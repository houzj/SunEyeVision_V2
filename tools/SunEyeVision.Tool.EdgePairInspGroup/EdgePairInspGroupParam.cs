using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SunEyeVision.PlatformSDKCS;
using CircleEdgePairInspTypes = SunEyeVision.Tool.CircleEdgePairInsp;
using LineEdgePairInspTypes = SunEyeVision.Tool.LineEdgePairInsp;

namespace SunEyeVision.Tool.EdgePairInspGroup;

/// <summary>子项模板（AlgorithmTab.xml 的 AddItemTemplates/SubModuleInfo/@Name，逐字）。</summary>
internal enum EdgePairInspGroupTemplate
{
	/// <summary>AlgorithmTab.xml:39 <c>SubModuleInfo Name="LinePairIns"</c> → 单工具 IMVSLineEdgePairInspModu。</summary>
	LinePairIns,

	/// <summary>AlgorithmTab.xml:1257 <c>SubModuleInfo Name="CirclePairIns"</c> → 单工具 IMVSCircleEdgePairInspModu。</summary>
	CirclePairIns
}

/// <summary>参数页列表项：<c>&lt;Hash&gt;_&lt;模板名&gt;</c>（AddList_EdgeInspGroup.ParseValue:323-333）。</summary>
internal readonly struct EdgePairInspGroupSubItemRef
{
	public EdgePairInspGroupSubItemRef(string hash, EdgePairInspGroupTemplate template)
	{
		Hash = hash;
		Template = template;
	}

	public string Hash { get; }

	public EdgePairInspGroupTemplate Template { get; }

	public string TemplateName => Template == EdgePairInspGroupTemplate.LinePairIns ? "LinePairIns" : "CirclePairIns";

	public string Name => Hash + "_" + TemplateName;
}

/// <summary>一个子项的执行输入（参数快照，取自 <c>&lt;参数名&gt;_&lt;Hash&gt;</c> 或动态输入端口）。</summary>
internal sealed class EdgePairInspGroupItem
{
	public EdgePairInspGroupSubItemRef Reference;
	public bool StandardInput;
	public LineEdgePairInspTypes.LineSegment? StandardLine1;
	public LineEdgePairInspTypes.LineSegment? StandardLine2;
	public LineEdgePairInspTypes.RoiBox? Roi;
	public CircleEdgePairInspTypes.AnnulusBox? StandardAnnulus1;
	public CircleEdgePairInspTypes.AnnulusBox? StandardAnnulus2;
	public CircleEdgePairInspTypes.AnnulusBox? RoiAnnulus;
	public LineEdgePairInspTypes.LineEdgePairInspOptions LineOptions;
	public CircleEdgePairInspTypes.CircleEdgePairInspOptions CircleOptions;

	public string Name => Reference.Name;

	public EdgePairInspGroupTemplate Template => Reference.Template;
}

/// <summary>
/// 边缘对组合缺陷检测的参数读取（键名口径同 EdgeInspGroupParam：子项参数后缀 <c>_&lt;Hash&gt;</c>，
/// 见 AddList_EdgeInspGroup.DoAdd:152-159 / SubAlgorithmTabRoot.ChangeItemNames:54-69）。
/// </summary>
internal static class EdgePairInspGroupParam
{
	/// <summary>参数页列表键（AlgorithmTab.xml:35 <c>AddList_EdgeInspGroup Name="InspGoupList"</c>）。</summary>
	public const string GroupListKey = "InspGoupList";

	/// <summary>组级开关（AlgorithmTab.xml:22-30，默认 False）；Algorithm.xml:1-6 只有这一项。</summary>
	public const string MidPointEnableKey = "MidPointEnable";

	/// <summary>子项未声明、取单工具 Algorithm.xml 默认值：IMVSLineEdgePairInspModuAlgorithm.xml / IMVSCircleEdgePairInspModuAlgorithm.xml。</summary>
	public const int DefaultFindMode = 2;

	public const int DefaultEdge0Polarity = 3;

	public const int DefaultEdge1Polarity = 3;

	/// <summary>解析列表值；空值返回空列表，格式非法/未知模板直接报错。</summary>
	public static List<EdgePairInspGroupSubItemRef> ParseList(string listValue)
	{
		var result = new List<EdgePairInspGroupSubItemRef>();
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
					$"边缘对组合缺陷检测参数 {GroupListKey} 的列表项「{token}」格式非法（应为 <Hash>_<模板名>）。");
			}
			result.Add(new EdgePairInspGroupSubItemRef(parts[0], ParseTemplate(parts[1], token)));
		}
		return result;
	}

	/// <summary>执行前的子项校验：空组显式拒绝（与 EdgeInspGroupParam.RequireSubItems 同口径）。</summary>
	public static List<EdgePairInspGroupSubItemRef> RequireSubItems(string listValue)
	{
		List<EdgePairInspGroupSubItemRef> references = ParseList(listValue);
		if (references.Count == 0)
		{
			throw new InvalidOperationException(
				"边缘对组合缺陷检测没有子项：请在参数页“缺陷列表”中添加直线对或圆弧对边缘检测子项。");
		}
		return references;
	}

	private static EdgePairInspGroupTemplate ParseTemplate(string templateName, string token)
	{
		if (string.Equals(templateName, "LinePairIns", StringComparison.Ordinal))
		{
			return EdgePairInspGroupTemplate.LinePairIns;
		}
		if (string.Equals(templateName, "CirclePairIns", StringComparison.Ordinal))
		{
			return EdgePairInspGroupTemplate.CirclePairIns;
		}
		throw new NotSupportedException(
			$"边缘对组合缺陷检测列表项「{token}」的模板名「{templateName}」未声明：" +
			"AlgorithmTab.xml 只声明了 LinePairIns（:39）与 CirclePairIns（:1257）。");
	}

	/// <summary>消费参数页列表命令并归一到 <c>Hash_模板名 ...</c>（命令格式同 AddList_EdgeInspGroup.cs:150 / SubData_EdgeInspGroup.cs:55）。</summary>
	public static List<string> ApplyListCommand(string currentList, string command)
	{
		List<string> names = ParseList(currentList).Select(reference => reference.Name).ToList();
		if (string.IsNullOrWhiteSpace(command))
		{
			return names;
		}
		if (command.StartsWith("Add:", StringComparison.Ordinal))
		{
			List<EdgePairInspGroupSubItemRef> parsed = TryParseList(command.Substring(4));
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

	private static List<EdgePairInspGroupSubItemRef> TryParseList(string value)
	{
		try
		{
			return ParseList(value);
		}
		catch (Exception)
		{
			return new List<EdgePairInspGroupSubItemRef>();
		}
	}

	/// <summary>读一个子项：参数值优先取动态输入端口，未连线退回参数表同名字符串，再退回声明默认值。</summary>
	public static EdgePairInspGroupItem ReadItem(EdgePairInspGroupSubItemRef reference,
		Func<string, string> readParam, Func<string, byte[]> readBinary, Func<string, double?> readPort,
		int imageWidth, int imageHeight)
	{
		var item = new EdgePairInspGroupItem
		{
			Reference = reference,
			StandardInput = ReadBool(reference, readParam, readPort, "StandardInput", false)
		};
		if (reference.Template == EdgePairInspGroupTemplate.LinePairIns)
		{
			if (item.StandardInput)
			{
				item.StandardLine1 = ReadLine(reference, readParam, readPort,
					"Line1PointStartX", "Line1PointStartY", "Line1PointEndX", "Line1PointEndY");
				item.StandardLine2 = ReadLine(reference, readParam, readPort,
					"Line2PointStartX", "Line2PointStartY", "Line2PointEndX", "Line2PointEndY");
				LineEdgePairInspTypes.LineSegment line1 = item.StandardLine1.Value;
				LineEdgePairInspTypes.LineSegment line2 = item.StandardLine2.Value;
				if (line1.StartX == 0d && line1.StartY == 0d && line1.EndX == 0d && line1.EndY == 0d)
				{
					throw new InvalidOperationException(
						$"边缘对组合缺陷检测子项 {reference.Name} 启用标准输入但第一段标准直线未连接/未赋值（Line1PointStartX 等全为 0）。");
				}
				if (line2.StartX == 0d && line2.StartY == 0d && line2.EndX == 0d && line2.EndY == 0d)
				{
					throw new InvalidOperationException(
						$"边缘对组合缺陷检测子项 {reference.Name} 启用标准输入但第二段标准直线未连接/未赋值（Line2PointStartX 等全为 0）。");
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
						$"边缘对组合缺陷检测子项 {reference.Name} 未取到检测区域：未启用标准输入，" +
						"也没有继承 ROI（InputROI: roicenterx 等）或参数页 ROI（RoiType）。");
				}
			}
			item.LineOptions = ReadLineOptions(reference, readParam, readPort);
		}
		else
		{
			if (item.StandardInput)
			{
				item.StandardAnnulus1 = ReadAnnulus(reference, readParam, readPort, "Annulus1");
				item.StandardAnnulus2 = ReadAnnulus(reference, readParam, readPort, "Annulus2");
				if (item.StandardAnnulus1.Value.OuterRadius <= 0d || item.StandardAnnulus2.Value.OuterRadius <= 0d)
				{
					throw new InvalidOperationException(
						$"边缘对组合缺陷检测子项 {reference.Name} 启用标准输入但标准扇环端口未连接/未赋值（OuterRadius≤0）。");
				}
			}
			item.RoiAnnulus = ReadRoiAnnulus(reference, readParam, readPort);
			if (item.RoiAnnulus == null && imageWidth > 0 && imageHeight > 0)
			{
				item.RoiAnnulus = ReadBinaryRoiAnnulus(reference, readBinary, imageWidth, imageHeight);
			}
			if (item.RoiAnnulus == null)
			{
				throw new InvalidOperationException(
					$"边缘对组合缺陷检测子项 {reference.Name} 未取到检测区域：" +
					"既没有继承 ROI（InputROIAnnulus: roiAnnulus*）也没有参数页 ROI（RoiType）。");
			}
			item.CircleOptions = ReadCircleOptions(reference, readParam, readPort);
		}
		return item;
	}

	public static LineEdgePairInspTypes.LineEdgePairInspOptions ReadLineOptions(EdgePairInspGroupSubItemRef reference,
		Func<string, string> readParam, Func<string, double?> readPort)
	{
		return new LineEdgePairInspTypes.LineEdgePairInspOptions
		{
			FindMode = DefaultFindMode,
			Edge0Polarity = DefaultEdge0Polarity,
			Edge1Polarity = DefaultEdge1Polarity,
			HalfKernelSize = ReadInt(reference, readParam, readPort, "HalfKernelSize", 1),
			EdgeStrength = ReadInt(reference, readParam, readPort, "EdgeStrength", 25),
			CaliperHeight = ReadInt(reference, readParam, readPort, "CaliperHeight", 50),
			CaliperWidth = ReadInt(reference, readParam, readPort, "CaliperWidth", 5),
			IdeaWidth = ReadInt(reference, readParam, readPort, "IdeaWidth", 40),
			RoughMinDis = ReadInt(reference, readParam, readPort, "RoughMinDis", 5),
			RoughMaxDis = ReadInt(reference, readParam, readPort, "RoughMaxDis", 50),
			SizeEnable = ReadBool(reference, readParam, readPort, "SizeEnable", false),
			RoughMinSize = ReadInt(reference, readParam, readPort, "RoughMinSize", 5),
			AreaEnable = ReadBool(reference, readParam, readPort, "AreaEnable", false),
			RoughMinArea = ReadInt(reference, readParam, readPort, "RoughMinArea", 5),
			CaliperNum = ReadInt(reference, readParam, readPort, "LineCaliperNum", 20),
			FitRejectNum = ReadInt(reference, readParam, readPort, "FitRejectNum", 0),
			FitRejectDist = ReadInt(reference, readParam, readPort, "FitRejectDist", 20),
			AngleTol = ReadInt(reference, readParam, readPort, "AngleTol", 50),
			TrackDistTol = ReadInt(reference, readParam, readPort, "TrackDistTol", 0)
		};
	}

	public static CircleEdgePairInspTypes.CircleEdgePairInspOptions ReadCircleOptions(EdgePairInspGroupSubItemRef reference,
		Func<string, string> readParam, Func<string, double?> readPort)
	{
		return new CircleEdgePairInspTypes.CircleEdgePairInspOptions
		{
			FindMode = DefaultFindMode,
			Edge0Polarity = DefaultEdge0Polarity,
			Edge1Polarity = DefaultEdge1Polarity,
			HalfKernelSize = ReadInt(reference, readParam, readPort, "HalfKernelSize", 1),
			EdgeStrength = ReadInt(reference, readParam, readPort, "EdgeStrength", 25),
			CaliperHeight = ReadInt(reference, readParam, readPort, "CaliperHeight", 50),
			CaliperWidth = ReadInt(reference, readParam, readPort, "CaliperWidth", 5),
			IdeaWidth = ReadInt(reference, readParam, readPort, "IdeaWidth", 40),
			RoughMinDis = ReadInt(reference, readParam, readPort, "RoughMinDis", 5),
			RoughMaxDis = ReadInt(reference, readParam, readPort, "RoughMaxDis", 50),
			SizeEnable = ReadBool(reference, readParam, readPort, "SizeEnable", false),
			RoughMinSize = ReadInt(reference, readParam, readPort, "RoughMinSize", 5),
			AreaEnable = ReadBool(reference, readParam, readPort, "AreaEnable", false),
			RoughMinArea = ReadInt(reference, readParam, readPort, "RoughMinArea", 5),
			CaliperNum = ReadInt(reference, readParam, readPort, "FitCaliperNum", 20),
			FitRejectNum = ReadInt(reference, readParam, readPort, "FitRejectNum", 0),
			FitRejectDist = ReadInt(reference, readParam, readPort, "FitRejectDist", 20),
			ConcentricTol = ReadInt(reference, readParam, readPort, "FitConcentricTol", 50),
			TrackDistTol = ReadInt(reference, readParam, readPort, "TrackDistTol", 0)
		};
	}

	/// <summary>组级 <c>MidPointEnable</c>（默认 False）。</summary>
	public static bool ReadMidPointEnable(Func<string, string> readParam)
	{
		string text = readParam?.Invoke(MidPointEnableKey);
		return !string.IsNullOrWhiteSpace(text) && bool.TryParse(text.Trim(), out bool value) && value;
	}

	// ---------------- 子项键读取 ----------------

	private static string Suffix(EdgePairInspGroupSubItemRef reference, string name)
	{
		return name + "_" + reference.Hash;
	}

	private static int ReadInt(EdgePairInspGroupSubItemRef reference, Func<string, string> readParam,
		Func<string, double?> readPort, string name, int fallback)
	{
		double? port = readPort?.Invoke(Suffix(reference, name));
		if (port.HasValue)
		{
			return (int)Math.Round(port.Value, MidpointRounding.AwayFromZero);
		}
		string text = readParam?.Invoke(Suffix(reference, name));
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
			throw new InvalidOperationException($"边缘对组合缺陷检测子项 {reference.Name} 的参数 {name} 取值无法解析：{text}");
		}
		return value;
	}

	private static bool ReadBool(EdgePairInspGroupSubItemRef reference, Func<string, string> readParam,
		Func<string, double?> readPort, string name, bool fallback)
	{
		double? port = readPort?.Invoke(Suffix(reference, name));
		if (port.HasValue)
		{
			return Math.Abs(port.Value) > double.Epsilon;
		}
		string text = readParam?.Invoke(Suffix(reference, name));
		if (string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		if (!bool.TryParse(text.Trim(), out bool value))
		{
			throw new InvalidOperationException($"边缘对组合缺陷检测子项 {reference.Name} 的参数 {name} 取值无法解析：{text}");
		}
		return value;
	}

	private static double ReadDouble(EdgePairInspGroupSubItemRef reference, Func<string, string> readParam,
		Func<string, double?> readPort, string name, double fallback)
	{
		double? port = readPort?.Invoke(Suffix(reference, name));
		if (port.HasValue)
		{
			return port.Value;
		}
		string text = readParam?.Invoke(Suffix(reference, name));
		if (string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"边缘对组合缺陷检测子项 {reference.Name} 的参数 {name} 取值无法解析：{text}");
		}
		return value;
	}

	private static LineEdgePairInspTypes.LineSegment ReadLine(EdgePairInspGroupSubItemRef reference,
		Func<string, string> readParam, Func<string, double?> readPort,
		string startX, string startY, string endX, string endY)
	{
		return new LineEdgePairInspTypes.LineSegment(
			ReadDouble(reference, readParam, readPort, startX, 0d),
			ReadDouble(reference, readParam, readPort, startY, 0d),
			ReadDouble(reference, readParam, readPort, endX, 0d),
			ReadDouble(reference, readParam, readPort, endY, 0d));
	}

	private static CircleEdgePairInspTypes.AnnulusBox ReadAnnulus(EdgePairInspGroupSubItemRef reference,
		Func<string, string> readParam, Func<string, double?> readPort, string prefix)
	{
		return new CircleEdgePairInspTypes.AnnulusBox(
			ReadDouble(reference, readParam, readPort, prefix + "CenterX", 0d),
			ReadDouble(reference, readParam, readPort, prefix + "CenterY", 0d),
			ReadDouble(reference, readParam, readPort, prefix + "InnerRadius", 0d),
			ReadDouble(reference, readParam, readPort, prefix + "OuterRadius", 0d),
			ReadDouble(reference, readParam, readPort, prefix + "StartAngle", 0d),
			ReadDouble(reference, readParam, readPort, prefix + "AngleExtend", 0d));
	}

	/// <summary>继承矩形 ROI（像素口径，证据同 EdgeInspGroupParam.ReadRoiBox）。</summary>
	private static LineEdgePairInspTypes.RoiBox? ReadRoiBox(EdgePairInspGroupSubItemRef reference,
		Func<string, string> readParam, Func<string, double?> readPort)
	{
		double width = ReadDouble(reference, readParam, readPort, "roiwidth", double.NaN);
		double height = ReadDouble(reference, readParam, readPort, "roiheight", double.NaN);
		if (double.IsNaN(width) || double.IsNaN(height) || width <= 0d || height <= 0d)
		{
			return null;
		}
		return new LineEdgePairInspTypes.RoiBox(
			ReadDouble(reference, readParam, readPort, "roicenterx", 0d),
			ReadDouble(reference, readParam, readPort, "roicentery", 0d),
			width, height,
			ReadDouble(reference, readParam, readPort, "roiangle", 0d));
	}

	/// <summary>继承扇环 ROI（<c>InputROIAnnulus</c>，6 个 float，像素口径）。</summary>
	private static CircleEdgePairInspTypes.AnnulusBox? ReadRoiAnnulus(EdgePairInspGroupSubItemRef reference,
		Func<string, string> readParam, Func<string, double?> readPort)
	{
		double outer = ReadDouble(reference, readParam, readPort, "roiAnnulusOuterRadius", double.NaN);
		double inner = ReadDouble(reference, readParam, readPort, "roiAnnulusInnerRadius", double.NaN);
		if (double.IsNaN(outer) || double.IsNaN(inner) || outer <= 0d || outer <= inner)
		{
			return null;
		}
		return new CircleEdgePairInspTypes.AnnulusBox(
			ReadDouble(reference, readParam, readPort, "roiAnnulusCenterX", 0d),
			ReadDouble(reference, readParam, readPort, "roiAnnulusCenterY", 0d),
			inner, outer,
			ReadDouble(reference, readParam, readPort, "roiAnnulusStartAngle", 0d),
			ReadDouble(reference, readParam, readPort, "roiAnnulusAngleExtend", 360d));
	}

	/// <summary>参数页 ROI（二进制 <c>RoiType_&lt;Hash&gt;</c>），只接受矩形；换算同 LineEdgePairInspModule.ReadParamRoi。</summary>
	private static LineEdgePairInspTypes.RoiBox? ReadBinaryRoiBox(EdgePairInspGroupSubItemRef reference,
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
				return new LineEdgePairInspTypes.RoiBox(box.fCenterX * imageWidth, box.fCenterY * imageHeight,
					box.fWidth * imageWidth, box.fHeight * imageHeight, box.fAngle);
			}
		}
		return null;
	}

	/// <summary>参数页 ROI（二进制 <c>RoiType_&lt;Hash&gt;</c>），只接受扇形环；换算同 CircleEdgePairInspModule.ReadParamAnnulus。</summary>
	private static CircleEdgePairInspTypes.AnnulusBox? ReadBinaryRoiAnnulus(EdgePairInspGroupSubItemRef reference,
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
				return new CircleEdgePairInspTypes.AnnulusBox(annulus.stCenterPoint.fX * imageWidth,
					annulus.stCenterPoint.fY * imageHeight,
					annulus.fInnerRadius * imageWidth, annulus.fOuterRadius * imageWidth,
					annulus.fStartAngle, annulus.fEndAngle - annulus.fStartAngle);
			}
		}
		return null;
	}
}
