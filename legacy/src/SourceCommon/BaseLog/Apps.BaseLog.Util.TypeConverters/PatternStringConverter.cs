using System;

namespace SunEyeVision.SourceCommon.BaseLog.Util.TypeConverters;

internal class PatternStringConverter : IConvertTo, IConvertFrom
{
	public bool CanConvertTo(Type targetType)
	{
		return typeof(string).IsAssignableFrom(targetType);
	}

	public object ConvertTo(object source, Type targetType)
	{
		if (source is PatternString patternString && CanConvertTo(targetType))
		{
			return patternString.Format();
		}
		throw ConversionNotSupportedException.Create(targetType, source);
	}

	public bool CanConvertFrom(Type sourceType)
	{
		return sourceType == typeof(string);
	}

	public object ConvertFrom(object source)
	{
		if (source is string pattern)
		{
			return new PatternString(pattern);
		}
		throw ConversionNotSupportedException.Create(typeof(PatternString), source);
	}
}
