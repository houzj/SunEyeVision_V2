using System.Collections.Generic;
using SunEyeVision.Xml;

namespace SunEyeVision.Frontend.Data;

public class BindingData : BaseNode
{
	public const string CustomShapePropertyName = "ConstShape";

	public int type;

	public string propertyName;

	public string bindingPath;

	public List<string> valveNames;
}
