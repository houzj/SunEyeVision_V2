using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.Util.TypeConverters;

namespace SunEyeVision.SourceCommon.BaseLog.Layout;

[TypeConverter(typeof(RawLayoutConverter))]
public interface IRawLayout
{
	object Format(LoggingEvent loggingEvent);
}
