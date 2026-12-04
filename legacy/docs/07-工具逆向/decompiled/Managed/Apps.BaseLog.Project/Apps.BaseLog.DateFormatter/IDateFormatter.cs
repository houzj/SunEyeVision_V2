using System;
using System.IO;

namespace Apps.BaseLog.DateFormatter;

public interface IDateFormatter
{
	void FormatDate(DateTime dateToFormat, TextWriter writer);
}
