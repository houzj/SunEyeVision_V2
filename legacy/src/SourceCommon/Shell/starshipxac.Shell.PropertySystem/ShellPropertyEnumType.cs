using SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem;

public class ShellPropertyEnumType
{
	private string displayText;

	private PROPENUMTYPE? enumType;

	private object minValue;

	private object setValue;

	private object enumerationValue;

	private IPropertyEnumType PropertyEnumTypeNative { get; set; }

	public string DisplayText
	{
		get
		{
			if (displayText == null)
			{
				PropertyEnumTypeNative.GetDisplayText(out displayText);
			}
			return displayText;
		}
	}

	internal PROPENUMTYPE EnumType
	{
		get
		{
			if (!enumType.HasValue)
			{
				PropertyEnumTypeNative.GetEnumType(out var penumtype);
				enumType = penumtype;
			}
			return enumType.Value;
		}
	}

	public object RangeMinValue
	{
		get
		{
			if (minValue == null)
			{
				PropVariant ppropvar = default;
				try
				{
					PropertyEnumTypeNative.GetRangeMinValue(out ppropvar);
					minValue = ppropvar.GetValue();
				}
				finally
				{
					ppropvar.Clear();
				}
			}
			return minValue;
		}
	}

	public object RangeSetValue
	{
		get
		{
			if (setValue == null)
			{
				PropVariant ppropvar = default;
				try
				{
					PropertyEnumTypeNative.GetRangeSetValue(out ppropvar);
					setValue = ppropvar.GetValue();
				}
				finally
				{
					ppropvar.Clear();
				}
			}
			return setValue;
		}
	}

	public object RangeValue
	{
		get
		{
			if (enumerationValue == null)
			{
				PropVariant ppropvar = default;
				try
				{
					PropertyEnumTypeNative.GetValue(out ppropvar);
					enumerationValue = ppropvar.GetValue();
				}
				finally
				{
					ppropvar.Clear();
				}
			}
			return enumerationValue;
		}
	}

	internal ShellPropertyEnumType(IPropertyEnumType propertyEnumTypeNative)
	{
		PropertyEnumTypeNative = propertyEnumTypeNative;
	}
}
