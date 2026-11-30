using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop;

[ComImport]
[Guid("7E9FB0D3-919F-4307-AB2E-9B1860310C93")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IShellItem2 : IShellItem
{
	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new HRESULT BindToHandler([In] IntPtr pbc, [In] ref Guid bhid, [In] ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out object ppv);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new HRESULT GetParent([MarshalAs(UnmanagedType.Interface)] out IShellItem ppsi);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new HRESULT GetDisplayName([In] SIGDN sigdnName, [MarshalAs(UnmanagedType.LPWStr)] out string ppszName);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new HRESULT GetAttributes([In] uint sfgaoMask, out uint psfgaoAttribs);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new HRESULT Compare([In][MarshalAs(UnmanagedType.Interface)] IShellItem psi, [In] SICHINTF hint, out int piOrder);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetPropertyStore([In] GETPROPERTYSTOREFLAGS flags, [In] ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out IPropertyStore ppv);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetPropertyStoreWithCreateObject([In] GETPROPERTYSTOREFLAGS flags, [In][MarshalAs(UnmanagedType.IUnknown)] object punkCreateObject, [In] ref Guid riid, out IntPtr ppv);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetPropertyStoreForKeys([In] ref PROPERTYKEY rgKeys, [In] uint cKeys, [In] GETPROPERTYSTOREFLAGS flags, [In] ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out IPropertyStore ppv);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetPropertyDescriptionList([In] ref PROPERTYKEY keyType, [In] ref Guid riid, out IntPtr ppv);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT Update([In][MarshalAs(UnmanagedType.Interface)] IBindCtx pbc);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetProperty([In] ref PROPERTYKEY key, out PropVariant ppropvar);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetCLSID([In] ref PROPERTYKEY key, out Guid pclsid);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetFileTime([In] ref PROPERTYKEY key, out System.Runtime.InteropServices.ComTypes.FILETIME pft);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetInt32([In] ref PROPERTYKEY key, out int pi);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetString([In] ref PROPERTYKEY key, [MarshalAs(UnmanagedType.LPWStr)] out string ppsz);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetUInt32([In] ref PROPERTYKEY key, out uint pui);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetUInt64([In] ref PROPERTYKEY key, out ulong pull);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetBool([In] ref PROPERTYKEY key, out int pf);
}
