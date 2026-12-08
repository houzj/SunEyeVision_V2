using System;
using System.Collections.Generic;
using System.Globalization;

namespace SunEyeVision.Tool.SaveImage;

/// <summary>
/// 输出图像的文件名与目录组装规则（纯逻辑，便于自测）。
///
/// 全部规则来自原生 SaveImage.dll（SHA256 42c78862…）：
///   路径槽位与名称段：Prepare 0x180039da0:147-158、185-193；常量 0x35866c="_OK"、0x358670="_NG"
///   后缀：PrepareImageSuffix 0x18003b0d0:57-197；序号为 "_"（0x357c1c）+ 递增计数，其他取值输出空串
///   扩展名：Prepare 0x180039da0:194-210；常量 0x358674=".jpg"、0x35867c=".bmp"、0x358684=".png"
///   日期目录：strftime 0x18003c070:40-50 生成 yyyyMM/yyyyMMdd，拼接与分隔符 0x355c54="\"
///   条件存图：Prepare 0x180039da0:125-158（ImageSaveTrigger/ImageSaveCondition/InImageSaveTriggerName）
/// </summary>
public static class SaveImageNaming
{
	/// <summary>路径槽位：OK 子路径。</summary>
	public const int SlotOk = 0;

	/// <summary>路径槽位：NG 子路径。</summary>
	public const int SlotNg = 1;

	/// <summary>路径槽位：基础路径（未启用条件存图时使用）。</summary>
	public const int SlotBase = 2;

	/// <summary>后缀类型：序号。</summary>
	public const int SuffixIndex = 0;

	/// <summary>后缀类型：时间（共享库格式未取证）。</summary>
	public const int SuffixTime = 1;

	/// <summary>条件存图：全部保存。</summary>
	public const int ConditionAll = 0;

	/// <summary>条件存图：仅 OK。</summary>
	public const int ConditionOk = 1;

	/// <summary>条件存图：仅 NG。</summary>
	public const int ConditionNg = 2;

	/// <summary>条件存图：不保存。</summary>
	public const int ConditionNone = 3;

	/// <summary>
	/// 条件判定与路径槽位（原厂 Prepare 0x180039da0:125-158）。
	/// 未启用条件存图时不按运行结果过滤且路径固定基础槽位；启用时即使条件为「全部」也按运行结果切 OK/NG 槽位。
	/// </summary>
	public static bool ResolveCondition(bool triggerMode, int condition, int triggerValue, out int slot)
	{
		if (!triggerMode)
		{
			slot = SlotBase;
			return true;
		}

		bool pass = condition switch
		{
			ConditionAll => true,
			ConditionOk => triggerValue != 0,
			ConditionNg => triggerValue == 0,
			ConditionNone => false,
			_ => throw new InvalidOperationException(
				$"输出图像 ImageSaveCondition 取值非法：{condition}（原厂枚举 0=全部、1=仅 OK、2=仅 NG、3=不保存）")
		};
		slot = triggerValue != 0 ? SlotOk : SlotNg;
		return pass;
	}

	/// <summary>名称段：OK 槽位 "_OK"、NG 槽位 "_NG"、基础槽位为空。</summary>
	public static string BuildSegment(int slot)
	{
		return slot switch
		{
			SlotOk => "_OK",
			SlotNg => "_NG",
			_ => string.Empty
		};
	}

	/// <summary>路径参数键：OK 槽位取 OK 键、NG 槽位取 NG 键、其余取基础键。</summary>
	public static string SelectPathKey(int slot, string baseKey, string okKey, string ngKey)
	{
		return slot switch
		{
			SlotOk => okKey,
			SlotNg => ngKey,
			_ => baseKey
		};
	}

	/// <summary>扩展名：0=".bmp"、1=".jpg"、2=".png"，其余取值报错（原厂只判 0/2，1 与非法值都落 .jpg，本方按报错优先拒绝非法值）。</summary>
	public static string BuildExtension(int imageType)
	{
		return imageType switch
		{
			0 => ".bmp",
			1 => ".jpg",
			2 => ".png",
			_ => throw new InvalidOperationException(
				$"输出图像 ImageType 取值非法：{imageType}（原厂枚举 0=BMP、1=JPEG、2=PNG）")
		};
	}

	/// <summary>后缀：序号档为 "_"+计数；时间档格式串在共享库内未取证，直接报错；其余取值输出空串。</summary>
	public static string BuildSuffix(int suffixType, int timeFormat, int sequence)
	{
		if (suffixType == SuffixIndex)
		{
			return "_" + sequence.ToString(CultureInfo.InvariantCulture);
		}
		if (suffixType == SuffixTime)
		{
			throw new NotSupportedException(
				$"输出图像的时间命名档尚未迁移（后缀类型=1，格式={timeFormat}）：原厂调用共享库 "
				+ "PublicFile/x64/SaveImageTool.dll 的 SIL_UTIL_GetUniqueTimestamp(buf,32,type)，"
				+ "四种时间格式串位于该共享库内，本方暂无对应格式证据");
		}
		return string.Empty;
	}

	/// <summary>完整文件名：名称基 + 名称段 + 后缀 + 扩展名（原厂 Prepare 0x180039da0:365-368）。</summary>
	public static string BuildFileName(string nameBase, int slot, string suffix, string extension)
	{
		return (nameBase ?? string.Empty) + BuildSegment(slot) + (suffix ?? string.Empty) + extension;
	}

	/// <summary>日期子目录：GenerateDir 时追加 yyyyMM\yyyyMMdd（原厂 0x180039da0:236-252、0x18003c070:40-50）。</summary>
	public static string BuildDirectory(string baseDirectory, bool generateDir, DateTime now)
	{
		if (string.IsNullOrWhiteSpace(baseDirectory))
		{
			throw new InvalidOperationException("输出图像保存目录为空，检查对应的路径参数");
		}
		string trimmed = baseDirectory.TrimEnd('\\');
		if (!generateDir)
		{
			return trimmed;
		}
		return trimmed
			+ "\\" + now.ToString("yyyyMM", CultureInfo.InvariantCulture)
			+ "\\" + now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
	}

	/// <summary>可叠加到渲染图的显示元素类型（原厂 SaveImageHelper.cs:20 的 DisplayElements 常量）。</summary>
	private static readonly HashSet<string> OverlayTypes = new HashSet<string>(
		"circle;point;line;rect;text;outlinepoint;micropoint;coordinate;group;polygon;annularsector;path;LineAngle;ellipse".Split(';'),
		StringComparer.Ordinal);

	/// <summary>
	/// 渲染图叠加的目标判定（原厂 SaveImageHelper.CheckObject :20-:38）：
	/// 类型在 14 类白名单内且该对象当前可见。
	/// </summary>
	public static bool IsOverlayTarget(string type, bool isDisplay)
	{
		return isDisplay && !string.IsNullOrEmpty(type) && OverlayTypes.Contains(type);
	}
}
