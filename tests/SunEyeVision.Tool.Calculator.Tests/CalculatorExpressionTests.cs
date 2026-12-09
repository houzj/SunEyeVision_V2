using System;
using System.Text;
using SunEyeVision.Tool.Calculator;
using Xunit;

namespace SunEyeVision.Tool.Calculator.Tests;

public class CalculatorExpressionTests
{
	[Fact]
	public void Evaluate_RespectsArithmeticPrecedence()
	{
		Assert.Equal(14, CalculatorExpression.Evaluate("2+3*4", Unused), 9);
		Assert.Equal(20, CalculatorExpression.Evaluate("(2+3)*4", Unused), 9);
		Assert.Equal(8, CalculatorExpression.Evaluate("2^3", Unused), 9);
		Assert.Equal(2, CalculatorExpression.Evaluate("10%4", Unused), 9);
	}

	[Fact]
	public void Evaluate_ResolvesTypedBase64Placeholders()
	{
		string token = "<float:<base64 " + Base64("Value1") + " />>";
		double value = CalculatorExpression.Evaluate(token + "*2", (type, name, index) =>
		{
			Assert.Equal("float", type);
			Assert.Equal("Value1", name);
			Assert.Equal(-1, index);
			return 4;
		});
		Assert.Equal(8, value, 9);
	}

	[Fact]
	public void Evaluate_ResolvesIndexedPlaceholder()
	{
		string token = "<float:<base64 " + Base64("Value1") + " />>[1]";
		double value = CalculatorExpression.Evaluate(token, (type, name, index) =>
		{
			Assert.Equal(1, index);
			return 99;
		});
		Assert.Equal(99, value, 9);
	}

	[Fact]
	public void Evaluate_SupportsEvidencedFunctions()
	{
		Assert.Equal(3, CalculatorExpression.Evaluate("sqrt(9)", Unused), 9);
		Assert.Equal(2, CalculatorExpression.Evaluate("pow(2,1)", Unused), 9);
		Assert.Equal(5, CalculatorExpression.Evaluate("max(3,5,4)", Unused), 9);
		Assert.Equal(3, CalculatorExpression.Evaluate("min(3,5,4)", Unused), 9);
		Assert.Equal(3, CalculatorExpression.Evaluate("round(2.5)", Unused), 9);
		Assert.Equal(-2, CalculatorExpression.Evaluate("trunc(-2.7)", Unused), 9);
		Assert.Equal(-1, CalculatorExpression.Evaluate("sign(-8)", Unused), 9);
		Assert.Equal(1, CalculatorExpression.Evaluate("abs(-1)", Unused), 9);
	}

	[Fact]
	public void Evaluate_SupportsComparisonsAndBooleanOperators()
	{
		Assert.Equal(1, CalculatorExpression.Evaluate("1<2 and 3>=3", Unused), 9);
		Assert.Equal(0, CalculatorExpression.Evaluate("1>2 or 0", Unused), 9);
		Assert.Equal(1, CalculatorExpression.Evaluate("not 0", Unused), 9);
	}

	[Fact]
	public void Evaluate_RejectsUnknownFunction()
	{
		Assert.Throws<NotSupportedException>(() => CalculatorExpression.Evaluate("mystery(1)", Unused));
	}

	[Fact]
	public void EvaluateString_SupportsLiteralAndVariable()
	{
		Assert.Equal("abc", CalculatorExpression.EvaluateString("\"abc\"", Unused, MissingString));
		string token = "<int:<base64 " + Base64("Text1") + " />>";
		Assert.Equal("hello", CalculatorExpression.EvaluateString(token, Unused, (type, name, index) => "hello"));
	}

	[Fact]
	public void TryParseSingleVariable_ParsesTypeNameAndIndex()
	{
		string token = "<POINT:<base64 " + Base64("Line1") + " />>[0]";
		Assert.True(CalculatorExpression.TryParseSingleVariable(token, out string type, out string name, out int index));
		Assert.Equal("POINT", type);
		Assert.Equal("Line1", name);
		Assert.Equal(0, index);
	}

	[Fact]
	public void CalculatorItem_JsonRoundTripKeepsDefaultSchema()
	{
		CalculatorItem item = CalculatorItem.FromJson(
			"{\"Name\":\"var0\",\"Expression\":\"0\",\"Initial\":0.0,\"Summation\":0,\"Index\":0,\"Type\":\"float\"}");
		Assert.Equal("var0", item.Name);
		Assert.Equal("0", item.Expression);
		Assert.Equal("float", item.Type);
		Assert.False(item.Summation);

		CalculatorItem roundTrip = CalculatorItem.FromJson(item.ToJson());
		Assert.Equal(item.Name, roundTrip.Name);
		Assert.Equal(item.Expression, roundTrip.Expression);
		Assert.Equal(item.Type, roundTrip.Type);
	}

	[Fact]
	public void CalculatorItem_RejectsUnknownType()
	{
		Assert.Throws<NotSupportedException>(() => CalculatorItem.FromJson(
			"{\"Name\":\"var0\",\"Expression\":\"0\",\"Type\":\"double\"}"));
	}

	private static double Unused(string type, string name, int index)
	{
		throw new InvalidOperationException("该表达式不应解析变量：" + name);
	}

	private static string MissingString(string type, string name, int index)
	{
		throw new InvalidOperationException("该表达式不应解析字符串变量：" + name);
	}

	private static string Base64(string value)
	{
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
	}
}
