using System;
using System.Collections.Generic;
using System.Text;
using SunEyeVision.Tool.FormatModule;
using Xunit;

namespace SunEyeVision.Tool.FormatModule.Tests;

/// <summary>
/// 格式化规格解析与求值自测。契约来源：
/// 用户手册 13.14.7（%5d → 00600、%1.3f 保留 3 位、数组间分隔符 () 示例）+
/// 反编译 Format.cs（落库 JSON 结构、占位符 &lt;type:varN&gt;、默认格式 %0d/%1.3f/%s）。
/// </summary>
public class FormatLogicTests
{
	private static Func<int, object> Vars(params object[] values)
	{
		Dictionary<int, object> map = new Dictionary<int, object>();
		for (int i = 0; i < values.Length; i++)
		{
			map[i] = values[i];
		}
		return index => map.TryGetValue(index, out object value) ? value : null;
	}

	private static FormatSpec ParseJson(string json)
	{
		return FormatLogic.Parse(Encoding.UTF8.GetBytes(json), null);
	}

	[Fact]
	public void ParseJson_TextAndSubscription_RowKeepsOrder()
	{
		string json = "{\"DelimDelimiter\":\"\\r\\n\",\"ArrayDelimiter\":\"()\",\"Rows\":[" +
			"{\"Index\":0,\"Formats\":[" +
			"{\"TextInfoType\":1,\"TempValue\":\"X=\"}," +
			"{\"TextInfoType\":0,\"TempValue\":\"<int:var0>[0]\"}]}]}";
		FormatSpec spec = ParseJson(json);

		Assert.Single(spec.Rows);
		Assert.Equal(2, spec.Rows[0].Tokens.Count);
		Assert.Equal(FormatTokenKind.Text, spec.Rows[0].Tokens[0].Kind);
		Assert.Equal(FormatTokenKind.Subscription, spec.Rows[0].Tokens[1].Kind);
		Assert.Equal(0, spec.Rows[0].Tokens[1].VarIndex);
		Assert.Equal("X=12", FormatLogic.Evaluate(spec, Vars(12))[0]);
	}

	[Fact]
	public void Evaluate_IntWidth_PadsWithZero()
	{
		// 手册 13.14.7：数据 600 + %5d → 00600。
		Assert.Equal("00600", FormatLogic.FormatValue(600, "int", "%5d"));
		Assert.Equal("600", FormatLogic.FormatValue(600, "int", "%0d"));
		Assert.Equal("-0012", FormatLogic.FormatValue(-12, "int", "%5d"));
	}

	[Fact]
	public void Evaluate_FloatPrecision_KeepsThreeDecimals()
	{
		Assert.Equal("1.235", FormatLogic.FormatValue(1.23456f, "float", "%1.3f"));
		Assert.Equal("12.3000", FormatLogic.FormatValue(12.3f, "float", "%1.4f"));
	}

	[Fact]
	public void Evaluate_StringType_UsesRawText()
	{
		Assert.Equal("OK", FormatLogic.FormatValue("OK", "string", "%s"));
		Assert.Equal(string.Empty, FormatLogic.FormatValue(null, "string", "%s"));
	}

	[Fact]
	public void Evaluate_Rows_JoinWithDelimiterOnlyWhenRowHasNoLineBreak()
	{
		string json = "{\"DelimDelimiter\":\";\",\"Rows\":[" +
			"{\"Formats\":[{\"TextInfoType\":1,\"TempValue\":\"A\"}]}," +
			"{\"Formats\":[{\"TextInfoType\":2,\"TempValue\":\"\\r\\n\"}]}," +
			"{\"Formats\":[{\"TextInfoType\":1,\"TempValue\":\"B\"}]}]}";
		FormatSpec spec = ParseJson(json);
		string[] rows = FormatLogic.Evaluate(spec, Vars());

		Assert.Equal(3, rows.Length);
		Assert.Equal("A;", rows[0]);
		Assert.Equal("\r\n", rows[1]);
		// 最后一行不补结束符。
		Assert.Equal("B", rows[2]);
	}

	[Fact]
	public void Evaluate_ArrayAllIndex_ProducesBracketGroups()
	{
		// 手册 13.14.7 示例：X;Y 两组数据、下标 *、数组间分隔符 () → (X1;Y1)(X2;Y2)(X3;Y3)。
		string json = "{\"ArrayDelimiter\":\"()\",\"Rows\":[" +
			"{\"Formats\":[{\"TextInfoType\":3,\"TempValue\":\"{<int:var0>;<int:var1>}[*]\"," +
			"\"PairInfo\":\";；*；0`<int:var0>，1`<int:var1>\"}]}]}";
		FormatSpec spec = ParseJson(json);
		string[] rows = FormatLogic.Evaluate(spec, Vars(new[] { 1, 2, 3 }, new[] { 4, 5, 6 }));

		Assert.Equal("(1;4)(2;5)(3;6)", rows[0]);
	}

	[Fact]
	public void Evaluate_ArrayFixedIndex_TakesThatGroupOnly()
	{
		string json = "{\"ArrayDelimiter\":\"()\",\"Rows\":[" +
			"{\"Formats\":[{\"TextInfoType\":3,\"TempValue\":\"{<int:var0>;<int:var1>}[1]\"," +
			"\"PairInfo\":\";；*；0`<int:var0>，1`<int:var1>\"}]}]}";
		FormatSpec spec = ParseJson(json);
		string[] rows = FormatLogic.Evaluate(spec, Vars(new[] { 1, 2, 3 }, new[] { 4, 5, 6 }));

		Assert.Equal("(2;5)", rows[0]);
	}

	[Fact]
	public void Parse_PlainText_FallsBackToSingleRow()
	{
		FormatSpec spec = FormatLogic.Parse(null, "hello\r\nworld");
		Assert.Single(spec.Rows);
		Assert.Equal(new[] { "hello\r\nworld" }, FormatLogic.Evaluate(spec, Vars()));
	}

	[Fact]
	public void Parse_PlaceholderWithInlineFormat_IsRead()
	{
		FormatToken token = FormatLogic.ParsePlaceholder("<float:var2(%1.2f)>");
		Assert.NotNull(token);
		Assert.Equal("float", token.ValueType);
		Assert.Equal(2, token.VarIndex);
		Assert.Equal("%1.2f", token.FormatSpec);
	}

	[Fact]
	public void Parse_LegacyFormatInfoArray_BecomesSingleRow()
	{
		FormatSpec spec = ParseJson("[{\"TextInfoType\":1,\"TempValue\":\"n=\"},{\"TextInfoType\":0,\"TempValue\":\"<int:var0>[0]\"}]");
		Assert.Single(spec.Rows);
		Assert.Equal("n=7", FormatLogic.Evaluate(spec, Vars(7))[0]);
	}
}
