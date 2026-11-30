using System;
using System.Data;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.Layout;

namespace SunEyeVision.SourceCommon.BaseLog.Appender;

public class AdoNetAppenderParameter
{
	private string m_parameterName;

	private DbType m_dbType;

	private bool m_inferType = true;

	private byte m_precision;

	private byte m_scale;

	private int m_size;

	private IRawLayout m_layout;

	public string ParameterName
	{
		get
		{
			return m_parameterName;
		}
		set
		{
			m_parameterName = value;
		}
	}

	public DbType DbType
	{
		get
		{
			return m_dbType;
		}
		set
		{
			m_dbType = value;
			m_inferType = false;
		}
	}

	public byte Precision
	{
		get
		{
			return m_precision;
		}
		set
		{
			m_precision = value;
		}
	}

	public byte Scale
	{
		get
		{
			return m_scale;
		}
		set
		{
			m_scale = value;
		}
	}

	public int Size
	{
		get
		{
			return m_size;
		}
		set
		{
			m_size = value;
		}
	}

	public IRawLayout Layout
	{
		get
		{
			return m_layout;
		}
		set
		{
			m_layout = value;
		}
	}

	public AdoNetAppenderParameter()
	{
		Precision = 0;
		Scale = 0;
		Size = 0;
	}

	public virtual void Prepare(IDbCommand command)
	{
		IDbDataParameter dbDataParameter = command.CreateParameter();
		dbDataParameter.ParameterName = ParameterName;
		if (!m_inferType)
		{
			dbDataParameter.DbType = DbType;
		}
		if (Precision != 0)
		{
			dbDataParameter.Precision = Precision;
		}
		if (Scale != 0)
		{
			dbDataParameter.Scale = Scale;
		}
		if (Size != 0)
		{
			dbDataParameter.Size = Size;
		}
		command.Parameters.Add(dbDataParameter);
	}

	public virtual void FormatValue(IDbCommand command, LoggingEvent loggingEvent)
	{
		IDbDataParameter dbDataParameter = (IDbDataParameter)command.Parameters[ParameterName];
		object obj = Layout.Format(loggingEvent);
		if (obj == null)
		{
			obj = DBNull.Value;
		}
		dbDataParameter.Value = obj;
	}
}
