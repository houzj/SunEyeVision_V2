using System.Runtime.InteropServices;

namespace starshipxac.Windows.Shell.Dialogs.Interop;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
internal struct COMDLG_FILTERSPEC
{
	[MarshalAs(UnmanagedType.LPWStr)]
	internal string pszName;

	[MarshalAs(UnmanagedType.LPWStr)]
	internal string pszSpec;

	internal COMDLG_FILTERSPEC(string name, string spec)
	{
		pszName = name;
		pszSpec = spec;
	}
}
