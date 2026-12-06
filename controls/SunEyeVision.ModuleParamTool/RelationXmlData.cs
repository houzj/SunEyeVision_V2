using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace SunEyeVision.ModuleParamTool;

[Serializable]
public class RelationXmlData
{
	[XmlElement("RelationData")]
	public List<RelationItem> RelationItems { get; set; }
}
