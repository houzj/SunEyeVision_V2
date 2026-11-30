using System;
using SunEyeVision.SourceCommon.BaseLog.Util.TypeConverters;

namespace SunEyeVision.SourceCommon.BaseLog.Layout;

public class RawLayoutConverter : IConvertFrom
{
	public bool CanConvertFrom(Type sourceType)
	{
		return typeof(ILayout).IsAssignableFrom(sourceType);
	}

	public object ConvertFrom(object source)
	{
		if (source is ILayout layout)
		{
			return new Layout2RawLayoutAdapter(layout);
		}
		throw ConversionNotSupportedException.Create(typeof(IRawLayout), source);
	}
}
