using System;

namespace SunEyeVision.GateWay.Base.Xml;

[AttributeUsage(AttributeTargets.All)]
public sealed class XmlMarkAttribute : Attribute
{
	private readonly bool _isXmlAttribute;

	public bool IsXmlAttribute => _isXmlAttribute;

	public XmlMarkAttribute(bool mark)
	{
		_isXmlAttribute = mark;
	}
}
