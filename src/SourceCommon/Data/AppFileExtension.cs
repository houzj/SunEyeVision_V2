using System.IO;
using System.Xml;
using SunEyeVision.SourceCommon.VMUtility.SingleInstance;

namespace SunEyeVision.SourceCommon.Data;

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
				return "solw";
			}
			if (RemoteOperate.IsRemoteMode)
			{
				return "solx";
			}
			return "sol";
		}
	}

	public static string Process
	{
		get
		{
			if (IsInternational)
			{
				return "prcw";
			}
			if (RemoteOperate.IsRemoteMode)
			{
				return "prcx";
			}
			return "prc";
		}
	}

	public static string Group
	{
		get
		{
			if (IsInternational)
			{
				return "grow";
			}
			if (RemoteOperate.IsRemoteMode)
			{
				return "grox";
			}
			return "gro";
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
			XmlNode xmlNode = xmlDocument.SelectSingleNode("VisionMasterCfgRoot/VersionSet");
			string innerText = xmlNode.InnerText;
			if (innerText == "1")
			{
				IsInternational = true;
			}
		}
	}
}
