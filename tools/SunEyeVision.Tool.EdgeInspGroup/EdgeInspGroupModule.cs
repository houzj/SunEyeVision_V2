using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;
using CircleEdgeInspTypes = SunEyeVision.Tool.CircleEdgeInsp;
using LineEdgeInspTypes = SunEyeVision.Tool.LineEdgeInsp;

namespace SunEyeVision.Tool.EdgeInspGroup;

/// <summary>
/// 边缘组合缺陷检测（原厂 DefectDetection/IMVSEdgeInspGroupModu）。
///
/// 定性：原厂托管类 <c>IMVSEdgeInspGroupModuTool : VmModule</c>（反编译 IMVSEdgeInspGroupModuCs:62），
/// 不是 <c>VmModuleSet</c>；<c>IsContainsModel=true / IsDynamicModu=true / IsImportProcess=true</c>（:91-95）。
/// 参数页用 <c>AddList_EdgeInspGroup</c>（AlgorithmTab.xml:22）承载两类子项：
/// <c>LineEdgeIns</c>（:26，直线边缘检测）/ <c>CircleEdgeIns</c>（:813，圆弧边缘检测）。
/// 执行时逐子项复用已交付的 IMVSLineEdgeInspModu / IMVSCircleEdgeInspModu 算法，按列表顺序合并输出
/// （FlawNum / FlawRect / DefectSize / DefectArea / CaliperStart / CaliperEnd / DefectType /
/// EdgePoints / EdgePointStatus / Caliper Point / StandardCircle / StandardAnnulus / StandardLine）。
/// 模型：原厂直接存取二进制参数 <c>ModelData</c>（Cs:127-152），本类沿用同一键名做原样往返。
/// </summary>
public class EdgeInspGroupModule : SevModule
{
	public EdgeInspGroupModule(object param)
		: base(param, "IMVSEdgeInspGroupModu")
	{
	}

	/// <summary>原厂 <c>IsContainsModel = true</c>（Cs:91）。</summary>
	public override bool IsContainsModel => true;

	/// <summary>原厂 <c>IsDynamicModu = true</c>（Cs:93）：子项由参数页动态追加。</summary>
	public override bool IsDynamicModu => true;

	/// <summary>原厂 <c>IsImportProcess = true</c>（Cs:95）：导入流程时执行 ImportProcess。</summary>
	public override bool IsImportProcess => true;

	/// <summary>
	/// 原厂 <c>ImportProcess</c>（Cs:157-180）把圆弧子项的 <c>InputCircle</c> 输入改名成 <c>InputAnnulus</c>。
	/// 本仓参数页的动态输入由 <c>AddList_EdgeInspGroup.AddIo</c> 按 <c>ModuleParamRoot</c> 直接建
	/// <c>InputAnnulus</c>（AlgorithmTab.xml:1548），没有需要改名的 <c>InputCircle</c>；保留空实现以对齐接口。
	/// </summary>
	public override void ImportProcess()
	{
	}

	/// <summary>
	/// 参数页列表命令 → 字符串表规范化（同 LineFindGroupModule.OnBinaryParamChanged）：
	/// 控件把命令写二进制表（AddList_EdgeInspGroup.SetParamUnit:342-353），执行/保存/重开都读字符串表。
	/// </summary>
	protected override void OnBinaryParamChanged(string key)
	{
		if (!string.Equals(key, EdgeInspGroupParam.GroupListKey, StringComparison.Ordinal))
		{
			return;
		}
		if (!TryGetBinaryParam(key, out byte[] data) || data == null || data.Length == 0)
		{
			return;
		}
		string command = DecodeText(data);
		if (string.IsNullOrWhiteSpace(command))
		{
			return;
		}
		string current = TryGetParamOrNull(EdgeInspGroupParam.GroupListKey) ?? string.Empty;
		List<string> names = EdgeInspGroupParam.ApplyListCommand(current, command);
		string normalized = string.Join(" ", names);
		SetParamValue(EdgeInspGroupParam.GroupListKey, normalized);
		SetBinaryParamValue(EdgeInspGroupParam.GroupListKey, EncodeText(normalized));
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		string listValue = ReadGroupListValue();
		List<EdgeInspGroupSubItemRef> references = EdgeInspGroupParam.RequireSubItems(listValue);

		var outcomes = new List<EdgeInspGroupItemOutcome>(references.Count);
		foreach (EdgeInspGroupSubItemRef reference in references)
		{
			EdgeInspGroupItem item = EdgeInspGroupParam.ReadItem(reference, TryGetParamOrNull,
				TryGetBinaryParamOrNull, ReadPortDouble, image.Width, image.Height);
			if (reference.Template == EdgeInspGroupTemplate.LineEdgeIns)
			{
				LineEdgeInspTypes.LineEdgeInspResultData result = LineEdgeInspTypes.LineEdgeInspAlgorithm.Run(
					image, item.StandardLine, item.Roi, item.LineOptions);
				outcomes.Add(EdgeInspGroupAggregator.FromLine(reference, result));
			}
			else
			{
				CircleEdgeInspTypes.CircleEdgeInspResultData result = CircleEdgeInspTypes.CircleEdgeInspAlgorithm.Run(
					image, item.StandardAnnulus, item.RoiAnnulus, item.CircleOptions);
				outcomes.Add(EdgeInspGroupAggregator.FromCircle(reference, result));
			}
		}
		EdgeInspGroupAggregate aggregate = EdgeInspGroupAggregator.Merge(outcomes);

		PublishResult(aggregate);
	}

	/// <summary>输入图像：端口 <c>InputImage/InImage</c>（IMVSEdgeInspGroupModu.xml:31-38）。</summary>
	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"边缘组合缺陷检测缺少输入端口 InputImage（检查 IMVSEdgeInspGroupModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"边缘组合缺陷检测缺少输入端口 InputImage/InImage（检查 IMVSEdgeInspGroupModu.xml 声明）");
		object raw = leaf.GetValue(ExecuteCount, 0);
		if (raw is ImageData direct && direct.ImageBuffer != null && direct.Width > 0 && direct.Height > 0)
		{
			return direct;
		}
		if (raw is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk)
		{
			byte[] buffer = chunk.GetData();
			int width = ReadLeafInt("InputImage", "InImageWidth");
			int height = ReadLeafInt("InputImage", "InImageHeight");
			int pixelFormat = ReadLeafInt("InputImage", "InImagePixelFormat");
			if (buffer == null || buffer.Length == 0 || width <= 0 || height <= 0)
			{
				throw new InvalidOperationException(
					$"边缘组合缺陷检测未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
					$"尺寸={width}x{height}，像素格式={pixelFormat}");
			}
			return new ImageData
			{
				ImageBuffer = buffer,
				Size = buffer.Length,
				Width = width,
				Height = height,
				PixelFormat = ImageData.GetPixelFormatByProtocol((uint)pixelFormat),
				DetailedPixelFormat = (uint)pixelFormat
			};
		}
		throw new InvalidOperationException(
			$"边缘组合缺陷检测未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
	}

	private int ReadLeafInt(string portName, string leafName)
	{
		object value = Inputs[portName]?.Children[leafName]?.GetValue(ExecuteCount, 0);
		return value == null ? 0 : Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	private string TryGetParamOrNull(string key)
	{
		return TryGetParam(key, out string value) ? value : null;
	}

	private byte[] TryGetBinaryParamOrNull(string key)
	{
		return TryGetBinaryParam(key, out byte[] value) ? value : null;
	}

	/// <summary>
	/// 动态输入端口值（AddList_EdgeInspGroup.AddIo:221-239 建的 <c>&lt;参数名&gt;_&lt;Hash&gt;</c>）。
	///
	/// 只读「已连上游」的端口（<c>RelateIO != null</c>，与 LineFindGroupModule.ReadInheritedRoi:172-179 同口径）：
	/// 端口存在但未连接时值是 0，若直接取会把参数页填写的 ROI/标量参数覆盖成全 0。
	/// 未连接返回 null，调用方退回参数表同名键。
	/// </summary>
	private double? ReadPortDouble(string key)
	{
		SevIO port = Inputs[key];
		if (port == null || port.RelateIO == null)
		{
			return null;
		}
		object value = port.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			return null;
		}
		try
		{
			return Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>读列表值：优先字符串表（模块已归一），回退二进制表（兼容旧方案/控件命令残留）。</summary>
	private string ReadGroupListValue()
	{
		string text = TryGetParamOrNull(EdgeInspGroupParam.GroupListKey);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		if (TryGetBinaryParam(EdgeInspGroupParam.GroupListKey, out byte[] data) && data != null && data.Length > 0)
		{
			string binaryText = DecodeText(data);
			if (!binaryText.StartsWith("Add:", StringComparison.Ordinal)
				&& !binaryText.StartsWith("Delete:", StringComparison.Ordinal))
			{
				return binaryText;
			}
		}
		return null;
	}

	private static string DecodeText(byte[] data)
	{
		return Encoding.UTF8.GetString(data).TrimEnd('\0');
	}

	private static byte[] EncodeText(string value)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
		byte[] padded = new byte[bytes.Length + 1];
		Buffer.BlockCopy(bytes, 0, padded, 0, bytes.Length);
		return padded;
	}

	/// <summary>按 IMVSEdgeInspGroupModu.xml:63-166 的输出逐项回填（ModuStatus/ModuRunTime 由执行引擎统一上报）。</summary>
	private void PublishResult(EdgeInspGroupAggregate aggregate)
	{
		PublishOutputValue(RequireOutput("FlawNum"), new object[] { aggregate.Defects.Count });

		SevIO flawRect = RequireOutput("FlawRect");
		PublishOutputValue(Child(flawRect, "FlawCenterX"), Floats(aggregate.Defects, defect => defect.CenterX));
		PublishOutputValue(Child(flawRect, "FlawCenterY"), Floats(aggregate.Defects, defect => defect.CenterY));
		PublishOutputValue(Child(flawRect, "FlawWidth"), Floats(aggregate.Defects, defect => defect.Width));
		PublishOutputValue(Child(flawRect, "FlawHeight"), Floats(aggregate.Defects, defect => defect.Height));
		PublishOutputValue(Child(flawRect, "FlawAngle"), Floats(aggregate.Defects, defect => defect.AngleDeg));

		PublishOutputValue(RequireOutput("DefectSize"), Floats(aggregate.Defects, defect => defect.Length));
		PublishOutputValue(RequireOutput("DefectArea"), Floats(aggregate.Defects, defect => defect.Area));
		PublishOutputValue(RequireOutput("CaliperStart"), Ints(aggregate.Defects, defect => defect.CaliperStart));
		PublishOutputValue(RequireOutput("CaliperEnd"), Ints(aggregate.Defects, defect => defect.CaliperEnd));
		PublishOutputValue(RequireOutput("DefectType"), Ints(aggregate.Defects, defect => defect.DefectType));

		SevIO edgePoints = RequireOutput("EdgePoints");
		PublishOutputValue(Child(edgePoints, "EdgePointX"), Floats(aggregate.EdgePoints, point => point.X));
		PublishOutputValue(Child(edgePoints, "EdgePointY"), Floats(aggregate.EdgePoints, point => point.Y));
		PublishOutputValue(RequireOutput("EdgePointStatus"), Ints(aggregate.EdgePoints, point => point.Status));
		PublishOutputValue(RequireOutput("EdgePointNum"), new object[] { aggregate.EdgePoints.Count });

		SevIO caliperPoint = RequireOutput("Caliper Point");
		PublishOutputValue(Child(caliperPoint, "CalipIdeaPointX"),
			Floats(aggregate.CaliperPoints, point => point.X));
		PublishOutputValue(Child(caliperPoint, "CalipIdeaPointY"),
			Floats(aggregate.CaliperPoints, point => point.Y));
		PublishOutputValue(RequireOutput("CalipIdeaPointStatus"),
			Ints(aggregate.CaliperPoints, point => point.Status));
		PublishOutputValue(RequireOutput("CalipIdeaPointNum"), new object[] { aggregate.CaliperPoints.Count });

		SevIO standardCircle = RequireOutput("StandardCircle");
		PublishOutputValue(Child(standardCircle, "StandardCircleRadius"),
			Floats(aggregate.Circles, circle => circle.Radius));
		PublishOutputValue(Child(standardCircle, "StandardCircleCenterX"),
			Floats(aggregate.Circles, circle => circle.CenterX));
		PublishOutputValue(Child(standardCircle, "StandardCircleCenterY"),
			Floats(aggregate.Circles, circle => circle.CenterY));

		SevIO standardAnnulus = RequireOutput("StandardAnnulus");
		PublishOutputValue(Child(standardAnnulus, "StandardAnnulusCenterX"),
			Floats(aggregate.Annuli, annulus => annulus.CenterX));
		PublishOutputValue(Child(standardAnnulus, "StandardAnnulusCenterY"),
			Floats(aggregate.Annuli, annulus => annulus.CenterY));
		PublishOutputValue(Child(standardAnnulus, "StandardAnnulusInnerRadius"),
			Floats(aggregate.Annuli, annulus => annulus.InnerRadius));
		PublishOutputValue(Child(standardAnnulus, "StandardAnnulusOuterRadius"),
			Floats(aggregate.Annuli, annulus => annulus.OuterRadius));
		PublishOutputValue(Child(standardAnnulus, "StandardAnnulusStartAngle"),
			Floats(aggregate.Annuli, annulus => annulus.StartAngleDeg));
		PublishOutputValue(Child(standardAnnulus, "StandardAnnulusAngleExtend"),
			Floats(aggregate.Annuli, annulus => annulus.AngleExtentDeg));

		SevIO standardLine = RequireOutput("StandardLine");
		PublishOutputValue(Child(standardLine, "StandardLinePointStartX"),
			Floats(aggregate.Lines, line => line.StartX));
		PublishOutputValue(Child(standardLine, "StandardLinePointStartY"),
			Floats(aggregate.Lines, line => line.StartY));
		PublishOutputValue(Child(standardLine, "StandardLinePointEndX"),
			Floats(aggregate.Lines, line => line.EndX));
		PublishOutputValue(Child(standardLine, "StandardLinePointEndY"),
			Floats(aggregate.Lines, line => line.EndY));
		PublishOutputValue(RequireOutput("StandardLineAngle"), Floats(aggregate.Lines, line => line.AngleDeg));
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"边缘组合缺陷检测缺少输出端口 {portName}（检查 IMVSEdgeInspGroupModu.xml 声明）");
	}

	/// <summary>
	/// 取输出端口的叶子节点。SevIOCollection 的名字索引走模块级 <c>allIos</c> 平表
	/// （SevIOCollection.GetIO:68-89 + AddAllIO:265-276），嵌套组合的叶子也能按名字直接命中；
	/// 这里仍显式报错，避免端口名拼错时静默丢结果。
	/// </summary>
	private SevIO Child(SevIO parent, string leafName)
	{
		return parent.Children[leafName] ?? throw new InvalidOperationException(
			$"边缘组合缺陷检测输出端口 {parent.Name} 缺少叶子 {leafName}（检查 IMVSEdgeInspGroupModu.xml 声明）");
	}

	private static object[] Floats<T>(IReadOnlyList<T> values, Func<T, double> selector)
	{
		var payload = new object[values.Count];
		for (int index = 0; index < values.Count; index++)
		{
			payload[index] = (float)selector(values[index]);
		}
		return payload;
	}

	private static object[] Ints<T>(IReadOnlyList<T> values, Func<T, int> selector)
	{
		var payload = new object[values.Count];
		for (int index = 0; index < values.Count; index++)
		{
			payload[index] = selector(values[index]);
		}
		return payload;
	}
}
