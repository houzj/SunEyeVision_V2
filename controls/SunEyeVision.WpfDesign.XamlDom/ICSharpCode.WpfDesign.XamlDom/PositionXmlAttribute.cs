using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// XML Attribute with line/column information.
/// </summary>
public class PositionXmlAttribute : XmlAttribute, IXmlLineInfo
{
	private int lineNumber;

	private int linePosition;

	private bool hasLineInfo;

	/// <summary>
	/// Gets the line number.
	/// </summary>
	public int LineNumber => lineNumber;

	/// <summary>
	/// Gets the line position (column).
	/// </summary>
	public int LinePosition => linePosition;

	internal PositionXmlAttribute(string prefix, string localName, string namespaceURI, XmlDocument doc, IXmlLineInfo lineInfo)
		: base(prefix, localName, namespaceURI, doc)
	{
		if (lineInfo != null)
		{
			lineNumber = lineInfo.LineNumber;
			linePosition = lineInfo.LinePosition;
			hasLineInfo = true;
		}
	}

	/// <summary>
	/// Gets whether the element has line information.
	/// </summary>
	public bool HasLineInfo()
	{
		return hasLineInfo;
	}
}
