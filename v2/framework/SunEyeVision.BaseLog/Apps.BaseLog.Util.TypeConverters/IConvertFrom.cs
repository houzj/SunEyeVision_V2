using System;

namespace SunEyeVision.BaseLog.Util.TypeConverters;

public interface IConvertFrom
{
	bool CanConvertFrom(Type sourceType);

	object ConvertFrom(object source);
}
