using System;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Xml;
using SunEyeVision.Frontend.Base.Interface;

namespace SunEyeVision.FrontendUI.Design.Coding;

public static class CodingHelper
{
	public static IDataSource GetDefaultSourceByValueType(string valueType)
	{
		return null;
	}

	public static string GetModuleBindingPath(int id)
	{
		return "Module " + id;
	}

	public static string GetDisplayBindingPath(int id, params string[] paramNames)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string value in paramNames)
		{
			stringBuilder.Append('.').Append(value);
		}
		return GetModuleBindingPath(id) + ".Display" + stringBuilder.ToString();
	}

	public static string GetOutputBindingPath(int id, params string[] paramNames)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string value in paramNames)
		{
			stringBuilder.Append('.').Append(value);
		}
		return GetModuleBindingPath(id) + ".Output" + stringBuilder.ToString();
	}

	public static string GetParamBindingPath(int id, params string[] paramNames)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string value in paramNames)
		{
			stringBuilder.Append('.').Append(value);
		}
		return GetModuleBindingPath(id) + ".AlgorithmParams" + stringBuilder.ToString();
	}

	public static string GetImageBindingUrl(string assemblyName, string imageName)
	{
		return "/" + assemblyName + ";component/Resources/" + imageName;
	}

	public static string GetItemName(string str)
	{
		return "[" + str + "]";
	}

	public static void SetPropertyBindingCode(StringBuilder sb, string propertyName, string bindingPath, bool isArray = false)
	{
		sb.Append("            VMManager.SetPropertyBinding(this, \"").Append(propertyName).Append("\", \"")
			.Append(bindingPath)
			.Append("\"" + (isArray ? "" : ", 0") + ");" + Environment.NewLine);
	}

	public static void SetPropertyCode(StringBuilder sb, string propertyName)
	{
		string subNameByType = GetSubNameByType(propertyName);
		sb.Append(Environment.NewLine + "        public Object ").Append(subNameByType).Append(";" + Environment.NewLine)
			.Append("        public Object ")
			.Append(propertyName + Environment.NewLine)
			.Append("        {" + Environment.NewLine)
			.Append("            get" + Environment.NewLine)
			.Append("            {" + Environment.NewLine)
			.Append("                return ")
			.Append(subNameByType)
			.Append(";" + Environment.NewLine)
			.Append("            }" + Environment.NewLine)
			.Append("            set" + Environment.NewLine)
			.Append("            {" + Environment.NewLine)
			.Append("                if (")
			.Append(subNameByType)
			.Append(" != value)" + Environment.NewLine)
			.Append("                {" + Environment.NewLine)
			.Append("                    ")
			.Append(subNameByType)
			.Append(" = value;" + Environment.NewLine)
			.Append("                    OnPropertyChanged(\"")
			.Append(propertyName)
			.Append("\");" + Environment.NewLine)
			.Append("                }" + Environment.NewLine)
			.Append("            }" + Environment.NewLine)
			.Append("         }" + Environment.NewLine);
	}

	public static string GetSubNameByType(string name)
	{
		if (name.Length > 0)
		{
			return char.ToLower(name.First()) + name.Substring(1, name.Length - 1);
		}
		return name;
	}

	public static void SetXamlBindingCode(XmlDocument doc, XmlNode child, string UIProperty, string bindingProperty, BindingMode mode = BindingMode.Default)
	{
		switch (mode)
		{
		case BindingMode.Default:
			AddAttributeWidthValue(doc, child, UIProperty, "{Binding " + bindingProperty + "}");
			break;
		case BindingMode.TwoWay:
			AddAttributeWidthValue(doc, child, UIProperty, "{Binding " + bindingProperty + ",Mode=TwoWay}");
			break;
		case BindingMode.OneTime:
			AddAttributeWidthValue(doc, child, UIProperty, "{Binding " + bindingProperty + ",Mode=OneTime}");
			break;
		case BindingMode.OneWay:
			AddAttributeWidthValue(doc, child, UIProperty, "{Binding " + bindingProperty + ",Mode=OneWay}");
			break;
		case BindingMode.OneWayToSource:
			AddAttributeWidthValue(doc, child, UIProperty, "{Binding " + bindingProperty + ",Mode=OneWayToSource}");
			break;
		default:
			AddAttributeWidthValue(doc, child, UIProperty, "{Binding " + bindingProperty + "}");
			break;
		}
	}

	public static void SetXamlCode(XmlDocument doc, XmlNode child, string UIProperty, string value)
	{
		AddAttributeWidthValue(doc, child, UIProperty, value);
	}

	public static void AddAttributeWidthValue(XmlDocument doc, XmlNode node, string AttributeName, string value, string namespaceURI = "")
	{
		XmlAttribute xmlAttribute = doc.CreateAttribute(AttributeName, namespaceURI);
		xmlAttribute.Value = value;
		if (node.Attributes == null)
		{
			if (node is XmlElement)
			{
				(node as XmlElement).SetAttributeNode(xmlAttribute);
			}
		}
		else
		{
			node.Attributes.Append(xmlAttribute);
		}
	}

	internal static string GetBindingInfoCode(string sourceName)
	{
		return "new BindingInfo(this, \"" + sourceName + "\")";
	}

	internal static string GetSubWindowClickCode(string clickEventStr, int v)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Environment.NewLine + "        private void ").Append(clickEventStr).Append(v)
			.Append("_Click")
			.Append("(object sender, RoutedEventArgs e)" + Environment.NewLine)
			.Append("        {" + Environment.NewLine)
			.Append("           var win = new ")
			.Append(clickEventStr)
			.Append(v)
			.Append("();" + Environment.NewLine)
			.Append("           win.Show();" + Environment.NewLine)
			.Append("           win.Owner = this;" + Environment.NewLine)
			.Append("        }" + Environment.NewLine);
		return stringBuilder.ToString();
	}
}
