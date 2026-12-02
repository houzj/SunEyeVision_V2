using System;
using SunEyeVision.BaseLog.Layout;

namespace SunEyeVision.BaseLog.Util.TypeConverters;

internal class PatternLayoutConverter : IConvertFrom
{
	public bool CanConvertFrom(Type sourceType)
	{
		return sourceType == typeof(string);
	}

	public object ConvertFrom(object source)
	{
		if (source is string pattern)
		{
			return new PatternLayout(pattern);
		}
		throw ConversionNotSupportedException.Create(typeof(PatternLayout), source);
	}
}
