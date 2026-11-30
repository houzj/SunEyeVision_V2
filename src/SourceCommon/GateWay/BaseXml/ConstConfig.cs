using System;
using System.Collections;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace SunEyeVision.SourceCommon.GateWay.BaseXml;

public class ConstConfig
{
	public static readonly string xmlPath = Application.StartupPath + "\\config\\";

	public static readonly string imagePath = Application.StartupPath + "\\images\\";

	public static readonly string appPath = Application.StartupPath;

	public static readonly string appAssemblyName = Application.ExecutablePath;

	public static readonly string zeroSpecDataPath = Application.StartupPath + "\\zerospec\\";

	public static readonly string zeroSpecHisDataPath = Application.StartupPath + "\\ZeroSpecHisData\\";

	private static readonly string filename = xmlPath + "const.xml";

	private Hashtable table = new Hashtable();

	private static object syncObj = typeof(ConstConfig);

	private static ConstConfig instance = null;

	private ConstConfig()
	{
		initXml();
	}

	private static ConstConfig GetInstance()
	{
		lock (syncObj)
		{
			if (instance == null)
			{
				instance = new ConstConfig();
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
				string text = "const";
				textWriter = File.CreateText(filename);
				string value = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<" + text + ">\r\n</" + text + ">";
				textWriter.Write(value);
				textWriter.Close();
				textWriter = null;
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(filename);
			XmlNode lastChild = xmlDocument.LastChild;
			foreach (XmlNode childNode in lastChild.ChildNodes)
			{
				table.Add(childNode.Name.ToLower(), childNode.InnerText);
			}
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

	public static string GetValue(string name)
	{
		return (string)GetInstance().table[name.ToLower()];
	}
}
