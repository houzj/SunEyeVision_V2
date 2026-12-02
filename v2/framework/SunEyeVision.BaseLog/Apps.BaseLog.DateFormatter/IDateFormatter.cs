using System;
using System.IO;

namespace SunEyeVision.BaseLog.DateFormatter;

public interface IDateFormatter
{
	void FormatDate(DateTime dateToFormat, TextWriter writer);
}
