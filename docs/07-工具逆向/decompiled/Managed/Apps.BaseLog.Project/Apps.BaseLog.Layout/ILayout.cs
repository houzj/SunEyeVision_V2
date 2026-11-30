using System.IO;
using Apps.BaseLog.Core;

namespace Apps.BaseLog.Layout;

public interface ILayout
{
	string ContentType { get; }

	string Header { get; }

	string Footer { get; }

	bool IgnoresException { get; }

	void Format(TextWriter writer, LoggingEvent loggingEvent);
}
