using System;
using System.Xml.Serialization;

namespace SunEyeVision.ModuleParamTool;

[Serializable]
public class RelationItem
{
	// 属性名按中立口径改名，但 XML 属性名是原厂 RelatioData.xaml 的数据契约
	// （Applications\Resources\RelatioData.xaml 用 VmModuleName / VmParamName），
	// 改名会读不到原厂映射表，属 rule-026 允许保留的原厂数据契约字符串。
	[XmlAttribute(AttributeName = "VmModuleName")]
	public string SevModuleName { get; set; }

	[XmlAttribute(AttributeName = "VmParamName")]
	public string SevParamName { get; set; }

	[XmlAttribute(AttributeName = "AlgorithmParmName")]
	public string AlgorithmParmName { get; set; }
}
