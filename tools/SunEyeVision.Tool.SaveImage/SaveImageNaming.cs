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

	/// <summary>
	/// 后缀：序号档为 "_"+计数；时间档按四种格式生成（共享库构造函数 0x180049610:44-55 硬编码的 fmt 模板，
	/// 由 SIL_UTIL_GetUniqueTimestamp 0x180049d30 用当时时间格式化）；其余取值输出空串。
	/// 时间格式取值超范围时钳制到 0..3（原厂 0x18003b0d0 的 clamp）。
	/// </summary>
	public static string BuildSuffix(int suffixType, int timeFormat, int sequence, DateTime? now = null)
	{
		if (suffixType == SuffixIndex)
		{
			return "_" + sequence.ToString(CultureInfo.InvariantCulture);
		}
		if (suffixType == SuffixTime)
		{
			return "_" + BuildTimeStamp(timeFormat, now ?? DateTime.Now);
		}
		return string.Empty;
	}

	/// <summary>
	/// 时间戳的四种格式（共享库 0x180049610:44-55）：
	///   0 "{:4d}{:02d}{:02d}{:02d}{:02d}{:02d}{:03d}"            → yyyyMMddHHmmssfff
	///   1 "{:4d}_{:02d}_{:02d}_{:02d}_{:02d}_{:02d}_{:03d}"      → yyyy_MM_dd_HH_mm_ss_fff
	///   2 "{:4d}_{:02d}_{:02d} {:02d}_{:02d}_{:02d}_{:03d}"      → yyyy_MM_dd HH_mm_ss_fff
	///   3 "{:4d}-{:02d}-{:02d} {:02d}.{:02d}.{:02d}.{:03d}"      → yyyy-MM-dd HH.mm.ss.fff
	/// 年取 tm_year+1900、月取 tm_mon+1，毫秒为 _ftime64 的毫秒部分（0x180049d30:92-99）。
	/// 格式值越界按格式 0 处理（原厂 0x18003b0d0:84-86 `if (3 &lt; uVar3) uVar3 = 0;`，无符号下负数同样归 0）。
	/// </summary>
	public static string BuildTimeStamp(int timeFormat, DateTime now)
	{
		int format = (timeFormat < 0 || timeFormat > 3) ? 0 : timeFormat;
		string milliseconds = now.Millisecond.ToString("000", CultureInfo.InvariantCulture);
		return format switch
		{
			0 => now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + milliseconds,
			1 => now.ToString("yyyy_MM_dd_HH_mm_ss", CultureInfo.InvariantCulture) + "_" + milliseconds,
			2 => now.ToString("yyyy_MM_dd HH_mm_ss", CultureInfo.InvariantCulture) + "_" + milliseconds,
			_ => now.ToString("yyyy-MM-dd HH.mm.ss", CultureInfo.InvariantCulture) + "." + milliseconds
		};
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
		if (trimmed.EndsWith(":", StringComparison.Ordinal))
		{
			trimmed += "\\";
		}
		if (!generateDir)
		{
			return trimmed;
		}
		string month = now.ToString("yyyyMM", CultureInfo.InvariantCulture);
		string day = now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
		string separator = trimmed.EndsWith("\\", StringComparison.Ordinal) ? string.Empty : "\\";
		return trimmed + separator + month + "\\" + day;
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

	/// <summary>
	/// 解析保存状态集合体（本方扩展，原厂为单条命令 "&lt;目标ID&gt;-&lt;对象名&gt;:0/1"）：
	/// 形如 "12-Circle1:1;12-Line1:0;"，返回以 "ID-对象名" 为键的字典。
	/// </summary>
	public static Dictionary<string, string> ParseSaveStatus(string text)
	{
		Dictionary<string, string> states = new Dictionary<string, string>(StringComparer.Ordinal);
		if (string.IsNullOrEmpty(text))
		{
			return states;
		}
		foreach (string pair in text.Split(';'))
		{
			int split = pair.LastIndexOf(':');
			if (split <= 0 || split == pair.Length - 1)
			{
				continue;
			}
			states[pair.Substring(0, split)] = pair.Substring(split + 1);
		}
		return states;
	}

	/// <summary>按目标模块与对象名取勾选状态；无记录视为勾选（与原厂缺省一致）。</summary>
	public static bool IsSaveVisible(IDictionary<string, string> states, uint targetId, string objectName)
	{
		if (states != null && states.TryGetValue(targetId.ToString(CultureInfo.InvariantCulture) + "-" + objectName, out string value))
		{
			return value != "0";
		}
		return true;
	}

	/// <summary>文字坐标的浮点比较下限（原厂 0x180359a30 = 1.192093e-07f，即 FLT_EPSILON）。</summary>
	public const float TextEpsilon = 1.192093e-07f;

	/// <summary>文字坐标的右/下边界内缩量（原厂 0x180359aa0 = 20.0f）。</summary>
	public const float TextEdgeInset = 20.0f;

	/// <summary>GraphRateType=1 时用于换算缩放的参照宽度（原厂 0x180359ac8 = 500.0f）。</summary>
	public const int GraphRateReferenceWidth = 500;

	/// <summary>
	/// 文字坐标钳制（原厂 GetProcessText 0x180038df0:165-190、205-230）：
	/// 小于 1.192093e-07f 归 0；大于图宽/图高归 边界-20。
	/// </summary>
	public static float ClampTextPosition(float value, int imageSize)
	{
		if (value < TextEpsilon)
		{
			return 0f;
		}
		if (value > imageSize)
		{
			return imageSize - TextEdgeInset;
		}
		return value;
	}

	/// <summary>
	/// 取第 <paramref name="index"/> 条文字的某轴坐标：该轴数组够长就取对应项，
	/// 短于文本数则退回数组首项（无值取 0），再按图幅钳制。
	/// 原厂把 X、Y 当两条独立数组各自补齐（0x180038df0:241-256），两轴互不耦合。
	/// </summary>
	public static float SelectTextPosition(IReadOnlyList<float> positions, int index, int contentCount, int imageSize)
	{
		if (positions != null && positions.Count >= contentCount && index < positions.Count)
		{
			return ClampTextPosition(positions[index], imageSize);
		}
		float first = positions != null && positions.Count > 0 ? positions[0] : 0f;
		return ClampTextPosition(first, imageSize);
	}

	/// <summary>
	/// 文字纵向缩放（原厂 GetProcessGraphic 0x180037d80:93-118）：
	/// GraphRateType 0=1.0、1=图宽/500、2=FontSizeRate，结果下限 1.0；
	/// 声明外取值报错（原厂按 0 处理，本方按报错优先拒绝非法配置）。
	/// </summary>
	public static float ResolveTextScale(int graphRateType, int imageWidth, float fontSizeRate)
	{
		float scale = graphRateType switch
		{
			0 => 1f,
			1 => (float)imageWidth / GraphRateReferenceWidth,
			2 => fontSizeRate,
			_ => throw new InvalidOperationException(
				$"输出图像 GraphRateType 取值非法：{graphRateType}（0=默认、1=按图宽、2=自定义比例）")
		};
		return scale < 1f ? 1f : scale;
	}

	/// <summary>
	/// 文字像素字号 = (int)(CharacterSize × 纵向缩放)（原厂 0x180037d80:158-160）：
	/// 原厂表达式为 `(int)(CharacterSize × 缩放 + DAT_180359a50)`，该常量实测 0.0f（并非 0.5），
	/// 即截断取整，与 <see cref="Math.Truncate(double)"/> 一致。
	/// </summary>
	public static int ResolveTextFontSize(float characterSize, int graphRateType, int imageWidth, float fontSizeRate)
	{
		return (int)Math.Truncate(characterSize * ResolveTextScale(graphRateType, imageWidth, fontSizeRate));
	}

	/// <summary>保存模式：覆盖（不做磁盘空间检查）。</summary>
	public const int SaveTypeOverwrite = 0;

	/// <summary>保存模式：不覆盖（保存前检查目标磁盘剩余空间）。</summary>
	public const int SaveTypeNoSave = 1;

	/// <summary>磁盘单位：MByte。</summary>
	public const int DiskUnitMByte = 0;

	/// <summary>磁盘单位：GByte。</summary>
	public const int DiskUnitGByte = 1;

	/// <summary>磁盘空间不足的错误码（原厂 0x18003d440:66 的 -0x1FFFFDF4）。</summary>
	public const int DiskFullErrorCode = unchecked((int)0xE000020C);

	/// <summary>拼接后完整路径超长的错误码（原厂 Prepare 0x180039da0:436-454、680-699 返回 0xE0000209）。</summary>
	public const int PathTooLongErrorCode = unchecked((int)0xE0000209);

	/// <summary>完整路径长度上限（原厂比较 0x103 = 259；按 Windows MAX_PATH-1 字符口径校验）。</summary>
	public const int MaxPathLength = 0x103;

	/// <summary>
	/// 保存所需的最小剩余空间（原厂 SaveImageModule::SaveImage 0x18003d440:37-66）：
	/// ImageSaveType=NoSave(1) 时按 DiskUnit 把 DiskFreespace 左移换算——GByte 移 30 位、MByte 移 20 位；
	/// DiskFreespace 超出声明范围 1..0x400 或单位取值非法直接报错。
	/// </summary>
	public static long RequiredFreeBytes(int diskFreespace, int diskUnit)
	{
		if (diskFreespace < 1 || diskFreespace > 0x400)
		{
			throw new InvalidOperationException(
				$"输出图像 DiskFreespace 取值非法：{diskFreespace}（声明范围 1..1024）");
		}
		return diskUnit switch
		{
			DiskUnitMByte => (long)diskFreespace << 20,
			DiskUnitGByte => (long)diskFreespace << 30,
			_ => throw new InvalidOperationException(
				$"输出图像 DiskUnit 取值非法：{diskUnit}（0=MByte、1=GByte）")
		};
	}
}
