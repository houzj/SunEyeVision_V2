using System;
using SunEyeVision.SourceCommon.BaseLog.Repository;

namespace SunEyeVision.SourceCommon.BaseLog.Core;

public class LoggerRepositoryCreationEventArgs : EventArgs
{
	private ILoggerRepository m_repository;

	public ILoggerRepository LoggerRepository => m_repository;

	public LoggerRepositoryCreationEventArgs(ILoggerRepository repository)
	{
		m_repository = repository;
	}
}
