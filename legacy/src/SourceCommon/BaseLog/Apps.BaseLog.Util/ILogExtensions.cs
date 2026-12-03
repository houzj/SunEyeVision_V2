using System;

namespace SunEyeVision.SourceCommon.BaseLog.Util;

public static class ILogExtensions
{
	private static readonly Type declaringType = typeof(ILogExtensions);

	public static void DebugExt(this ILog logger, Func<object> callback)
	{
		try
		{
			if (logger.IsDebugEnabled)
			{
				logger.Debug(callback());
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void DebugExt(this ILog logger, Func<object> callback, Exception exception)
	{
		try
		{
			if (logger.IsDebugEnabled)
			{
				logger.Debug(callback(), exception);
			}
		}
		catch (Exception exception2)
		{
			LogLog.Error(declaringType, "Exception while logging", exception2);
		}
	}

	public static void DebugExt(this ILog logger, object message)
	{
		try
		{
			if (logger.IsDebugEnabled)
			{
				logger.Debug(message);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void DebugExt(this ILog logger, object message, Exception exception)
	{
		try
		{
			if (logger.IsDebugEnabled)
			{
				logger.Debug(message, exception);
			}
		}
		catch (Exception exception2)
		{
			LogLog.Error(declaringType, "Exception while logging", exception2);
		}
	}

	public static void DebugFormatExt(this ILog logger, string format, object arg0)
	{
		try
		{
			if (logger.IsDebugEnabled)
			{
				logger.DebugFormat(format, arg0);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void DebugFormatExt(this ILog logger, string format, params object[] args)
	{
		try
		{
			if (logger.IsDebugEnabled)
			{
				logger.DebugFormat(format, args);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void DebugFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
	{
		try
		{
			if (logger.IsDebugEnabled)
			{
				logger.DebugFormat(provider, format, args);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void DebugFormatExt(this ILog logger, string format, object arg0, object arg1)
	{
		try
		{
			if (logger.IsDebugEnabled)
			{
				logger.DebugFormat(format, arg0, arg1);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void DebugFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
	{
		try
		{
			if (logger.IsDebugEnabled)
			{
				logger.DebugFormat(format, arg0, arg1, arg2);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void InfoExt(this ILog logger, Func<object> callback)
	{
		try
		{
			if (logger.IsInfoEnabled)
			{
				logger.Info(callback());
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void InfoExt(this ILog logger, Func<object> callback, Exception exception)
	{
		try
		{
			if (logger.IsInfoEnabled)
			{
				logger.Info(callback(), exception);
			}
		}
		catch (Exception exception2)
		{
			LogLog.Error(declaringType, "Exception while logging", exception2);
		}
	}

	public static void InfoExt(this ILog logger, object message)
	{
		try
		{
			if (logger.IsInfoEnabled)
			{
				logger.Info(message);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void InfoExt(this ILog logger, object message, Exception exception)
	{
		try
		{
			if (logger.IsInfoEnabled)
			{
				logger.Info(message, exception);
			}
		}
		catch (Exception exception2)
		{
			LogLog.Error(declaringType, "Exception while logging", exception2);
		}
	}

	public static void InfoFormatExt(this ILog logger, string format, object arg0)
	{
		try
		{
			if (logger.IsInfoEnabled)
			{
				logger.InfoFormat(format, arg0);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void InfoFormatExt(this ILog logger, string format, params object[] args)
	{
		try
		{
			if (logger.IsInfoEnabled)
			{
				logger.InfoFormat(format, args);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void InfoFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
	{
		try
		{
			if (logger.IsInfoEnabled)
			{
				logger.InfoFormat(provider, format, args);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void InfoFormatExt(this ILog logger, string format, object arg0, object arg1)
	{
		try
		{
			if (logger.IsInfoEnabled)
			{
				logger.InfoFormat(format, arg0, arg1);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void InfoFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
	{
		try
		{
			if (logger.IsInfoEnabled)
			{
				logger.InfoFormat(format, arg0, arg1, arg2);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void WarnExt(this ILog logger, Func<object> callback)
	{
		try
		{
			if (logger.IsWarnEnabled)
			{
				logger.Warn(callback());
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void WarnExt(this ILog logger, Func<object> callback, Exception exception)
	{
		try
		{
			if (logger.IsWarnEnabled)
			{
				logger.Warn(callback(), exception);
			}
		}
		catch (Exception exception2)
		{
			LogLog.Error(declaringType, "Exception while logging", exception2);
		}
	}

	public static void WarnExt(this ILog logger, object message)
	{
		try
		{
			if (logger.IsWarnEnabled)
			{
				logger.Warn(message);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void WarnExt(this ILog logger, object message, Exception exception)
	{
		try
		{
			if (logger.IsWarnEnabled)
			{
				logger.Warn(message, exception);
			}
		}
		catch (Exception exception2)
		{
			LogLog.Error(declaringType, "Exception while logging", exception2);
		}
	}

	public static void WarnFormatExt(this ILog logger, string format, object arg0)
	{
		try
		{
			if (logger.IsWarnEnabled)
			{
				logger.WarnFormat(format, arg0);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void WarnFormatExt(this ILog logger, string format, params object[] args)
	{
		try
		{
			if (logger.IsWarnEnabled)
			{
				logger.WarnFormat(format, args);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void WarnFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
	{
		try
		{
			if (logger.IsWarnEnabled)
			{
				logger.WarnFormat(provider, format, args);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void WarnFormatExt(this ILog logger, string format, object arg0, object arg1)
	{
		try
		{
			if (logger.IsWarnEnabled)
			{
				logger.WarnFormat(format, arg0, arg1);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void WarnFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
	{
		try
		{
			if (logger.IsWarnEnabled)
			{
				logger.WarnFormat(format, arg0, arg1, arg2);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void ErrorExt(this ILog logger, Func<object> callback)
	{
		try
		{
			if (logger.IsErrorEnabled)
			{
				logger.Error(callback());
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void ErrorExt(this ILog logger, Func<object> callback, Exception exception)
	{
		try
		{
			if (logger.IsErrorEnabled)
			{
				logger.Error(callback(), exception);
			}
		}
		catch (Exception exception2)
		{
			LogLog.Error(declaringType, "Exception while logging", exception2);
		}
	}

	public static void ErrorExt(this ILog logger, object message)
	{
		try
		{
			if (logger.IsErrorEnabled)
			{
				logger.Error(message);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void ErrorExt(this ILog logger, object message, Exception exception)
	{
		try
		{
			if (logger.IsErrorEnabled)
			{
				logger.Error(message, exception);
			}
		}
		catch (Exception exception2)
		{
			LogLog.Error(declaringType, "Exception while logging", exception2);
		}
	}

	public static void ErrorFormatExt(this ILog logger, string format, object arg0)
	{
		try
		{
			if (logger.IsErrorEnabled)
			{
				logger.ErrorFormat(format, arg0);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void ErrorFormatExt(this ILog logger, string format, params object[] args)
	{
		try
		{
			if (logger.IsErrorEnabled)
			{
				logger.ErrorFormat(format, args);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void ErrorFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
	{
		try
		{
			if (logger.IsErrorEnabled)
			{
				logger.ErrorFormat(provider, format, args);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void ErrorFormatExt(this ILog logger, string format, object arg0, object arg1)
	{
		try
		{
			if (logger.IsErrorEnabled)
			{
				logger.ErrorFormat(format, arg0, arg1);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void ErrorFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
	{
		try
		{
			if (logger.IsErrorEnabled)
			{
				logger.ErrorFormat(format, arg0, arg1, arg2);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void FatalExt(this ILog logger, Func<object> callback)
	{
		try
		{
			if (logger.IsFatalEnabled)
			{
				logger.Fatal(callback());
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void FatalExt(this ILog logger, Func<object> callback, Exception exception)
	{
		try
		{
			if (logger.IsFatalEnabled)
			{
				logger.Fatal(callback(), exception);
			}
		}
		catch (Exception exception2)
		{
			LogLog.Error(declaringType, "Exception while logging", exception2);
		}
	}

	public static void FatalExt(this ILog logger, object message)
	{
		try
		{
			if (logger.IsFatalEnabled)
			{
				logger.Fatal(message);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void FatalExt(this ILog logger, object message, Exception exception)
	{
		try
		{
			if (logger.IsFatalEnabled)
			{
				logger.Fatal(message, exception);
			}
		}
		catch (Exception exception2)
		{
			LogLog.Error(declaringType, "Exception while logging", exception2);
		}
	}

	public static void FatalFormatExt(this ILog logger, string format, object arg0)
	{
		try
		{
			if (logger.IsFatalEnabled)
			{
				logger.FatalFormat(format, arg0);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void FatalFormatExt(this ILog logger, string format, params object[] args)
	{
		try
		{
			if (logger.IsFatalEnabled)
			{
				logger.FatalFormat(format, args);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void FatalFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
	{
		try
		{
			if (logger.IsFatalEnabled)
			{
				logger.FatalFormat(provider, format, args);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void FatalFormatExt(this ILog logger, string format, object arg0, object arg1)
	{
		try
		{
			if (logger.IsFatalEnabled)
			{
				logger.FatalFormat(format, arg0, arg1);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}

	public static void FatalFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
	{
		try
		{
			if (logger.IsFatalEnabled)
			{
				logger.FatalFormat(format, arg0, arg1, arg2);
			}
		}
		catch (Exception exception)
		{
			LogLog.Error(declaringType, "Exception while logging", exception);
		}
	}
}
