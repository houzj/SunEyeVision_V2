using System;

namespace SunEyeVision.SourceCommon.BaseLog.Util.TypeConverters;

internal class TypeConverter : IConvertFrom
{
	public bool CanConvertFrom(Type sourceType)
	{
		return sourceType == typeof(string);
	}

	public object ConvertFrom(object source)
	{
		if (source is string typeName)
		{
			return SystemInfo.GetTypeFromString(typeName, throwOnError: true, ignoreCase: true);
		}
		throw ConversionNotSupportedException.Create(typeof(Type), source);
	}
}
