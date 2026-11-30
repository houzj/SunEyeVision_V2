using System;
using System.IO;
using System.Security;
using System.Text;
using System.Threading;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.Layout;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Appender;

public class FileAppender : TextWriterAppender
{
	private sealed class LockingStream : Stream, IDisposable
	{
		public sealed class LockStateException : LogException
		{
			public LockStateException(string message)
				: base(message)
			{
			}
		}

		private Stream m_realStream;

		private LockingModelBase m_lockingModel;

		private int m_readTotal = -1;

		private int m_lockLevel;

		public override bool CanRead => false;

		public override bool CanSeek
		{
			get
			{
				AssertLocked();
				return m_realStream.CanSeek;
			}
		}

		public override bool CanWrite
		{
			get
			{
				AssertLocked();
				return m_realStream.CanWrite;
			}
		}

		public override long Length
		{
			get
			{
				AssertLocked();
				return m_realStream.Length;
			}
		}

		public override long Position
		{
			get
			{
				AssertLocked();
				return m_realStream.Position;
			}
			set
			{
				AssertLocked();
				m_realStream.Position = value;
			}
		}

		public LockingStream(LockingModelBase locking)
		{
			if (locking == null)
			{
				throw new ArgumentException("Locking model may not be null", "locking");
			}
			m_lockingModel = locking;
		}

		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			AssertLocked();
			IAsyncResult asyncResult = m_realStream.BeginRead(buffer, offset, count, callback, state);
			m_readTotal = EndRead(asyncResult);
			return asyncResult;
		}

		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			AssertLocked();
			IAsyncResult asyncResult = m_realStream.BeginWrite(buffer, offset, count, callback, state);
			EndWrite(asyncResult);
			return asyncResult;
		}

		public override void Close()
		{
			m_lockingModel.CloseFile();
		}

		public override int EndRead(IAsyncResult asyncResult)
		{
			AssertLocked();
			return m_readTotal;
		}

		public override void EndWrite(IAsyncResult asyncResult)
		{
		}

		public override void Flush()
		{
			AssertLocked();
			m_realStream.Flush();
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			return m_realStream.Read(buffer, offset, count);
		}

		public override int ReadByte()
		{
			return m_realStream.ReadByte();
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			AssertLocked();
			return m_realStream.Seek(offset, origin);
		}

		public override void SetLength(long value)
		{
			AssertLocked();
			m_realStream.SetLength(value);
		}

		void IDisposable.Dispose()
		{
			Close();
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			AssertLocked();
			m_realStream.Write(buffer, offset, count);
		}

		public override void WriteByte(byte value)
		{
			AssertLocked();
			m_realStream.WriteByte(value);
		}

		private void AssertLocked()
		{
			if (m_realStream == null)
			{
				throw new LockStateException("The file is not currently locked");
			}
		}

		public bool AcquireLock()
		{
			bool result = false;
			lock (this)
			{
				if (m_lockLevel == 0)
				{
					m_realStream = m_lockingModel.AcquireLock();
				}
				if (m_realStream != null)
				{
					m_lockLevel++;
					result = true;
				}
			}
			return result;
		}

		public void ReleaseLock()
		{
			lock (this)
			{
				m_lockLevel--;
				if (m_lockLevel == 0)
				{
					m_lockingModel.ReleaseLock();
					m_realStream = null;
				}
			}
		}
	}

	public abstract class LockingModelBase
	{
		private FileAppender m_appender;

		public FileAppender CurrentAppender
		{
			get
			{
				return m_appender;
			}
			set
			{
				m_appender = value;
			}
		}

		public abstract void OpenFile(string filename, bool append, Encoding encoding);

		public abstract void CloseFile();

		public abstract void ActivateOptions();

		public abstract void OnClose();

		public abstract Stream AcquireLock();

		public abstract void ReleaseLock();

		protected Stream CreateStream(string filename, bool append, FileShare fileShare)
		{
			using (CurrentAppender.SecurityContext.Impersonate(this))
			{
				string directoryName = Path.GetDirectoryName(filename);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				FileMode mode = (append ? FileMode.Append : FileMode.Create);
				return new FileStream(filename, mode, FileAccess.Write, fileShare);
			}
		}

		protected void CloseStream(Stream stream)
		{
			using (CurrentAppender.SecurityContext.Impersonate(this))
			{
				stream.Close();
			}
		}
	}

	public class ExclusiveLock : LockingModelBase
	{
		private Stream m_stream;

		public override void OpenFile(string filename, bool append, Encoding encoding)
		{
			try
			{
				m_stream = CreateStream(filename, append, FileShare.Read);
			}
			catch (Exception ex)
			{
				CurrentAppender.ErrorHandler.Error("Unable to acquire lock on file " + filename + ". " + ex.Message);
			}
		}

		public override void CloseFile()
		{
			CloseStream(m_stream);
			m_stream = null;
		}

		public override Stream AcquireLock()
		{
			return m_stream;
		}

		public override void ReleaseLock()
		{
		}

		public override void ActivateOptions()
		{
		}

		public override void OnClose()
		{
		}
	}

	public class MinimalLock : LockingModelBase
	{
		private string m_filename;

		private bool m_append;

		private Stream m_stream;

		public override void OpenFile(string filename, bool append, Encoding encoding)
		{
			m_filename = filename;
			m_append = append;
		}

		public override void CloseFile()
		{
		}

		public override Stream AcquireLock()
		{
			if (m_stream == null)
			{
				try
				{
					m_stream = CreateStream(m_filename, m_append, FileShare.Read);
					m_append = true;
				}
				catch (Exception ex)
				{
					CurrentAppender.ErrorHandler.Error("Unable to acquire lock on file " + m_filename + ". " + ex.Message);
				}
			}
			return m_stream;
		}

		public override void ReleaseLock()
		{
			CloseStream(m_stream);
			m_stream = null;
		}

		public override void ActivateOptions()
		{
		}

		public override void OnClose()
		{
		}
	}

	public class InterProcessLock : LockingModelBase
	{
		private Mutex m_mutex;

		private Stream m_stream;

		private int m_recursiveWatch;

		[SecuritySafeCritical]
		public override void OpenFile(string filename, bool append, Encoding encoding)
		{
			try
			{
				m_stream = CreateStream(filename, append, FileShare.ReadWrite);
			}
			catch (Exception ex)
			{
				CurrentAppender.ErrorHandler.Error("Unable to acquire lock on file " + filename + ". " + ex.Message);
			}
		}

		public override void CloseFile()
		{
			try
			{
				CloseStream(m_stream);
				m_stream = null;
			}
			finally
			{
				ReleaseLock();
			}
		}

		public override Stream AcquireLock()
		{
			if (m_mutex != null)
			{
				m_mutex.WaitOne();
				m_recursiveWatch++;
				if (m_stream != null && m_stream.CanSeek)
				{
					m_stream.Seek(0L, SeekOrigin.End);
				}
			}
			else
			{
				CurrentAppender.ErrorHandler.Error("Programming error, no mutex available to acquire lock! From here on things will be dangerous!");
			}
			return m_stream;
		}

		public override void ReleaseLock()
		{
			if (m_mutex != null)
			{
				if (m_recursiveWatch > 0)
				{
					m_recursiveWatch--;
					m_mutex.ReleaseMutex();
				}
			}
			else
			{
				CurrentAppender.ErrorHandler.Error("Programming error, no mutex available to release the lock!");
			}
		}

		public override void ActivateOptions()
		{
			if (m_mutex == null)
			{
				string name = CurrentAppender.File.Replace("\\", "_").Replace(":", "_").Replace("/", "_");
				m_mutex = new Mutex(initiallyOwned: false, name);
			}
			else
			{
				CurrentAppender.ErrorHandler.Error("Programming error, mutex already initialized!");
			}
		}

		public override void OnClose()
		{
			if (m_mutex != null)
			{
				m_mutex.Close();
				m_mutex = null;
			}
			else
			{
				CurrentAppender.ErrorHandler.Error("Programming error, mutex not initialized!");
			}
		}
	}

	private bool m_appendToFile = true;

	private string m_fileName;

	private Encoding m_encoding = Encoding.Default;

	private SunEyeVision.SourceCommon.BaseLog.Core.SecurityContext m_securityContext;

	private LockingStream m_stream;

	private LockingModelBase m_lockingModel = new ExclusiveLock();

	private static readonly Type declaringType = typeof(FileAppender);

	public virtual string File
	{
		get
		{
			return m_fileName;
		}
		set
		{
			m_fileName = value;
		}
	}

	public bool AppendToFile
	{
		get
		{
			return m_appendToFile;
		}
		set
		{
			m_appendToFile = value;
		}
	}

	public Encoding Encoding
	{
		get
		{
			return m_encoding;
		}
		set
		{
			m_encoding = value;
		}
	}

	public SunEyeVision.SourceCommon.BaseLog.Core.SecurityContext SecurityContext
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

	public LockingModelBase LockingModel
	{
		get
		{
			return m_lockingModel;
		}
		set
		{
			m_lockingModel = value;
		}
	}

	public FileAppender()
	{
	}

	[Obsolete("Instead use the default constructor and set the Layout, File & AppendToFile properties")]
	public FileAppender(ILayout layout, string filename, bool append)
	{
		Layout = layout;
		File = filename;
		AppendToFile = append;
		ActivateOptions();
	}

	[Obsolete("Instead use the default constructor and set the Layout & File properties")]
	public FileAppender(ILayout layout, string filename)
		: this(layout, filename, append: true)
	{
	}

	public override void ActivateOptions()
	{
		base.ActivateOptions();
		if (m_securityContext == null)
		{
			m_securityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
		}
		if (m_lockingModel == null)
		{
			m_lockingModel = new ExclusiveLock();
		}
		m_lockingModel.CurrentAppender = this;
		m_lockingModel.ActivateOptions();
		if (m_fileName != null)
		{
			using (SecurityContext.Impersonate(this))
			{
				m_fileName = ConvertToFullPath(m_fileName.Trim());
			}
			SafeOpenFile(m_fileName, m_appendToFile);
		}
		else
		{
			LogLog.Warn(declaringType, "FileAppender: File option not set for appender [" + Name + "].");
			LogLog.Warn(declaringType, "FileAppender: Are you using FileAppender instead of ConsoleAppender?");
		}
	}

	protected override void Reset()
	{
		base.Reset();
		m_fileName = null;
	}

	protected override void OnClose()
	{
		base.OnClose();
		m_lockingModel.OnClose();
	}

	protected override void PrepareWriter()
	{
		SafeOpenFile(m_fileName, m_appendToFile);
	}

	protected override void Append(LoggingEvent loggingEvent)
	{
		if (m_stream.AcquireLock())
		{
			try
			{
				base.Append(loggingEvent);
			}
			finally
			{
				m_stream.ReleaseLock();
			}
		}
	}

	protected override void Append(LoggingEvent[] loggingEvents)
	{
		if (m_stream.AcquireLock())
		{
			try
			{
				base.Append(loggingEvents);
			}
			finally
			{
				m_stream.ReleaseLock();
			}
		}
	}

	protected override void WriteFooter()
	{
		if (m_stream != null)
		{
			m_stream.AcquireLock();
			try
			{
				base.WriteFooter();
			}
			finally
			{
				m_stream.ReleaseLock();
			}
		}
	}

	protected override void WriteHeader()
	{
		if (m_stream != null && m_stream.AcquireLock())
		{
			try
			{
				base.WriteHeader();
			}
			finally
			{
				m_stream.ReleaseLock();
			}
		}
	}

	protected override void CloseWriter()
	{
		if (m_stream != null)
		{
			m_stream.AcquireLock();
			try
			{
				base.CloseWriter();
			}
			finally
			{
				m_stream.ReleaseLock();
			}
		}
	}

	protected void CloseFile()
	{
		WriteFooterAndCloseWriter();
	}

	protected virtual void SafeOpenFile(string fileName, bool append)
	{
		try
		{
			OpenFile(fileName, append);
		}
		catch (Exception e)
		{
			ErrorHandler.Error("OpenFile(" + fileName + "," + append + ") call failed.", e, ErrorCode.FileOpenFailure);
		}
	}

	protected virtual void OpenFile(string fileName, bool append)
	{
		if (LogLog.IsErrorEnabled)
		{
			bool flag = false;
			using (SecurityContext.Impersonate(this))
			{
				flag = Path.IsPathRooted(fileName);
			}
			if (!flag)
			{
				LogLog.Error(declaringType, "INTERNAL ERROR. OpenFile(" + fileName + "): File name is not fully qualified.");
			}
		}
		lock (this)
		{
			Reset();
			LogLog.Debug(declaringType, "Opening file for writing [" + fileName + "] append [" + append + "]");
			m_fileName = fileName;
			m_appendToFile = append;
			LockingModel.CurrentAppender = this;
			LockingModel.OpenFile(fileName, append, m_encoding);
			m_stream = new LockingStream(LockingModel);
			if (m_stream != null)
			{
				m_stream.AcquireLock();
				try
				{
					SetQWForFiles(new StreamWriter(m_stream, m_encoding));
				}
				finally
				{
					m_stream.ReleaseLock();
				}
			}
			WriteHeader();
		}
	}

	protected virtual void SetQWForFiles(Stream fileStream)
	{
		SetQWForFiles(new StreamWriter(fileStream, m_encoding));
	}

	protected virtual void SetQWForFiles(TextWriter writer)
	{
		QuietWriter = new QuietTextWriter(writer, ErrorHandler);
	}

	protected static string ConvertToFullPath(string path)
	{
		return SystemInfo.ConvertToFullPath(path);
	}
}
