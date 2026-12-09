using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.LineFindGroup;

/// <summary>参数页列表项：<c>&lt;Hash&gt;_&lt;模板名&gt;</c>（AddList_EdgeInspGroup.cs:314-331 的解析口径）。</summary>
internal readonly struct LineFindGroupSubItemRef
{
	public LineFindGroupSubItemRef(string hash, string templateName)
	{
		Hash = hash;
		TemplateName = templateName;
	}

	public string Hash { get; }

	public string TemplateName { get; }

	public string Name => Hash + "_" + TemplateName;
}

/// <summary>
/// 直线查找组合的参数读取：把参数页写入的
/// <c>LineFindGroupList</c>、<c>&lt;参数名&gt;_&lt;Hash&gt;</c>（字符串）与
/// <c>RoiType_&lt;Hash&gt;</c>（二进制）还原成算法输入。
///
/// 键名格式证据（反编译 IMVSLineFindGroupModuCs.dll）：
///   Cs:421  <c>Params["LineFindGroupList"]</c> 形如 <c>HASH_LineFind HASH_LineFind</c>；
///   Cs:440-450  子项参数键 = <c>&lt;参数名&gt;_&lt;Hash&gt;</c>；
///   Cs:451-466  子项 ROI 键 = <c>&lt;名&gt;_&lt;Hash&gt;</c>，值走 IUserBytesData。
/// </summary>
internal static class LineFindGroupParam
{
	/// <summary>AddItemTemplates/SubModuleInfo 的 Name（AlgorithmTab.xml:15）。</summary>
	public const string SubItemTemplateName = "LineFind";

	/// <summary>子项参数键（Cs:353-359，共 20 个；执行时读取其中检测参数，其余用于模型往返）。</summary>
	public static readonly string[] SubItemParameterKeys =
	{
		"AngleLimitEnable", "AngleLimitLow", "AngleLimitHigh",
		"FitPointsLimitEnable", "FitPointsLimitLow", "FitPointsLimitHigh",
		"EdgePolarity", "KernelSize", "InitType", "RayNum",
		"FitFun", "RejectNum", "EdgeStrength", "RegionWidth", "FindOrient",
		"RejectDist", "FindMode", "ScoreLimitEnable", "ScoreLimitLow", "ScoreLimitHigh"
	};

	/// <summary>子项 ROI 键（Cs:359，共 3 个）。</summary>
	public static readonly string[] SubItemRoiKeys = { "FixtureInfo", "RoiType", "ExternRoiType" };

	/// <summary>解析列表值；空值返回空列表，格式非法直接报错（不静默跳过子项）。</summary>
	public static List<LineFindGroupSubItemRef> ParseList(string listValue)
	{
		var result = new List<LineFindGroupSubItemRef>();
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
					$"直线查找组合参数 LineFindGroupList 的列表项「{token}」格式非法（应为 <Hash>_<模板名>）。");
			}
			if (!string.Equals(parts[1], SubItemTemplateName, StringComparison.Ordinal))
			{
				throw new NotSupportedException(
					$"直线查找组合列表项「{token}」的模板名「{parts[1]}」不是 {SubItemTemplateName}：" +
					"AlgorithmTab.xml 只声明了 LineFind 一种 AddItemTemplates。");
			}
			result.Add(new LineFindGroupSubItemRef(parts[0], parts[1]));
		}
		return result;
	}

	/// <summary>
	/// 消费参数页 <c>AddList_EdgeInspGroup</c> 的列表命令并按序归一为 <c>HASH_LineFind ...</c>。
	/// 命令格式取自控件：Add:<c>Hash_模板名</c>（AddList_EdgeInspGroup.cs:150）、
	/// Delete:<c>Hash</c>（SubData_EdgeInspGroup.cs:55）；非命令值按规范列表整体替换。
	/// 非法命令/未知模板忽略（不让界面输入事件打断执行链）。
	/// </summary>
	public static List<string> ApplyListCommand(string currentList, string command)
	{
		var names = ParseList(currentList).Select(reference => reference.Name).ToList();
		if (string.IsNullOrWhiteSpace(command))
		{
			return names;
		}
		if (command.StartsWith("Add:", StringComparison.Ordinal))
		{
			List<LineFindGroupSubItemRef> parsed = TryParseList(command.Substring(4));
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
		List<LineFindGroupSubItemRef> replacement = TryParseList(command);
		return replacement.Select(reference => reference.Name).ToList();
	}

	private static List<LineFindGroupSubItemRef> TryParseList(string value)
	{
		try
		{
			return ParseList(value);
		}
		catch (Exception)
		{
			return new List<LineFindGroupSubItemRef>();
		}
	}

	/// <summary>读组级 14 项参数；缺键按 Algorithm.xml 默认值补齐。</summary>
	public static LineFindGroupOptions ReadOptions(Func<string, string> readString)
	{
		if (readString == null)
		{
			throw new ArgumentNullException(nameof(readString));
		}
		return new LineFindGroupOptions
		{
			RejectNum = ReadInt(readString, "RejectNum", 0),
			RejectDist = ReadInt(readString, "RejectDist", 5),
			InitType = ReadInt(readString, "InitType", 2),
			WeightFunc = ReadInt(readString, "WeightFunc", 2),
			MaxIters = ReadInt(readString, "MaxIters", 20),
			NumLimitEnable = ReadBool(readString, "NumLimitEnable", false),
			NumLimitLow = ReadInt(readString, "NumLimitLow", 0),
			NumLimitHigh = ReadInt(readString, "NumLimitHigh", 100),
			AngleLimitEnable = ReadBool(readString, "AngleLimitEnable", false),
			AngleLimitLow = ReadDouble(readString, "AngleLimitLow", -180d),
			AngleLimitHigh = ReadDouble(readString, "AngleLimitHigh", 180d),
			ScoreLimitEnable = ReadBool(readString, "ScoreLimitEnable", false),
			ScoreLimitLow = ReadDouble(readString, "ScoreLimitLow", 0d),
			ScoreLimitHigh = ReadDouble(readString, "ScoreLimitHigh", 9999d)
		};
	}

	/// <summary>读一个子项：参数键带 <c>_&lt;Hash&gt;</c> 后缀，ROI 走 <c>RoiType_&lt;Hash&gt;</c>。</summary>
	public static LineFindGroupItem ReadItem(LineFindGroupSubItemRef reference, Func<string, string> readString,
		Func<string, byte[]> readBinary, int imageWidth, int imageHeight)
	{
		return ReadItem(reference, readString, readBinary, imageWidth, imageHeight, null);
	}

	/// <summary>
	/// 读一个子项；<paramref name="inheritedRoi"/> 非空时优先于参数页绘制值（上游 ROI 继承，
	/// 端口为 AddList_EdgeInspGroup 写入的 <c>roicenterx_&lt;Hash&gt;</c> 等）。
	/// </summary>
	public static LineFindGroupItem ReadItem(LineFindGroupSubItemRef reference, Func<string, string> readString,
		Func<string, byte[]> readBinary, int imageWidth, int imageHeight, RoiLineCaliper? inheritedRoi)
	{
		string suffix = "_" + reference.Hash;
		var options = new LineFindGroupSubOptions
		{
			FindMode = ReadInt(readString, "FindMode" + suffix, 1),
			EdgePolarity = ReadInt(readString, "EdgePolarity" + suffix, 3),
			EdgeStrength = ReadInt(readString, "EdgeStrength" + suffix, 5),
			KernelSize = ReadInt(readString, "KernelSize" + suffix, 1),
			RayNum = ReadInt(readString, "RayNum" + suffix, 6),
			RegionWidth = ReadInt(readString, "RegionWidth" + suffix, 5)
		};
		RoiLineCaliper roi = inheritedRoi.HasValue && inheritedRoi.Value.bRoiType == (byte)RoiType.ROI_TYPE_LINECALIPER
			? inheritedRoi.Value
			: ReadCaliperRoi(reference, readBinary, imageWidth, imageHeight);
		return new LineFindGroupItem(reference.Name, roi, options);
	}

	/// <summary>
	/// 继承矩形（ROIBOX 端口）转直线卡尺：长轴为直线走向、长边为测量长度、短边为搜索长度。
	/// 与 LineFindModule.LineFromInheritedBox 同口径（同一套 InputROI 端口声明）。
	/// </summary>
	public static RoiLineCaliper LineCaliperFromBox(double centerX, double centerY, double width, double height,
		double angleDegrees, int imageWidth, int imageHeight)
	{
		bool longIsWidth = width >= height;
		double length = longIsWidth ? width : height;
		double search = longIsWidth ? height : width;
		double lineAngle = angleDegrees + (longIsWidth ? 0d : 90d);
		double radians = lineAngle * Math.PI / 180d;
		double dx = Math.Cos(radians);
		double dy = Math.Sin(radians);
		return new RoiLineCaliper
		{
			bRoiType = (byte)RoiType.ROI_TYPE_LINECALIPER,
			fStartX = (float)((centerX - dx * length / 2d) / imageWidth),
			fStartY = (float)((centerY - dy * length / 2d) / imageHeight),
			fEndX = (float)((centerX + dx * length / 2d) / imageWidth),
			fEndY = (float)((centerY + dy * length / 2d) / imageHeight),
			fWidth = 0f,
			fHeight = (float)(search / imageHeight),
			fAngle = (float)lineAngle,
			nNum = 0
		};
	}

	/// <summary>
	/// 子项 ROI：<c>RoiType_&lt;Hash&gt;</c>。缺失/IMAGE 类型按全屏 ROI 处理（与 LineFind.ReadCaliperRoi 同口径），
	/// 非 LineCaliper 显式拒绝（不静默当成全屏）。
	/// </summary>
	private static RoiLineCaliper ReadCaliperRoi(LineFindGroupSubItemRef reference, Func<string, byte[]> readBinary,
		int imageWidth, int imageHeight)
	{
		string key = "RoiType_" + reference.Hash;
		byte[] data = readBinary?.Invoke(key);
		if (data == null || data.Length < 2)
		{
			return FullImageCaliper(imageWidth, imageHeight);
		}
		if (data[0] == (byte)RoiType.ROI_TYPE_IMAGE)
		{
			return FullImageCaliper(imageWidth, imageHeight);
		}
		if (data[0] != (byte)RoiType.ROI_TYPE_LINECALIPER || data.Length < Marshal.SizeOf(typeof(RoiLineCaliper)))
		{
			throw new NotSupportedException(
				$"直线查找组合子项 {reference.Name} 不支持 ROI 类型 {data[0]}：子项只声明了 LineCaliper（AlgorithmTab.xml:34）。");
		}
		return SevRoiCodec.ToStructure<RoiLineCaliper>(data);
	}

	/// <summary>全屏 ROI（中心 0.5/0.5、宽高 1/1、角度 0）→ 直线卡尺。</summary>
	private static RoiLineCaliper FullImageCaliper(int imageWidth, int imageHeight)
	{
		double centerX = imageWidth / 2d;
		double centerY = imageHeight / 2d;
		return new RoiLineCaliper
		{
			bRoiType = (byte)RoiType.ROI_TYPE_LINECALIPER,
			fStartX = 0f,
			fStartY = (float)(centerY / imageHeight),
			fEndX = 1f,
			fEndY = (float)(centerY / imageHeight),
			fWidth = 0f,
			fHeight = 1f,
			fAngle = 0f,
			nNum = 0
		};
	}

	private static int ReadInt(Func<string, string> readString, string key, int fallback)
	{
		string text = readString(key);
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
			throw new InvalidOperationException($"直线查找组合参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private static bool ReadBool(Func<string, string> readString, string key, bool fallback)
	{
		string text = readString(key);
		if (string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		if (!bool.TryParse(text.Trim(), out bool value))
		{
			throw new InvalidOperationException($"直线查找组合参数 {key} 取值无法解析：{text}");
		}
		return value;
	}

	private static double ReadDouble(Func<string, string> readString, string key, double fallback)
	{
		string text = readString(key);
		if (string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
		{
			throw new InvalidOperationException($"直线查找组合参数 {key} 取值无法解析：{text}");
		}
		return value;
	}
}
