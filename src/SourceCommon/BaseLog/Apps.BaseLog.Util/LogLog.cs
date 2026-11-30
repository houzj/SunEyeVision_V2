#define TRACE
using System;
using System.Collections;
using System.Diagnostics;

namespace SunEyeVision.SourceCommon.BaseLog.Util;

public sealed class LogLog
{
	public class LogReceivedAdapter : IDisposable
	{
		private readonly IList items;

		private readonly LogReceivedEventHandler handler;

		public IList Items => items;

		public LogReceivedAdapter(IList items)
		{
			this.items = items;
			handler = LogLog_LogReceived;
			LogReceived += handler;
		}

		private void LogLog_LogReceived(object source, LogReceivedEventArgs e)
		{
			items.Add(e.LogLog);
		}

		public void Dispose()
		{
			LogReceived -= handler;
		}
	}

	private readonly Type source;

	private readonly DateTime timeStamp;

	private readonly string prefix;

	private readonly string message;

	private readonly Exception exception;

	private static bool s_debugEnabled;

	private static bool s_quietMode;

	private static bool s_emitInternalMessages;

	private const string PREFIX = "SunEyeVision.SourceCommon.BaseLog: ";

	private const string ERR_PREFIX = "SunEyeVision.SourceCommon.BaseLog:ERROR ";

	private const string WARN_PREFIX = "SunEyeVision.SourceCommon.BaseLog:WARN ";

	public Type Source => source;

	public DateTime TimeStamp => timeStamp;

	public string Prefix => prefix;

	public string Message => message;

	public Exception Exception => exception;

	public static bool InternalDebugging
	{
		get
		{
			return s_debugEnabled;
		}
		set
		{
			s_debugEnabled = value;
		}
	}

	public static bool QuietMode
	{
		get
		{
			return s_quietMode;
		}
		set
		{
			s_quietMode = value;
		}
	}

	public static bool EmitInternalMessages
	{
		get
		{
			return s_emitInternalMessages;
		}
		set
		{
			s_emitInternalMessages = value;
		}
	}

	public static bool IsDebugEnabled
	{
		get
		{
			if (s_debugEnabled)
			{
				return !s_quietMode;
			}
			return false;
		}
	}

	public static bool IsWarnEnabled => !s_quietMode;

	public static bool IsErrorEnabled => !s_quietMode;

	public static event LogReceivedEventHandler LogReceived;

	public override string ToString()
	{
		return Prefix + Source.Name + ": " + Message;
	}

	public LogLog(Type source, string prefix, string message, Exception exception)
	{
		timeStamp = DateTime.Now;
		this.source = source;
		this.prefix = prefix;
		this.message = message;
		this.exception = exception;
	}

	static LogLog()
	{
		s_debugEnabled = false;
		s_quietMode = false;
		s_emitInternalMessages = true;
		try
		{
			InternalDebugging = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("SunEyeVision.SourceCommon.BaseLog.Internal.Debug"), defaultValue: false);
			QuietMode = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("SunEyeVision.SourceCommon.BaseLog.Internal.Quiet"), defaultValue: false);
			EmitInternalMessages = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("SunEyeVision.SourceCommon.BaseLog.Internal.Emit"), defaultValue: true);
		}
		catch (Exception ex)
		{
			Error(typeof(LogLog), "Exception while reading ConfigurationSettings. Check your .config file is well formed XML.", ex);
		}
	}

	public static void OnLogReceived(Type source, string prefix, string message, Exception exception)
	{
		if (LogReceived != null)
		{
			LogReceived(null, new LogReceivedEventArgs(new LogLog(source, prefix, message, exception)));
		}
	}

	public static void Debug(Type source, string message)
	{
		if (IsDebugEnabled)
		{
			if (EmitInternalMessages)
			{
				EmitOutLine("SunEyeVision.SourceCommon.BaseLog: " + message);
			}
			OnLogReceived(source, "SunEyeVision.SourceCommon.BaseLog: ", message, null);
		}
	}

	public static void Debug(Type source, string message, Exception exception)
	{
		if (!IsDebugEnabled)
		{
			return;
		}
		if (EmitInternalMessages)
		{
			EmitOutLine("SunEyeVision.SourceCommon.BaseLog: " + message);
			if (exception != null)
			{
				EmitOutLine(exception.ToString());
			}
		}
		OnLogReceived(source, "SunEyeVision.SourceCommon.BaseLog: ", message, exception);
	}

	public static void Warn(Type source, string message)
	{
		if (IsWarnEnabled)
		{
			if (EmitInternalMessages)
			{
				EmitErrorLine("SunEyeVision.SourceCommon.BaseLog:WARN " + message);
			}
			OnLogReceived(source, "SunEyeVision.SourceCommon.BaseLog:WARN ", message, null);
		}
	}

	public static void Warn(Type source, string message, Exception exception)
	{
		if (!IsWarnEnabled)
		{
			return;
		}
		if (EmitInternalMessages)
		{
			EmitErrorLine("SunEyeVision.SourceCommon.BaseLog:WARN " + message);
			if (exception != null)
			{
				EmitErrorLine(exception.ToString());
			}
		}
		OnLogReceived(source, "SunEyeVision.SourceCommon.BaseLog:WARN ", message, exception);
	}

	public static void Error(Type source, string message)
	{
		if (IsErrorEnabled)
		{
			if (EmitInternalMessages)
			{
				EmitErrorLine("SunEyeVision.SourceCommon.BaseLog:ERROR " + message);
			}
			OnLogReceived(source, "SunEyeVision.SourceCommon.BaseLog:ERROR ", message, null);
		}
	}

	public static void Error(Type source, string message, Exception exception)
	{
		if (!IsErrorEnabled)
		{
			return;
		}
		if (EmitInternalMessages)
		{
			EmitErrorLine("SunEyeVision.SourceCommon.BaseLog:ERROR " + message);
			if (exception != null)
			{
				EmitErrorLine(exception.ToString());
			}
		}
		OnLogReceived(source, "SunEyeVision.SourceCommon.BaseLog:ERROR ", message, exception);
	}

	private static void EmitOutLine(string message)
	{
		try
		{
			Console.Out.WriteLine(message);
			Trace.WriteLine(message);
		}
		catch
		{
		}
	}

	private static void EmitErrorLine(string message)
	{
		try
		{
			Console.Error.WriteLine(message);
			Trace.WriteLine(message);
		}
		catch
		{
		}
	}
}
