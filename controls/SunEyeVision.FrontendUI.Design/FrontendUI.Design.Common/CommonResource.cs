using SunEyeVision.PropertyGrid.CustomAttribute;

namespace SunEyeVision.FrontendUI.Design.Common;

public class CommonResource
{
	public enum CommandType
	{
		[EnumDisplay("参数配置", true)]
		ParameterConfiguration,
		[EnumDisplay("参数重置", true)]
		ParameterReset
	}

	public enum Pattern
	{
		[EnumDisplay("int", false)]
		intType,
		[EnumDisplay("float", false)]
		floatType
	}

	public enum EnumValueType
	{
		[EnumDisplay("string", false)]
		stringType,
		[EnumDisplay("int", false)]
		intType,
		[EnumDisplay("float", false)]
		floatType
	}

	public const string CONTROLLER_FILTER = "controllercommands";

	public const string CALCULATOR_MODULENAME = "CalculatorModule";

	public const string DATAQUEUE_MODULENAME = "DataQueueModule";

	public const string CALCULATOR_MODULE_KEY = "AllCalculators";

	public const string DATAQUEUE_MODULE_KEY = "AllDataQueueModules";

	public const string ALLPROCESS_KEY = "AllProcess";

	public const string ISMAXIMIZED = "IsMaximizedWhenFrontendIndependently";

	public const int GLOBALVARIABLEMODULEID = 13000;

	public const string _globalSciptKey = "GlobalScipt-";

	public const string SOLUTIONPATHKEY = "SolutionPath";

	public const string LOACL_VARIABLE_KEY = "[UserVar]";

	public const string NaNString_KEY = "NaN";

	public const string GENERALCHARACTER_RegexString = "^[一-龥A-Za-z0-9]+$";

	public const int FILENAME_MAXLENGTH = 260;

	public const int TEXT_MAXLENGTH = 256;

	public const int CANVAS_MAXLIMIT = 16384;

	public const int TEMPLATE_MAXLIMIT = 50;

	public const int SIZE_MAXLIMIT = 10000;

	public const int MARGIN_MIXLIMIT = -10000;

	public const int MARGIN_MAXLIMIT = 10000;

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

	public static string CommandTypeConvertsToString(CommandType enumValueType)
	{
		string result = string.Empty;
		switch (enumValueType)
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
