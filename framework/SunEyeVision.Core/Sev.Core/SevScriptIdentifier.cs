using System;
using System.Collections.Generic;

namespace SunEyeVision.Core;

/// <summary>
/// 脚本变量名的标识符合法性校验（原厂 <c>ShellHepler.IsValidIdentifier</c> 的同义实现）。
///
/// 取证：<c>ModuleControls/ShellModuleControl/Apps.XmlParser.ParamTab/ShellHepler.cs:10-24</c>
/// 原厂用 <c>CSharpCodeProvider.IsValidIdentifier</c> 判断，并取反（名字叫 IsValidIdentifier 但返回 true 表示非法）；
/// 空串与异常都按非法处理。<c>ShellDynamicIO.NameA</c> 在非法时只回显旧值、不落库。
/// .NET 10 没有 CodeDom 编译器，这里按 C# 标识符规则复现同一判定：
/// 首个字符为字母或下划线，后续为字母/数字/下划线，且不是保留关键字；允许 <c>@</c> 前缀（Roslyn 亦接受）。
/// </summary>
public static class SevScriptIdentifier
{
	/// <summary>C# 保留关键字（作为标识符非法；上下文关键字如 var/dynamic 允许）。</summary>
	private static readonly HashSet<string> ReservedKeywords = new HashSet<string>(StringComparer.Ordinal)
	{
		"abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
		"class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
		"enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
		"foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
		"long", "namespace", "new", "null", "object", "operator", "out", "override", "params",
		"private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
		"sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true",
		"try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual",
		"void", "volatile", "while"
	};

	/// <summary>
	/// 变量名是否可作为属性名：空值、保留关键字、非法首字符或含非标识符字符一律为 false。
	/// <c>@</c> 前缀允许（<c>@class</c> 是合法的 C# 标识符）。
	/// </summary>
	public static bool IsValid(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		string text = name;
		bool escaped = text[0] == '@';
		if (escaped)
		{
			if (text.Length == 1)
			{
				return false;
			}
			text = text.Substring(1);
		}
		if (ReservedKeywords.Contains(text))
		{
			// @ 前缀可以引用关键字；不带前缀的关键字不能当属性名。
			return escaped;
		}
		char first = text[0];
		if (first != '_' && !char.IsLetter(first))
		{
			return false;
		}
		for (int i = 1; i < text.Length; i++)
		{
			char c = text[i];
			if (c != '_' && !char.IsLetterOrDigit(c))
			{
				return false;
			}
		}
		return true;
	}
}
