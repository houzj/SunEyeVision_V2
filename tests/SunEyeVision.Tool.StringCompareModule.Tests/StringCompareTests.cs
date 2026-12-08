using System;
using System.Collections.Generic;
using System.Text;
using SunEyeVision.Tool.StringCompareModule;
using Xunit;

namespace SunEyeVision.Tool.StringCompareModule.Tests;

public class StringCompareTests
{
	private static byte[] Encode(string table)
	{
		return Encoding.UTF8.GetBytes(table + "\0");
	}

	private static StringCompareRow Row(string name, int realIndex, bool visible = true)
	{
		return new StringCompareRow { InputName = name, RealIndex = realIndex, Visible = visible };
	}

	// 1 正常命中：按真实索引升序，首行相等即命中
	[Fact]
	public void Match_FirstHit_ReturnsRealIndexAndOk()
	{
		List<StringCompareRow> rows = new List<StringCompareRow> { Row("InputString0", 1), Row("InputString1", 2) };
		Dictionary<string, string> values = new Dictionary<string, string> { ["InputString0"] = "ABC", ["InputString1"] = "XYZ" };

		(int index, int status) = StringCompareAlgorithm.Match(rows, n => values.TryGetValue(n, out string v) ? v : null, "ABC");

		Assert.Equal(1, index);
		Assert.Equal(1, status);
	}

	// 2 未命中：Index=0、Status=0
	[Fact]
	public void Match_NoHit_ReturnsZeroStatusZero()
	{
		List<StringCompareRow> rows = new List<StringCompareRow> { Row("InputString0", 1) };
		(int index, int status) = StringCompareAlgorithm.Match(rows, _ => "XYZ", "ABC");
		Assert.Equal(0, index);
		Assert.Equal(0, status);
	}

	// 3 空表：不抛异常，返回 0/0
	[Fact]
	public void Match_EmptyTable_ReturnsZero()
	{
		(int index, int status) = StringCompareAlgorithm.Match(new List<StringCompareRow>(), _ => null, "ABC");
		Assert.Equal(0, index);
		Assert.Equal(0, status);
	}

	// 4 隐藏行不参与比较
	[Fact]
	public void Match_HiddenRowSkipped()
	{
		List<StringCompareRow> rows = new List<StringCompareRow> { Row("InputString0", 1, visible: false), Row("InputString1", 2) };
		(int index, int status) = StringCompareAlgorithm.Match(rows, _ => "ABC", "ABC");
		Assert.Equal(2, index);
		Assert.Equal(1, status);
	}

	// 5 行输入未连接（读取为 null）：跳过该行，不中止
	[Fact]
	public void Match_UnconnectedRowSkipped()
	{
		List<StringCompareRow> rows = new List<StringCompareRow> { Row("InputString0", 1), Row("InputString1", 2) };
		(int index, int status) = StringCompareAlgorithm.Match(
			rows, n => n == "InputString1" ? "ABC" : null, "ABC");
		Assert.Equal(2, index);
		Assert.Equal(1, status);
	}

	// 6 区分大小写（原厂逐字符比较）
	[Fact]
	public void Match_IsCaseSensitive()
	{
		(int index, int status) = StringCompareAlgorithm.Match(
			new List<StringCompareRow> { Row("InputString0", 1) }, _ => "abc", "ABC");
		Assert.Equal(0, index);
		Assert.Equal(0, status);
	}

	// 7 尾部 \r\n 参与裁剪后相等
	[Fact]
	public void Match_TrimsTrailingNewLines()
	{
		(int index, int status) = StringCompareAlgorithm.Match(
			new List<StringCompareRow> { Row("InputString0", 1) }, _ => "ABC\r\n", "ABC\n");
		Assert.Equal(1, index);
		Assert.Equal(1, status);
	}

	// 8 重复真实索引：按真实索引升序稳定处理，命中较小索引
	[Fact]
	public void Match_DuplicateIndex_PicksLowerOrder()
	{
		List<StringCompareRow> rows = new List<StringCompareRow> { Row("InputString0", 5), Row("InputString1", 5) };
		(int index, int status) = StringCompareAlgorithm.Match(rows, _ => "ABC", "ABC");
		Assert.Equal(5, index);
		Assert.Equal(1, status);
	}

	// 9 真实索引为 0 的行不算命中（原厂要求真实索引字段非空）
	[Fact]
	public void Match_ZeroRealIndex_NotCountedAsHit()
	{
		(int index, int status) = StringCompareAlgorithm.Match(
			new List<StringCompareRow> { Row("InputString0", 0) }, _ => "ABC", "ABC");
		Assert.Equal(0, index);
		Assert.Equal(0, status);
	}

	// 10 解析：原厂落库格式（名称\n序号-可见--真实索引\r）
	[Fact]
	public void Parse_ReadsOriginalStorageFormat()
	{
		byte[] data = Encode("InputString0\n0-True--1\rInputString1\n1-False--2\r");
		List<StringCompareRow> rows = StringCompareRows.Parse(data);

		Assert.Equal(2, rows.Count);
		Assert.Equal("InputString0", rows[0].InputName);
		Assert.Equal(0, rows[0].DisplayIndex);
		Assert.True(rows[0].Visible);
		Assert.Equal(1, rows[0].RealIndex);
		Assert.False(rows[1].Visible);
		Assert.Equal(2, rows[1].RealIndex);
	}

	// 11 异常路径：行格式非法直接报错
	[Fact]
	public void Parse_InvalidRow_Throws()
	{
		byte[] data = Encode("InputString0\n不是数字-True--1\r");
		Assert.Throws<InvalidOperationException>(() => StringCompareRows.Parse(data));
	}

	// 12 空/缺参数：返回空表，不抛异常
	[Fact]
	public void Parse_NullOrEmpty_ReturnsEmpty()
	{
		Assert.Empty(StringCompareRows.Parse(null));
		Assert.Empty(StringCompareRows.Parse(Array.Empty<byte>()));
	}
}
