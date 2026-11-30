using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

[ComImport]
[Guid("11E1FBF9-2D56-4A6B-8DB3-7CD193A471F2")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IPropertyEnumType
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetEnumType(out PROPENUMTYPE penumtype);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetValue(out PropVariant ppropvar);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetRangeMinValue(out PropVariant ppropvar);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetRangeSetValue(out PropVariant ppropvar);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetDisplayText([MarshalAs(UnmanagedType.LPWStr)] out string ppszDisplay);
}
