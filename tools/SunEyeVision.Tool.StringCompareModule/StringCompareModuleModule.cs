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
		string compared = StringCompareAlgorithm.TrimTrailingNewLine(input);

		if (!TryGetBinaryParam(CompareTextKey, out byte[] data))
		{
			throw new InvalidOperationException("字符比较缺少比较表参数 StrCompareText（请在参数页添加比较项）");
		}
		List<StringCompareRow> rows = StringCompareRows.Parse(data);

		int index;
		int status;
		(index, status) = StringCompareAlgorithm.Match(
			rows,
			name => Inputs[name]?.GetValue(ExecuteCount, 0) as string,
			compared);

		PublishOutputValue(Outputs["StringMatch"], new object[] { compared });
		PublishOutputValue(Outputs["Index"], new object[] { index });
		// 原厂「首个命中且真实索引非空 → ModuStatus=1；未命中 → 0」（StringCompareModule.dll FUN_18000b830）；引擎统一发布。
		ReportedResultOk = status == 1;
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

}
