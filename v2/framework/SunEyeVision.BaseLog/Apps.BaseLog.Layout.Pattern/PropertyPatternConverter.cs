using System.IO;
using SunEyeVision.BaseLog.Core;
using SunEyeVision.BaseLog.Util;

namespace SunEyeVision.BaseLog.Layout.Pattern;

internal sealed class PropertyPatternConverter : PatternLayoutConverter
{
	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		if (Option != null)
		{
			PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.LookupProperty(Option));
		}
		else
		{
			PatternConverter.WriteDictionary(writer, loggingEvent.Repository, loggingEvent.GetProperties());
		}
	}
}
