using System;

namespace SunEyeVision.Frontend.Base.Utility;

/// <summary>
/// 前端界面枚举与字符串互转（原厂 Frontend.Base.Utility.Resource）。
/// 证据：FrontendUI.WPF.dll 的 IL 以 <c>[Frontend.Base]Frontend.Base.Utility.Resource/CommandType</c>
/// 这种嵌套形态引用 123 处（含 <c>Enum.TryParse&lt;Resource/CommandType&gt;</c> 泛型实参），
/// 因此枚举必须嵌套在 Resource 内，不能是顶层枚举。
/// 安装目录 Frontend.Base.dll 未含该类型（WPF 对更新版 Frontend.Base 编译），
/// 方法体与设计侧同名 CommonResource 逐字一致，据此重建。
/// </summary>
public class Resource
{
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
