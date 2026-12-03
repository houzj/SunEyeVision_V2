using System;
using System.IO;
using System.Xml;

namespace SunEyeVision.SourceCommon.GateWay.BaseXml;

public class VarConfig
{
	private static readonly string filename = ConstConfig.xmlPath + "var.xml";

	private XmlNode appNode = null;

	private XmlDocument xmlDoc = null;

	private static object syncObj = typeof(VarConfig);

	private static VarConfig instance = null;

	private VarConfig()
	{
		initXml();
	}

	private static VarConfig GetInstance()
	{
		lock (syncObj)
		{
			if (instance == null)
			{
				instance = new VarConfig();
			}
		}
		return instance;
	}

	private void initXml()
	{
		TextWriter textWriter = null;
		try
		{
			if (!File.Exists(filename))
			{
				string text = "var";
				textWriter = File.CreateText(filename);
				string value = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<" + text + ">\r\n</" + text + ">";
				textWriter.Write(value);
				textWriter.Close();
				textWriter = null;
			}
			xmlDoc = new XmlDocument();
			xmlDoc.Load(filename);
			appNode = xmlDoc.LastChild;
		}
		catch (Exception ex)
		{
			Console.WriteLine(filename + "初始化失败: " + ex.Message);
		}
		finally
		{
			textWriter?.Close();
		}
	}

	private XmlNode GetXmlNode(string name)
	{
		if (name == null)
		{
			return null;
		}
		foreach (XmlNode childNode in appNode.ChildNodes)
		{
			if (childNode.Name.ToLower().Equals(name.ToLower()))
			{
				return childNode;
			}
		}
		return null;
	}

	private string _GetValue(string name)
	{
		return GetXmlNode(name)?.InnerText;
	}

	public static string GetValue(string name)
	{
		return GetInstance()._GetValue(name);
	}

	private void _SetValue(string name, string value)
	{
		XmlNode xmlNode = GetXmlNode(name);
		if (xmlNode == null)
		{
			XmlNode xmlNode2 = xmlDoc.CreateElement(name);
			xmlNode2.InnerText = value;
			appNode.AppendChild(xmlNode2);
		}
		else
		{
			xmlNode.InnerText = value;
		}
		xmlDoc.Save(filename);
	}

	public static void SetValue(string name, string value)
	{
		try
		{
			GetInstance()._SetValue(name, value);
		}
		catch (Exception ex)
		{
			throw new Exception("Var.xml Error! " + ex.Message);
		}
	}
}
