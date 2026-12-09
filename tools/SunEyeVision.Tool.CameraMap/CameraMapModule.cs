using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.CameraMap;

/// <summary>
/// 相机映射模块（原厂 Calibration/IMVSCameraMapModu）。
///
/// 端口与参数声明沿用原厂包（IMVSCameraMapModu.xml / ...Algorithm.xml / ...AlgorithmTab.xml / ...Display.xml）。
/// 原厂执行链（IMVSCameraMapModu.dll，SHA256 9455BC13…）：
///   Process(0x18000b830) → GetProcessInput(0x18000a710) → ProcessAlg(0x18000bd20) → ProcessOutput(0x18000c450)。
///   - GetProcessInput 按 8 组读 TargetPointX/Y{n}（示教点）与 ObjectPointX/Y{n}（运行点）；
///     同组 4 个端口值个数必须一致且各为 1，否则返回 -0x1fffffff（0xE0000001）。
///   - ProcessAlg 按 (object, target) 调用 AddAlignPairPoint，再 Run；0 对点时 Process 返回 0xE0000309。
///     参数页列序：TargetPoint 渲染在左（示教点），ObjectPoint 渲染在右（运行点）
///     （controls/SunEyeVision.XmlUi/styles/paramusercontroldatatemplate.xaml:1902,1911,2063-2067），
///     故端口映射为 TargetPoint=示教点、ObjectPoint=运行点，写盘矩阵方向为示教→运行（与实机 .iwcal 一致）。
///   - ProcessOutput 依次写 CalibStatus、ScaleX、ScaleY、TranslateX、TranslateY、Rotate、Scale、Skew、Aspect；
///     ScaleX/Y 来自 CameraMap 的 RatioX/RatioY，其余来自矩阵转参数。
///   - WriteCalibFile 直接把 GetTargetMatrix 的 9 个 float 写成 36 字节 .iwcal。
///
/// 参数（Algorithm.xml:3-35、AlgorithmTab.xml:1799-1965）：
///   - SaveCalibPath：「生成标定文件」命令参数，SetParam 里 Path 非空时 ProcessCalibMatrix + WriteCalibFile；
///   - CalibPathName：标定文件路径；RefreshFileEnable=True 时每次执行后写该路径；
///   - Data1..Data8：点对启用位，值格式 DataN#K（SetParam 用 sscanf("Data%d#%d")，K≠0 启用第 N 组）；
///   - HomoFreedom：1=Perspective、2=Affine、3=Similarity（默认 1）；
///   - WeightFun / WeightFactor：原厂传给 MVDCameraMapCpp 的鲁棒权重（1 最小二乘/2 Huber/3 Tukey，默认 3/20）。
///
/// 未证实项：WeightFun/WeightFactor 的鲁棒迭代未实现（本实现为最小二乘），仅做取值校验；
/// 透视档的结果字段分解无原厂证据。详见 CameraMapAlgorithm 注释。
/// </summary>
public class CameraMapModule : SevModule
{
	private const int MaxGroupCount = 8;

	/// <summary>第 1、2 组原厂端口名带 Point 后缀，第 3~8 组没有（IMVSCameraMapModu.xml:31-126）。</summary>
	private static readonly string[] TargetGroupNames =
	{
		"TargetPointInput1", "TargetPointInput2", "TargetInput3", "TargetInput4",
		"TargetInput5", "TargetInput6", "TargetInput7", "TargetInput8"
	};

	private static readonly string[] ObjectGroupNames =
	{
		"ObjectPointInput1", "ObjectPointInput2", "ObjectInput3", "ObjectInput4",
		"ObjectInput5", "ObjectInput6", "ObjectInput7", "ObjectInput8"
	};

	// 原厂模块契约：构造只接收 proInfo 单参（CreateModuleToolRe 用 new object[1]{proInfo} 反射创建）。
	public CameraMapModule(object param)
		: base(param, "IMVSCameraMapModu")
	{
	}

	public override void ExecuteModule()
	{
		bool[] enabled = ReadEnabledGroups();
		List<CameraMapPair> pairs = new List<CameraMapPair>();

		for (int index = 0; index < MaxGroupCount; index++)
		{
			if (!enabled[index])
			{
				continue;
			}

			int number = index + 1;
			string suffix = number.ToString(CultureInfo.InvariantCulture);
			double? teachX = ReadLeaf(TargetGroupNames[index], "TargetPointX" + suffix, number, "示教点 X");
			double? teachY = ReadLeaf(TargetGroupNames[index], "TargetPointY" + suffix, number, "示教点 Y");
			double? runX = ReadLeaf(ObjectGroupNames[index], "ObjectPointX" + suffix, number, "运行点 X");
			double? runY = ReadLeaf(ObjectGroupNames[index], "ObjectPointY" + suffix, number, "运行点 Y");

			int present = (teachX.HasValue ? 1 : 0) + (teachY.HasValue ? 1 : 0) + (runX.HasValue ? 1 : 0) + (runY.HasValue ? 1 : 0);
			if (present == 0)
			{
				continue;
			}
			if (present != 4)
			{
				throw new InvalidOperationException(
					$"相机映射第 {number} 组只有 {present}/4 个坐标有值：" +
					"原厂 GetProcessInput(0x18000a710) 要求同组示教/运行共 4 个端口值个数一致且各为 1，否则返回 0xE0000001。");
			}

			pairs.Add(new CameraMapPair(
				new CameraMapPoint(teachX.Value, teachY.Value),
				new CameraMapPoint(runX.Value, runY.Value)));
		}

		if (pairs.Count < CameraMapAlgorithm.MinimumPairCount)
		{
			throw new InvalidOperationException(
				$"相机映射没有可用的点对（当前 {pairs.Count} 对）：" +
				"原厂 CameraMapCpp.h:30 要求至少 2 对，Process 在 0 对时返回 0xE0000309；" +
				"启用位由 DataN 参数（DataN#K，K≠0 启用）控制。");
		}

		int homoFreedom = ReadIntParam("HomoFreedom", CameraMapAlgorithm.FreedomPerspective, CameraMapAlgorithm.FreedomPerspective, CameraMapAlgorithm.FreedomSimilarity);
		// 原厂把 HomoFreedom/WeightFun/WeightFactor 原样转给 MVDCameraMapCpp.SetRunParam(0x18000ce30)；
		// 本实现未做鲁棒迭代，仅按原厂值域校验，避免非法值被静默接受。
		ReadIntParam("WeightFun", 3, 1, 3);
		ReadIntParam("WeightFactor", 20, 1, 200);

		CameraMapOutcome outcome = CameraMapAlgorithm.Run(new CameraMapInput(pairs, homoFreedom));

		PublishOutputValue(RequireOutput("ScaleX"), new object[] { (float)outcome.ScaleX });
		PublishOutputValue(RequireOutput("ScaleY"), new object[] { (float)outcome.ScaleY });
		PublishOutputValue(RequireOutput("TranslateX"), new object[] { (float)outcome.TranslateX });
		PublishOutputValue(RequireOutput("TranslateY"), new object[] { (float)outcome.TranslateY });
		PublishOutputValue(RequireOutput("Rotate"), new object[] { (float)outcome.Rotate });
		PublishOutputValue(RequireOutput("Scale"), new object[] { (float)outcome.Scale });
		PublishOutputValue(RequireOutput("Skew"), new object[] { (float)outcome.Skew });
		PublishOutputValue(RequireOutput("Aspect"), new object[] { (float)outcome.Aspect });
		PublishOutputValue(RequireOutput("CalibStatus"), new object[] { outcome.CalibStatus });

		SaveCalibrationFile(outcome.Matrix);

		// 原厂 ProcessAlg 成功即把状态置 1（OK），ProcessOutput 只在状态为 1 时写各结果字段。
		ReportedResultOk = true;
	}

	/// <summary>
	/// 读 Data1..Data8 的启用位。原厂 SetParam(0x18000ce30) 用 sscanf("Data%d#%d") 解析参数值，
	/// 把第二个数 K 写到 this+0x18+N*4（N 为第一个数），GetProcessInput 只读启用位非 0 的组。
	/// 方案里没有任何 DataN（例如直接 new 模块自测）时按全部 8 组尝试，空组自然跳过。
	/// </summary>
	private bool[] ReadEnabledGroups()
	{
		bool[] enabled = new bool[MaxGroupCount];
		bool anyDeclared = false;
		for (int index = 0; index < MaxGroupCount; index++)
		{
			string paramName = "Data" + (index + 1).ToString(CultureInfo.InvariantCulture);
			if (!TryGetParam(paramName, out string raw) || string.IsNullOrWhiteSpace(raw))
			{
				continue;
			}

			anyDeclared = true;
			if (!TryParseDataTag(raw.Trim(), out int group, out int flag))
			{
				throw new InvalidOperationException(
					$"相机映射参数 {paramName} 的值「{raw}」格式非法（原厂 sscanf 期望 DataN#K，如 Data1#1）。");
			}
			if (group < 1 || group > MaxGroupCount)
			{
				throw new InvalidOperationException(
					$"相机映射参数 {paramName} 的值「{raw}」指向第 {group} 组，超出 1~8 组（IMVSCameraMapModu.xml:29-127）。");
			}
			enabled[group - 1] = flag != 0;
		}

		if (!anyDeclared)
		{
			for (int index = 0; index < MaxGroupCount; index++)
			{
				enabled[index] = true;
			}
		}
		return enabled;
	}

	/// <summary>
	/// 解析点对启用位参数值 <c>DataN#K</c>。原厂用 sscanf("Data%d#%d")，只取前两个十进制整数，
	/// 尾部多余内容会被忽略；这里保持同样口径（允许尾部附加文本），但不接受前缀/分隔符错误。
	/// </summary>
	internal static bool TryParseDataTag(string text, out int group, out int flag)
	{
		group = 0;
		flag = 0;
		if (string.IsNullOrEmpty(text) || !text.StartsWith("Data", StringComparison.Ordinal))
		{
			return false;
		}

		int index = 4;
		int start = index;
		while (index < text.Length && char.IsDigit(text[index]))
		{
			index++;
		}
		if (index == start || index >= text.Length || text[index] != '#')
		{
			return false;
		}
		if (!int.TryParse(text.Substring(start, index - start), NumberStyles.Integer, CultureInfo.InvariantCulture, out group))
		{
			return false;
		}

		index++;
		start = index;
		if (index < text.Length && (text[index] == '-' || text[index] == '+'))
		{
			index++;
		}
		while (index < text.Length && char.IsDigit(text[index]))
		{
			index++;
		}
		return index > start
			&& int.TryParse(text.Substring(start, index - start), NumberStyles.Integer, CultureInfo.InvariantCulture, out flag);
	}

	/// <summary>
	/// 读一组里的一个坐标叶子。组端口不存在或声明缺叶子按声明错误抛出；
	/// 无值返回 null（原厂按值个数 0 处理：整组 0 个值跳过，部分有值报错）。
	/// </summary>
	private double? ReadLeaf(string groupName, string leafName, int number, string displayName)
	{
		SevIO group = Inputs[groupName] ?? throw new InvalidOperationException(
			$"相机映射缺少输入端口 {groupName}（检查 IMVSCameraMapModu.xml 声明）");
		SevIO leaf = group.Children[leafName] ?? throw new InvalidOperationException(
			$"相机映射缺少输入端口 {groupName}/{leafName}（检查 IMVSCameraMapModu.xml 声明）");

		object value = leaf.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			return null;
		}

		if (value is Array array)
		{
			if (array.Length == 0)
			{
				return null;
			}
			if (array.Length != 1)
			{
				throw new InvalidOperationException(
					$"相机映射第 {number} 组{displayName}本次有 {array.Length} 个值：" +
					"原厂 GetProcessInput(0x18000a710) 要求每个端口值个数为 1，否则返回 0xE0000001。");
			}
			value = array.GetValue(0);
			if (value == null)
			{
				return null;
			}
		}

		double result = Convert.ToDouble(value, CultureInfo.InvariantCulture);
		if (double.IsNaN(result) || double.IsInfinity(result))
		{
			throw new InvalidOperationException($"相机映射第 {number} 组{displayName}为非法数值（NaN/Inf）。");
		}
		return result;
	}

	private int ReadIntParam(string key, int defaultValue, int minimum, int maximum)
	{
		if (!TryGetParam(key, out string text) || string.IsNullOrWhiteSpace(text))
		{
			return defaultValue;
		}
		if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidOperationException(
				$"相机映射参数 {key} 的值「{text}」不是整数（原厂取值 {minimum}~{maximum}）。");
		}
		if (value < minimum || value > maximum)
		{
			throw new InvalidOperationException(
				$"相机映射参数 {key}={value} 越界（原厂取值 {minimum}~{maximum}）。");
		}
		return value;
	}

	private bool ReadBoolParam(string key)
	{
		return TryGetParam(key, out string text)
			&& !string.IsNullOrWhiteSpace(text)
			&& text.Trim().Equals("True", StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>
	/// 落盘：SaveCalibPath 非空即写（对应原厂 SetParam("SaveCalibPath") 的「生成标定文件」命令）；
	/// 否则 RefreshFileEnable=True 且 CalibPathName 非空时写（对应 ProcessAlg 每次执行后 WriteCalibFile）。
	/// </summary>
	private void SaveCalibrationFile(float[] matrix)
	{
		string savePath = ParamText("SaveCalibPath");
		if (savePath.Length > 0)
		{
			CameraMapCalibFile.Write(savePath, matrix);
			return;
		}

		if (ReadBoolParam("RefreshFileEnable"))
		{
			string refreshPath = ParamText("CalibPathName");
			if (refreshPath.Length > 0)
			{
				CameraMapCalibFile.Write(refreshPath, matrix);
			}
		}
	}

	private string ParamText(string key)
	{
		return TryGetParam(key, out string text) && text != null ? text.Trim() : string.Empty;
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"相机映射缺少输出端口 {portName}（检查 IMVSCameraMapModu.xml 声明）");
	}
}
