using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Static class that can generate XAML markup extension code ("{Binding Path=...}").
/// </summary>
public static class MarkupExtensionPrinter
{
	/// <summary>
	/// Gets whether shorthand XAML markup extension code can be generated for the object.
	/// </summary>
	public static bool CanPrint(XamlObject obj)
	{
		if (obj.ElementType == typeof(MultiBinding) || obj.ElementType == typeof(PriorityBinding))
		{
			return false;
		}
		return CanPrint(obj, isNested: false, GetNonMarkupExtensionParent(obj));
	}

	/// <summary>
	/// Generates XAML markup extension code for the object.
	/// </summary>
	public static string Print(XamlObject obj)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.Append(obj.GetNameForMarkupExtension());
		bool flag = true;
		List<XamlProperty> list = obj.Properties.ToList();
		if (obj.ElementType == typeof(Binding))
		{
			XamlProperty xamlProperty = obj.Properties.FirstOrDefault((XamlProperty x) => x.PropertyName == "Path");
			if (xamlProperty != null && xamlProperty.IsSet)
			{
				stringBuilder.Append(" ");
				AppendPropertyValue(stringBuilder, xamlProperty.PropertyValue, isStringProperty: false);
				list.Remove(xamlProperty);
				flag = false;
			}
		}
		else if (obj.ElementType == typeof(Reference))
		{
			XamlProperty xamlProperty2 = obj.Properties.FirstOrDefault((XamlProperty x) => x.PropertyName == "Name");
			if (xamlProperty2 != null && xamlProperty2.IsSet)
			{
				stringBuilder.Append(" ");
				AppendPropertyValue(stringBuilder, xamlProperty2.PropertyValue, isStringProperty: false);
				list.Remove(xamlProperty2);
				flag = false;
			}
		}
		else if (obj.ElementType == typeof(StaticResourceExtension))
		{
			XamlProperty xamlProperty3 = obj.Properties.FirstOrDefault((XamlProperty x) => x.PropertyName == "ResourceKey");
			if (xamlProperty3 != null && xamlProperty3.IsSet)
			{
				stringBuilder.Append(" ");
				AppendPropertyValue(stringBuilder, xamlProperty3.PropertyValue, isStringProperty: false);
				list.Remove(xamlProperty3);
				flag = false;
			}
		}
		foreach (XamlProperty item in list)
		{
			if (item.IsSet)
			{
				if (flag)
				{
					stringBuilder.Append(" ");
				}
				else
				{
					stringBuilder.Append(", ");
				}
				flag = false;
				stringBuilder.Append(item.GetNameForMarkupExtension());
				stringBuilder.Append("=");
				AppendPropertyValue(stringBuilder, item.PropertyValue, item.ReturnType == typeof(string));
			}
		}
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	private static void AppendPropertyValue(StringBuilder sb, XamlPropertyValue value, bool isStringProperty)
	{
		if (value is XamlTextValue { Text: var text })
		{
			bool flag = text.Contains(' ');
			if (flag)
			{
				sb.Append('\'');
			}
			if (isStringProperty)
			{
				sb.Append(text.Replace("\\", "\\\\").Replace("{", "\\{").Replace("}", "\\}"));
			}
			else
			{
				sb.Append(text.Replace("\\", "\\\\"));
			}
			if (flag)
			{
				sb.Append('\'');
			}
		}
		else if (value is XamlObject)
		{
			sb.Append(Print(value as XamlObject));
		}
	}

	private static bool CanPrint(XamlObject obj, bool isNested, XamlObject nonMarkupExtensionParent)
	{
		if ((isNested || obj.ParentObject == nonMarkupExtensionParent) && IsStaticResourceThatReferencesLocalResource(obj, nonMarkupExtensionParent))
		{
			return false;
		}
		foreach (XamlProperty item in obj.Properties.Where((XamlProperty prop) => prop.IsSet))
		{
			XamlPropertyValue propertyValue = item.PropertyValue;
			if (!(propertyValue is XamlTextValue))
			{
				if (!(propertyValue is XamlObject { IsMarkupExtension: not false } xamlObject))
				{
					return false;
				}
				if (!CanPrint(xamlObject, isNested: true, nonMarkupExtensionParent))
				{
					return false;
				}
			}
		}
		return true;
	}

	private static XamlObject GetNonMarkupExtensionParent(XamlObject markupExtensionObject)
	{
		XamlObject xamlObject = markupExtensionObject;
		while (xamlObject != null && xamlObject.IsMarkupExtension)
		{
			xamlObject = xamlObject.ParentObject;
		}
		return xamlObject;
	}

	private static bool IsStaticResourceThatReferencesLocalResource(XamlObject obj, XamlObject nonMarkupExtensionParent)
	{
		if (obj.Instance is StaticResourceExtension { ResourceKey: not null } staticResourceExtension && nonMarkupExtensionParent != null)
		{
			object obj2 = nonMarkupExtensionParent.ServiceProvider.Resolver.FindLocalResource(staticResourceExtension.ResourceKey);
			if (obj2 != null)
			{
				return true;
			}
		}
		return false;
	}
}
