using System.IO;
using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Layout;

public interface ILayout
{
	string ContentType { get; }

	string Header { get; }

	string Footer { get; }

	bool IgnoresException { get; }

	void Format(TextWriter writer, LoggingEvent loggingEvent);
}
