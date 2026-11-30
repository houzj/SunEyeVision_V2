using System;

namespace SunEyeVision.SourceCommon.GateWay.BaseXml;

public class XmlException : Exception
{
	public XmlException()
	{
	}

	public XmlException(string message)
		: base(message)
	{
	}

	public XmlException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
