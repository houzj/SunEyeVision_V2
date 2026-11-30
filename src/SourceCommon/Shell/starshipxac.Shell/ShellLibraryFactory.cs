using System;
using System.IO;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.Interop.Library;

namespace SunEyeVision.SourceCommon.Shell.Shell;

public static class ShellLibraryFactory
{
	internal static readonly Guid FOLDERID_Libraries = new Guid("1B3EA5DC-B587-4786-B4EF-BD1DC332AEAE");

	internal static readonly string FileExtension = ".library-ms";

	public static ShellLibrary CreateLibrary(string libraryName, bool overwrite)
	{
		IShellLibraryNative shellLibraryNative = CreateShellLibraryNativeInterface();
		Guid kfidToSaveIn = FOLDERID_Libraries;
		LIBRARYSAVEFLAGS librarySaveOptions = GetLibrarySaveOptions(overwrite);
		shellLibraryNative.SaveInKnownFolder(ref kfidToSaveIn, libraryName, librarySaveOptions, out var savedTo);
		return new ShellLibrary(new ShellItem(savedTo), shellLibraryNative, libraryName);
	}

	public static ShellLibrary Create(string libraryName, ShellKnownFolder sourceKnownFolder, bool overwrite)
	{
		IShellLibraryNative shellLibraryNative = CreateShellLibraryNativeInterface();
		Guid kfidToSaveIn = sourceKnownFolder.FolderId;
		LIBRARYSAVEFLAGS librarySaveOptions = GetLibrarySaveOptions(overwrite);
		shellLibraryNative.SaveInKnownFolder(ref kfidToSaveIn, libraryName, librarySaveOptions, out var savedTo);
		return new ShellLibrary(new ShellItem(savedTo), shellLibraryNative, libraryName);
	}

	public static ShellLibrary Create(string libraryName, string sourcePath, bool overwrite)
	{
		if (!Directory.Exists(sourcePath))
		{
			throw new DirectoryNotFoundException(ErrorMessages.ShellLibraryFolderNotFound);
		}
		Guid riid = new Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe");
		LIBRARYSAVEFLAGS librarySaveOptions = GetLibrarySaveOptions(overwrite);
		ShellNativeMethods.SHCreateItemFromParsingName(sourcePath, IntPtr.Zero, ref riid, out IShellItem shellItem);
		IShellLibraryNative shellLibraryNative = CreateShellLibraryNativeInterface();
		shellLibraryNative.Save(shellItem, libraryName, librarySaveOptions, out var savedTo);
		return new ShellLibrary(new ShellItem(savedTo), shellLibraryNative, libraryName);
	}

	public static ShellLibrary Load(string libraryName, bool isReadOnly = true)
	{
		string path = Path.Combine(ShellKnownFolders.Libraries.Path, libraryName + FileExtension);
		Guid riid = new Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe");
		HRESULT hRESULT = ShellNativeMethods.SHCreateItemFromParsingName(path, IntPtr.Zero, ref riid, out IShellItem shellItem);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		IShellLibraryNative shellLibraryNative = CreateShellLibraryNativeInterface();
		uint grfMode = ((!isReadOnly) ? 2u : 0u);
		shellLibraryNative.LoadLibraryFromItem(shellItem, grfMode);
		return new ShellLibrary(new ShellItem((IShellItem2)shellItem), shellLibraryNative, libraryName);
	}

	public static ShellLibrary Load(ShellKnownFolder sourceKnownFolder, bool isReadOnly = true)
	{
		IShellItem2 shellItemInterface = sourceKnownFolder.ShellItem.ShellItemInterface;
		IShellLibraryNative shellLibraryNative = CreateShellLibraryNativeInterface();
		try
		{
			Guid knownfidLibrary = sourceKnownFolder.FolderId;
			uint grfMode = ((!isReadOnly) ? 2u : 0u);
			shellLibraryNative.LoadLibraryFromKnownFolder(ref knownfidLibrary, grfMode);
		}
		catch (Exception innerException)
		{
			throw new ArgumentException(ErrorMessages.ShellLibraryInvalidLibrary, innerException);
		}
		ShellItem shellItem = new ShellItem(shellItemInterface);
		string displayName = shellItem.GetDisplayName();
		return new ShellLibrary(shellItem, shellLibraryNative, displayName);
	}

	public static ShellLibrary Load(string libraryName, string sourcePath, bool isReadOnly = true)
	{
		string path = Path.Combine(sourcePath, libraryName + FileExtension);
		IShellLibraryNative shellLibraryNative = CreateShellLibraryNativeInterface();
		IShellItem2 shellItemInterface = ShellFactory.FromFilePath(path).ShellItem.ShellItemInterface;
		uint grfMode = ((!isReadOnly) ? 2u : 0u);
		shellLibraryNative.LoadLibraryFromItem(shellItemInterface, grfMode);
		return new ShellLibrary(new ShellItem(shellItemInterface), shellLibraryNative, libraryName);
	}

	internal static ShellLibrary FromShellItem(ShellItem shellItem, bool isReadOnly)
	{
		IShellLibraryNative shellLibraryNative = CreateShellLibraryNativeInterface();
		uint grfMode = ((!isReadOnly) ? 2u : 0u);
		shellLibraryNative.LoadLibraryFromItem(shellItem.ShellItemInterface, grfMode);
		string displayName = shellItem.GetDisplayName();
		return new ShellLibrary(shellItem, shellLibraryNative, displayName);
	}

	private static IShellLibraryNative CreateShellLibraryNativeInterface()
	{
		return (IShellLibraryNative)new ShellLibraryCoClass();
	}

	private static LIBRARYSAVEFLAGS GetLibrarySaveOptions(bool overwrite)
	{
		if (!overwrite)
		{
			return LIBRARYSAVEFLAGS.LSF_FAILIFTHERE;
		}
		return LIBRARYSAVEFLAGS.LSF_OVERRIDEEXISTING;
	}
}
