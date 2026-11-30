using System;
using System.Globalization;
using System.IO;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Appender;

public class ManagedColoredConsoleAppender : AppenderSkeleton
{
	public class LevelColors : LevelMappingEntry
	{
		private ConsoleColor foreColor;

		private bool hasForeColor;

		private ConsoleColor backColor;

		private bool hasBackColor;

		public ConsoleColor ForeColor
		{
			get
			{
				return foreColor;
			}
			set
			{
				foreColor = value;
				hasForeColor = true;
			}
		}

		internal bool HasForeColor => hasForeColor;

		public ConsoleColor BackColor
		{
			get
			{
				return backColor;
			}
			set
			{
				backColor = value;
				hasBackColor = true;
			}
		}

		internal bool HasBackColor => hasBackColor;
	}

	public const string ConsoleOut = "Console.Out";

	public const string ConsoleError = "Console.Error";

	private bool m_writeToErrorStream;

	private LevelMapping m_levelMapping = new LevelMapping();

	public virtual string Target
	{
		get
		{
			if (!m_writeToErrorStream)
			{
				return "Console.Out";
			}
			return "Console.Error";
		}
		set
		{
			string strB = value.Trim();
			if (string.Compare("Console.Error", strB, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				m_writeToErrorStream = true;
			}
			else
			{
				m_writeToErrorStream = false;
			}
		}
	}

	protected override bool RequiresLayout => true;

	public void AddMapping(LevelColors mapping)
	{
		m_levelMapping.Add(mapping);
	}

	protected override void Append(LoggingEvent loggingEvent)
	{
		TextWriter textWriter = ((!m_writeToErrorStream) ? Console.Out : Console.Error);
		Console.ResetColor();
		if (m_levelMapping.Lookup(loggingEvent.Level) is LevelColors levelColors)
		{
			if (levelColors.HasBackColor)
			{
				Console.BackgroundColor = levelColors.BackColor;
			}
			if (levelColors.HasForeColor)
			{
				Console.ForegroundColor = levelColors.ForeColor;
			}
		}
		string value = RenderLoggingEvent(loggingEvent);
		textWriter.Write(value);
		Console.ResetColor();
	}

	public override void ActivateOptions()
	{
		base.ActivateOptions();
		m_levelMapping.ActivateOptions();
	}
}
