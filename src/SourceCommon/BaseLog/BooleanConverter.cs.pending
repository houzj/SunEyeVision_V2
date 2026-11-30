using System;

namespace SunEyeVision.SourceCommon.BaseLog.Util.TypeConverters;

internal class BooleanConverter : IConvertFrom
{
	public bool CanConvertFrom(Type sourceType)
	{
		return sourceType == typeof(string);
	}

	public object ConvertFrom(object source)
	{
		if (source is string value)
		{
			return bool.Parse(value);
		}
		throw ConversionNotSupportedException.Create(typeof(bool), source);
	}
}
