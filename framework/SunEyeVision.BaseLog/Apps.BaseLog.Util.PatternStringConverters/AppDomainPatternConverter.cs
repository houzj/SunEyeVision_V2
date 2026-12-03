using System.IO;

namespace SunEyeVision.BaseLog.Util.PatternStringConverters;

internal sealed class AppDomainPatternConverter : PatternConverter
{
	protected override void Convert(TextWriter writer, object state)
	{
		writer.Write(SystemInfo.ApplicationFriendlyName);
	}
}
