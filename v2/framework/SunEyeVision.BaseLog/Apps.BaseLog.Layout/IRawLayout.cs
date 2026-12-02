using SunEyeVision.BaseLog.Core;
using SunEyeVision.BaseLog.Util.TypeConverters;

namespace SunEyeVision.BaseLog.Layout;

[TypeConverter(typeof(RawLayoutConverter))]
public interface IRawLayout
{
	object Format(LoggingEvent loggingEvent);
}
