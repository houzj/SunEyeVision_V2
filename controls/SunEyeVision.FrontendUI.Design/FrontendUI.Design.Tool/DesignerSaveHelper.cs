using System.IO;

namespace SunEyeVision.FrontendUI.Design.Tool;

public class DesignerSaveHelper
{
	public static string DesignerFileExtension = ".design";

	public static void SaveToFile(string strFilePath, string strDeign)
	{
		if (string.IsNullOrEmpty(strDeign))
		{
			return;
		}
		using StreamWriter streamWriter = new StreamWriter(strFilePath);
		streamWriter.Write(strDeign);
	}

	public static string ReadFromFile(string strFilePath)
	{
		if (!File.Exists(strFilePath))
		{
			return "";
		}
		string result = "";
		using (StreamReader streamReader = new StreamReader(strFilePath))
		{
			result = streamReader.ReadToEnd();
		}
		return result;
	}
}
