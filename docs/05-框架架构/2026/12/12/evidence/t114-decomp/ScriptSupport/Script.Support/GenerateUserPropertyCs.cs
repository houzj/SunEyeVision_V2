using System.Collections.Generic;
using System.Text;

namespace Script.Support;

public class GenerateUserPropertyCs
{
	private static readonly GenerateUserPropertyCs _instance;

	private string CodeTemplate = "using System;\r\nusing System.Text;\r\nusing System.Windows.Forms;\r\nusing Script.Methods;\r\nusing Conceal;\r\npublic partial class UserScript:ScriptMethods,IProcessMethods\r\n{\r\n    \r\n{property}\r\n\r\n}";

	private string InputTemplate = "    public {type} {name}\r\n    {\r\n        get\r\n        {\r\n            {type} tmp = {defaultvalue};\r\n            nErrorCode = Get{typeName}Value(\"{name}\", ref tmp);\r\n            return tmp;\r\n        }\r\n    }";

	private string OutputTemplate = "    public {type} {name}\r\n    {\r\n        set\r\n        {\r\n            nErrorCode = Set{typeName}Value(\"{name}\", value);\r\n        }\r\n    }";

	private string InputTemplateV2 = "    public {type} {name}\r\n    {\r\n        get\r\n        {\r\n            {type} tmp = {defaultvalue};\r\n            nErrorCode = (InternalObject as InternalMethods).Get{typeName}ArrayValue(\"{name}\", ref tmp);\r\n            return tmp;\r\n        }\r\n    }";

	private string OutputTemplateV2 = "    public {type} {name}\r\n    {\r\n        set\r\n        {\r\n            nErrorCode = (InternalObject as InternalMethods).Set{typeName}ArrayValue(\"{name}\", value);\r\n        }\r\n    }";

	public static GenerateUserPropertyCs Instance => _instance;

	static GenerateUserPropertyCs()
	{
		_instance = new GenerateUserPropertyCs();
	}

	public string GeneralPropertyCode(List<IOInfo> inputIo, List<IOInfo> outputIo)
	{
		string empty = string.Empty;
		if (inputIo == null || outputIo == null || inputIo.Count <= 0 || outputIo.Count <= 0)
		{
			return empty;
		}
		List<string> list = new List<string>();
		GetPorpertyList(inputIo, list, isInput: true);
		GetPorpertyList(outputIo, list);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string item in list)
		{
			stringBuilder.Append(item).Append("\r\n\r\n");
		}
		empty = CodeTemplate;
		return empty.Replace("{property}", stringBuilder.ToString());
	}

	private void GetPorpertyList(List<IOInfo> Ios, List<string> PropertyList, bool isInput = false)
	{
		string text = "";
		string newValue = "";
		foreach (IOInfo Io in Ios)
		{
			text = ((!isInput) ? GetOutputTemplate(Io.IoType) : GetInputTemplate(Io.IoType));
			switch (Io.IoType)
			{
			case "int":
				text = text.Replace("{type}", Io.IoType).Replace("{name}", Io.IoName).Replace("{typeName}", "Int");
				newValue = "0";
				break;
			case "int[]":
				text = text.Replace("{type}", "int[]").Replace("{name}", Io.IoName).Replace("{typeName}", "Int");
				newValue = "new int[]{}";
				break;
			case "float":
				text = text.Replace("{type}", Io.IoType).Replace("{name}", Io.IoName).Replace("{typeName}", "Float");
				newValue = "0f";
				break;
			case "float[]":
				text = text.Replace("{type}", "float[]").Replace("{name}", Io.IoName).Replace("{typeName}", "Float");
				newValue = "new float[]{}";
				break;
			case "string":
				text = text.Replace("{type}", Io.IoType).Replace("{name}", Io.IoName).Replace("{typeName}", "String");
				newValue = "string.Empty";
				break;
			case "string[]":
				text = text.Replace("{type}", "string[]").Replace("{name}", Io.IoName).Replace("{typeName}", "String");
				newValue = "new string[]{}";
				break;
			case "byte":
				text = text.Replace("{type}", "byte[]").Replace("{name}", Io.IoName).Replace("{typeName}", "Bytes");
				newValue = "new byte[]{}";
				break;
			case "image":
				text = text.Replace("{type}", "ImageData").Replace("{name}", Io.IoName).Replace("{typeName}", "Image");
				newValue = "new ImageData()";
				break;
			case "roibox":
				text = text.Replace("{type}", "RoiboxData").Replace("{name}", Io.IoName).Replace("{typeName}", "Roibox");
				newValue = "new RoiboxData()";
				break;
			case "roibox[]":
				text = text.Replace("{type}", "RoiboxData[]").Replace("{name}", Io.IoName).Replace("{typeName}", "RoiBox");
				newValue = "new RoiboxData[]{}";
				break;
			case "roiannulus":
				text = text.Replace("{type}", "AnnulusData[]").Replace("{name}", Io.IoName).Replace("{typeName}", "Annulus");
				newValue = "new AnnulusData[]{}";
				break;
			case "roipolygon":
				text = text.Replace("{type}", "PolygonData[]").Replace("{name}", Io.IoName).Replace("{typeName}", "Polygon");
				newValue = "new PolygonData[]{}";
				break;
			case "point":
				text = text.Replace("{type}", "PointData[]").Replace("{name}", Io.IoName).Replace("{typeName}", "Point");
				newValue = "new PointData[]{}";
				break;
			case "line":
				text = text.Replace("{type}", "LineData[]").Replace("{name}", Io.IoName).Replace("{typeName}", "Line");
				newValue = "new LineData[]{}";
				break;
			case "fixture":
				text = text.Replace("{type}", "FixtureData[]").Replace("{name}", Io.IoName).Replace("{typeName}", "Fixture");
				newValue = "new FixtureData[]{}";
				break;
			case "circle":
				text = text.Replace("{type}", "CircleData[]").Replace("{name}", Io.IoName).Replace("{typeName}", "Circle");
				newValue = "new CircleData[]{}";
				break;
			case "rect":
				text = text.Replace("{type}", "RectData[]").Replace("{name}", Io.IoName).Replace("{typeName}", "Rect");
				newValue = "new RectData[]{}";
				break;
			case "ellipse":
				text = text.Replace("{type}", "EllipseData[]").Replace("{name}", Io.IoName).Replace("{typeName}", "Ellipse");
				newValue = "new EllipseData[]{}";
				break;
			case "pointset":
				text = text.Replace("{type}", "byte[]").Replace("{name}", Io.IoName).Replace("{typeName}", "ContourPoint");
				newValue = "new byte[]{}";
				break;
			}
			if (isInput)
			{
				text = text.Replace("{defaultvalue}", newValue);
			}
			PropertyList.Add(text);
		}
	}

	private string GetInputTemplate(string type)
	{
		switch (type)
		{
		case "int":
		case "float":
		case "string":
		case "byte":
		case "image":
		case "roibox":
			return InputTemplate;
		default:
			return InputTemplateV2;
		}
	}

	private string GetOutputTemplate(string type)
	{
		switch (type)
		{
		case "int":
		case "float":
		case "string":
		case "byte":
		case "image":
		case "roibox":
			return OutputTemplate;
		default:
			return OutputTemplateV2;
		}
	}
}
