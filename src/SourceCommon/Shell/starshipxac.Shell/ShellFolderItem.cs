using System;
using System.IO;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell;

public sealed class ShellFolderItem : IDisposable
{
	private bool disposed;

	internal IShellFolder ShellFolderInterface { get; private set; }

	private ShellFolderItem(IShellFolder shellFolderInterface)
	{
		ShellFolderInterface = shellFolderInterface;
	}

	~ShellFolderItem()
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
			Marshal.ReleaseComObject(ShellFolderInterface);
			ShellFolderInterface = null;
			disposed = true;
		}
	}

	public static ShellFolderItem FromShellItem(ShellItem shellItem)
	{
		Guid bhid = ShellBHID.BHID_SFObject;
		HRESULT hRESULT = shellItem.ShellItemInterface.BindToHandler(IntPtr.Zero, ref bhid, ref ShellIIDGuid.IShellFolder, out var ppv);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return new ShellFolderItem(ppv as IShellFolder);
	}

	internal IEnumIDList EnumObjects(SHCONTF options)
	{
		HRESULT hRESULT = ShellFolderInterface.EnumObjects(IntPtr.Zero, options, out var ppenumIDList);
		if (hRESULT == COMErrorCodes.Cancelled)
		{
			Exception exceptionForHR = Marshal.GetExceptionForHR(hRESULT);
			throw new DirectoryNotFoundException(exceptionForHR.Message, exceptionForHR);
		}
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppenumIDList;
	}

	public IntPtr GetUIObjectOf(IntPtr pidl, string shellIID)
	{
		IntPtr[] array = new IntPtr[1] { pidl };
		Guid riid = new Guid(shellIID);
		ShellFolderInterface.GetUIObjectOf(IntPtr.Zero, (uint)array.Length, array, ref riid, IntPtr.Zero, out var ppv);
		return ppv;
	}

	public IntPtr ParseDisplayName(string displayName)
	{
		uint pchEaten = 0u;
		uint pdwAttributes = 0u;
		ShellFolderInterface.ParseDisplayName(IntPtr.Zero, IntPtr.Zero, displayName, ref pchEaten, out var ppidl, ref pdwAttributes);
		return ppidl;
	}
}
