using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Xml;
using SunEyeVision.Log;

namespace SunEyeVision.Controls.Wpf.GlobalUI;

public class CameraDeviceTypeHelper
{
	public static void GetModuleType(string path, ObservableCollection<CameraInfo> cameraInfos)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("ParamRoot");
		XmlNode lastChild = xmlNode.FirstChild.FirstChild.LastChild;
		if (lastChild == null)
		{
			return;
		}
		foreach (XmlNode childNode in lastChild.ChildNodes)
		{
			XmlElement xmlElement = (XmlElement)childNode;
			if (!(xmlElement.GetAttribute("Name") == "ModuleType") || !(childNode.InnerText == "6"))
			{
				continue;
			}
			CameraInfo cameraInfo = new CameraInfo();
			cameraInfo.Type = Path.GetFileNameWithoutExtension(path);
			if (Path.GetFileNameWithoutExtension(path) == "ImageCollectIKModu")
			{
				string isShowIKCamera = GetIsShowIKCamera();
				if (!bool.Parse(isShowIKCamera))
				{
					continue;
				}
			}
			cameraInfo.IsShow = !(cameraInfo.Type == "ImageCollect3DModu") && !(cameraInfo.Type == "RGBDImageCollect3DModu") && !(cameraInfo.Type == "Image4KCollect3DModu");
			cameraInfos.Add(cameraInfo);
		}
	}

	public static string GetIsShowIKCamera()
	{
		string text = "";
		string text2 = "";
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			string path = GetSevInstallPath() + "mylibs\\Librarys.Config";
			string[] array = File.ReadAllLines(path);
			string text3 = array[array.Length - 1];
			string[] array2 = text3.Split('.');
			string text4 = array2[0];
			text2 = GetSevInstallPath() + text4 + ".cfg";
			xmlDocument.Load(text2);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("SunEyeVisionCfgRoot/IsShowIKCamera");
			text = xmlNode.InnerText;
		}
		catch
		{
			text = "false";
			LogHelper.Error("GetIsShowIKCamera()" + text2);
		}
		return text;
	}

	/// <summary>
	/// 资源根目录（本产品安装目录）。
	/// 原件按 AssemblyFoldersEx\VisionMaster 与卸载信息注册表定位安装路径，机器上装有原厂时会静默指向原厂目录；
	/// 本产品只认自身安装目录，口径与 CurrentPathHelper 一致。
	/// </summary>
	private static string GetSevInstallPath()
	{
		string path = AppContext.BaseDirectory;
		return path.EndsWith("\\") ? path : path + "\\";
	}
}
