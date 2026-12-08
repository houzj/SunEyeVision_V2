using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.StringCompareModule;

/// <summary>
/// 字符比较判定（纯逻辑，便于自测）。
/// 语义取证：StringCompareModule.dll（SHA-256 ee31538c…6a60f）执行 FUN_18000b830（0x18000b830）：
/// 按真实索引升序（比较器 0x18000b230 对条目首行 atoi）逐行读取该行绑定输入，
/// 与 StringA 做区分大小写的完全相等比较；首个命中且真实索引非空即 Index=真实索引、Status=1；
/// 全部未命中 Index=0、Status=0。
/// </summary>
internal static class StringCompareAlgorithm
{
	/// <summary>返回 (Index, Status)；readInput 对未连接/读取失败的行返回 null（原厂跳过该行）。</summary>
	public static (int Index, int Status) Match(
		IReadOnlyList<StringCompareRow> rows, Func<string, string> readInput, string input)
	{
		if (rows == null)
		{
			throw new ArgumentNullException(nameof(rows));
		}
		if (readInput == null)
		{
			throw new ArgumentNullException(nameof(readInput));
		}
		string compared = TrimTrailingNewLine(input ?? string.Empty);

		List<StringCompareRow> ordered = new List<StringCompareRow>(rows);
		// 行首排序键即真实索引（比较器 0x18000b230 对条目首行 atoi 升序）。
		ordered.Sort((a, b) => a.RealIndex.CompareTo(b.RealIndex));
		foreach (StringCompareRow row in ordered)
		{
			if (!row.Visible || string.IsNullOrEmpty(row.InputName))
			{
				continue;
			}
			string rowValue = readInput(row.InputName);
			if (rowValue == null)
			{
				// 原厂读取该行输入失败即跳过（FUN_18000b830 的 iVar7 != 0 分支），不中止整模块。
				continue;
			}
			if (string.Equals(TrimTrailingNewLine(rowValue), compared, StringComparison.Ordinal)
				&& row.RealIndex != 0)
			{
				return (row.RealIndex, 1);
			}
		}
		return (0, 0);
	}

	/// <summary>原厂只去掉末尾的 \r / \n（FUN_18000b830 尾部裁剪循环）。</summary>
	public static string TrimTrailingNewLine(string value)
	{
		int end = value.Length;
		while (end > 0 && (value[end - 1] == '\r' || value[end - 1] == '\n'))
		{
			end--;
		}
		return value.Substring(0, end);
	}
}
