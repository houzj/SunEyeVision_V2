using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop.KnownFolder;

[ComImport]
[Guid("4DF0C730-DF9D-4AE3-9153-AA6B82E9795A")]
internal class KnownFolderManager : IKnownFolderManager
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void FolderIdFromCsidl(int csidl, out Guid knownFolderID);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void FolderIdToCsidl([In][MarshalAs(UnmanagedType.LPStruct)] Guid id, out int csidl);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void GetFolderIds(out IntPtr folders, out uint count);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern HRESULT GetFolder([In][MarshalAs(UnmanagedType.LPStruct)] Guid id, [MarshalAs(UnmanagedType.Interface)] out IKnownFolder knownFolder);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void GetFolderByName(string canonicalName, [MarshalAs(UnmanagedType.Interface)] out IKnownFolder knownFolder);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void RegisterFolder([In][MarshalAs(UnmanagedType.LPStruct)] Guid knownFolderGuid, [In] ref KNOWNFOLDER_DEFINITION pKFD);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void UnregisterFolder([In][MarshalAs(UnmanagedType.LPStruct)] Guid knownFolderGuid);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void FindFolderFromPath([In][MarshalAs(UnmanagedType.LPWStr)] string path, [In] int mode, [MarshalAs(UnmanagedType.Interface)] out IKnownFolder knownFolder);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern HRESULT FindFolderFromIDList(IntPtr pidl, [MarshalAs(UnmanagedType.Interface)] out IKnownFolder knownFolder);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void Redirect();
}
