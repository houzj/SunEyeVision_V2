using System;
using System.Text;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Class derived from System.Xml.XmlDocument that remembers line/column information for elements and attributes
/// when loading from a <see cref="T:System.Xml.XmlTextReader" /> or other <see cref="T:System.Xml.IXmlLineInfo" />-implementing reader.
/// </summary>
public class PositionXmlDocument : XmlDocument
{
	private IXmlLineInfo lineInfo;

	internal XmlWriter oldWriter;

	internal StringBuilder writerSb;

	internal Func<char[]> bufGetter;

	internal Func<int> contentPosFieldGetter;

	internal Func<int> buffPosGetter;

	internal int lastCharacterPos = 0;

	internal int linePositionPrevious = 0;

	internal int lineCnt = 0;

	/// <summary>
	/// Creates a PositionXmlElement.
	/// </summary>
	public override XmlElement CreateElement(string prefix, string localName, string namespaceURI)
	{
		return new PositionXmlElement(prefix, localName, namespaceURI, this, lineInfo);
	}

	/// <summary>
	/// Creates a PositionXmlAttribute.
	/// </summary>
	public override XmlAttribute CreateAttribute(string prefix, string localName, string namespaceURI)
	{
		return new PositionXmlAttribute(prefix, localName, namespaceURI, this, lineInfo);
	}

	/// <summary>
	/// Loads the XML document from the specified <see cref="T:System.Xml.XmlReader" />.
	/// </summary>
	public override void Load(XmlReader reader)
	{
		lineInfo = reader as IXmlLineInfo;
		try
		{
			base.Load(reader);
		}
		finally
		{
			lineInfo = null;
		}
	}
}
