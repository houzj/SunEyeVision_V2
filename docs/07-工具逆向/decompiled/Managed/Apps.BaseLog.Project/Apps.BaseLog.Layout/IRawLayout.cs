using Apps.BaseLog.Core;
using Apps.BaseLog.Util.TypeConverters;

namespace Apps.BaseLog.Layout;

[TypeConverter(typeof(RawLayoutConverter))]
public interface IRawLayout
{
	object Format(LoggingEvent loggingEvent);
}
