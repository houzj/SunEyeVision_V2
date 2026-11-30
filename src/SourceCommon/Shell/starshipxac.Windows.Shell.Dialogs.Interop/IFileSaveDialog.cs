using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Interop;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Interop;

[ComImport]
[Guid("84bccd23-5fde-4cdb-aea4-af64b83d78ab")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IFileSaveDialog : IFileDialog2, IFileDialog, IModalWindow
{
	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new int Show([In] IntPtr parent);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SetFileTypes([In] uint cFileTypes, [In] ref COMDLG_FILTERSPEC rgFilterSpec);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetFileTypeIndex([In] uint iFileType);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetFileTypeIndex(out uint piFileType);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void Advise([In][MarshalAs(UnmanagedType.Interface)] IFileDialogEvents pfde, out uint pdwCookie);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void Unadvise([In] uint dwCookie);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetOptions([In] FILEOPENDIALOGOPTIONS fos);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetOptions(out FILEOPENDIALOGOPTIONS pfos);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetDefaultFolder([In][MarshalAs(UnmanagedType.Interface)] IShellItem psi);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetFolder([In][MarshalAs(UnmanagedType.Interface)] IShellItem psi);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetFolder([MarshalAs(UnmanagedType.Interface)] out IShellItem ppsi);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetCurrentSelection([MarshalAs(UnmanagedType.Interface)] out IShellItem ppsi);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetFileName([In][MarshalAs(UnmanagedType.LPWStr)] string pszName);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetFileName([MarshalAs(UnmanagedType.LPWStr)] out string pszName);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetTitle([In][MarshalAs(UnmanagedType.LPWStr)] string pszTitle);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetOkButtonLabel([In][MarshalAs(UnmanagedType.LPWStr)] string pszText);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetFileNameLabel([In][MarshalAs(UnmanagedType.LPWStr)] string pszLabel);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetResult([MarshalAs(UnmanagedType.Interface)] out IShellItem ppsi);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void AddPlace([In][MarshalAs(UnmanagedType.Interface)] IShellItem psi, FDAP fdap);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetDefaultExtension([In][MarshalAs(UnmanagedType.LPWStr)] string pszDefaultExtension);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void Close([MarshalAs(UnmanagedType.Error)] int hr);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetClientGuid([In] ref Guid guid);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void ClearClientData();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetFilter([MarshalAs(UnmanagedType.Interface)] IntPtr pFilter);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SetSaveAsItem([In][MarshalAs(UnmanagedType.Interface)] IShellItem psi);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SetProperties([In][MarshalAs(UnmanagedType.Interface)] IntPtr pStore);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	int SetCollectedProperties([In] IPropertyDescriptionList pList, [In] bool fAppendDefault);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetProperties(out IPropertyStore ppStore);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void ApplyProperties([In][MarshalAs(UnmanagedType.Interface)] IShellItem psi, [In][MarshalAs(UnmanagedType.Interface)] IntPtr pStore, [In][ComAliasName("ShellObjects.wireHWND")] ref IntPtr hwnd, [In][MarshalAs(UnmanagedType.Interface)] IntPtr pSink);
}
