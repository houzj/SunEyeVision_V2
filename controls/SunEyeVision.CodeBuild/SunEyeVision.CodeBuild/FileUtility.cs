using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace SunEyeVision.CodeBuild;

public static class FileUtility
{
	private static readonly char[] separators = new char[2]
	{
		Path.DirectorySeparatorChar,
		Path.AltDirectorySeparatorChar
	};

	private static string applicationRootPath = AppDomain.CurrentDomain.BaseDirectory;

	private const string fileNameRegEx = "^([a-zA-Z]:)?[^:]+$";

	private static string netFrameworkInstallRoot = null;

	private static string netSdk20InstallRoot = null;

	private static string windowsSdk60InstallRoot = null;

	private static string windowsSdk60aInstallRoot = null;

	private static string windowsSdk61InstallRoot = null;

	private static string windowsSdk70InstallRoot = null;

	private static string windowsSdk71InstallRoot = null;

	private static string windowsSdk80InstallRoot = null;

	public static readonly int MaxPathLength = 260;

	public static string ApplicationRootPath
	{
		get
		{
			return applicationRootPath;
		}
		set
		{
			applicationRootPath = value;
		}
	}

	public static string NetSdk20InstallRoot
	{
		get
		{
			if (netSdk20InstallRoot == null)
			{
				netSdk20InstallRoot = GetPathFromRegistry("SOFTWARE\\Microsoft\\.NETFramework", "sdkInstallRootv2.0") ?? string.Empty;
			}
			return netSdk20InstallRoot;
		}
	}

	public static string WindowsSdk60InstallRoot
	{
		get
		{
			if (windowsSdk60InstallRoot == null)
			{
				windowsSdk60InstallRoot = GetPathFromRegistry("SOFTWARE\\Microsoft\\Microsoft SDKs\\Windows\\v6.0", "InstallationFolder") ?? string.Empty;
			}
			return windowsSdk60InstallRoot;
		}
	}

	public static string WindowsSdk60aInstallRoot
	{
		get
		{
			if (windowsSdk60aInstallRoot == null)
			{
				windowsSdk60aInstallRoot = GetPathFromRegistry("SOFTWARE\\Microsoft\\Microsoft SDKs\\Windows\\v6.0a", "InstallationFolder") ?? string.Empty;
			}
			return windowsSdk60aInstallRoot;
		}
	}

	public static string WindowsSdk61InstallRoot
	{
		get
		{
			if (windowsSdk61InstallRoot == null)
			{
				windowsSdk61InstallRoot = GetPathFromRegistry("SOFTWARE\\Microsoft\\Microsoft SDKs\\Windows\\v6.1", "InstallationFolder") ?? string.Empty;
			}
			return windowsSdk61InstallRoot;
		}
	}

	public static string WindowsSdk70InstallRoot
	{
		get
		{
			if (windowsSdk70InstallRoot == null)
			{
				windowsSdk70InstallRoot = GetPathFromRegistry("SOFTWARE\\Microsoft\\Microsoft SDKs\\Windows\\v7.0", "InstallationFolder") ?? string.Empty;
			}
			return windowsSdk70InstallRoot;
		}
	}

	public static string WindowsSdk71InstallRoot
	{
		get
		{
			if (windowsSdk71InstallRoot == null)
			{
				windowsSdk71InstallRoot = GetPathFromRegistry("SOFTWARE\\Microsoft\\Microsoft SDKs\\Windows\\v7.1", "InstallationFolder") ?? string.Empty;
			}
			return windowsSdk71InstallRoot;
		}
	}

	public static string WindowsSdk80NetFxTools
	{
		get
		{
			if (windowsSdk80InstallRoot == null)
			{
				windowsSdk80InstallRoot = GetPathFromRegistryX86("SOFTWARE\\Microsoft\\Microsoft SDKs\\Windows\\v8.0A\\WinSDK-NetFx40Tools", "InstallationFolder") ?? string.Empty;
			}
			return windowsSdk80InstallRoot;
		}
	}

	public static event EventHandler<FileNameEventArgs> FileLoaded;

	public static event EventHandler<FileNameEventArgs> FileSaved;

	private static string GetPathFromRegistry(string key, string valueName)
	{
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(key))
		{
			if (registryKey != null)
			{
				object value = registryKey.GetValue(valueName);
				if (value != null)
				{
					string text = value.ToString();
					if (!string.IsNullOrEmpty(text))
					{
						return text;
					}
				}
			}
		}
		return null;
	}

	private static string GetPathFromRegistryX86(string key, string valueName)
	{
		using (RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
		{
			using RegistryKey registryKey2 = registryKey.OpenSubKey(key);
			if (registryKey2 != null)
			{
				object value = registryKey2.GetValue(valueName);
				if (value != null)
				{
					string text = value.ToString();
					if (!string.IsNullOrEmpty(text))
					{
						return text;
					}
				}
			}
		}
		return null;
	}

	public static bool IsUrl(string path)
	{
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		return path.IndexOf("://", StringComparison.Ordinal) > 0;
	}

	public static string GetSdkPath(string exeName)
	{
		if (!string.IsNullOrEmpty(WindowsSdk80NetFxTools))
		{
			string text = Path.Combine(WindowsSdk80NetFxTools, exeName);
			if (File.Exists(text))
			{
				return text;
			}
		}
		if (!string.IsNullOrEmpty(WindowsSdk71InstallRoot))
		{
			string text = Path.Combine(WindowsSdk71InstallRoot, "bin\\" + exeName);
			if (File.Exists(text))
			{
				return text;
			}
		}
		if (!string.IsNullOrEmpty(WindowsSdk70InstallRoot))
		{
			string text = Path.Combine(WindowsSdk70InstallRoot, "bin\\" + exeName);
			if (File.Exists(text))
			{
				return text;
			}
		}
		if (!string.IsNullOrEmpty(WindowsSdk61InstallRoot))
		{
			string text = Path.Combine(WindowsSdk61InstallRoot, "bin\\" + exeName);
			if (File.Exists(text))
			{
				return text;
			}
		}
		if (!string.IsNullOrEmpty(WindowsSdk60aInstallRoot))
		{
			string text = Path.Combine(WindowsSdk60aInstallRoot, "bin\\" + exeName);
			if (File.Exists(text))
			{
				return text;
			}
		}
		if (!string.IsNullOrEmpty(WindowsSdk60InstallRoot))
		{
			string text = Path.Combine(WindowsSdk60InstallRoot, "bin\\" + exeName);
			if (File.Exists(text))
			{
				return text;
			}
		}
		if (!string.IsNullOrEmpty(NetSdk20InstallRoot))
		{
			string text = Path.Combine(NetSdk20InstallRoot, "bin\\" + exeName);
			if (File.Exists(text))
			{
				return text;
			}
		}
		return null;
	}

	public static string GetRelativePath(string baseDirectoryPath, string absPath)
	{
		if (string.IsNullOrEmpty(baseDirectoryPath))
		{
			return absPath;
		}
		if (IsUrl(absPath) || IsUrl(baseDirectoryPath))
		{
			return absPath;
		}
		baseDirectoryPath = NormalizePath(baseDirectoryPath);
		absPath = NormalizePath(absPath);
		string[] array = ((baseDirectoryPath != ".") ? baseDirectoryPath.Split(separators) : new string[0]);
		string[] array2 = ((absPath != ".") ? absPath.Split(separators) : new string[0]);
		int i;
		for (i = 0; i < Math.Min(array.Length, array2.Length) && array[i].Equals(array2[i], StringComparison.OrdinalIgnoreCase); i++)
		{
		}
		if (i == 0 && (Path.IsPathRooted(baseDirectoryPath) || Path.IsPathRooted(absPath)))
		{
			return absPath;
		}
		if (i == array.Length && i == array2.Length)
		{
			return ".";
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int j = i; j < array.Length; j++)
		{
			stringBuilder.Append("..");
			stringBuilder.Append(Path.DirectorySeparatorChar);
		}
		stringBuilder.Append(string.Join(Path.DirectorySeparatorChar.ToString(), array2, i, array2.Length - i));
		if (stringBuilder[stringBuilder.Length - 1] == Path.DirectorySeparatorChar)
		{
			stringBuilder.Length--;
		}
		return stringBuilder.ToString();
	}

	public static void DeepCopy(string sourceDirectory, string destinationDirectory, bool overwrite)
	{
		if (!Directory.Exists(destinationDirectory))
		{
			Directory.CreateDirectory(destinationDirectory);
		}
		string[] files = Directory.GetFiles(sourceDirectory);
		foreach (string text in files)
		{
			File.Copy(text, Path.Combine(destinationDirectory, Path.GetFileName(text)), overwrite);
		}
		files = Directory.GetDirectories(sourceDirectory);
		foreach (string text2 in files)
		{
			DeepCopy(text2, Path.Combine(destinationDirectory, Path.GetFileName(text2)), overwrite);
		}
	}

	public static bool IsValidPath(string fileName)
	{
		if (fileName == null || fileName.Length == 0 || fileName.Length >= MaxPathLength)
		{
			return false;
		}
		if (fileName.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
		{
			return false;
		}
		if (fileName.IndexOf('?') >= 0 || fileName.IndexOf('*') >= 0)
		{
			return false;
		}
		if (!Regex.IsMatch(fileName, "^([a-zA-Z]:)?[^:]+$"))
		{
			return false;
		}
		if (fileName[fileName.Length - 1] == ' ')
		{
			return false;
		}
		if (fileName[fileName.Length - 1] == '.')
		{
			return false;
		}
		string text = Path.GetFileNameWithoutExtension(fileName);
		if (text != null)
		{
			text = text.ToUpperInvariant();
		}
		switch (text)
		{
		case "CON":
		case "PRN":
		case "AUX":
		case "NUL":
			return false;
		default:
		{
			char c = ((text.Length == 4) ? text[3] : '\0');
			if (text.StartsWith("COM", StringComparison.Ordinal) || text.StartsWith("LPT", StringComparison.Ordinal))
			{
				return !char.IsDigit(c);
			}
			return true;
		}
		}
	}

	public static bool IsValidDirectoryEntryName(string name)
	{
		if (!IsValidPath(name))
		{
			return false;
		}
		if (name.IndexOfAny(new char[3]
		{
			Path.AltDirectorySeparatorChar,
			Path.DirectorySeparatorChar,
			Path.VolumeSeparatorChar
		}) >= 0)
		{
			return false;
		}
		if (name.Trim(' ').Length == 0)
		{
			return false;
		}
		return true;
	}

	private static bool MatchN(string src, int srcidx, string pattern, int patidx)
	{
		int length = pattern.Length;
		int length2 = src.Length;
		while (patidx != length)
		{
			char c = pattern[patidx++];
			switch (c)
			{
			case '?':
				if (srcidx == src.Length)
				{
					return false;
				}
				srcidx++;
				break;
			default:
				if (srcidx == src.Length || src[srcidx] != c)
				{
					return false;
				}
				srcidx++;
				break;
			case '*':
				if (patidx == pattern.Length)
				{
					return true;
				}
				while (srcidx < length2)
				{
					if (MatchN(src, srcidx, pattern, patidx))
					{
						return true;
					}
					srcidx++;
				}
				return false;
			}
		}
		return srcidx == length2;
	}

	public static FileOperationResult ObservedSave(FileOperationDelegate saveFile, FileName fileName, string message, FileErrorPolicy policy = FileErrorPolicy.Inform)
	{
		try
		{
			saveFile();
			RaiseFileSaved(new FileNameEventArgs(fileName));
			return FileOperationResult.OK;
		}
		catch (IOException e)
		{
			return ObservedSaveHandleException(e, saveFile, fileName, message, policy);
		}
		catch (UnauthorizedAccessException e2)
		{
			return ObservedSaveHandleException(e2, saveFile, fileName, message, policy);
		}
	}

	private static FileOperationResult ObservedSaveHandleException(Exception e, FileOperationDelegate saveFile, FileName fileName, string message, FileErrorPolicy policy)
	{
		IMessageService requiredService = ServiceSingleton.GetRequiredService<IMessageService>();
		switch (policy)
		{
		case FileErrorPolicy.Inform:
			requiredService.InformSaveError(fileName, message, "${res:FileUtilityService.ErrorWhileSaving}", e);
			break;
		case FileErrorPolicy.ProvideAlternative:
		{
			ChooseSaveErrorResult chooseSaveErrorResult = requiredService.ChooseSaveError(fileName, message, "${res:FileUtilityService.ErrorWhileSaving}", e, chooseLocationEnabled: false);
			if (chooseSaveErrorResult.IsRetry)
			{
				return ObservedSave(saveFile, fileName, message, policy);
			}
			_ = chooseSaveErrorResult.IsIgnore;
			return FileOperationResult.Failed;
		}
		}
		return FileOperationResult.Failed;
	}

	public static FileOperationResult ObservedSave(NamedFileOperationDelegate saveFileAs, FileName fileName, string message, FileErrorPolicy policy = FileErrorPolicy.Inform)
	{
		try
		{
			Directory.CreateDirectory(fileName.GetParentDirectory());
			saveFileAs(fileName);
			RaiseFileSaved(new FileNameEventArgs(fileName));
			return FileOperationResult.OK;
		}
		catch (IOException e)
		{
			return ObservedSaveHandleError(e, saveFileAs, fileName, message, policy);
		}
		catch (UnauthorizedAccessException e2)
		{
			return ObservedSaveHandleError(e2, saveFileAs, fileName, message, policy);
		}
	}

	private static FileOperationResult ObservedSaveHandleError(Exception e, NamedFileOperationDelegate saveFileAs, FileName fileName, string message, FileErrorPolicy policy)
	{
		message = message + Environment.NewLine + Environment.NewLine + e.Message;
		IMessageService requiredService = ServiceSingleton.GetRequiredService<IMessageService>();
		switch (policy)
		{
		case FileErrorPolicy.Inform:
			requiredService.InformSaveError(fileName, message, "${res:FileUtilityService.ErrorWhileSaving}", e);
			break;
		case FileErrorPolicy.ProvideAlternative:
		{
			ChooseSaveErrorResult chooseSaveErrorResult = requiredService.ChooseSaveError(fileName, message, "${res:FileUtilityService.ErrorWhileSaving}", e, chooseLocationEnabled: true);
			if (chooseSaveErrorResult.IsRetry)
			{
				return ObservedSave(saveFileAs, fileName, message, policy);
			}
			if (chooseSaveErrorResult.IsIgnore)
			{
				return FileOperationResult.Failed;
			}
			if (chooseSaveErrorResult.IsSaveAlternative)
			{
				return ObservedSave(saveFileAs, chooseSaveErrorResult.AlternativeFileName, message, policy);
			}
			break;
		}
		}
		return FileOperationResult.Failed;
	}

	public static FileOperationResult ObservedLoad(FileOperationDelegate loadFile, FileName fileName, string message, FileErrorPolicy policy)
	{
		try
		{
			loadFile();
			OnFileLoaded(new FileNameEventArgs(fileName));
			return FileOperationResult.OK;
		}
		catch (IOException e)
		{
			return ObservedLoadHandleException(e, loadFile, fileName, message, policy);
		}
		catch (UnauthorizedAccessException e2)
		{
			return ObservedLoadHandleException(e2, loadFile, fileName, message, policy);
		}
		catch (FormatException e3)
		{
			return ObservedLoadHandleException(e3, loadFile, fileName, message, policy);
		}
	}

	private static FileOperationResult ObservedLoadHandleException(Exception e, FileOperationDelegate loadFile, FileName fileName, string message, FileErrorPolicy policy)
	{
		message = message + Environment.NewLine + Environment.NewLine + e.Message;
		IMessageService requiredService = ServiceSingleton.GetRequiredService<IMessageService>();
		switch (policy)
		{
		case FileErrorPolicy.Inform:
			requiredService.InformSaveError(fileName, message, "${res:FileUtilityService.ErrorWhileLoading}", e);
			break;
		case FileErrorPolicy.ProvideAlternative:
		{
			ChooseSaveErrorResult chooseSaveErrorResult = requiredService.ChooseSaveError(fileName, message, "${res:FileUtilityService.ErrorWhileLoading}", e, chooseLocationEnabled: false);
			if (chooseSaveErrorResult.IsRetry)
			{
				return ObservedLoad(loadFile, fileName, message, policy);
			}
			_ = chooseSaveErrorResult.IsIgnore;
			return FileOperationResult.Failed;
		}
		}
		return FileOperationResult.Failed;
	}

	private static void OnFileLoaded(FileNameEventArgs e)
	{
		if (FileLoaded != null)
		{
			FileLoaded(null, e);
		}
	}

	public static void RaiseFileSaved(FileNameEventArgs e)
	{
		if (FileSaved != null)
		{
			FileSaved(null, e);
		}
	}

	public static string NormalizePath(string fileName)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			return fileName;
		}
		bool flag = false;
		int i;
		for (i = 0; i < fileName.Length && fileName[i] != '/' && fileName[i] != '\\'; i++)
		{
			if (fileName[i] == ':')
			{
				if (i > 1)
				{
					flag = true;
				}
				break;
			}
		}
		char c = (flag ? '/' : Path.DirectorySeparatorChar);
		StringBuilder stringBuilder = new StringBuilder();
		bool flag2;
		if ((!flag && fileName.StartsWith("\\\\", StringComparison.Ordinal)) || fileName.StartsWith("//", StringComparison.Ordinal))
		{
			i = 2;
			stringBuilder.Append(c);
			flag2 = false;
		}
		else
		{
			i = 0;
			flag2 = !flag && (fileName.Length < 2 || fileName[1] != ':');
		}
		int num = 0;
		int num2 = i;
		for (; i <= fileName.Length; i++)
		{
			if (i != fileName.Length && fileName[i] != '/' && fileName[i] != '\\')
			{
				continue;
			}
			int num3 = i - num2;
			switch (num3)
			{
			case 0:
				if (flag)
				{
					stringBuilder.Append(c);
				}
				break;
			case 1:
				if (fileName[num2] != '.')
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(c);
					}
					stringBuilder.Append(fileName[num2]);
				}
				break;
			case 2:
				if (fileName[num2] == '.' && fileName[num2 + 1] == '.')
				{
					int num4 = stringBuilder.Length - 1;
					while (num4 >= 0 && stringBuilder[num4] != c)
					{
						num4--;
					}
					if (num4 > 0)
					{
						stringBuilder.Length = num4;
					}
					else if (flag2)
					{
						if (stringBuilder.Length == 0)
						{
							num++;
						}
						else
						{
							stringBuilder.Length = 0;
						}
					}
					break;
				}
				goto default;
			default:
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(c);
				}
				stringBuilder.Append(fileName, num2, num3);
				break;
			}
			num2 = i + 1;
		}
		if (!flag)
		{
			if (flag2)
			{
				for (int j = 0; j < num; j++)
				{
					stringBuilder.Insert(0, ".." + c);
				}
			}
			if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == c)
			{
				stringBuilder.Length--;
			}
			if (stringBuilder.Length == 2 && stringBuilder[1] == ':')
			{
				stringBuilder.Append(c);
			}
			if (stringBuilder.Length == 0)
			{
				return ".";
			}
		}
		return stringBuilder.ToString();
	}

	public static bool IsBaseDirectory(string baseDirectory, string testDirectory)
	{
		if (baseDirectory == null || testDirectory == null)
		{
			return false;
		}
		baseDirectory = NormalizePath(baseDirectory);
		if (baseDirectory == ".")
		{
			return !Path.IsPathRooted(testDirectory);
		}
		baseDirectory = AddTrailingSeparator(baseDirectory);
		testDirectory = AddTrailingSeparator(NormalizePath(testDirectory));
		return testDirectory.StartsWith(baseDirectory, StringComparison.OrdinalIgnoreCase);
	}

	private static string AddTrailingSeparator(string input)
	{
		if (input[input.Length - 1] == Path.DirectorySeparatorChar)
		{
			return input;
		}
		return input + Path.DirectorySeparatorChar;
	}
}
