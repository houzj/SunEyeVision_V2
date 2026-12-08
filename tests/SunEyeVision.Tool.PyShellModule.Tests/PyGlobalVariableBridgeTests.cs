using System;
using Xunit;

namespace SunEyeVision.Tool.PyShellModule.Tests;

/// <summary>
/// 全局/局部变量按声明类型转换的契约（原厂 <c>libShTool.pyd</c> <c>FUN_1800095d0</c>：
/// 类型 0 → int、1 → float、2 → string、3 → byte，单个元素给标量）。
/// </summary>
public class PyGlobalVariableBridgeTests
{
	[Fact]
	public void ConvertSimple_Int_ReturnsInt()
	{
		object value = PyGlobalVariableBridge.ConvertSimple("int", "12", "var0");

		Assert.Equal(12, Assert.IsType<int>(value));
	}

	[Fact]
	public void ConvertSimple_Float_ReturnsFloat()
	{
		object value = PyGlobalVariableBridge.ConvertSimple("float", "1.5", "var1");

		Assert.Equal(1.5f, Assert.IsType<float>(value));
	}

	[Fact]
	public void ConvertSimple_String_ReturnsString()
	{
		object value = PyGlobalVariableBridge.ConvertSimple("string", "abc", "var2");

		Assert.Equal("abc", Assert.IsType<string>(value));
	}

	[Theory]
	[InlineData("int[]")]
	[InlineData("float[]")]
	[InlineData("string[]")]
	[InlineData("byte")]
	public void ConvertSimple_UnsupportedType_ThrowsWithTypeName(string typeName)
	{
		// 数组与 byte 的原厂值表示（IMVS_VARIABLE 的 stVarValue 多值指针）尚无样本证据，
		// 不按字符串猜转换，必须显式报错。
		NotSupportedException ex = Assert.Throws<NotSupportedException>(
			() => PyGlobalVariableBridge.ConvertSimple(typeName, "1", "var3"));

		Assert.Contains(typeName, ex.Message);
	}

	[Fact]
	public void ConvertSimple_IntWithNonNumericValue_Throws()
	{
		Assert.Throws<FormatException>(
			() => PyGlobalVariableBridge.ConvertSimple("int", "abc", "var4"));
	}

	[Fact]
	public void ToText_Int_AcceptsLongAndInt()
	{
		Assert.Equal("12", PyGlobalVariableBridge.ToText(12L, "int"));
		Assert.Equal("12", PyGlobalVariableBridge.ToText(12, "int"));
	}

	[Fact]
	public void ToText_Float_AcceptsDoubleAndFloat()
	{
		Assert.Equal("1.5", PyGlobalVariableBridge.ToText(1.5d, "float"));
		Assert.Equal("1.5", PyGlobalVariableBridge.ToText(1.5f, "float"));
	}

	[Fact]
	public void ToText_String_AcceptsString()
	{
		Assert.Equal("abc", PyGlobalVariableBridge.ToText("abc", "string"));
	}

	[Theory]
	[InlineData("int", "12")]
	[InlineData("float", 12L)]
	[InlineData("string", 12L)]
	[InlineData("int[]", 12L)]
	[InlineData("byte", 12L)]
	public void ToText_TypeMismatchOrUnsupported_ReturnsNull(string typeName, object value)
	{
		// 原厂 ioHelper.py:180-190 类型不符只提示、不写；本侧对应「返回 null → 跳过写入」。
		Assert.Null(PyGlobalVariableBridge.ToText(value, typeName));
	}

	[Fact]
	public void Read_InvalidModuleId_Throws()
	{
		Assert.Throws<InvalidOperationException>(
			() => PyGlobalVariableBridge.Read(0, "var0"));
	}
}
