using System;
using System.Runtime.InteropServices;
using System.Text;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop;

internal static class ShellLightwaightNativeMethods
{
	[DllImport("shlwapi.dll", BestFitMapping = false, CharSet = CharSet.Unicode, ExactSpelling = true, ThrowOnUnmappableChar = true)]
	internal static extern int SHLoadIndirectString(string pszSource, StringBuilder pszOutBuf, int cchOutBuf, IntPtr ppvReserved);

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	internal static extern int StrCmpLogicalW(string x, string y);

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
	internal static extern HRESULT StrFormatByteSizeEx(ulong ull, SFBS_FLAGS flags, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszBuf, int cchBuf);

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool PathCompactPathEx([MarshalAs(UnmanagedType.LPTStr)] StringBuilder pszOut, [MarshalAs(UnmanagedType.LPTStr)] string pszSrc, int cchMax, uint dwFlags);

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern int PathParseIconLocation([MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszIconFile);

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
	internal static extern void IUnknown_AtomicRelease([In][Out] ref IntPtr ppunk);

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
	internal static extern HRESULT IUnknown_GetWindow([In][MarshalAs(UnmanagedType.IUnknown)] object punk, out IntPtr phwnd);

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
	internal static extern HRESULT IUnknown_QueryService([In][MarshalAs(UnmanagedType.IUnknown)] object punk, [In] Guid guidService, [In] Guid riid, out IntPtr ppvOut);

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
	internal static extern void IUnknown_Set([In][Out][MarshalAs(UnmanagedType.IUnknown)] ref object ppunk, [In][MarshalAs(UnmanagedType.IUnknown)] object punk);

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT IUnknown_SetSite([In][MarshalAs(UnmanagedType.IUnknown)] object punk, [In][MarshalAs(UnmanagedType.IUnknown)] object punkSite);
}
