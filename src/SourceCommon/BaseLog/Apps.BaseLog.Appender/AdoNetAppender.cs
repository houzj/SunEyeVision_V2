using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Appender;

public class AdoNetAppender : BufferingAppenderSkeleton
{
	protected ArrayList m_parameters;

	private SecurityContext m_securityContext;

	private IDbConnection m_dbConnection;

	private string m_connectionString;

	private string m_appSettingsKey;

	private string m_connectionStringName;

	private string m_connectionType;

	private string m_commandText;

	private CommandType m_commandType;

	private bool m_useTransactions;

	private bool m_reconnectOnError;

	private static readonly Type declaringType = typeof(AdoNetAppender);

	public string ConnectionString
	{
		get
		{
			return m_connectionString;
		}
		set
		{
			m_connectionString = value;
		}
	}

	public string AppSettingsKey
	{
		get
		{
			return m_appSettingsKey;
		}
		set
		{
			m_appSettingsKey = value;
		}
	}

	public string ConnectionStringName
	{
		get
		{
			return m_connectionStringName;
		}
		set
		{
			m_connectionStringName = value;
		}
	}

	public string ConnectionType
	{
		get
		{
			return m_connectionType;
		}
		set
		{
			m_connectionType = value;
		}
	}

	public string CommandText
	{
		get
		{
			return m_commandText;
		}
		set
		{
			m_commandText = value;
		}
	}

	public CommandType CommandType
	{
		get
		{
			return m_commandType;
		}
		set
		{
			m_commandType = value;
		}
	}

	public bool UseTransactions
	{
		get
		{
			return m_useTransactions;
		}
		set
		{
			m_useTransactions = value;
		}
	}

	public SecurityContext SecurityContext
	{
		get
		{
			return m_securityContext;
		}
		set
		{
			m_securityContext = value;
		}
	}

	public bool ReconnectOnError
	{
		get
		{
			return m_reconnectOnError;
		}
		set
		{
			m_reconnectOnError = value;
		}
	}

	protected IDbConnection Connection
	{
		get
		{
			return m_dbConnection;
		}
		set
		{
			m_dbConnection = value;
		}
	}

	public AdoNetAppender()
	{
		ConnectionType = "System.Data.OleDb.OleDbConnection, System.Data, Version=1.0.3300.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";
		UseTransactions = true;
		CommandType = CommandType.Text;
		m_parameters = new ArrayList();
		ReconnectOnError = false;
	}

	public override void ActivateOptions()
	{
		base.ActivateOptions();
		if (SecurityContext == null)
		{
			SecurityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
		}
		InitializeDatabaseConnection();
	}

	protected override void OnClose()
	{
		base.OnClose();
		DiposeConnection();
	}

	protected override void SendBuffer(LoggingEvent[] events)
	{
		if (ReconnectOnError && (Connection == null || Connection.State != ConnectionState.Open))
		{
			LogLog.Debug(declaringType, "Attempting to reconnect to database. Current Connection State: " + ((Connection == null) ? SystemInfo.NullText : Connection.State.ToString()));
			InitializeDatabaseConnection();
		}
		if (Connection == null || Connection.State != ConnectionState.Open)
		{
			return;
		}
		if (UseTransactions)
		{
			using (IDbTransaction dbTransaction = Connection.BeginTransaction())
			{
				try
				{
					SendBuffer(dbTransaction, events);
					dbTransaction.Commit();
					return;
				}
				catch (Exception e)
				{
					try
					{
						dbTransaction.Rollback();
					}
					catch (Exception)
					{
					}
					ErrorHandler.Error("Exception while writing to database", e);
					return;
				}
			}
		}
		SendBuffer(null, events);
	}

	public void AddParameter(AdoNetAppenderParameter parameter)
	{
		m_parameters.Add(parameter);
	}

	protected virtual void SendBuffer(IDbTransaction dbTran, LoggingEvent[] events)
	{
		if (CommandText != null && CommandText.Trim() != "")
		{
			using (IDbCommand dbCommand = Connection.CreateCommand())
			{
				dbCommand.CommandText = CommandText;
				dbCommand.CommandType = CommandType;
				if (dbTran != null)
				{
					dbCommand.Transaction = dbTran;
				}
				dbCommand.Prepare();
				foreach (LoggingEvent loggingEvent in events)
				{
					dbCommand.Parameters.Clear();
					foreach (AdoNetAppenderParameter parameter in m_parameters)
					{
						parameter.Prepare(dbCommand);
						parameter.FormatValue(dbCommand, loggingEvent);
					}
					dbCommand.ExecuteNonQuery();
				}
				return;
			}
		}
		using IDbCommand dbCommand2 = Connection.CreateCommand();
		if (dbTran != null)
		{
			dbCommand2.Transaction = dbTran;
		}
		LoggingEvent[] array = events;
		foreach (LoggingEvent logEvent in array)
		{
			string logStatement = GetLogStatement(logEvent);
			LogLog.Debug(declaringType, "LogStatement [" + logStatement + "]");
			dbCommand2.CommandText = logStatement;
			dbCommand2.ExecuteNonQuery();
		}
	}

	protected virtual string GetLogStatement(LoggingEvent logEvent)
	{
		if (Layout == null)
		{
			ErrorHandler.Error("AdoNetAppender: No Layout specified.");
			return "";
		}
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		Layout.Format(stringWriter, logEvent);
		return stringWriter.ToString();
	}

	protected virtual IDbConnection CreateConnection(Type connectionType, string connectionString)
	{
		IDbConnection dbConnection = (IDbConnection)Activator.CreateInstance(connectionType);
		dbConnection.ConnectionString = connectionString;
		return dbConnection;
	}

	protected virtual string ResolveConnectionString(out string connectionStringContext)
	{
		if (ConnectionString != null && ConnectionString.Length > 0)
		{
			connectionStringContext = "ConnectionString";
			return ConnectionString;
		}
		if (!string.IsNullOrEmpty(ConnectionStringName))
		{
			ConnectionStringSettings connectionStringSettings = ConfigurationManager.ConnectionStrings[ConnectionStringName];
			if (connectionStringSettings != null)
			{
				connectionStringContext = "ConnectionStringName";
				return connectionStringSettings.ConnectionString;
			}
			throw new LogException("Unable to find [" + ConnectionStringName + "] ConfigurationManager.ConnectionStrings item");
		}
		if (AppSettingsKey != null && AppSettingsKey.Length > 0)
		{
			connectionStringContext = "AppSettingsKey";
			string appSetting = SystemInfo.GetAppSetting(AppSettingsKey);
			if (appSetting == null || appSetting.Length == 0)
			{
				throw new LogException("Unable to find [" + AppSettingsKey + "] AppSettings key.");
			}
			return appSetting;
		}
		connectionStringContext = "Unable to resolve connection string from ConnectionString, ConnectionStrings, or AppSettings.";
		return string.Empty;
	}

	protected virtual Type ResolveConnectionType()
	{
		try
		{
			return SystemInfo.GetTypeFromString(ConnectionType, throwOnError: true, ignoreCase: false);
		}
		catch (Exception e)
		{
			ErrorHandler.Error("Failed to load connection type [" + ConnectionType + "]", e);
			throw;
		}
	}

	private void InitializeDatabaseConnection()
	{
		string connectionStringContext = "Unable to determine connection string context.";
		string text = string.Empty;
		try
		{
			DiposeConnection();
			text = ResolveConnectionString(out connectionStringContext);
			Connection = CreateConnection(ResolveConnectionType(), text);
			using (SecurityContext.Impersonate(this))
			{
				Connection.Open();
			}
		}
		catch (Exception e)
		{
			ErrorHandler.Error("Could not open database connection [" + text + "]. Connection string context [" + connectionStringContext + "].", e);
			Connection = null;
		}
	}

	private void DiposeConnection()
	{
		if (Connection != null)
		{
			try
			{
				Connection.Close();
			}
			catch (Exception exception)
			{
				LogLog.Warn(declaringType, "Exception while disposing cached connection object", exception);
			}
			Connection = null;
		}
	}
}
