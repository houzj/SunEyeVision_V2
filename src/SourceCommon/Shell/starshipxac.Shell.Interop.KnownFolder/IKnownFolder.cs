using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop.KnownFolder;

[ComImport]
[Guid("3AA7AF7E-9B36-420c-A8E3-F77D4674A488")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IKnownFolder
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	Guid GetId();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	KF_CATEGORY GetCategory();

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetShellItem([In] int i, ref Guid interfaceGuid, [MarshalAs(UnmanagedType.Interface)] out IShellItem2 shellItem);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.LPWStr)]
	string GetPath([In] int option);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SetPath([In] int i, [In] string path);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetIDList([In] int i, out IntPtr itemIdentifierListPointer);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	Guid GetFolderType();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	KF_REDIRECTION_CAPABILITIES GetRedirectionCapabilities();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetFolderDefinition([MarshalAs(UnmanagedType.Struct)] out KNOWNFOLDER_DEFINITION definition);
}
