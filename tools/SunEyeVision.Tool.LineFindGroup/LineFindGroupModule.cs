using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.LineFindGroup;

/// <summary>
/// 直线查找组合模块（原厂 Location/IMVSLineFindGroupModu）。
///
/// 定性：普通节点（ToolItemInfo.xml 无 displayType），原厂托管类 <c>IMVSLineFindGroupModuTool : VmModule</c>
/// （反编译 Cs:348），不是 <c>VmModuleSet</c>。参数页用 <c>AddList_EdgeInspGroup</c> 承载多个“直线查找”
/// 子项（AlgorithmTab.xml:11-17），执行时把各子项卡尺检出的点集合并后做一次组级鲁棒拟合。
///
/// 参数/ROI 键名（Cs:421-466）：<c>LineFindGroupList</c> = <c>HASH_LineFind ...</c>；
/// 子项参数 = <c>&lt;参数名&gt;_&lt;Hash&gt;</c>（UserStringData）；
/// 子项 ROI = <c>RoiType_&lt;Hash&gt;</c>（UserBytesData）。
/// 模型 = 参数派生的 XML（Cs:417-520），本类按同一键格式往返。
/// </summary>
public class LineFindGroupModule : SevModule
{
	/// <summary>参数页列表键（AddList_EdgeInspGroup 的 ComName，AlgorithmTab.xml:11）。</summary>
	private const string GroupListKey = "LineFindGroupList";

	public LineFindGroupModule(object param)
		: base(param, "IMVSLineFindGroupModu")
	{
	}

	/// <summary>原厂 <c>IMVSLineFindGroupModuTool.IsContainsModel = true</c>（Cs:385）。</summary>
	public override bool IsContainsModel => true;

	/// <summary>原厂 <c>IsDynamicModu = true</c>（Cs:387）：子项由参数页动态追加输入/列表项。</summary>
	public override bool IsDynamicModu => true;

	/// <summary>原厂 <c>IsConfigTriggerSaveModel = true</c>（Cs:389）：参数变更时模型参与撤销/重做。</summary>
	public override bool IsConfigTriggerSaveModel => true;

	/// <summary>
	/// 参数页 <c>AddList_EdgeInspGroup</c> 的列表存储桥。
	///
	/// 该控件按原厂口径用 <c>IUserBytesData</c> 写“命令字符串”到 <c>LineFindGroupList</c>
	/// （AddList_EdgeInspGroup.cs:150、SubData_EdgeInspGroup.cs:55），但 v2 的参数存储把
	/// 字符串参数与二进制参数放在两张表（SevEngineWorld.Parameters / BinaryParameters）。
	/// 控件层已同步把命令归一到字符串表（AddList.cs 的 TrackListCommand），这里保留模块侧消费：
	/// 一是兼容只有二进制命令的旧方案，二是把命令再确认成 <c>HASH_LineFind ...</c> 规范列表并双写两表，
	/// 保证执行、保存、重开一致（命令应用幂等，与控件层重复应用不会产生重复子项）。
	/// </summary>
	protected override void OnBinaryParamChanged(string key)
	{
		if (!string.Equals(key, GroupListKey, StringComparison.Ordinal))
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

		string current = TryGetParamOrNull(GroupListKey) ?? string.Empty;
		List<string> names = LineFindGroupParam.ApplyListCommand(current, command);
		string normalized = string.Join(" ", names);
		SetParamValue(GroupListKey, normalized);
		SetBinaryParamValue(GroupListKey, EncodeText(normalized));
	}

	public override void ExecuteModule()
	{
		ImageData image = ReadInputImage();
		LineFindGroupOptions options = LineFindGroupParam.ReadOptions(TryGetParamOrNull);
		string listValue = ReadGroupListValue();
		List<LineFindGroupSubItemRef> references = LineFindGroupParam.ParseList(listValue);
		if (references.Count == 0)
		{
			throw new InvalidOperationException(
				"直线查找组合没有直线查找子项：请在参数页“直线查找列表”中点添加（最多 3 项）。");
		}
		if (references.Count > LineFindGroupAlgorithm.MaxSubItemCount)
		{
			throw new InvalidOperationException(
				$"直线查找组合最多 {LineFindGroupAlgorithm.MaxSubItemCount} 个直线查找子项（当前 {references.Count} 个）。");
		}

		var items = new List<LineFindGroupItem>(references.Count);
		foreach (LineFindGroupSubItemRef reference in references)
		{
			RoiLineCaliper? inheritedRoi = ReadInheritedRoi(reference.Hash, image.Width, image.Height);
			items.Add(LineFindGroupParam.ReadItem(reference, TryGetParamOrNull, TryGetBinaryParamOrNull,
				image.Width, image.Height, inheritedRoi));		}

		long started = Stopwatch.GetTimestamp();
		LineFindGroupOutcome outcome = LineFindGroupAlgorithm.Run(image, items, options);
		double runTime = System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds;

		PublishResult(outcome, runTime);
	}

	/// <summary>
	/// 读输入图像：直连时端口值是 <see cref="ImageData"/>；上游模块结果回写时按原厂口径承载为 chunk
	/// （同 LineFindModule.ReadInputImage / SevIO.SetValueFromServer 的 ImageType 分支）。
	/// </summary>
	private ImageData ReadInputImage()
	{
		SevIO port = Inputs["InputImage"] ?? throw new InvalidOperationException(
			"直线查找组合缺少输入端口 InputImage（检查 IMVSLineFindGroupModu.xml 声明）");
		SevIO leaf = port.Children["InImage"] ?? throw new InvalidOperationException(
			"直线查找组合缺少输入端口 InputImage/InImage（检查 IMVSLineFindGroupModu.xml 声明）");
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
					$"直线查找组合未取到输入图像（InputImage.InImage）：chunk 缓冲={(buffer == null ? "null" : buffer.Length + " 字节")}，" +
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
			$"直线查找组合未取到输入图像（InputImage.InImage）：值={(raw == null ? "null" : raw.GetType().Name)}");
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
	/// 子项 ROI 继承：AddList_EdgeInspGroup 给每个子项追加 InputROI 输入端口
	/// （ChangeParamName 后缀 <c>_&lt;Hash&gt;</c>，AddList_EdgeInspGroup.cs:241-258）。
	/// 继承值优先于参数页绘制值（与 LineFind.MultiLineFind 的继承口径一致）；未连接返回 null。
	/// </summary>
	private RoiLineCaliper? ReadInheritedRoi(string hash, int imageWidth, int imageHeight)
	{
		string suffix = "_" + hash;
		if (Inputs["roicenterx" + suffix]?.RelateIO == null
			&& Inputs["roiwidth" + suffix]?.RelateIO == null
			&& Inputs["roiheight" + suffix]?.RelateIO == null)
		{
			return null;
		}
		double centerX = ReadInputDouble("roicenterx" + suffix, 0);
		double centerY = ReadInputDouble("roicentery" + suffix, 0);
		double width = ReadInputDouble("roiwidth" + suffix, 0);
		double height = ReadInputDouble("roiheight" + suffix, 0);
		double angle = ReadInputDouble("roiangle" + suffix, 0);
		if (!(width > 0) || !(height > 0))
		{
			return null;
		}
		return LineFindGroupParam.LineCaliperFromBox(centerX, centerY, width, height, angle, imageWidth, imageHeight);
	}

	private double ReadInputDouble(string portName, double fallback)
	{
		object value = Inputs[portName]?.GetValue(ExecuteCount, 0);
		return value == null ? fallback : Convert.ToDouble(value, CultureInfo.InvariantCulture);
	}

	/// <summary>读列表值：优先字符串表（模块已归一），回退二进制表（兼容旧方案/控件命令残留）。</summary>
	private string ReadGroupListValue()
	{
		string text = TryGetParamOrNull(GroupListKey);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		if (TryGetBinaryParam(GroupListKey, out byte[] data) && data != null && data.Length > 0)
		{
			string binaryText = DecodeText(data);
			// 旧方案/控件残留可能只有一条 Add:/Delete: 命令，无法据此还原列表，按“无子项”报错更诚实。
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

	/// <summary>按 IMVSLineFindGroupModu.xml 的 Output 分类逐字回填。</summary>
	private void PublishResult(LineFindGroupOutcome outcome, double runTime)
	{
		PublishOutputValue(RequireOutput("ModuRunTime"), new object[] { (float)runTime });
		// ModuStatus 由执行引擎统一发布；这里只自报判据结果（与 LineFind 同口径）。
		ReportedResultOk = outcome.Passed;

		SevIO line = RequireOutput("OutputLine");
		PublishOutputValue(line.Children["LineStartPoint"].Children["LineStartPointX"], new object[] { (float)outcome.StartX });
		PublishOutputValue(line.Children["LineStartPoint"].Children["LineStartPointY"], new object[] { (float)outcome.StartY });
		PublishOutputValue(line.Children["LineEndPoint"].Children["LineEndPointX"], new object[] { (float)outcome.EndX });
		PublishOutputValue(line.Children["LineEndPoint"].Children["LineEndPointY"], new object[] { (float)outcome.EndY });

		PublishOutputValue(RequireOutput("LineAngle"), new object[] { (float)outcome.AngleDegrees });
		PublishOutputValue(RequireOutput("LineFitScore"), new object[] { (float)outcome.FitError });
		PublishOutputValue(RequireOutput("LineFitStatus"), new object[] { outcome.FitStatus });
		PublishOutputValue(RequireOutput("FitPointNum"), new object[] { outcome.TotalPointCount });
		PublishOutputValue(RequireOutput("FitUsedPointNum"), new object[] { outcome.UsedPointCount });

		SevIO fittingPoint = RequireOutput("OutputFittingPoint");
		PublishOutputValue(fittingPoint.Children["FitPointX"], outcome.Edges.Select(edge => (object)(float)edge.X).ToArray());
		PublishOutputValue(fittingPoint.Children["FitPointY"], outcome.Edges.Select(edge => (object)(float)edge.Y).ToArray());
		PublishOutputValue(RequireOutput("FitDist"), outcome.Edges.Select(edge => (object)(float)edge.Distance).ToArray());
		PublishOutputValue(RequireOutput("FitUsedPoint"), outcome.Edges.Select(edge => (object)(edge.Used ? 1 : 0)).ToArray());

		SevIO boundingRect = RequireOutput("MinBoudingRect");
		PublishOutputValue(boundingRect.Children["CenterPoint"].Children["CenterX"],
			outcome.MinBoundingRects.Select(box => (object)(float)box.CenterX).ToArray());
		PublishOutputValue(boundingRect.Children["CenterPoint"].Children["CenterY"],
			outcome.MinBoundingRects.Select(box => (object)(float)box.CenterY).ToArray());
		PublishOutputValue(boundingRect.Children["BoxWidth"],
			outcome.MinBoundingRects.Select(box => (object)(float)box.Width).ToArray());
		PublishOutputValue(boundingRect.Children["BoxHeight"],
			outcome.MinBoundingRects.Select(box => (object)(float)box.Height).ToArray());
		PublishOutputValue(boundingRect.Children["Angle"],
			outcome.MinBoundingRects.Select(box => (object)(float)box.AngleDegrees).ToArray());

		SevIO caliperBox = RequireOutput("DetectCaliperBox");
		PublishOutputValue(caliperBox.Children["DetectCaliperCenterPoint"].Children["DetectCaliperCenterX"],
			outcome.DetectCaliperBoxes.Select(box => (object)(float)box.CenterX).ToArray());
		PublishOutputValue(caliperBox.Children["DetectCaliperCenterPoint"].Children["DetectCaliperCenterY"],
			outcome.DetectCaliperBoxes.Select(box => (object)(float)box.CenterY).ToArray());
		PublishOutputValue(caliperBox.Children["DetectCaliperWidth"],
			outcome.DetectCaliperBoxes.Select(box => (object)(float)box.Width).ToArray());
		PublishOutputValue(caliperBox.Children["DetectCaliperHeight"],
			outcome.DetectCaliperBoxes.Select(box => (object)(float)box.Height).ToArray());
		PublishOutputValue(caliperBox.Children["DetectCaliperAngle"],
			outcome.DetectCaliperBoxes.Select(box => (object)(float)box.AngleDegrees).ToArray());
	}

	private SevIO RequireOutput(string portName)
	{
		return Outputs[portName] ?? throw new InvalidOperationException(
			$"直线查找组合缺少输出端口 {portName}（检查 IMVSLineFindGroupModu.xml 声明）");
	}

	/// <summary>
	/// 模型 = 参数派生 XML（原厂 Cs:417-471）：逐子项收集 20 个参数键与 3 个 ROI 键，
	/// 参数按 <c>键#值</c> 保存，ROI 按 Base64 保存；列表为空时返回 null（原厂同口径）。
	/// 原厂 XML 节点由 Hik.Xml BaseNode 生成，本实现保持相同的键名与层级语义，元素名按结果类命名。
	/// </summary>
	public override byte[] GetModel()
	{
		List<LineFindGroupSubItemRef> references = LineFindGroupParam.ParseList(ReadGroupListValue());
		if (references.Count == 0)
		{
			return null;
		}
		var root = new XElement("IMVSLineFindGroupModelData");
		var infos = new XElement("LineFindInfos");
		root.Add(infos);
		foreach (LineFindGroupSubItemRef reference in references)
		{
			string suffix = "_" + reference.Hash;
			var info = new XElement("IMVSLineParam", new XAttribute("NameString", reference.Name));
			foreach (string key in LineFindGroupParam.SubItemParameterKeys)
			{
				string value = TryGetParamOrNull(key + suffix);
				if (value != null)
				{
					info.Add(new XElement("ParamsString", key + suffix + "#" + value));
				}
			}
			var roiParams = new XElement("ROIParams");
			foreach (string key in LineFindGroupParam.SubItemRoiKeys)
			{
				byte[] value = TryGetBinaryParamOrNull(key + suffix);
				if (value != null)
				{
					roiParams.Add(new XElement("IMVSLineROIParam",
						new XAttribute("ParamKey", key + suffix),
						new XAttribute("ParamValue", Convert.ToBase64String(value))));
				}
			}
			info.Add(roiParams);
			infos.Add(info);
		}
		return Encoding.UTF8.GetBytes(root.ToString(SaveOptions.DisableFormatting));
	}

	/// <summary>导入模型：先按当前列表逐项 Delete，再按模型逐项 Add 并回填参数/ROI（原厂 Cs:473-520 同序）。</summary>
	public override void ImportModel(object model)
	{
		byte[] data = model as byte[];
		if (data == null && model is string modelText)
		{
			data = Encoding.UTF8.GetBytes(modelText);
		}
		if (data == null)
		{
			return;
		}

		foreach (LineFindGroupSubItemRef reference in LineFindGroupParam.ParseList(TryGetParamOrNull(GroupListKey)))
		{
			// 原厂逐项写 "Delete:<Hash>" 通知参数页删行（Cs:478-488）。
			Params[GroupListKey] = "Delete:" + reference.Hash;
		}

		XDocument document;
		try
		{
			using var stream = new MemoryStream(data);
			document = XDocument.Load(stream);
		}
		catch (Exception)
		{
			return;
		}

		XElement root = document.Root;
		if (root == null)
		{
			return;
		}
		var names = new List<string>();
		foreach (XElement info in root.Element("LineFindInfos")?.Elements("IMVSLineParam") ?? Enumerable.Empty<XElement>())
		{
			string name = (string)info.Attribute("NameString");
			if (string.IsNullOrWhiteSpace(name))
			{
				continue;
			}
			names.Add(name);
			foreach (XElement parameter in info.Elements("ParamsString"))
			{
				string text = parameter.Value ?? string.Empty;
				int split = text.IndexOf('#');
				if (split <= 0)
				{
					continue;
				}
				Params[text.Substring(0, split)] = text.Substring(split + 1);
			}
			foreach (XElement roi in info.Element("ROIParams")?.Elements("IMVSLineROIParam") ?? Enumerable.Empty<XElement>())
			{
				string key = (string)roi.Attribute("ParamKey");
				string value = (string)roi.Attribute("ParamValue");
				if (string.IsNullOrEmpty(key) || value == null)
				{
					continue;
				}
				try
				{
					SetBinaryParamValue(key, Convert.FromBase64String(value));
				}
				catch (FormatException)
				{
					// 单个 ROI 值损坏不阻断其余子项的导入（原厂 import 亦整体 try/catch）。
				}
			}
		}

		// 原厂逐项写 "Add:<Hash>_LineFind"（Cs:501）；本产品无服务端命令解析，
		// 最终把列表值规范化为空格分隔的列表项，保证重开方案时能读回全部子项。
		if (names.Count > 0)
		{
			string normalized = string.Join(" ", names);
			Params[GroupListKey] = normalized;
			// 同步二进制表：参数页控件按二进制值恢复列表。
			SetBinaryParamValue(GroupListKey, EncodeText(normalized));
		}
	}
}
