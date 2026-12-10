using System.IO;
using System.Reflection;
using SunEyeVision.Log;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.FrontendUI.Design.Helper;

internal class DefaultDesignerTool
{
	public static string GetDefaultDesign(string fileName)
	{
		string result = null;
		string currentPath = CurrentPathHelper.Instance.GetCurrentPath();
		string empty = string.Empty;
		empty = ((!CurrentPathHelper.Instance.IsSDKMode) ? Path.Combine(Path.GetDirectoryName(currentPath), "myLibs\\Config\\" + fileName) : Path.Combine(Path.GetDirectoryName(currentPath), "Config\\" + fileName));
		if (File.Exists(empty))
		{
			try
			{
				using FileStream stream = new FileStream(empty, FileMode.Open, FileAccess.Read, FileShare.Read);
				using StreamReader streamReader = new StreamReader(stream);
				result = streamReader.ReadToEnd();
			}
			catch
			{
				return result;
			}
		}
		else
		{
			LogHelper.frontedLog.Error($"没有找到文件[{empty}]");
		}
		return result;
	}

	public static string GetLocalizedFilePath()
	{
		Assembly assembly = Assembly.GetAssembly(typeof(FrontendEdit));
		return Path.Combine(Path.GetDirectoryName(assembly.Location), "Config\\localized.xml");
	}
}
