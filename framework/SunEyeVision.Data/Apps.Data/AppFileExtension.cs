using System.IO;
using System.Xml;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.Data;

public static class AppFileExtension
{
	public static string MultSolution;

	private static bool IsInternational { get; set; }

	public static string Solution
	{
		get
		{
			if (IsInternational)
			{
				return "sevw";
			}
			if (RemoteOperate.IsRemoteMode)
			{
				return "sevx";
			}
			return "sev";
		}
	}

	public static string Process
	{
		get
		{
			if (IsInternational)
			{
				return "sepw";
			}
			if (RemoteOperate.IsRemoteMode)
			{
				return "sepx";
			}
			return "sep";
		}
	}

	public static string Group
	{
		get
		{
			if (IsInternational)
			{
				return "segw";
			}
			if (RemoteOperate.IsRemoteMode)
			{
				return "segx";
			}
			return "seg";
		}
	}

	static AppFileExtension()
	{
		MultSolution = "msol";
		XmlDocument xmlDocument = new XmlDocument();
		string text = CurrentPathHelper.Instance.GetCurrentPath() + "LangCFG\\VMVersionSet.cfg";
		if (File.Exists(text))
		{
			xmlDocument.Load(text);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("SunEyeVisionCfgRoot/VersionSet");
			string innerText = xmlNode.InnerText;
			if (innerText == "1")
			{
				IsInternational = true;
			}
		}
	}
}
