using System;

namespace Apps.BaseLog.Util.TypeConverters;

public interface IConvertTo
{
	bool CanConvertTo(Type targetType);

	object ConvertTo(object source, Type targetType);
}
