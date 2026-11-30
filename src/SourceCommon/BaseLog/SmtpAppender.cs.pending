using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using SunEyeVision.SourceCommon.BaseLog.Core;

namespace SunEyeVision.SourceCommon.BaseLog.Appender;

public class SmtpAppender : BufferingAppenderSkeleton
{
	public enum SmtpAuthentication
	{
		None,
		Basic,
		Ntlm
	}

	private string m_to;

	private string m_cc;

	private string m_bcc;

	private string m_from;

	private string m_subject;

	private string m_smtpHost;

	private Encoding m_subjectEncoding = Encoding.UTF8;

	private Encoding m_bodyEncoding = Encoding.UTF8;

	private SmtpAuthentication m_authentication;

	private string m_username;

	private string m_password;

	private int m_port = 25;

	private MailPriority m_mailPriority;

	private bool m_enableSsl;

	private string m_replyTo;

	private static readonly char[] ADDRESS_DELIMITERS = new char[2] { ',', ';' };

	public string To
	{
		get
		{
			return m_to;
		}
		set
		{
			m_to = MaybeTrimSeparators(value);
		}
	}

	public string Cc
	{
		get
		{
			return m_cc;
		}
		set
		{
			m_cc = MaybeTrimSeparators(value);
		}
	}

	public string Bcc
	{
		get
		{
			return m_bcc;
		}
		set
		{
			m_bcc = MaybeTrimSeparators(value);
		}
	}

	public string From
	{
		get
		{
			return m_from;
		}
		set
		{
			m_from = value;
		}
	}

	public string Subject
	{
		get
		{
			return m_subject;
		}
		set
		{
			m_subject = value;
		}
	}

	public string SmtpHost
	{
		get
		{
			return m_smtpHost;
		}
		set
		{
			m_smtpHost = value;
		}
	}

	[Obsolete("Use the BufferingAppenderSkeleton Fix methods")]
	public bool LocationInfo
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public SmtpAuthentication Authentication
	{
		get
		{
			return m_authentication;
		}
		set
		{
			m_authentication = value;
		}
	}

	public string Username
	{
		get
		{
			return m_username;
		}
		set
		{
			m_username = value;
		}
	}

	public string Password
	{
		get
		{
			return m_password;
		}
		set
		{
			m_password = value;
		}
	}

	public int Port
	{
		get
		{
			return m_port;
		}
		set
		{
			m_port = value;
		}
	}

	public MailPriority Priority
	{
		get
		{
			return m_mailPriority;
		}
		set
		{
			m_mailPriority = value;
		}
	}

	public bool EnableSsl
	{
		get
		{
			return m_enableSsl;
		}
		set
		{
			m_enableSsl = value;
		}
	}

	public string ReplyTo
	{
		get
		{
			return m_replyTo;
		}
		set
		{
			m_replyTo = value;
		}
	}

	public Encoding SubjectEncoding
	{
		get
		{
			return m_subjectEncoding;
		}
		set
		{
			m_subjectEncoding = value;
		}
	}

	public Encoding BodyEncoding
	{
		get
		{
			return m_bodyEncoding;
		}
		set
		{
			m_bodyEncoding = value;
		}
	}

	protected override bool RequiresLayout => true;

	protected override void SendBuffer(LoggingEvent[] events)
	{
		try
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			string header = Layout.Header;
			if (header != null)
			{
				stringWriter.Write(header);
			}
			for (int i = 0; i < events.Length; i++)
			{
				RenderLoggingEvent(stringWriter, events[i]);
			}
			header = Layout.Footer;
			if (header != null)
			{
				stringWriter.Write(header);
			}
			SendEmail(stringWriter.ToString());
		}
		catch (Exception e)
		{
			ErrorHandler.Error("Error occurred while sending e-mail notification.", e);
		}
	}

	protected virtual void SendEmail(string messageBody)
	{
		SmtpClient smtpClient = new SmtpClient();
		if (!string.IsNullOrEmpty(m_smtpHost))
		{
			smtpClient.Host = m_smtpHost;
		}
		smtpClient.Port = m_port;
		smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
		smtpClient.EnableSsl = m_enableSsl;
		if (m_authentication == SmtpAuthentication.Basic)
		{
			smtpClient.Credentials = new NetworkCredential(m_username, m_password);
		}
		else if (m_authentication == SmtpAuthentication.Ntlm)
		{
			smtpClient.Credentials = CredentialCache.DefaultNetworkCredentials;
		}
		using MailMessage mailMessage = new MailMessage();
		mailMessage.Body = messageBody;
		mailMessage.BodyEncoding = m_bodyEncoding;
		mailMessage.From = new MailAddress(m_from);
		mailMessage.To.Add(m_to);
		if (!string.IsNullOrEmpty(m_cc))
		{
			mailMessage.CC.Add(m_cc);
		}
		if (!string.IsNullOrEmpty(m_bcc))
		{
			mailMessage.Bcc.Add(m_bcc);
		}
		if (!string.IsNullOrEmpty(m_replyTo))
		{
			mailMessage.ReplyToList.Add(new MailAddress(m_replyTo));
		}
		mailMessage.Subject = m_subject;
		mailMessage.SubjectEncoding = m_subjectEncoding;
		mailMessage.Priority = m_mailPriority;
		smtpClient.Send(mailMessage);
	}

	private static string MaybeTrimSeparators(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s.Trim(ADDRESS_DELIMITERS);
		}
		return s;
	}
}
