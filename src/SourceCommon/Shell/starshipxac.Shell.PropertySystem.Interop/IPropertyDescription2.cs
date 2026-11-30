using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.Search.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

[ComImport]
[Guid("57D2EDED-5062-400E-B107-5DAE79FE57A6")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IPropertyDescription2 : IPropertyDescription
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetPropertyKey(out PROPERTYKEY pkey);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetCanonicalName([MarshalAs(UnmanagedType.LPWStr)] out string ppszName);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetPropertyType(out VarEnum pvartype);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] out string ppszName);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetEditInvitation([MarshalAs(UnmanagedType.LPWStr)] out string ppszInvite);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetTypeFlags([In] PROPDESC_TYPE_FLAGS mask, out PROPDESC_TYPE_FLAGS ppdtFlags);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetViewFlags(out PROPDESC_VIEW_FLAGS ppdvFlags);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetDefaultColumnWidth(out uint pcxChars);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetDisplayType(out PROPDESC_DISPLAYTYPE pdisplaytype);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetColumnState(out uint pcsFlags);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetGroupingRange(out PROPDESC_GROUPING_RANGE pgr);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetRelativeDescriptionType(out PROPDESC_RELATIVEDESCRIPTION_TYPE prdt);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetRelativeDescription([In] PropVariant propvar1, [In] PropVariant propvar2, [MarshalAs(UnmanagedType.LPWStr)] out string ppszDesc1, [MarshalAs(UnmanagedType.LPWStr)] out string ppszDesc2);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetSortDescription(out PROPDESC_SORTDESCRIPTION psd);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetSortDescriptionLabel([In] int fDescending, [MarshalAs(UnmanagedType.LPWStr)] out string ppszDescription);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetAggregationType(out PROPDESC_AGGREGATION_TYPE paggtype);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetConditionType(out PROPDESC_CONDITION_TYPE pcontype, out CONDITION_OPERATION popDefault);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetEnumTypeList([In] ref Guid riid, out IntPtr ppv);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void CoerceToCanonicalValue([In][Out] PropVariant ppropvar);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void FormatForDisplay([In] PropVariant propvar, [In] ref PROPDESC_FORMAT_FLAGS pdfFlags, [MarshalAs(UnmanagedType.LPWStr)] out string ppszDisplay);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new HRESULT IsValueCanonical([In] PropVariant propvar);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetImageReferenceForValue([In] ref PropVariant propvar, [MarshalAs(UnmanagedType.LPWStr)] out string ppszImageRes);
}
