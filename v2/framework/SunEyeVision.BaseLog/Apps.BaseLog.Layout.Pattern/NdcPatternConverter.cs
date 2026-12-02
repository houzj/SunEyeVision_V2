using System.IO;
using SunEyeVision.BaseLog.Core;
using SunEyeVision.BaseLog.Util;

namespace SunEyeVision.BaseLog.Layout.Pattern;

internal sealed class NdcPatternConverter : PatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.LookupProperty("NDC"));
	}
}
