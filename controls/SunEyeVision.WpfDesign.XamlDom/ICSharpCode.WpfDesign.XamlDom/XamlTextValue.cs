using System;
using System.Text;
using System.Xml;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// A textual value in a .xaml file.
/// </summary>
public sealed class XamlTextValue : XamlPropertyValue
{
	private XamlDocument document;

	private XmlAttribute attribute;

	private XmlText textNode;

	private XmlSpace xmlSpace;

	private string textValue;

	private XmlCDataSection cDataSection;

	/// <summary>
	/// The text represented by the value.
	/// </summary>
	public string Text
	{
		get
		{
			if (attribute != null)
			{
				if (attribute.Value.StartsWith("{}", StringComparison.Ordinal))
				{
					return attribute.Value.Substring(2);
				}
				return attribute.Value;
			}
			if (textValue != null)
			{
				return textValue;
			}
			if (cDataSection != null)
			{
				return cDataSection.Value;
			}
			return NormalizeWhitespace(textNode.Value);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (attribute != null)
			{
				attribute.Value = value;
			}
			else if (textValue != null)
			{
				textValue = value;
			}
			else if (cDataSection != null)
			{
				cDataSection.Value = value;
			}
			else
			{
				textNode.Value = value;
			}
		}
	}

	internal XamlTextValue(XamlDocument document, XmlAttribute attribute)
	{
		this.document = document;
		this.attribute = attribute;
	}

	internal XamlTextValue(XamlDocument document, string textValue)
	{
		this.document = document;
		if (textValue.StartsWith("{"))
		{
			textValue = "{}" + textValue;
		}
		this.textValue = textValue;
	}

	internal XamlTextValue(XamlDocument document, XmlText textNode, XmlSpace xmlSpace)
	{
		this.document = document;
		this.xmlSpace = xmlSpace;
		this.textNode = textNode;
	}

	internal XamlTextValue(XamlDocument document, XmlCDataSection cDataSection, XmlSpace xmlSpace)
	{
		this.document = document;
		this.xmlSpace = xmlSpace;
		this.cDataSection = cDataSection;
	}

	private string NormalizeWhitespace(string text)
	{
		if (xmlSpace == XmlSpace.Preserve)
		{
			return text.Replace("\r", "");
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (char c in text)
		{
			if (char.IsWhiteSpace(c))
			{
				if (!flag)
				{
					stringBuilder.Append(' ');
				}
				flag = true;
			}
			else
			{
				flag = false;
				stringBuilder.Append(c);
			}
		}
		if ((stringBuilder.Length > 0) & flag)
		{
			stringBuilder.Length--;
		}
		return stringBuilder.ToString();
	}

	internal override object GetValueFor(XamlPropertyInfo targetProperty)
	{
		if (ParentProperty == null)
		{
			throw new InvalidOperationException("Cannot call GetValueFor while ParentProperty is null");
		}
		if (targetProperty == null)
		{
			return Text;
		}
		return XamlParser.CreateObjectFromAttributeText(Text, targetProperty, ParentProperty.ParentObject);
	}

	internal override void RemoveNodeFromParent()
	{
		if (attribute != null && attribute.OwnerElement != null)
		{
			attribute.OwnerElement.RemoveAttribute(attribute.Name);
		}
		else if (textNode != null)
		{
			textNode.ParentNode.RemoveChild(textNode);
		}
		else if (cDataSection != null)
		{
			cDataSection.ParentNode.RemoveChild(cDataSection);
		}
	}

	internal override void AddNodeTo(XamlProperty property)
	{
		if (attribute != null)
		{
			property.ParentObject.XmlElement.Attributes.Append(attribute);
		}
		else if (textValue != null)
		{
			attribute = property.SetAttribute(textValue);
			textValue = null;
		}
		else if (cDataSection != null)
		{
			property.AddChildNodeToProperty(cDataSection);
		}
		else
		{
			property.AddChildNodeToProperty(textNode);
		}
	}

	internal override XmlNode GetNodeForCollection()
	{
		if (textNode != null)
		{
			return textNode;
		}
		if (cDataSection != null)
		{
			return cDataSection;
		}
		throw new NotImplementedException();
	}
}
