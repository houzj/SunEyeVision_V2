using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.Search.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

[ComImport]
[Guid("6F79D558-3E96-4549-A1D1-7D75D2288814")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IPropertyDescription
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetPropertyKey(out PROPERTYKEY pkey);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetCanonicalName([MarshalAs(UnmanagedType.LPWStr)] out string ppszName);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetPropertyType(out VARENUM pvartype);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetDisplayName(out IntPtr ppszName);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetEditInvitation(out IntPtr ppszInvite);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetTypeFlags([In] PROPDESC_TYPE_FLAGS mask, out PROPDESC_TYPE_FLAGS ppdtFlags);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetViewFlags(out PROPDESC_VIEW_FLAGS ppdvFlags);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetDefaultColumnWidth(out uint pcxChars);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetDisplayType(out PROPDESC_DISPLAYTYPE pdisplaytype);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetColumnState(out SHCOLSTATE pcsFlags);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetGroupingRange(out PROPDESC_GROUPING_RANGE pgr);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetRelativeDescriptionType(out PROPDESC_RELATIVEDESCRIPTION_TYPE prdt);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetRelativeDescription([In] PropVariant propvar1, [In] PropVariant propvar2, [MarshalAs(UnmanagedType.LPWStr)] out string ppszDesc1, [MarshalAs(UnmanagedType.LPWStr)] out string ppszDesc2);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetSortDescription(out PROPDESC_SORTDESCRIPTION psd);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetSortDescriptionLabel([In] bool fDescending, out IntPtr ppszDescription);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetAggregationType(out PROPDESC_AGGREGATION_TYPE paggtype);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetConditionType(out PROPDESC_CONDITION_TYPE pcontype, out CONDITION_OPERATION popDefault);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT GetEnumTypeList([In] ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out IPropertyEnumTypeList ppv);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void CoerceToCanonicalValue([In][Out] PropVariant propvar);

	[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT FormatForDisplay([In] ref PropVariant propvar, [In] ref PROPDESC_FORMAT_FLAGS pdfFlags, [MarshalAs(UnmanagedType.LPWStr)] out string ppszDisplay);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	HRESULT IsValueCanonical([In] PropVariant propvar);
}
