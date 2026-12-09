using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace SunEyeVision.Tool.Calculator;

/// <summary>
/// 计算器表达式求值（原厂 CalculatorModule.dll 内部表达式引擎的等价实现）。
///
/// 证据：
///   · 变量占位符：原生字符串表 <c>&lt;(int|float|POINT):(&lt;base64 ... /&gt;)&gt;</c>、
///     <c>%pointx</c> / <c>%pointy</c>（CalculatorModule.dll 字符串表，
///     反编译侧对应 CalculatorModuleControl.decompiled.cs:1949 <c>&lt;{0}:&lt;base64 {1} /&gt;&gt;</c>）；
///   · 函数集合：CalculatorModule.dll 字符串表实测含 abs/acos/acosh/asin/asinh/atan/atanh/
///     ceil/cos/cosh/exp/floor/log/log10/max/min/pow/round/sin/sinh/sqrt/tan/tanh，另有 pi 常量；
///   · JSON 结构与默认值：CalculatorModuleCs.decompiled.cs:323。
///
/// 说明：原厂内部表达式引擎的具体语法没有托管源码；本类按上述函数集合与常规四则/比较/逻辑优先级实现，
/// 变量解析交给调用方（模块层按输入端口或前序变量项取值），属于等价实现而非逐位复刻。
/// </summary>
public static class CalculatorExpression
{
	private static readonly Regex VariablePattern = new Regex(
		@"\G<\s*(?<type>int|float|POINT)\s*:\s*<\s*base64\s+(?<name>[A-Za-z0-9+/=\s]+?)\s*/\s*>\s*>\s*(?:\[\s*(?<index>\d+)\s*\])?",
		RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex SingleVariablePattern = new Regex(
		@"^\s*<\s*(?<type>int|float|POINT)\s*:\s*<\s*base64\s+(?<name>[A-Za-z0-9+/=\s]+?)\s*/\s*>\s*>\s*(?:\[\s*(?<index>\d+)\s*\])?\s*$",
		RegexOptions.Compiled | RegexOptions.CultureInvariant);

	/// <summary>
	/// 求数值表达式。resolve(type, name, index) 中 index=-1 表示没有下标；
	/// type 为占位符声明的类型（int/float/POINT），name 为 base64 解码后的端口/变量名。
	/// </summary>
	public static double Evaluate(string expression, Func<string, string, int, double> resolve)
	{
		if (string.IsNullOrWhiteSpace(expression))
		{
			return 0d;
		}
		Parser parser = new Parser(Tokenize(expression), resolve);
		double value = parser.ParseExpression();
		parser.RequireEnd();
		if (double.IsNaN(value) || double.IsInfinity(value))
		{
			throw new InvalidOperationException($"计算器表达式结果不是有限数：{expression}");
		}
		return value;
	}

	/// <summary>
	/// 字符串表达式：原厂 string 类型的运算规则未取证，本实现只支持
	/// 单引号/双引号字面量、单个 string 变量占位符，以及数值表达式转字符串。
	/// </summary>
	public static string EvaluateString(string expression, Func<string, string, int, double> resolve,
		Func<string, string, int, string> resolveString)
	{
		string text = expression?.Trim() ?? string.Empty;
		if (text.Length == 0)
		{
			return string.Empty;
		}
		if ((text.StartsWith("\"", StringComparison.Ordinal) && text.EndsWith("\"", StringComparison.Ordinal))
			|| (text.StartsWith("'", StringComparison.Ordinal) && text.EndsWith("'", StringComparison.Ordinal)))
		{
			return text.Substring(1, text.Length - 2);
		}
		if (SingleVariablePattern.Match(text) is Match match && match.Success)
		{
			string name = DecodeName(match.Groups["name"].Value);
			int index = match.Groups["index"].Success ? int.Parse(match.Groups["index"].Value, CultureInfo.InvariantCulture) : -1;
			return resolveString(match.Groups["type"].Value, name, index);
		}
		double numeric;
		try
		{
			numeric = Evaluate(text, resolve);
		}
		catch (InvalidOperationException ex)
		{
			throw new NotSupportedException(
				$"计算器字符串复合表达式未取证，未实现（仅支持字面量、单变量占位符和数值表达式）：{expression}", ex);
		}
		return numeric.ToString("0.############", CultureInfo.InvariantCulture);
	}

	/// <summary>解析单个变量占位符（POINT 输出用）。</summary>
	public static bool TryParseSingleVariable(string expression, out string type, out string name, out int index)
	{
		type = null;
		name = null;
		index = -1;
		Match match = SingleVariablePattern.Match(expression ?? string.Empty);
		if (!match.Success)
		{
			return false;
		}
		type = match.Groups["type"].Value;
		name = DecodeName(match.Groups["name"].Value);
		index = match.Groups["index"].Success ? int.Parse(match.Groups["index"].Value, CultureInfo.InvariantCulture) : -1;
		return true;
	}

	private static string DecodeName(string token)
	{
		string compact = Regex.Replace(token ?? string.Empty, @"\s+", string.Empty);
		try
		{
			byte[] bytes = Convert.FromBase64String(compact);
			return Encoding.UTF8.GetString(bytes);
		}
		catch (FormatException)
		{
			return compact;
		}
	}

	private static List<Token> Tokenize(string expression)
	{
		List<Token> tokens = new List<Token>();
		int position = 0;
		while (position < expression.Length)
		{
			char current = expression[position];
			if (char.IsWhiteSpace(current))
			{
				position++;
				continue;
			}
			if (current == '<')
			{
				Match match = VariablePattern.Match(expression, position);
				if (match.Success)
				{
					tokens.Add(new Token
					{
						Kind = TokenKind.Variable,
						Type = match.Groups["type"].Value,
						Text = DecodeName(match.Groups["name"].Value),
						Index = match.Groups["index"].Success
							? int.Parse(match.Groups["index"].Value, CultureInfo.InvariantCulture)
							: -1
					});
					position = match.Index + match.Length;
					continue;
				}
			}
			if (char.IsDigit(current) || (current == '.' && position + 1 < expression.Length && char.IsDigit(expression[position + 1])))
			{
				int start = position;
				while (position < expression.Length
					&& (char.IsDigit(expression[position]) || expression[position] == '.'
						|| expression[position] == 'e' || expression[position] == 'E'
						|| ((expression[position] == '+' || expression[position] == '-')
							&& position > start && (expression[position - 1] == 'e' || expression[position - 1] == 'E'))))
				{
					position++;
				}
				string literal = expression.Substring(start, position - start);
				if (!double.TryParse(literal, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
				{
					throw new InvalidOperationException($"计算器表达式数值无法解析：{literal}");
				}
				tokens.Add(new Token { Kind = TokenKind.Number, Number = value, Text = literal });
				continue;
			}
			if (char.IsLetter(current) || current == '_' || current > 0x7f)
			{
				int start = position;
				while (position < expression.Length
					&& (char.IsLetterOrDigit(expression[position]) || expression[position] == '_' || expression[position] > 0x7f))
				{
					position++;
				}
				tokens.Add(new Token { Kind = TokenKind.Identifier, Text = expression.Substring(start, position - start) });
				continue;
			}
			string two = position + 1 < expression.Length ? expression.Substring(position, 2) : null;
			if (two == "<=" || two == ">=" || two == "==" || two == "!=" || two == "&&" || two == "||")
			{
				tokens.Add(new Token { Kind = TokenKind.Operator, Text = two });
				position += 2;
				continue;
			}
			if ("+-*/%^(),<>!".IndexOf(current) >= 0)
			{
				tokens.Add(new Token { Kind = TokenKind.Operator, Text = current.ToString() });
				position++;
				continue;
			}
			throw new InvalidOperationException($"计算器表达式含不支持的字符 \"{current}\"：{expression}");
		}
		tokens.Add(new Token { Kind = TokenKind.End });
		return tokens;
	}

	private sealed class Parser
	{
		private readonly List<Token> _tokens;
		private readonly Func<string, string, int, double> _resolve;
		private int _position;

		internal Parser(List<Token> tokens, Func<string, string, int, double> resolve)
		{
			_tokens = tokens;
			_resolve = resolve;
		}

		private Token Current => _tokens[_position];

		private bool MatchOperator(string text)
		{
			if (Current.Kind == TokenKind.Operator && Current.Text == text)
			{
				_position++;
				return true;
			}
			return false;
		}

		private bool MatchIdentifier(string text)
		{
			if (Current.Kind == TokenKind.Identifier && string.Equals(Current.Text, text, StringComparison.OrdinalIgnoreCase))
			{
				_position++;
				return true;
			}
			return false;
		}

		internal double ParseExpression()
		{
			return ParseOr();
		}

		internal void RequireEnd()
		{
			if (Current.Kind != TokenKind.End)
			{
				throw new InvalidOperationException($"计算器表达式末尾有多余内容：{Current.Text}");
			}
		}

		private double ParseOr()
		{
			double value = ParseAnd();
			while (true)
			{
				if (MatchOperator("||") || MatchIdentifier("or"))
				{
					double right = ParseAnd();
					value = value != 0d || right != 0d ? 1d : 0d;
					continue;
				}
				return value;
			}
		}

		private double ParseAnd()
		{
			double value = ParseEquality();
			while (true)
			{
				if (MatchOperator("&&") || MatchIdentifier("and"))
				{
					double right = ParseEquality();
					value = value != 0d && right != 0d ? 1d : 0d;
					continue;
				}
				return value;
			}
		}

		private double ParseEquality()
		{
			double value = ParseComparison();
			while (true)
			{
				if (MatchOperator("=="))
				{
					value = value == ParseComparison() ? 1d : 0d;
					continue;
				}
				if (MatchOperator("!="))
				{
					value = value != ParseComparison() ? 1d : 0d;
					continue;
				}
				return value;
			}
		}

		private double ParseComparison()
		{
			double value = ParseAdditive();
			while (true)
			{
				if (MatchOperator("<="))
				{
					value = value <= ParseAdditive() ? 1d : 0d;
					continue;
				}
				if (MatchOperator(">="))
				{
					value = value >= ParseAdditive() ? 1d : 0d;
					continue;
				}
				if (MatchOperator("<"))
				{
					value = value < ParseAdditive() ? 1d : 0d;
					continue;
				}
				if (MatchOperator(">"))
				{
					value = value > ParseAdditive() ? 1d : 0d;
					continue;
				}
				return value;
			}
		}

		private double ParseAdditive()
		{
			double value = ParseMultiplicative();
			while (true)
			{
				if (MatchOperator("+"))
				{
					value += ParseMultiplicative();
					continue;
				}
				if (MatchOperator("-"))
				{
					value -= ParseMultiplicative();
					continue;
				}
				return value;
			}
		}

		private double ParseMultiplicative()
		{
			double value = ParsePower();
			while (true)
			{
				if (MatchOperator("*"))
				{
					value *= ParsePower();
					continue;
				}
				if (MatchOperator("/"))
				{
					double divisor = ParsePower();
					if (divisor == 0d)
					{
						throw new DivideByZeroException("计算器表达式除以 0");
					}
					value /= divisor;
					continue;
				}
				if (MatchOperator("%"))
				{
					double divisor = ParsePower();
					if (divisor == 0d)
					{
						throw new DivideByZeroException("计算器表达式对 0 取模");
					}
					value %= divisor;
					continue;
				}
				return value;
			}
		}

		private double ParsePower()
		{
			double value = ParseUnary();
			if (MatchOperator("^"))
			{
				value = Math.Pow(value, ParsePower());
			}
			return value;
		}

		private double ParseUnary()
		{
			if (MatchOperator("-"))
			{
				return -ParseUnary();
			}
			if (MatchOperator("+"))
			{
				return ParseUnary();
			}
			if (MatchOperator("!") || MatchIdentifier("not"))
			{
				return ParseUnary() == 0d ? 1d : 0d;
			}
			return ParsePrimary();
		}

		private double ParsePrimary()
		{
			Token token = Current;
			if (token.Kind == TokenKind.Number)
			{
				_position++;
				return token.Number;
			}
			if (token.Kind == TokenKind.Variable)
			{
				_position++;
				return _resolve(token.Type, token.Text, token.Index);
			}
			if (token.Kind == TokenKind.Identifier)
			{
				_position++;
				string name = token.Text;
				if (MatchOperator("("))
				{
					List<double> arguments = new List<double>();
					if (!MatchOperator(")"))
					{
						do
						{
							arguments.Add(ParseExpression());
						}
						while (MatchOperator(","));
						if (!MatchOperator(")"))
						{
							throw new InvalidOperationException($"计算器函数 {name} 缺少右括号");
						}
					}
					return CallFunction(name, arguments);
				}
				if (string.Equals(name, "pi", StringComparison.OrdinalIgnoreCase))
				{
					return Math.PI;
				}
				return _resolve("float", name, -1);
			}
			if (MatchOperator("("))
			{
				double value = ParseExpression();
				if (!MatchOperator(")"))
				{
					throw new InvalidOperationException("计算器表达式缺少右括号");
				}
				return value;
			}
			throw new InvalidOperationException($"计算器表达式语法错误：{token.Kind} {token.Text}");
		}

		private static double CallFunction(string name, List<double> arguments)
		{
			switch (name.ToLowerInvariant())
			{
				case "abs": Require(arguments, 1, name); return Math.Abs(arguments[0]);
				case "acos": Require(arguments, 1, name); return Math.Acos(arguments[0]);
				case "acosh": Require(arguments, 1, name); return Math.Acosh(arguments[0]);
				case "asin": Require(arguments, 1, name); return Math.Asin(arguments[0]);
				case "asinh": Require(arguments, 1, name); return Math.Asinh(arguments[0]);
				case "atan": Require(arguments, 1, name); return Math.Atan(arguments[0]);
				case "atanh": Require(arguments, 1, name); return Math.Atanh(arguments[0]);
				case "ceil": Require(arguments, 1, name); return Math.Ceiling(arguments[0]);
				case "cos": Require(arguments, 1, name); return Math.Cos(arguments[0]);
				case "cosh": Require(arguments, 1, name); return Math.Cosh(arguments[0]);
				case "exp": Require(arguments, 1, name); return Math.Exp(arguments[0]);
				case "floor": Require(arguments, 1, name); return Math.Floor(arguments[0]);
				case "log": Require(arguments, 1, name); return Math.Log(arguments[0]);
				case "log10": Require(arguments, 1, name); return Math.Log10(arguments[0]);
				case "max": RequireAtLeast(arguments, 1, name); return Max(arguments);
				case "min": RequireAtLeast(arguments, 1, name); return Min(arguments);
				case "pow": Require(arguments, 2, name); return Math.Pow(arguments[0], arguments[1]);
				case "round":
					if (arguments.Count == 1)
					{
						return Math.Round(arguments[0], MidpointRounding.AwayFromZero);
					}
					Require(arguments, 2, name);
					return Math.Round(arguments[0], (int)arguments[1], MidpointRounding.AwayFromZero);
				case "sign": Require(arguments, 1, name); return Math.Sign(arguments[0]);
				case "sin": Require(arguments, 1, name); return Math.Sin(arguments[0]);
				case "sinh": Require(arguments, 1, name); return Math.Sinh(arguments[0]);
				case "sqrt": Require(arguments, 1, name); return Math.Sqrt(arguments[0]);
				case "tan": Require(arguments, 1, name); return Math.Tan(arguments[0]);
				case "tanh": Require(arguments, 1, name); return Math.Tanh(arguments[0]);
				case "trunc": Require(arguments, 1, name); return Math.Truncate(arguments[0]);
				default:
					throw new NotSupportedException($"计算器函数 {name} 未在原生字符串表中取证，未实现");
			}
		}

		private static void Require(List<double> arguments, int count, string name)
		{
			if (arguments.Count != count)
			{
				throw new InvalidOperationException($"计算器函数 {name} 需要 {count} 个参数，实际 {arguments.Count}");
			}
		}

		private static void RequireAtLeast(List<double> arguments, int count, string name)
		{
			if (arguments.Count < count)
			{
				throw new InvalidOperationException($"计算器函数 {name} 至少需要 {count} 个参数，实际 {arguments.Count}");
			}
		}

		private static double Max(List<double> arguments)
		{
			double value = arguments[0];
			for (int i = 1; i < arguments.Count; i++)
			{
				value = Math.Max(value, arguments[i]);
			}
			return value;
		}

		private static double Min(List<double> arguments)
		{
			double value = arguments[0];
			for (int i = 1; i < arguments.Count; i++)
			{
				value = Math.Min(value, arguments[i]);
			}
			return value;
		}
	}

	private enum TokenKind
	{
		Number,
		Identifier,
		Operator,
		Variable,
		End
	}

	private sealed class Token
	{
		public TokenKind Kind { get; set; }

		public string Text { get; set; }

		public double Number { get; set; }

		public string Type { get; set; }

		public int Index { get; set; } = -1;
	}
}
