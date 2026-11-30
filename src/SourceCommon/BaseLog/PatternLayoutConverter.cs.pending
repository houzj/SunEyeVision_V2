using System;
using SunEyeVision.SourceCommon.BaseLog.Layout;

namespace SunEyeVision.SourceCommon.BaseLog.Util.TypeConverters;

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
