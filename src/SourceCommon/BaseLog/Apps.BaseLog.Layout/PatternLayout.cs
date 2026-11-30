using System;
using System.Collections;
using System.IO;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.Layout.Pattern;
using SunEyeVision.SourceCommon.BaseLog.Util;
using SunEyeVision.SourceCommon.BaseLog.Util.PatternStringConverters;

namespace SunEyeVision.SourceCommon.BaseLog.Layout;

public class PatternLayout : LayoutSkeleton
{
	public const string DefaultConversionPattern = "%message%newline";

	public const string DetailConversionPattern = "%timestamp [%thread] %level %logger %ndc - %message%newline";

	private static Hashtable s_globalRulesRegistry;

	private string m_pattern;

	private PatternConverter m_head;

	private Hashtable m_instanceRulesRegistry = new Hashtable();

	public string ConversionPattern
	{
		get
		{
			return m_pattern;
		}
		set
		{
			m_pattern = value;
		}
	}

	static PatternLayout()
	{
		s_globalRulesRegistry = new Hashtable(45);
		s_globalRulesRegistry.Add("literal", typeof(LiteralPatternConverter));
		s_globalRulesRegistry.Add("newline", typeof(NewLinePatternConverter));
		s_globalRulesRegistry.Add("n", typeof(NewLinePatternConverter));
		s_globalRulesRegistry.Add("c", typeof(LoggerPatternConverter));
		s_globalRulesRegistry.Add("logger", typeof(LoggerPatternConverter));
		s_globalRulesRegistry.Add("C", typeof(TypeNamePatternConverter));
		s_globalRulesRegistry.Add("class", typeof(TypeNamePatternConverter));
		s_globalRulesRegistry.Add("type", typeof(TypeNamePatternConverter));
		s_globalRulesRegistry.Add("d", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.DatePatternConverter));
		s_globalRulesRegistry.Add("date", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.DatePatternConverter));
		s_globalRulesRegistry.Add("exception", typeof(ExceptionPatternConverter));
		s_globalRulesRegistry.Add("F", typeof(FileLocationPatternConverter));
		s_globalRulesRegistry.Add("file", typeof(FileLocationPatternConverter));
		s_globalRulesRegistry.Add("l", typeof(FullLocationPatternConverter));
		s_globalRulesRegistry.Add("location", typeof(FullLocationPatternConverter));
		s_globalRulesRegistry.Add("L", typeof(LineLocationPatternConverter));
		s_globalRulesRegistry.Add("line", typeof(LineLocationPatternConverter));
		s_globalRulesRegistry.Add("m", typeof(MessagePatternConverter));
		s_globalRulesRegistry.Add("message", typeof(MessagePatternConverter));
		s_globalRulesRegistry.Add("M", typeof(MethodLocationPatternConverter));
		s_globalRulesRegistry.Add("method", typeof(MethodLocationPatternConverter));
		s_globalRulesRegistry.Add("p", typeof(LevelPatternConverter));
		s_globalRulesRegistry.Add("level", typeof(LevelPatternConverter));
		s_globalRulesRegistry.Add("P", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.PropertyPatternConverter));
		s_globalRulesRegistry.Add("property", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.PropertyPatternConverter));
		s_globalRulesRegistry.Add("properties", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.PropertyPatternConverter));
		s_globalRulesRegistry.Add("r", typeof(RelativeTimePatternConverter));
		s_globalRulesRegistry.Add("timestamp", typeof(RelativeTimePatternConverter));
		s_globalRulesRegistry.Add("stacktrace", typeof(StackTracePatternConverter));
		s_globalRulesRegistry.Add("stacktracedetail", typeof(StackTraceDetailPatternConverter));
		s_globalRulesRegistry.Add("t", typeof(ThreadPatternConverter));
		s_globalRulesRegistry.Add("thread", typeof(ThreadPatternConverter));
		s_globalRulesRegistry.Add("x", typeof(NdcPatternConverter));
		s_globalRulesRegistry.Add("ndc", typeof(NdcPatternConverter));
		s_globalRulesRegistry.Add("X", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.PropertyPatternConverter));
		s_globalRulesRegistry.Add("mdc", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.PropertyPatternConverter));
		s_globalRulesRegistry.Add("a", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.AppDomainPatternConverter));
		s_globalRulesRegistry.Add("appdomain", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.AppDomainPatternConverter));
		s_globalRulesRegistry.Add("u", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.IdentityPatternConverter));
		s_globalRulesRegistry.Add("identity", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.IdentityPatternConverter));
		s_globalRulesRegistry.Add("utcdate", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.UtcDatePatternConverter));
		s_globalRulesRegistry.Add("utcDate", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.UtcDatePatternConverter));
		s_globalRulesRegistry.Add("UtcDate", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.UtcDatePatternConverter));
		s_globalRulesRegistry.Add("w", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.UserNamePatternConverter));
		s_globalRulesRegistry.Add("username", typeof(SunEyeVision.SourceCommon.BaseLog.Layout.Pattern.UserNamePatternConverter));
	}

	public PatternLayout()
		: this("%message%newline")
	{
	}

	public PatternLayout(string pattern)
	{
		IgnoresException = true;
		m_pattern = pattern;
		if (m_pattern == null)
		{
			m_pattern = "%message%newline";
		}
		ActivateOptions();
	}

	protected virtual PatternParser CreatePatternParser(string pattern)
	{
		PatternParser patternParser = new PatternParser(pattern);
		foreach (DictionaryEntry item in s_globalRulesRegistry)
		{
			ConverterInfo converterInfo = new ConverterInfo();
			converterInfo.Name = (string)item.Key;
			converterInfo.Type = (Type)item.Value;
			patternParser.PatternConverters[item.Key] = converterInfo;
		}
		foreach (DictionaryEntry item2 in m_instanceRulesRegistry)
		{
			patternParser.PatternConverters[item2.Key] = item2.Value;
		}
		return patternParser;
	}

	public override void ActivateOptions()
	{
		m_head = CreatePatternParser(m_pattern).Parse();
		for (PatternConverter patternConverter = m_head; patternConverter != null; patternConverter = patternConverter.Next)
		{
			if (patternConverter is PatternLayoutConverter { IgnoresException: false })
			{
				IgnoresException = false;
				break;
			}
		}
	}

	public override void Format(TextWriter writer, LoggingEvent loggingEvent)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (loggingEvent == null)
		{
			throw new ArgumentNullException("loggingEvent");
		}
		for (PatternConverter patternConverter = m_head; patternConverter != null; patternConverter = patternConverter.Next)
		{
			patternConverter.Format(writer, loggingEvent);
		}
	}

	public void AddConverter(ConverterInfo converterInfo)
	{
		if (converterInfo == null)
		{
			throw new ArgumentNullException("converterInfo");
		}
		if (!typeof(PatternConverter).IsAssignableFrom(converterInfo.Type))
		{
			throw new ArgumentException(string.Concat("The converter type specified [", converterInfo.Type, "] must be a subclass of SunEyeVision.SourceCommon.BaseLog.Util.PatternConverter"), "converterInfo");
		}
		m_instanceRulesRegistry[converterInfo.Name] = converterInfo;
	}

	public void AddConverter(string name, Type type)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		ConverterInfo converterInfo = new ConverterInfo();
		converterInfo.Name = name;
		converterInfo.Type = type;
		AddConverter(converterInfo);
	}
}
