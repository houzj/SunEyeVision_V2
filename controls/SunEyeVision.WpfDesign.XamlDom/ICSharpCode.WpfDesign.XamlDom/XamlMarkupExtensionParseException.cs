using System;
using System.Runtime.Serialization;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Exception thrown when XAML loading fails because there is a syntax error in a markup extension.
/// </summary>
[Serializable]
public class XamlMarkupExtensionParseException : XamlLoadException
{
	/// <summary>
	/// Create a new XamlMarkupExtensionParseException instance.
	/// </summary>
	public XamlMarkupExtensionParseException()
	{
	}

	/// <summary>
	/// Create a new XamlMarkupExtensionParseException instance.
	/// </summary>
	public XamlMarkupExtensionParseException(string message)
		: base(message)
	{
	}

	/// <summary>
	/// Create a new XamlMarkupExtensionParseException instance.
	/// </summary>
	public XamlMarkupExtensionParseException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	/// <summary>
	/// Create a new XamlMarkupExtensionParseException instance.
	/// </summary>
	protected XamlMarkupExtensionParseException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
