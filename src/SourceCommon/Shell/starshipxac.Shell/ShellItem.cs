using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell;

public sealed class ShellItem : IDisposable
{
	private bool disposed;

	internal IShellItem2 ShellItemInterface { get; private set; }

	internal PIDL PIDL { get; private set; }

	public bool IsLink { get; private set; }

	public bool IsFileSystem { get; private set; }

	public bool IsFolder { get; private set; }

	public bool IsStream => (GetAttributes(SFGAO.SFGAO_STREAM) & SFGAO.SFGAO_STREAM) != 0;

	internal ShellItem(IShellItem shellItem)
		: this((IShellItem2)shellItem)
	{
	}

	internal ShellItem(IShellItem2 shellItem2)
	{
		ShellItemInterface = shellItem2;
		PIDL = PIDL.FromShellItem(ShellItemInterface);
		try
		{
			uint attributes = GetAttributes(SFGAO.SFGAO_LINK | SFGAO.SFGAO_FILESYSTEM | SFGAO.SFGAO_FOLDER);
			IsLink = (attributes & SFGAO.SFGAO_LINK) != 0;
			IsFileSystem = (attributes & SFGAO.SFGAO_FILESYSTEM) != 0;
			IsFolder = (attributes & SFGAO.SFGAO_FOLDER) != 0;
		}
		catch
		{
			IsLink = false;
			IsFileSystem = false;
			IsFolder = false;
		}
	}

	~ShellItem()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			Marshal.FinalReleaseComObject(ShellItemInterface);
			ShellItemInterface = null;
			disposed = true;
		}
	}

	public static ShellItem FromParsingName(string parsingName)
	{
		HRESULT hRESULT = ShellNativeMethods.SHCreateItemFromParsingName(parsingName, IntPtr.Zero, ref ShellIIDGuid.IShellItem2, out IShellItem2 shellItem);
		if (shellItem == null || HRESULT.Failed(hRESULT))
		{
			throw new ShellException(ErrorMessages.ShellFactoryUnableToCreateItem, Marshal.GetExceptionForHR(hRESULT));
		}
		return new ShellItem(shellItem);
	}

	internal static ShellItem FromPIDL(PIDL pidl)
	{
		HRESULT hRESULT = ShellNativeMethods.SHCreateItemFromIDList(pidl, ref ShellIIDGuid.IShellItem2, out var ppv);
		if (HRESULT.Failed(hRESULT))
		{
			throw new ShellException(ErrorMessages.ShellFactoryUnableToCreateItem, Marshal.GetExceptionForHR(hRESULT));
		}
		return new ShellItem(ppv);
	}

	internal static ShellItem FromIdList(IntPtr idListPtr, ShellFolderItem parentFolder)
	{
		HRESULT hRESULT = ShellNativeMethods.SHCreateItemWithParent(IntPtr.Zero, parentFolder.ShellFolderInterface, idListPtr, ShellIIDGuid.IShellItem2, out var ppvItem);
		if (HRESULT.Failed(hRESULT))
		{
			throw new ShellException(ErrorMessages.ShellFactoryUnableToCreateItem, Marshal.GetExceptionForHR(hRESULT));
		}
		return new ShellItem((IShellItem2)ppvItem);
	}

	public string GetParsingName()
	{
		return GetParsingName(ShellItemInterface);
	}

	public string GetItemType()
	{
		return GetItemType(ShellItemInterface);
	}

	internal IShellFolder GetShellFolder()
	{
		Guid bhid = ShellBHID.BHID_SFObject;
		HRESULT hRESULT = ShellItemInterface.BindToHandler(IntPtr.Zero, ref bhid, ref ShellIIDGuid.IShellFolder, out var ppv);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppv as IShellFolder;
	}

	internal IStream GetStream()
	{
		Guid bhid = ShellBHID.BHID_Stream;
		HRESULT hRESULT = ShellItemInterface.BindToHandler(IntPtr.Zero, ref bhid, ref ShellIIDGuid.IStream, out var ppv);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return (IStream)ppv;
	}

	public string GetDisplayName()
	{
		return GetDisplayName(DisplayNameTypes.Default);
	}

	public string GetDisplayName(DisplayNameTypes displayNameType)
	{
		HRESULT displayName = ShellItemInterface.GetDisplayName((SIGDN)displayNameType, out var ppszName);
		if (HRESULT.Failed(displayName))
		{
			throw new ShellException(ErrorMessages.ShellItemCannotGetDisplayName, displayName);
		}
		return ppszName;
	}

	public ShellItem GetParent()
	{
		HRESULT parent = ShellItemInterface.GetParent(out var ppsi);
		if (parent == COMErrorCodes.MK_E_NOOBJECT)
		{
			return null;
		}
		if (HRESULT.Failed(parent))
		{
			throw ShellException.FromHRESULT(parent);
		}
		return new ShellItem((IShellItem2)ppsi);
	}

	private static string GetParsingName(IShellItem2 shellItem)
	{
		HRESULT displayName = shellItem.GetDisplayName(SIGDN.SIGDN_DESKTOPABSOLUTEPARSING, out var ppszName);
		if (HRESULT.Failed(displayName) && displayName != COMErrorCodes.E_INVALIDARG)
		{
			throw new ShellException(ErrorMessages.ShellHelperGetParsingNameFailed, displayName);
		}
		return ppszName;
	}

	private static string GetItemType(IShellItem2 shellItem)
	{
		PROPERTYKEY key = new PROPERTYKEY(new Guid("28636AA6-953D-11D2-B5D6-00C04FD918D0"), 11u);
		if (HRESULT.Failed(shellItem.GetString(ref key, out var ppsz)))
		{
			try
			{
				return Path.GetExtension(GetParsingName(shellItem));
			}
			catch (Exception)
			{
				return string.Empty;
			}
		}
		return ppsz;
	}

	private uint GetAttributes(uint mask = uint.MaxValue)
	{
		ShellItemInterface.GetAttributes(mask, out var psfgaoAttribs);
		return psfgaoAttribs;
	}

	internal object GetPropertyValue(ShellPropertyKey propertyKey)
	{
		PropVariant ppropvar = default;
		try
		{
			ShellItemInterface.GetProperty(ref propertyKey.PropertyKeyNative, out ppropvar);
			return ppropvar.GetValue();
		}
		finally
		{
			ppropvar.Clear();
		}
	}

	internal T GetPropertyValue<T>(ShellPropertyKey propertyKey)
	{
		PropVariant ppropvar = default;
		try
		{
			ShellItemInterface.GetProperty(ref propertyKey.PropertyKeyNative, out ppropvar);
			return ppropvar.GetValue<T>();
		}
		finally
		{
			ppropvar.Clear();
		}
	}
}
