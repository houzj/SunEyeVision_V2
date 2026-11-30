using System;

namespace Hik.Xml;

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
