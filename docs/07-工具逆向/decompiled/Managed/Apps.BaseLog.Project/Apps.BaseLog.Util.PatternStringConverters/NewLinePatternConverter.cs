using System.Globalization;
using Apps.BaseLog.Core;

namespace Apps.BaseLog.Util.PatternStringConverters;

internal sealed class NewLinePatternConverter : LiteralPatternConverter, IOptionHandler
{
	public void ActivateOptions()
	{
		if (string.Compare(Option, "DOS", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			Option = "\r\n";
		}
		else if (string.Compare(Option, "UNIX", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			Option = "\n";
		}
		else
		{
			Option = SystemInfo.NewLine;
		}
	}
}
