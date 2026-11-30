using System;
using System.IO;
using System.Text.RegularExpressions;

namespace SunEyeVision.SourceCommon.Data.Common;

public static class RegexCheckHelper
{
	private static string NamePattern = "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$";

	private static int NameMaxLength = 32;

	public static bool NameCharCheck(string name)
	{
		if (!Regex.IsMatch(name, NamePattern))
		{
			return false;
		}
		return true;
	}

	public static bool NameLengthCheck(string name)
	{
		if (name.Length > NameMaxLength)
		{
			return false;
		}
		return true;
	}

	public static bool ImagePathCheck(string filePath)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(filePath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string extension = Path.GetExtension(filePath);
			if (!Directory.Exists(directoryName) || (extension != ".jpg" && extension != ".bmp" && extension != ".png" && extension != ".jpeg"))
			{
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
