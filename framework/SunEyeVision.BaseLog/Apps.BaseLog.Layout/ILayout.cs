using System.IO;
using SunEyeVision.BaseLog.Core;

namespace SunEyeVision.BaseLog.Layout;

public interface ILayout
{
	string ContentType { get; }

	string Header { get; }

	string Footer { get; }

	bool IgnoresException { get; }

	void Format(TextWriter writer, LoggingEvent loggingEvent);
}
