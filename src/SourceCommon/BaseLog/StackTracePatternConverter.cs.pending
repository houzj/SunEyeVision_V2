using System;
using System.IO;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Layout.Pattern;

internal class StackTracePatternConverter : PatternLayoutConverter, IOptionHandler
{
	private int m_stackFrameLevel = 1;

	private static readonly Type declaringType = typeof(StackTracePatternConverter);

	public void ActivateOptions()
	{
		if (Option == null)
		{
			return;
		}
		string text = Option.Trim();
		if (text.Length == 0)
		{
			return;
		}
		if (SystemInfo.TryParse(text, out int val))
		{
			if (val <= 0)
			{
				LogLog.Error(declaringType, "StackTracePatternConverter: StackeFrameLevel option (" + text + ") isn't a positive integer.");
			}
			else
			{
				m_stackFrameLevel = val;
			}
		}
		else
		{
			LogLog.Error(declaringType, "StackTracePatternConverter: StackFrameLevel option \"" + text + "\" not a decimal integer.");
		}
	}

	protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
	{
		StackFrameItem[] stackFrames = loggingEvent.LocationInformation.StackFrames;
		if (stackFrames == null || stackFrames.Length == 0)
		{
			LogLog.Error(declaringType, "loggingEvent.LocationInformation.StackFrames was null or empty.");
			return;
		}
		int num = m_stackFrameLevel - 1;
		while (num >= 0)
		{
			if (num >= stackFrames.Length)
			{
				num--;
				continue;
			}
			StackFrameItem stackFrameItem = stackFrames[num];
			writer.Write("{0}.{1}", stackFrameItem.ClassName, GetMethodInformation(stackFrameItem.Method));
			if (num > 0)
			{
				writer.Write(" > ");
			}
			num--;
		}
	}

	internal virtual string GetMethodInformation(MethodItem method)
	{
		return method.Name;
	}
}
