using System;

namespace SunEyeVision.Frontend.Base.Utility;

/// <summary>
/// 前端界面枚举与字符串互转（原厂 Frontend.Base.Utility.Resource 的枚举与转换方法）。
/// 取值与设计器侧 SunEyeVision.FrontendUI.Design.Common.CommonResource 同名枚举一致。
/// 缺口：原件嵌套在 Resource 类内；本方按消费点（运行界面控件直接写 Pattern / CommandType）落为顶层枚举。
/// </summary>
public enum CommandType
{
	ParameterConfiguration,
	ParameterReset
}

public enum Pattern
{
	intType,
	floatType
}

public enum EnumValueType
{
	stringType,
	intType,
	floatType
}

public static class Resource
{
	public static string EnumValueTypeConvertsToString(EnumValueType enumValueType)
	{
		string result = string.Empty;
		switch (enumValueType)
		{
		case EnumValueType.stringType:
			result = "string";
			break;
		case EnumValueType.intType:
			result = "int";
			break;
		case EnumValueType.floatType:
			result = "float";
			break;
		}
		return result;
	}

	public static EnumValueType StringToEnumValueTypeConverts(string enumValueType)
	{
		EnumValueType result = EnumValueType.stringType;
		switch (enumValueType)
		{
		case "string":
		case "stringType":
			result = EnumValueType.stringType;
			break;
		case "int":
		case "intType":
			result = EnumValueType.intType;
			break;
		case "float":
		case "floatType":
			result = EnumValueType.floatType;
			break;
		}
		return result;
	}

	public static string CommandTypeConvertsToString(CommandType commandType)
	{
		string result = string.Empty;
		switch (commandType)
		{
		case CommandType.ParameterConfiguration:
			result = "ParameterConfiguration";
			break;
		case CommandType.ParameterReset:
			result = "ParameterReset";
			break;
		}
		return result;
	}

	public static CommandType StringToCommandTypeConverts(string commandType)
	{
		CommandType result = CommandType.ParameterConfiguration;
		if (!(commandType == "ParameterConfiguration"))
		{
			if (commandType == "ParameterReset")
			{
				result = CommandType.ParameterReset;
			}
		}
		else
		{
			result = CommandType.ParameterConfiguration;
		}
		return result;
	}

	public static Pattern StringToPatternTypeConverts(string patternType)
	{
		Pattern result = Pattern.intType;
		switch (patternType)
		{
		case "intT":
		case "intType":
			result = Pattern.intType;
			break;
		case "float":
		case "floatType":
			result = Pattern.floatType;
			break;
		}
		return result;
	}
}
