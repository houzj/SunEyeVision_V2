using System;
using System.Collections.Generic;
using System.Diagnostics;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.StringCompareModule;

/// <summary>
/// 字符比较模块（原厂 Logic/StringCompareModule）。
///
/// 语义取证（StringCompareModule.dll，SHA-256 ee31538c3af7277219b41ff5e4d0b68999da72e5fa33281297c11e559be6a60f）：
/// 执行 FUN_18000b830：读 StringA 并去掉尾部 \r\n → 由 StrCompareText 行表构建条目 →
/// 按行首字段 atoi 升序（比较器 0x18000b230）→ 逐行读该行绑定的字符串输入，
/// 与 StringA 做区分大小写的完全相等比较 → 首个命中且真实索引非空：Index=atoi(真实索引)、
/// ModuStatus=1；未命中 Index=0、ModuStatus=0。最后写 StringMatch=去尾部换行后的输入串。
/// 行落库格式取证：StringCompareDynamicIO.SetDisplayIndexSetParamUnit（同上语料目录）。
/// </summary>
public class StringCompareModuleModule : SevModule
{
	private const string CompareTextKey = "StrCompareText";
	private const string InputKey = "StringA";

	public StringCompareModuleModule(object param)
		: base(param, "StringCompareModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		string input = Inputs[InputKey]?.GetValue(ExecuteCount, 0) as string;
		if (input == null)
		{
			throw new InvalidOperationException("字符比较未取到输入字符串（StringA）");
		}
		string compared = TrimTrailingNewLine(input);

		if (!TryGetBinaryParam(CompareTextKey, out byte[] data))
		{
			throw new InvalidOperationException("字符比较缺少比较表参数 StrCompareText（请在参数页添加比较项）");
		}
		List<StringCompareRow> rows = StringCompareRows.Parse(data);

		int index = 0;
		int status = 0;
		// 行首排序键即真实索引（比较器 0x18000b230 对条目首行 atoi 升序）。
		rows.Sort((a, b) => a.RealIndex.CompareTo(b.RealIndex));
		foreach (StringCompareRow row in rows)
		{
			if (!row.Visible || string.IsNullOrEmpty(row.InputName))
			{
				continue;
			}
			string rowValue = Inputs[row.InputName]?.GetValue(ExecuteCount, 0) as string;
			if (rowValue == null)
			{
				// 原厂执行中读取该行输入失败即跳过（FUN_18000b830 的 iVar7 != 0 分支），不中止整模块。
				continue;
			}
			// 原厂逐字符比较且要求同时到达终止符：区分大小写的完全相等。
			if (string.Equals(TrimTrailingNewLine(rowValue), compared, StringComparison.Ordinal)
				&& row.RealIndex != 0)
			{
				index = row.RealIndex;
				status = 1;
				break;
			}
		}

		PublishOutputValue(Outputs["StringMatch"], new object[] { compared });
		PublishOutputValue(Outputs["Index"], new object[] { index });
		PublishOutputValue(Outputs["ModuStatus"], new object[] { status });
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

	/// <summary>原厂只去掉末尾的 \r / \n（FUN_18000b830 尾部裁剪循环）。</summary>
	private static string TrimTrailingNewLine(string value)
	{
		int end = value.Length;
		while (end > 0 && (value[end - 1] == '\r' || value[end - 1] == '\n'))
		{
			end--;
		}
		return value.Substring(0, end);
	}
}
