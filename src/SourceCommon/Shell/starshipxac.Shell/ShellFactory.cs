using System;
using System.Globalization;
using System.IO;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.Interop.KnownFolder;

namespace SunEyeVision.SourceCommon.Shell.Shell;

public static class ShellFactory
{
	public static ShellObject FromParsingName(string parsingName)
	{
		return Create(ShellItem.FromParsingName(parsingName));
	}

	public static ShellFile FromFilePath(string path)
	{
		string absolutePath = GetAbsolutePath(path);
		if (!File.Exists(absolutePath))
		{
			throw new FileNotFoundException(string.Format(CultureInfo.CurrentUICulture, ErrorMessages.FilePathNotExist, new object[1] { path }), path);
		}
		return new ShellFile(ShellItem.FromParsingName(absolutePath));
	}

	public static ShellFolder FromFolderPath(string path)
	{
		string absolutePath = GetAbsolutePath(path);
		if (!Directory.Exists(absolutePath))
		{
			throw new DirectoryNotFoundException(string.Format(CultureInfo.InvariantCulture, ErrorMessages.FilePathNotExist, new object[1] { path }));
		}
		return new ShellFolder(ShellItem.FromParsingName(absolutePath));
	}

	public static ShellObject FromShellItem(ShellItem shellItem)
	{
		return Create(shellItem);
	}

	public static ShellFolder FromShellFolderItem(ShellItem shellItem)
	{
		if (!shellItem.IsFolder)
		{
			return null;
		}
		return CreateFolder(shellItem);
	}

	private static ShellObject Create(ShellItem shellItem)
	{
		if (shellItem.IsLink)
		{
			return new ShellLink(shellItem);
		}
		if (shellItem.IsFolder)
		{
			return CreateFolder(shellItem);
		}
		if (shellItem.IsFileSystem)
		{
			return new ShellFile(shellItem);
		}
		if (shellItem.IsStream)
		{
			return new ShellFile(shellItem);
		}
		return new ShellNonFileSystemItem(shellItem);
	}

	private static ShellFolder CreateFolder(ShellItem shellItem)
	{
		ShellLibrary shellLibrary = ShellLibraryFactory.FromShellItem(shellItem, isReadOnly: true);
		if (SameItemType(shellItem.GetItemType(), ShellLibraryFactory.FileExtension) && shellLibrary != null)
		{
			return shellLibrary;
		}
		if (SameItemType(shellItem, ShellSearchConnector.FileExtension))
		{
			return new ShellSearchConnector(shellItem);
		}
		if (SameItemType(shellItem, ShellSavedSearchCollection.FileExtension))
		{
			return new ShellSavedSearchCollection(shellItem);
		}
		IKnownFolder knownFolderNative = GetKnownFolderNative(shellItem);
		if (knownFolderNative != null)
		{
			return new ShellKnownFolder(shellItem, knownFolderNative);
		}
		return new ShellFolder(shellItem);
	}

	public static bool SameItemType(string itemType, string extension)
	{
		return string.Equals(itemType, extension, StringComparison.OrdinalIgnoreCase);
	}

	private static bool SameItemType(ShellItem shellItem, string extension)
	{
		return SameItemType(shellItem.GetItemType(), extension);
	}

	private static IKnownFolder GetKnownFolderNative(ShellItem shellItem)
	{
		PIDL pidl = PIDL.FromShellItem(shellItem.ShellItemInterface);
		if (pidl.IsNull)
		{
			return null;
		}
		return ShellKnownFolderFactory.FromPIDL(pidl);
	}

	private static string GetAbsolutePath(string path)
	{
		if (Uri.IsWellFormedUriString(path, UriKind.Absolute))
		{
			return path;
		}
		return Path.GetFullPath(path);
	}
}
