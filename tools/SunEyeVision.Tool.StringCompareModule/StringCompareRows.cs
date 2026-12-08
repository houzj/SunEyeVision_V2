using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SunEyeVision.Tool.StringCompareModule;

/// <summary>
/// 比较表一行。落库格式取证自反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/StringCompareModuleControl/Apps.XmlParser.ParamTab/StringCompareDynamicIO.cs:
/// 每条可见行 "{名称}\n{序号-1}-{可见}--{真实索引}\r"，末尾 "\0"，UTF-8 字节。
/// </summary>
internal sealed class StringCompareRow
{
	public string InputName;
	public int DisplayIndex;
	public bool Visible;
	public int RealIndex;
}

internal static class StringCompareRows
{
	/// <summary>解析 StrCompareText；无内容返回空表。</summary>
	public static List<StringCompareRow> Parse(byte[] data)
	{
		List<StringCompareRow> rows = new List<StringCompareRow>();
		if (data == null || data.Length == 0)
		{
			return rows;
		}
		string text = Encoding.UTF8.GetString(data).TrimEnd('\0');
		foreach (string line in text.Split('\r'))
		{
			if (string.IsNullOrEmpty(line))
			{
				continue;
			}
			string[] parts = line.Split('\n');
			if (parts.Length < 2)
			{
				continue;
			}
			string[] fields = parts[1].Split('-');
			if (fields.Length < 2
				|| !int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int displayIndex)
				|| !bool.TryParse(fields[1], out bool visible))
			{
				// 原厂 Control 写入的每行第二段为 "{序号}-{可见}-{空}-{真实索引}"，格式不符说明参数被外部篡改。
				throw new InvalidOperationException($"字符比较的比较表行 \"{line}\" 格式非法（期望 \"名称\\n序号-可见--真实索引\"）");
			}
			int realIndex = 0;
			if (fields.Length >= 4 && !string.IsNullOrWhiteSpace(fields[3]))
			{
				if (!int.TryParse(fields[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out realIndex))
				{
					throw new InvalidOperationException($"字符比较的比较表行 \"{line}\" 真实索引 \"{fields[3]}\" 不是整数");
				}
			}
			rows.Add(new StringCompareRow
			{
				InputName = parts[0],
				DisplayIndex = displayIndex,
				Visible = visible,
				RealIndex = realIndex
			});
		}
		return rows;
	}
}
