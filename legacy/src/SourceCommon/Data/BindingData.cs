using System.Collections.Generic;
using SunEyeVision.SourceCommon.Xml;

namespace SunEyeVision.SourceCommon.Data;

public class BindingData : BaseNode
{
	public const string CustomShapePropertyName = "ConstShape";

	public int type;

	public string propertyName;

	public string bindingPath;

	public List<string> valveNames;
}
