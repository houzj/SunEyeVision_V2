using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Internal;
using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem;

public class ShellPropertyDescription : IDisposable
{
	private bool disposed;

	private IPropertyDescription propertyDescriptionNative;

	private string canonicalName;

	private PROPERTYKEY propertyKey;

	private string displayName;

	private string editInvitation;

	private VARENUM? varEnumType;

	private PropertyDisplayTypes? displayType;

	private PropertyAggregationTypes? aggregationTypes;

	private uint? defaultColumWidth;

	private PropertyTypeFlags? propertyTypeFlags;

	private PropertyViewFlags? propertyViewFlags;

	private Type valueType;

	private ReadOnlyCollection<ShellPropertyEnumType> propertyEnumTypes;

	private PropertyColumnStates? columnState;

	private PropertyConditionTypes? conditionType;

	private PropertyConditionOperations? conditionOperation;

	private PropertyGroupingRange? groupingRange;

	private PropertySortDescription? sortDescription;

	private IPropertyDescription PropertyDescriptionNative => propertyDescriptionNative;

	public string CanonicalName
	{
		get
		{
			if (canonicalName == null)
			{
				PropertySystemNativeMethods.PSGetNameFromPropertyKey(ref propertyKey, out canonicalName);
			}
			return canonicalName ?? string.Empty;
		}
	}

	public string DisplayName
	{
		get
		{
			if (PropertyDescriptionNative != null && displayName == null && HRESULT.Succeeded(PropertyDescriptionNative.GetDisplayName(out var ppszName)) && ppszName != IntPtr.Zero)
			{
				displayName = Marshal.PtrToStringUni(ppszName);
				Marshal.FreeCoTaskMem(ppszName);
			}
			return displayName;
		}
	}

	public string EditInvitation
	{
		get
		{
			if (PropertyDescriptionNative != null && editInvitation == null && HRESULT.Succeeded(PropertyDescriptionNative.GetEditInvitation(out var ppszInvite)) && ppszInvite != IntPtr.Zero)
			{
				editInvitation = Marshal.PtrToStringUni(ppszInvite);
				Marshal.FreeCoTaskMem(ppszInvite);
			}
			return editInvitation;
		}
	}

	public VARENUM VarEnumType
	{
		get
		{
			if (PropertyDescriptionNative != null && !varEnumType.HasValue && HRESULT.Succeeded(PropertyDescriptionNative.GetPropertyType(out var pvartype)))
			{
				varEnumType = pvartype;
			}
			return varEnumType ?? VARENUM.VT_EMPTY;
		}
	}

	public Type ValueType
	{
		get
		{
			if (valueType == null)
			{
				valueType = ShellPropertyFactory.VarEnumToSystemType(VarEnumType);
			}
			return valueType;
		}
	}

	public PropertyDisplayTypes DisplayType
	{
		get
		{
			if (PropertyDescriptionNative != null && !displayType.HasValue && HRESULT.Succeeded(PropertyDescriptionNative.GetDisplayType(out var pdisplaytype)))
			{
				displayType = (PropertyDisplayTypes)pdisplaytype;
			}
			return displayType ?? PropertyDisplayTypes.String;
		}
	}

	public uint DefaultColumWidth
	{
		get
		{
			if (PropertyDescriptionNative != null && !defaultColumWidth.HasValue && HRESULT.Succeeded(PropertyDescriptionNative.GetDefaultColumnWidth(out var pcxChars)))
			{
				defaultColumWidth = pcxChars;
			}
			return defaultColumWidth ?? 0;
		}
	}

	public PropertyAggregationTypes AggregationTypes
	{
		get
		{
			if (PropertyDescriptionNative != null && !aggregationTypes.HasValue && HRESULT.Succeeded(PropertyDescriptionNative.GetAggregationType(out var paggtype)))
			{
				aggregationTypes = (PropertyAggregationTypes)paggtype;
			}
			return aggregationTypes ?? PropertyAggregationTypes.Default;
		}
	}

	public ReadOnlyCollection<ShellPropertyEnumType> PropertyEnumTypes
	{
		get
		{
			if (PropertyDescriptionNative != null && propertyEnumTypes == null)
			{
				List<ShellPropertyEnumType> list = new List<ShellPropertyEnumType>();
				Guid riid = new Guid("A99400F4-3D84-4557-94BA-1242FB2CC9A6");
				HRESULT enumTypeList = PropertyDescriptionNative.GetEnumTypeList(ref riid, out var ppv);
				if (ppv != null && HRESULT.Succeeded(enumTypeList))
				{
					ppv.GetCount(out var pctypes);
					riid = new Guid("11E1FBF9-2D56-4A6B-8DB3-7CD193A471F2");
					for (uint num = 0u; num < pctypes; num++)
					{
						ppv.GetAt(num, ref riid, out var ppv2);
						list.Add(new ShellPropertyEnumType(ppv2));
					}
				}
				propertyEnumTypes = new ReadOnlyCollection<ShellPropertyEnumType>(list);
			}
			return propertyEnumTypes;
		}
	}

	public PropertyColumnStates ColumnState
	{
		get
		{
			if (PropertyDescriptionNative != null && !columnState.HasValue && HRESULT.Succeeded(PropertyDescriptionNative.GetColumnState(out var pcsFlags)))
			{
				columnState = (PropertyColumnStates)pcsFlags;
			}
			return columnState ?? PropertyColumnStates.Default;
		}
	}

	public PropertyConditionTypes ConditionType
	{
		get
		{
			if (PropertyDescriptionNative != null && !conditionType.HasValue && HRESULT.Succeeded(PropertyDescriptionNative.GetConditionType(out var pcontype, out var popDefault)))
			{
				conditionOperation = (PropertyConditionOperations)popDefault;
				conditionType = (PropertyConditionTypes)pcontype;
			}
			return conditionType ?? PropertyConditionTypes.None;
		}
	}

	public PropertyConditionOperations ConditionOperation
	{
		get
		{
			if (PropertyDescriptionNative != null && !conditionOperation.HasValue && HRESULT.Succeeded(PropertyDescriptionNative.GetConditionType(out var pcontype, out var popDefault)))
			{
				conditionOperation = (PropertyConditionOperations)popDefault;
				conditionType = (PropertyConditionTypes)pcontype;
			}
			return conditionOperation ?? PropertyConditionOperations.Implicit;
		}
	}

	public PropertyGroupingRange GroupingRange
	{
		get
		{
			if (PropertyDescriptionNative != null && !groupingRange.HasValue && HRESULT.Succeeded(PropertyDescriptionNative.GetGroupingRange(out var pgr)))
			{
				groupingRange = (PropertyGroupingRange)pgr;
			}
			return groupingRange ?? PropertyGroupingRange.Discrete;
		}
	}

	public PropertySortDescription SortDescription
	{
		get
		{
			if (PropertyDescriptionNative != null && !sortDescription.HasValue && HRESULT.Succeeded(PropertyDescriptionNative.GetSortDescription(out var psd)))
			{
				sortDescription = (PropertySortDescription)psd;
			}
			return sortDescription ?? PropertySortDescription.General;
		}
	}

	public PropertyTypeFlags TypeFlags
	{
		get
		{
			if (PropertyDescriptionNative != null && !propertyTypeFlags.HasValue)
			{
				HRESULT typeFlags = PropertyDescriptionNative.GetTypeFlags(PROPDESC_TYPE_FLAGS.PDTF_MASK_ALL, out var ppdtFlags);
				propertyTypeFlags = (PropertyTypeFlags)(HRESULT.Succeeded(typeFlags) ? ppdtFlags : PROPDESC_TYPE_FLAGS.PDTF_DEFAULT);
			}
			return propertyTypeFlags ?? PropertyTypeFlags.Default;
		}
	}

	public PropertyViewFlags ViewFlags
	{
		get
		{
			if (PropertyDescriptionNative != null && !propertyViewFlags.HasValue)
			{
				HRESULT viewFlags = PropertyDescriptionNative.GetViewFlags(out var ppdvFlags);
				propertyViewFlags = (PropertyViewFlags)(HRESULT.Succeeded(viewFlags) ? ppdvFlags : PROPDESC_VIEW_FLAGS.PDVF_DEFAULT);
			}
			return propertyViewFlags ?? PropertyViewFlags.Default;
		}
	}

	public bool HasSystemDescription => PropertyDescriptionNative != null;

	internal ShellPropertyDescription(PROPERTYKEY propertyKey)
	{
		this.propertyKey = propertyKey;
		Guid riid = new Guid("6F79D558-3E96-4549-A1D1-7D75D2288814");
		HRESULT hRESULT = PropertySystemNativeMethods.PSGetPropertyDescription(ref this.propertyKey, ref riid, out propertyDescriptionNative);
		if (HRESULT.Failed(hRESULT))
		{
			throw new ShellException(string.Format(ErrorMessages.ShellPropertyDescriptionError, propertyKey), hRESULT);
		}
	}

	~ShellPropertyDescription()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (propertyDescriptionNative != null)
			{
				Marshal.ReleaseComObject(propertyDescriptionNative);
				propertyDescriptionNative = null;
			}
			disposed = true;
		}
	}

	public string GetSortDescriptionLabel(bool descending)
	{
		string result = string.Empty;
		if (PropertyDescriptionNative != null && HRESULT.Succeeded(PropertyDescriptionNative.GetSortDescriptionLabel(descending, out var ppszDescription)) && ppszDescription != IntPtr.Zero)
		{
			result = Marshal.PtrToStringUni(ppszDescription);
			Marshal.FreeCoTaskMem(ppszDescription);
		}
		return result;
	}

	internal string GetDisplayText(ref PropVariant propVariant, PropertyDescriptionFormatFlags formatFlags)
	{
		string ppszDisplay = string.Empty;
		if (PropertyDescriptionNative != null)
		{
			PROPDESC_FORMAT_FLAGS pdfFlags = (PROPDESC_FORMAT_FLAGS)formatFlags;
			if (HRESULT.Failed(PropertyDescriptionNative.FormatForDisplay(ref propVariant, ref pdfFlags, out ppszDisplay)))
			{
				ppszDisplay = string.Empty;
			}
		}
		return ppszDisplay;
	}

	internal bool TryGetDisplayText(ref PropVariant propVariant, PropertyDescriptionFormatFlags formatFlags, out string result)
	{
		if (PropertyDescriptionNative == null)
		{
			result = null;
			return false;
		}
		PROPDESC_FORMAT_FLAGS pdfFlags = (PROPDESC_FORMAT_FLAGS)formatFlags;
		if (HRESULT.Failed(PropertyDescriptionNative.FormatForDisplay(ref propVariant, ref pdfFlags, out result)))
		{
			result = null;
			return false;
		}
		return true;
	}

	internal string GetImageReferencePath(ref PropVariant propVariant)
	{
		string ppszImageRes = null;
		if (PropertyDescriptionNative is IPropertyDescription2)
		{
			((IPropertyDescription2)PropertyDescriptionNative).GetImageReferenceForValue(ref propVariant, out ppszImageRes);
		}
		return ppszImageRes;
	}
}
