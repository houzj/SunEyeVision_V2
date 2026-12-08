using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.AndModule;

/// <summary>
/// 逻辑运算模块（原厂 Logic/AndModule）。
///
/// 执行语义取证见 <see cref="AndLogic"/>：读取 AndText 中依次列出的动态输入（AndInput0..31），
/// 按 LogicalMode 归约，发布 IAndResult（int 0/1）、StrAndResult（"OK"/"NG"）、
/// ModuStatus（有任一输入读取成功为 1）与 ModuRunTime。
/// </summary>
public class AndModuleModule : SevModule
{
	private const string ModeKey = "LogicalMode";
	private const string RowKey = "AndText";

	public AndModuleModule(object param)
		: base(param, "AndModule")
	{
	}

	public override void ExecuteModule()
	{
		Stopwatch watch = Stopwatch.StartNew();

		int mode = AndLogic.ParseMode(TryGetParam(ModeKey, out string modeText) ? modeText : null);
		TryGetParam(RowKey, out string rowText);
		List<string> rowNames = AndLogic.ParseRowNames(rowText);

		List<(bool HasValue, int Value)> rows = new List<(bool HasValue, int Value)>(rowNames.Count);
		foreach (string name in rowNames)
		{
			SevIO io = Inputs[name];
			if (io == null)
			{
				rows.Add((false, 0));
				continue;
			}
			object raw = io.GetValue(ExecuteCount, 0);
			bool hasValue = TryToInt(raw, out int value);
			rows.Add((hasValue, hasValue ? value : 0));
		}

		(int result, int status) = AndLogic.Evaluate(mode, rows);

		PublishOutputValue(Outputs["IAndResult"], new object[] { result });
		PublishOutputValue(Outputs["StrAndResult"], new object[] { AndLogic.ToText(result) });
		// 原厂 ModuStatus = 有任一读取成功 ? 1 : 0（AndModule.dll FUN_180007890）；交给执行引擎统一发布，
		// 这里只自报结果状态，避免工具自写被引擎覆盖。
		ReportedResultOk = status == 1;
		watch.Stop();
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { (float)watch.Elapsed.TotalMilliseconds });
	}

	/// <summary>原厂 VM_M_GetInt 的等价转换：取不到整型即视为该行读取失败。</summary>
	private static bool TryToInt(object raw, out int value)
	{
		value = 0;
		switch (raw)
		{
			case null:
				return false;
			case int intValue:
				value = intValue;
				return true;
			case bool boolValue:
				value = boolValue ? 1 : 0;
				return true;
			case double doubleValue:
				value = (int)doubleValue;
				return true;
			case float floatValue:
				value = (int)floatValue;
				return true;
			case long longValue:
				value = (int)longValue;
				return true;
			case string text:
				return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
			default:
				try
				{
					value = Convert.ToInt32(raw, CultureInfo.InvariantCulture);
					return true;
				}
				catch (InvalidCastException)
				{
					return false;
				}
				catch (FormatException)
				{
					return false;
				}
				catch (OverflowException)
				{
					return false;
				}
		}
	}
}
