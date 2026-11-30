using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using SunEyeVision.SourceCommon.Shell.Shell.Interop.KnownFolder;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop;

internal static class ShellNativeMethods
{
	internal static readonly HRESULT InPlaceStringTruncated = (HRESULT)262560;

	internal static void FreeKnownFolderDefinitionFields(ref KNOWNFOLDER_DEFINITION pKFD)
	{
		Marshal.FreeCoTaskMem(pKFD.pszName);
		Marshal.FreeCoTaskMem(pKFD.pszDescription);
		Marshal.FreeCoTaskMem(pKFD.pszRelativePath);
		Marshal.FreeCoTaskMem(pKFD.pszParsingName);
		Marshal.FreeCoTaskMem(pKFD.pszTooltip);
		Marshal.FreeCoTaskMem(pKFD.pszLocalizedName);
		Marshal.FreeCoTaskMem(pKFD.pszIcon);
		Marshal.FreeCoTaskMem(pKFD.pszSecurity);
	}

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	internal static extern uint ExtractIconEx(string szFileName, int nIconIndex, IntPtr[] phiconLarge, IntPtr[] phiconSmall, uint nIcons);

	internal static uint ExtractIconEx_GetCount(string szFileName)
	{
		return ExtractIconEx(szFileName, -1, null, null, 0u);
	}

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern uint ILGetSize(IntPtr pidl);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern PIDL ILFindLastID(PIDL pidl);

	[DllImport("shell32.dll")]
	internal static extern void ILFree(IntPtr pidl);

	[DllImport("shell32.dll", ExactSpelling = true, PreserveSig = false)]
	internal static extern void SHBindToParent([In][MarshalAs(UnmanagedType.LPStruct)] ITEMIDLIST pidl, [In][MarshalAs(UnmanagedType.LPStruct)] Guid riid, [MarshalAs(UnmanagedType.Interface)] out object ppv, IntPtr ppidlLast);

	[DllImport("shell32.dll", ExactSpelling = true, PreserveSig = false)]
	internal static extern void SHBindToParent([In][MarshalAs(UnmanagedType.Struct)] PIDL pidl, [In][MarshalAs(UnmanagedType.LPStruct)] Guid riid, [MarshalAs(UnmanagedType.Interface)] out IShellFolder pParentShellFolder, IntPtr ppidlLast = default(IntPtr));

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT SHCreateShellItem(IntPtr pidlParent, [In][MarshalAs(UnmanagedType.Interface)] IShellFolder psfParent, IntPtr pidl, [MarshalAs(UnmanagedType.Interface)] out IShellItem ppsi);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT SHCreateShellItemArrayFromDataObject(IDataObject pdo, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out IShellItemArray iShellItemArray);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT SHCreateItemFromParsingName([MarshalAs(UnmanagedType.LPWStr)] string path, IntPtr pbc, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out IShellItem2 shellItem);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT SHCreateItemFromParsingName([MarshalAs(UnmanagedType.LPWStr)] string path, IntPtr pbc, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out IShellItem shellItem);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT SHCreateItemFromIDList(IntPtr pidl, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out IShellItem2 ppv);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT SHParseDisplayName([MarshalAs(UnmanagedType.LPWStr)] string pszName, IntPtr pbc, out IntPtr ppidl, uint sfgaoIn, out uint psfgaoOut);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT SHGetIDListFromObject(IntPtr iUnknown, out IntPtr ppidl);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT SHGetDesktopFolder([MarshalAs(UnmanagedType.Interface)] out IShellFolder ppshf);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT SHCreateItemWithParent(IntPtr pidParent, [In][MarshalAs(UnmanagedType.Interface)] IShellFolder psfParent, [In] IntPtr pidl, [In][MarshalAs(UnmanagedType.LPStruct)] Guid riid, [MarshalAs(UnmanagedType.Interface)] out IShellItem ppvItem);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHGetPathFromIDListW")]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool SHGetPathFromIDList(IntPtr pidl, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszPath);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHGetFileInfoW", SetLastError = true)]
	internal static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes, ref SHFILEINFO psfi, uint cbFileInfo, uint uFlags);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHGetFileInfoW", SetLastError = true)]
	internal static extern IntPtr SHGetFileInfo(PIDL pidl, uint dwFileAttributes, ref SHFILEINFO psfi, uint cbFileInfo, uint uFlags);

	internal static IntPtr SHGetFileInfo(PIDL pidl, uint dwFileAttributes, ref SHFILEINFO psfi, uint uFlags)
	{
		uint cbFileInfo = (uint)Marshal.SizeOf(psfi);
		return SHGetFileInfo(pidl, dwFileAttributes, ref psfi, cbFileInfo, uFlags);
	}
}
