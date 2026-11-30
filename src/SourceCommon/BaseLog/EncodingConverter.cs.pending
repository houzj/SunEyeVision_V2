using System;
using System.Text;

namespace SunEyeVision.SourceCommon.BaseLog.Util.TypeConverters;

internal class EncodingConverter : IConvertFrom
{
	public bool CanConvertFrom(Type sourceType)
	{
		return sourceType == typeof(string);
	}

	public object ConvertFrom(object source)
	{
		if (source is string name)
		{
			return Encoding.GetEncoding(name);
		}
		throw ConversionNotSupportedException.Create(typeof(Encoding), source);
	}
}
