using System;

namespace SunEyeVision.SourceCommon.Xml;

[AttributeUsage(AttributeTargets.All)]
public sealed class XmlLoadOnlyAttribute : Attribute
{
	private readonly bool _isXmlLoadOnlyAttribute;

	public bool IsXmlLoadOnlyAttribute => _isXmlLoadOnlyAttribute;

	public XmlLoadOnlyAttribute(bool mark)
	{
		_isXmlLoadOnlyAttribute = mark;
	}
}
