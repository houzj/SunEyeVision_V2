using System;
using System.Text.RegularExpressions;
using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Filter;

public class StringMatchFilter : FilterSkeleton
{
	protected bool m_acceptOnMatch = true;

	protected string m_stringToMatch;

	protected string m_stringRegexToMatch;

	protected Regex m_regexToMatch;

	public bool AcceptOnMatch
	{
		get
		{
			return m_acceptOnMatch;
		}
		set
		{
			m_acceptOnMatch = value;
		}
	}

	public string StringToMatch
	{
		get
		{
			return m_stringToMatch;
		}
		set
		{
			m_stringToMatch = value;
		}
	}

	public string RegexToMatch
	{
		get
		{
			return m_stringRegexToMatch;
		}
		set
		{
			m_stringRegexToMatch = value;
		}
	}

	public override void ActivateOptions()
	{
		if (m_stringRegexToMatch != null)
		{
			m_regexToMatch = new Regex(m_stringRegexToMatch, RegexOptions.Compiled);
		}
	}

	public override FilterDecision Decide(LoggingEvent loggingEvent)
	{
		if (loggingEvent == null)
		{
			throw new ArgumentNullException("loggingEvent");
		}
		string renderedMessage = loggingEvent.RenderedMessage;
		if (renderedMessage == null || (m_stringToMatch == null && m_regexToMatch == null))
		{
			return FilterDecision.Neutral;
		}
		if (m_regexToMatch != null)
		{
			if (!m_regexToMatch.Match(renderedMessage).Success)
			{
				return FilterDecision.Neutral;
			}
			if (m_acceptOnMatch)
			{
				return FilterDecision.Accept;
			}
			return FilterDecision.Deny;
		}
		if (m_stringToMatch != null)
		{
			if (renderedMessage.IndexOf(m_stringToMatch) == -1)
			{
				return FilterDecision.Neutral;
			}
			if (m_acceptOnMatch)
			{
				return FilterDecision.Accept;
			}
			return FilterDecision.Deny;
		}
		return FilterDecision.Neutral;
	}
}
