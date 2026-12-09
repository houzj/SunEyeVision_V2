using System.Collections.Generic;

namespace SunEyeVision.FrontendUI.Design.Tool;

internal class XamlNode
{
	public string NodeNameA { get; set; }

	public string XamlPropertyTextA { get; set; }

	public List<XamlNode> ChildNodeA { get; set; } = new List<XamlNode>();

	public XamlNode()
	{
	}

	public XamlNode(string strNodeName, string strXamlPropertyText)
	{
		NodeNameA = strNodeName;
		XamlPropertyTextA = strXamlPropertyText;
		ChildNodeA = new List<XamlNode>();
	}
}
