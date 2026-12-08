using System;
using System.Collections.Generic;

namespace SunEyeVision.Tool.AndModule;

/// <summary>
/// 逻辑运算判定（原厂 Logic/AndModule）。
///
/// 取证（AndModule.dll，SHA-256 5c1553706c3a1cf4b747ab4d833aa2922d0573f8324a9823c251e70bb65f5665）：
/// 1) 执行 FUN_180007890（0x180007890）：逐行 VM_M_GetInt 读 AndInput{i}；
///    读成功 → 行值缓存 "%d" 并置「有成功读取」；读失败 → 行值按 0 参与。
///    首行取 b = (值 != 0)；其后 (mode-1 &amp; 0xfffffffd)==0 → AND、(mode-2 &amp; 0xfffffffd)==0 → OR，
///    即 1/3 与、2/4 或；末尾 (mode-3)&lt;3 时对 b 取反，即 3/4/5 取反。
///    ModuStatus = 有任一读取成功 ? 1 : 0；IAndResult = (b 且 status==1) ? 1 : 0。
/// 2) StrAndResult：构造 FUN_180008460（0x180008460）把成员 +0x58 初始化为 0x4b4f（"OK"）、
///    +0xd8 初始化为 0x474e（"NG"）；执行末尾按 (!b || status==0) 选 +0xd8，否则 +0x58。
/// 3) 模式枚举：AndModuleAlgorithmTab.xml EnumEntry_LogicType Value：And=1 Or=2 AndNot=3 OrNot=4 Not=5。
/// 4) 行表 AndText：反编译 AndDynamicIO.SetParamUnit —— 可见行名称以 ';' 连接写入。
/// </summary>
internal static class AndLogic
{
	internal const int ModeAnd = 1;
	internal const int ModeOr = 2;
	internal const int ModeNand = 3;
	internal const int ModeNor = 4;
	internal const int ModeNot = 5;

	/// <summary>
	/// 按行顺序归约。<paramref name="rows"/> 中 <c>HasValue=false</c> 表示该行输入读取失败，
	/// 原厂按 0 参与并计入「读取失败」。
	/// </summary>
	internal static (int Result, int Status) Evaluate(int mode, IReadOnlyList<(bool HasValue, int Value)> rows)
	{
		if (mode < ModeAnd || mode > ModeNot)
		{
			throw new InvalidOperationException($"逻辑运算模式 {mode} 不合法（应为 1 AND / 2 OR / 3 NAND / 4 NOR / 5 NOT）");
		}

		int status = 0;
		bool value = false;
		bool first = true;
		if (rows != null)
		{
			foreach ((bool hasValue, int rowValue) in rows)
			{
				if (hasValue)
				{
					status = 1;
				}
				int current = hasValue ? rowValue : 0;
				if (first)
				{
					// 原厂首个条目只取值，不做归约。
					value = current != 0;
					first = false;
					continue;
				}
				switch (mode)
				{
					case ModeAnd:
					case ModeNand:
						value &= current != 0;
						break;
					case ModeOr:
					case ModeNor:
						value |= current != 0;
						break;
				}
			}
		}
		if (mode >= ModeNand)
		{
			value = !value;
		}
		int result = value && status == 1 ? 1 : 0;
		return (result, status);
	}

	/// <summary>运算结果文本：原厂成功文案 "OK"、失败文案 "NG"（构造初始化 0x4b4f / 0x474e）。</summary>
	internal static string ToText(int result)
	{
		return result != 0 ? "OK" : "NG";
	}

	/// <summary>解析 LogicalMode 参数文本；缺省按 Algorithm.xml 默认值 1。</summary>
	internal static int ParseMode(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return ModeAnd;
		}
		if (!int.TryParse(text.Trim(), out int mode) || mode < ModeAnd || mode > ModeNot)
		{
			throw new InvalidOperationException(
				$"逻辑运算模式 \"{text}\" 不合法（应为 1 AND / 2 OR / 3 NAND / 4 NOR / 5 NOT）");
		}
		return mode;
	}

	/// <summary>解析 AndText：可见行名称以 ';' 连接（反编译 AndDynamicIO.SetParamUnit）。</summary>
	internal static List<string> ParseRowNames(string andText)
	{
		List<string> names = new List<string>();
		if (string.IsNullOrEmpty(andText))
		{
			return names;
		}
		foreach (string part in andText.Split(';'))
		{
			string name = part.Trim();
			if (name.Length > 0)
			{
				names.Add(name);
			}
		}
		return names;
	}
}
