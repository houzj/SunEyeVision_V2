using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;
using CircleEdgeInspTypes = SunEyeVision.Tool.CircleEdgeInsp;
using LineEdgeInspTypes = SunEyeVision.Tool.LineEdgeInsp;

namespace SunEyeVision.Tool.EdgeInspGroup;

/// <summary>子项模板（AlgorithmTab.xml 的 AddItemTemplates/SubModuleInfo/@Name，逐字）。</summary>
internal enum EdgeInspGroupTemplate
{
	/// <summary>AlgorithmTab.xml:26 <c>SubModuleInfo Name="LineEdgeIns"</c> → 单工具 IMVSLineEdgeInspModu。</summary>
	LineEdgeIns,

	/// <summary>AlgorithmTab.xml:813 <c>SubModuleInfo Name="CircleEdgeIns"</c> → 单工具 IMVSCircleEdgeInspModu。</summary>
	CircleEdgeIns
}

/// <summary>参数页列表项：<c>&lt;Hash&gt;_&lt;模板名&gt;</c>（AddList_EdgeInspGroup.ParseValue:323-333）。</summary>
internal readonly struct EdgeInspGroupSubItemRef
{
	public EdgeInspGroupSubItemRef(string hash, EdgeInspGroupTemplate template)
	{
		Hash = hash;
		Template = template;
	}

	public string Hash { get; }

	public EdgeInspGroupTemplate Template { get; }

	public string TemplateName => Template == EdgeInspGroupTemplate.LineEdgeIns ? "LineEdgeIns" : "CircleEdgeIns";

	public string Name => Hash + "_" + TemplateName;
}

/// <summary>一个子项的执行输入（参数快照，取自 <c>&lt;参数名&gt;_&lt;Hash&gt;</c> 或动态输入端口）。</summary>
internal sealed class EdgeInspGroupItem
{
	public EdgeInspGroupSubItemRef Reference;
	public bool StandardInput;
	public LineEdgeInspTypes.LineSegment? StandardLine;
	public LineEdgeInspTypes.RoiBox? Roi;
	public CircleEdgeInspTypes.AnnulusBox? StandardAnnulus;
	public CircleEdgeInspTypes.AnnulusBox? RoiAnnulus;
	public LineEdgeInspTypes.LineEdgeInspOptions LineOptions;
	public CircleEdgeInspTypes.CircleEdgeInspOptions CircleOptions;

	public string Name => Reference.Name;

	public EdgeInspGroupTemplate Template => Reference.Template;
}

/// <summary>
/// 边缘组合缺陷检测的参数读取。
///
/// 键名口径（原厂 Group 把子项参数并入模块自身参数表，后缀 <c>_&lt;Hash&gt;</c>）：
///   AddList_EdgeInspGroup.DoAdd:152-159 → <c>AlgorithmRoot.UserStringData = owner.Params</c>、
///   <c>AlgorithmRoot.ChangeItemNames(HashCode)</c> → SubAlgorithmTabRoot.ChangeItemNames:54-69 给每个
///   NameValueItem 置 <c>ComTailName="_&lt;Hash&gt;"</c>，ComName = Name + ComTailName（NameValueItem:358）。
/// 动态输入端口：AddList_EdgeInspGroup.AddIo:221-239 按 ModuleParamRoot 的 Input 组合逐个
/// <c>ChangeParamName</c> 加后缀后挂到模块 Inputs，因此同名键既可能是端口也可能是参数值。
/// </summary>
internal static class EdgeInspGroupParam
{
	/// <summary>参数页列表键（AlgorithmTab.xml:22 <c>AddList_EdgeInspGroup Name="InspGoupList"</c>）。</summary>
	public const string GroupListKey = "InspGoupList";

	/// <summary>
	/// 子项参数中未在 AlgorithmTab 声明、但单工具 Algorithm.xml 有默认值的键。
	/// 取值来自 IMVSLineEdgeInspModuAlgorithm.xml / IMVSCircleEdgeInspModuAlgorithm.xml：
	/// FindMode=2、EdgePolarity=3、FlawPolarityEnable=0。
	/// </summary>
	public const int DefaultFindMode = 2;

	public const int DefaultEdgePolarity = 3;

	public const int DefaultFlawPolarityEnable = 0;

	/// <summary>解析列表值；空值返回空列表，格式非法/未知模板直接报错（不静默跳过子项）。</summary>
	public static List<EdgeInspGroupSubItemRef> ParseList(string listValue)
	{
		var result = new List<EdgeInspGroupSubItemRef>();
		if (string.IsNullOrWhiteSpace(listValue))
		{
			return result;
		}
		foreach (string token in listValue.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
		{
			string[] parts = token.Split('_');
			if (parts.Length != 2 || parts[0].Length == 0 || parts[1].Length == 0)
			{
				throw new InvalidOperationException(
					$"边缘组合缺陷检测参数 {GroupListKey} 的列表项「{token}」格式非法（应为 <Hash>_<模板名>）。");
			}
			EdgeInspGroupTemplate template = ParseTemplate(parts[1], token);
			result.Add(new EdgeInspGroupSubItemRef(parts[0], template));
		}
		return result;
	}

	/// <summary>
	/// 执行前的子项校验：空组显式拒绝。原厂无子项时不产生任何结果，
	/// 本仓按「不静默跑出空结果」口径直接报错（与 LineFindGroupModule 同口径）。
	/// </summary>
	public static List<EdgeInspGroupSubItemRef> RequireSubItems(string listValue)
	{
		List<EdgeInspGroupSubItemRef> references = ParseList(listValue);
		if (references.Count == 0)
		{
			throw new InvalidOperationException(
				"边缘组合缺陷检测没有子项：请在参数页“缺陷列表”中添加直线或圆弧边缘检测子项。");
		}
		return references;
	}

	private static EdgeInspGroupTemplate ParseTemplate(string templateName, string token)
	{
		if (string.Equals(templateName, "LineEdgeIns", StringComparison.Ordinal))
		{
			return EdgeInspGroupTemplate.LineEdgeIns;
		}
		if (string.Equals(templateName, "CircleEdgeIns", StringComparison.Ordinal))
		{
			return EdgeInspGroupTemplate.CircleEdgeIns;
		}
		throw new NotSupportedException(
			$"边缘组合缺陷检测列表项「{token}」的模板名「{templateName}」未声明：" +
			"AlgorithmTab.xml 只声明了 LineEdgeIns（:26）与 CircleEdgeIns（:813）。");
	}

	/// <summary>
	/// 消费参数页列表命令并归一到 <c>Hash_模板名 ...</c>。
	/// 命令格式取自控件：<c>Add:&lt;Hash&gt;_&lt;模板名&gt;</c>（AddList_EdgeInspGroup.cs:150）、
	/// <c>Delete:&lt;Hash&gt;</c>（SubData_EdgeInspGroup.cs:55）；非命令值按规范列表整体替换。
	/// 非法命令/未知模板忽略（不让界面输入事件打断执行链）。
	/// </summary>
	public static List<string> ApplyListCommand(string currentList, string command)
	{
		List<string> names = ParseList(currentList).Select(reference => reference.Name).ToList();
		if (string.IsNullOrWhiteSpace(command))
		{
			return names;
		}
		if (command.StartsWith("Add:", StringComparison.Ordinal))
		{
			List<EdgeInspGroupSubItemRef> parsed = TryParseList(command.Substring(4));
			if (parsed.Count == 1 && !names.Contains(parsed[0].Name))
			{
				names.Add(parsed[0].Name);
			}
			return names;
		}
		if (command.StartsWith("Delete:", StringComparison.Ordinal))
		{
			string hash = command.Substring(7);
			names.RemoveAll(name => name.StartsWith(hash + "_", StringComparison.Ordinal));
			return names;
		}
		return TryParseList(command).Select(reference => reference.Name).ToList();
	}

	private static List<EdgeInspGroupSubItemRef> TryParseList(string value)
	{
		try
		{
			return ParseList(value);
		}
		catch (Exception)
		{
			return new List<EdgeInspGroupSubItemRef>();
		}
	}

	/// <summary>
	/// 读一个子项。参数值优先取动态输入端口（上游连线），未连线时退回参数表同名字符串；
	/// 两者都没有时按 AlgorithmTab 的 DefaultValue 补齐。
	/// </summary>
	public static EdgeInspGroupItem ReadItem(EdgeInspGroupSubItemRef reference, Func<string, string> readParam,
		Func<string, byte[]> readBinary, Func<string, double?> readPort, int imageWidth, int imageHeight)
	{
		var item = new EdgeInspGroupItem
		{
			Reference = reference,
			StandardInput = ReadBool(reference, readParam, readPort, "StandardInput", false)
		};
		if (reference.Template == EdgeInspGroupTemplate.LineEdgeIns)
		{
			if (item.StandardInput)
			{
				item.StandardLine = ReadLine(reference, readParam, readPort,
					"LinePointStartX", "LinePointStartY", "LinePointEndX", "LinePointEndY");
				LineEdgeInspTypes.LineSegment line = item.StandardLine.Value;
				if (line.StartX == 0d && line.StartY == 0d && line.EndX == 0d && line.EndY == 0d)
				{
					throw new InvalidOperationException(
						$"边缘组合缺陷检测子项 {reference.Name} 启用标准输入但标准直线端口未连接/未赋值（LinePointStartX 等全为 0）。");
				}
			}
			else
			{
				item.Roi = ReadRoiBox(reference, readParam, readPort);
				if (item.Roi == null && imageWidth > 0 && imageHeight > 0)
				{
					item.Roi = ReadBinaryRoiBox(reference, readBinary, imageWidth, imageHeight);
				}
				if (item.Roi == null)
				{
					throw new InvalidOperationException(
						$"边缘组合缺陷检测子项 {reference.Name} 未取到检测区域：未启用标准输入，" +
						"也没有继承 ROI（InputROI: roicenterx 等）或参数页 ROI（RoiType）。");
				}
			}
			item.LineOptions = ReadLineOptions(reference, readParam, readPort);
		}
		else
		{
			if (item.StandardInput)
			{
				item.StandardAnnulus = ReadAnnulus(reference, readParam, readPort,
					"AnnulusCenterX", "AnnulusCenterY", "AnnulusInnerRadius", "AnnulusOuterRadius",
					"AnnulusStartAngle", "AnnulusAngleExtend");
				if (item.StandardAnnulus.Value.OuterRadius <= 0d)
				{
					throw new InvalidOperationException(
						$"边缘组合缺陷检测子项 {reference.Name} 启用标准输入但标准扇环端口未连接/未赋值（AnnulusOuterRadius≤0）。");
				}
			}
			else
			{
				item.RoiAnnulus = ReadRoiAnnulus(reference, readParam, readPort);
				if (item.RoiAnnulus == null && imageWidth > 0 && imageHeight > 0)
				{
					item.RoiAnnulus = ReadBinaryRoiAnnulus(reference, readBinary, imageWidth, imageHeight);
				}
				if (item.RoiAnnulus == null)
				{
					throw new InvalidOperationException(
						$"边缘组合缺陷检测子项 {reference.Name} 未取到检测区域：未启用标准输入，" +
						"也没有继承 ROI（InputROIAnnulus: roiAnnulus*）或参数页 ROI（RoiType）。");
				}
			}
			item.CircleOptions = ReadCircleOptions(reference, readParam, readPort);
		}
		return item;
	}

	public static LineEdgeInspTypes.LineEdgeInspOptions ReadLineOptions(EdgeInspGroupSubItemRef reference,
		Func<string, string> readParam, Func<string, double?> readPort)
	{
		return new LineEdgeInspTypes.LineEdgeInspOptions
		{
			FindMode = DefaultFindMode,
			EdgePolarity = DefaultEdgePolarity,
			HalfKernelSize = ReadInt(reference, readParam, readPort, "HalfKernelSize", 1),
			EdgeStrength = ReadInt(reference, readParam, readPort, "EdgeStrength", 25),
			CaliperHeight = ReadInt(reference, readParam, readPort, "CaliperHeight", 50),
			CaliperWidth = ReadInt(reference, readParam, readPort, "CaliperWidth", 5),
			FlawPolarityEnable = DefaultFlawPolarityEnable,
			RoughMinDis = ReadInt(reference, readParam, readPort, "RoughMinDis", 5),
			SizeEnable = ReadBool(reference, readParam, readPort, "SizeEnable", false),
			RoughMinSize = ReadInt(reference, readParam, readPort, "RoughMinSize", 5),
			AreaEnable = ReadBool(reference, readParam, readPort, "AreaEnable", false),
			RoughMinArea = ReadInt(reference, readParam, readPort, "RoughMinArea", 5),
			CaliperNum = ReadInt(reference, readParam, readPort, "LineCaliperNum", 20),
			FitRejectNum = ReadInt(reference, readParam, readPort, "FitRejectNum", 0),
			FitRejectDist = ReadInt(reference, readParam, readPort, "FitRejectDist", 20),
			TrackDistTol = ReadInt(reference, readParam, readPort, "TrackDistTol", 0)
		};
	}

	public static CircleEdgeInspTypes.CircleEdgeInspOptions ReadCircleOptions(EdgeInspGroupSubItemRef reference,
		Func<string, string> readParam, Func<string, double?> readPort)
	{
		return new CircleEdgeInspTypes.CircleEdgeInspOptions
		{
			FindMode = DefaultFindMode,
			EdgePolarity = DefaultEdgePolarity,
			HalfKernelSize = ReadInt(reference, readParam, readPort, "HalfKernelSize", 1),
			EdgeStrength = ReadInt(reference, readParam, readPort, "EdgeStrength", 25),
			CaliperHeight = ReadInt(reference, readParam, readPort, "CaliperHeight", 50),
			CaliperWidth = ReadInt(reference, readParam, readPort, "CaliperWidth", 5),
			FlawPolarityEnable = DefaultFlawPolarityEnable,
			RoughMinDis = ReadInt(reference, readParam, readPort, "RoughMinDis", 5),
			SizeEnable = ReadBool(reference, readParam, readPort, "SizeEnable", false),
			RoughMinSize = ReadInt(reference, readParam, readPort, "RoughMinSize", 5),
			AreaEnable = ReadBool(reference, readParam, readPort, "AreaEnable", false),
			RoughMinArea = ReadInt(reference, readParam, readPort, "RoughMinArea", 5),
			CaliperNum = ReadInt(reference, readParam, readPort, "CircleCaliperNum", 20),
			FitRejectNum = ReadInt(reference, readParam, readPort, "FitRejectNum", 0),
			FitRejectDist = ReadInt(reference, readParam, readPort, "FitRejectDist", 20),
			TrackDistTol = ReadInt(reference, readParam, readPort, "TrackDistTol", 0)
		};
	}

	// ---------------- 子项键读取 ----------------

	private static string Suffix(EdgeInspGroupSubItemRef reference, string name)
	{
		return name + "_" + reference.Hash;
	}

	/// <summary>参数键读值（字符串表）；不存在返回 null。</summary>
	private static string ReadParamText(EdgeInspGroupSubItemRef reference, Func<string, string> readParam, string name)
	{
		return readParam?.Invoke(Suffix(reference, name));
	}

	private static int ReadInt(EdgeInspGroupSubItemRef reference, Func<string, string> readParam,
		Func<string, double?> readPort, string name, int fallback)
	{
		double? port = readPort?.Invoke(Suffix(reference, name));
		if (port.HasValue)
		{
			return (int)Math.Round(port.Value, MidpointRounding.AwayFromZero);
		}
		string text = ReadParamText(reference, readParam, name);
		if (string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		string trimmed = text.Trim();
		bool parsed = trimmed.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
			? int.TryParse(trimmed.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int value)
			: int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
		if (!parsed)
		{
			throw new InvalidOperationException($"边缘组合缺陷检测子项 {reference.Name} 的参数 {name} 取值无法解析：{text}");
		}
		return value;
	}

	private static bool ReadBool(EdgeInspGroupSubItemRef reference, Func<string, string> readParam,
		Func<string, double?> readPort, string name, bool fallback)
	{
		double? port = readPort?.Invoke(Suffix(reference, name));
		if (port.HasValue)
		{
			return Math.Abs(port.Value) > double.Epsilon;
		}
		string text = ReadParamText(reference, readParam, name);
		if (string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		if (!bool.TryParse(text.Trim(), out bool value))
		{
			throw new InvalidOperationException($"边缘组合缺陷检测子项 {reference.Name} 的参数 {name} 取值无法解析：{text}");
		}
		return value;
	}

	private static double ReadDouble(EdgeInspGroupSubItemRef reference, Func<string, string> readParam,
		Func<string, double?> readPort, string name, double fallback)
	{
		double? port = readPort?.Invoke(Suffix(reference, name));
		if (port.HasValue)
		{
			return port.Value;
		}
		string text = ReadParamText(reference, readParam, name);
		if (string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"边缘组合缺陷检测子项 {reference.Name} 的参数 {name} 取值无法解析：{text}");
		}
		return value;
	}

	private static LineEdgeInspTypes.LineSegment ReadLine(EdgeInspGroupSubItemRef reference,
		Func<string, string> readParam, Func<string, double?> readPort,
		string startX, string startY, string endX, string endY)
	{
		return new LineEdgeInspTypes.LineSegment(
			ReadDouble(reference, readParam, readPort, startX, 0d),
			ReadDouble(reference, readParam, readPort, startY, 0d),
			ReadDouble(reference, readParam, readPort, endX, 0d),
			ReadDouble(reference, readParam, readPort, endY, 0d));
	}

	private static CircleEdgeInspTypes.AnnulusBox ReadAnnulus(EdgeInspGroupSubItemRef reference,
		Func<string, string> readParam, Func<string, double?> readPort,
		string centerX, string centerY, string inner, string outer, string start, string extent)
	{
		return new CircleEdgeInspTypes.AnnulusBox(
			ReadDouble(reference, readParam, readPort, centerX, 0d),
			ReadDouble(reference, readParam, readPort, centerY, 0d),
			ReadDouble(reference, readParam, readPort, inner, 0d),
			ReadDouble(reference, readParam, readPort, outer, 0d),
			ReadDouble(reference, readParam, readPort, start, 0d),
			ReadDouble(reference, readParam, readPort, extent, 0d));
	}

	/// <summary>
	/// 继承矩形 ROI（<c>InputROI</c> 组合，5 个 float）。坐标口径＝像素，
	/// 证据：RoiManager.SetInheritRoi:330-345 用 InputType.INPUT_TYPE_BOX 把 RectBox 原值写进
	/// <c>roicenterx/roicentery/roiwidth/roiheight/roiangle</c>，InputItem.SetInputValue(List&lt;RectBox&gt;):229-262
	/// 直接写 CenterPoint/BoxWidth/BoxHeight/Angle，无归一化换算。
	/// </summary>
	private static LineEdgeInspTypes.RoiBox? ReadRoiBox(EdgeInspGroupSubItemRef reference,
		Func<string, string> readParam, Func<string, double?> readPort)
	{
		double width = ReadDouble(reference, readParam, readPort, "roiwidth", double.NaN);
		double height = ReadDouble(reference, readParam, readPort, "roiheight", double.NaN);
		if (double.IsNaN(width) || double.IsNaN(height) || width <= 0d || height <= 0d)
		{
			return null;
		}
		return new LineEdgeInspTypes.RoiBox(
			ReadDouble(reference, readParam, readPort, "roicenterx", 0d),
			ReadDouble(reference, readParam, readPort, "roicentery", 0d),
			width, height,
			ReadDouble(reference, readParam, readPort, "roiangle", 0d));
	}

	/// <summary>继承扇环 ROI（<c>InputROIAnnulus</c> 组合，6 个 float，像素口径同 SetInheritRoi:347-361）。</summary>
	private static CircleEdgeInspTypes.AnnulusBox? ReadRoiAnnulus(EdgeInspGroupSubItemRef reference,
		Func<string, string> readParam, Func<string, double?> readPort)
	{
		double outer = ReadDouble(reference, readParam, readPort, "roiAnnulusOuterRadius", double.NaN);
		double inner = ReadDouble(reference, readParam, readPort, "roiAnnulusInnerRadius", double.NaN);
		if (double.IsNaN(outer) || double.IsNaN(inner) || outer <= 0d || outer <= inner)
		{
			return null;
		}
		return new CircleEdgeInspTypes.AnnulusBox(
			ReadDouble(reference, readParam, readPort, "roiAnnulusCenterX", 0d),
			ReadDouble(reference, readParam, readPort, "roiAnnulusCenterY", 0d),
			inner, outer,
			ReadDouble(reference, readParam, readPort, "roiAnnulusStartAngle", 0d),
			ReadDouble(reference, readParam, readPort, "roiAnnulusAngleExtend", 360d));
	}

	/// <summary>
	/// 参数页 ROI（二进制 <c>RoiType_&lt;Hash&gt;</c>）。只接受矩形；归一化存储换算与
	/// LineEdgeInspModule.ReadParamRoi 同口径（中心/宽高 × 图像尺寸）。
	/// </summary>
	private static LineEdgeInspTypes.RoiBox? ReadBinaryRoiBox(EdgeInspGroupSubItemRef reference,
		Func<string, byte[]> readBinary, int imageWidth, int imageHeight)
	{
		byte[] data = readBinary?.Invoke(Suffix(reference, "RoiType"));
		if (data == null || data.Length == 0)
		{
			return null;
		}
		foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
		{
			if (entry[0] == (byte)RoiType.ROI_TYPE_BOX)
			{
				RoiBox box = SevRoiCodec.ToStructure<RoiBox>(entry);
				return new LineEdgeInspTypes.RoiBox(box.fCenterX * imageWidth, box.fCenterY * imageHeight,
					box.fWidth * imageWidth, box.fHeight * imageHeight, box.fAngle);
			}
		}
		return null;
	}

	/// <summary>
	/// 参数页 ROI（二进制 <c>RoiType_&lt;Hash&gt;</c>），只接受扇形环；
	/// 换算与 CircleEdgeInspModule.ReadParamAnnulus 同口径（中心 ÷ 宽高、半径 ÷ 图像宽）。
	/// </summary>
	private static CircleEdgeInspTypes.AnnulusBox? ReadBinaryRoiAnnulus(EdgeInspGroupSubItemRef reference,
		Func<string, byte[]> readBinary, int imageWidth, int imageHeight)
	{
		byte[] data = readBinary?.Invoke(Suffix(reference, "RoiType"));
		if (data == null || data.Length == 0)
		{
			return null;
		}
		foreach (byte[] entry in SevRoiCodec.ParseEntries(data))
		{
			if (entry[0] == (byte)RoiType.ROI_TYPE_ANNULUS)
			{
				RoiAnnulus annulus = SevRoiCodec.ToStructure<RoiAnnulus>(entry);
				return new CircleEdgeInspTypes.AnnulusBox(annulus.stCenterPoint.fX * imageWidth,
					annulus.stCenterPoint.fY * imageHeight,
					annulus.fInnerRadius * imageWidth, annulus.fOuterRadius * imageWidth,
					annulus.fStartAngle, annulus.fEndAngle - annulus.fStartAngle);
			}
		}
		return null;
	}

	/// <summary>列表项的继承 ROI 前缀是否连到上游（判断端口存在的辅助，保留给调用方诊断）。</summary>
	public static bool HasRoiPorts(EdgeInspGroupSubItemRef reference, Func<string, double?> readPort)
	{
		return readPort != null
			&& (readPort(Suffix(reference, "roiwidth")).HasValue
				|| readPort(Suffix(reference, "roiAnnulusOuterRadius")).HasValue);
	}
}
