using System.Threading;

namespace SunEyeVision.SourceCommon.BaseLog.Util;

public sealed class ReaderWriterLock
{
	private ReaderWriterLockSlim m_lock;

	public ReaderWriterLock()
	{
		m_lock = new ReaderWriterLockSlim();
	}

	public void AcquireReaderLock()
	{
		try
		{
		}
		finally
		{
			m_lock.EnterReadLock();
		}
	}

	public void ReleaseReaderLock()
	{
		m_lock.ExitReadLock();
	}

	public void AcquireWriterLock()
	{
		try
		{
		}
		finally
		{
			m_lock.EnterWriteLock();
		}
	}

	public void ReleaseWriterLock()
	{
		m_lock.ExitWriteLock();
	}
}
