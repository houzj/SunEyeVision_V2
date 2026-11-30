using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Threading;
using SunEyeVision.SourceCommon.BaseLog.Core;
using SunEyeVision.SourceCommon.BaseLog.Util;

namespace SunEyeVision.SourceCommon.BaseLog.Appender;

public class RollingFileAppender : FileAppender
{
	public enum RollingMode
	{
		Once,
		Size,
		Date,
		Composite
	}

	protected enum RollPoint
	{
		InvalidRollPoint = -1,
		TopOfMinute,
		TopOfHour,
		HalfDay,
		TopOfDay,
		TopOfWeek,
		TopOfMonth
	}

	public interface IDateTime
	{
		DateTime Now { get; }
	}

	private class LocalDateTime : IDateTime
	{
		public DateTime Now => DateTime.Now;
	}

	private class UniversalDateTime : IDateTime
	{
		public DateTime Now => DateTime.UtcNow;
	}

	private static readonly Type declaringType = typeof(RollingFileAppender);

	private IDateTime m_dateTime;

	private string m_datePattern = ".yyyy-MM-dd";

	private string m_scheduledFilename;

	private DateTime m_nextCheck = DateTime.MaxValue;

	private DateTime m_now;

	private RollPoint m_rollPoint;

	private long m_maxFileSize = 10485760L;

	private int m_maxSizeRollBackups;

	private int m_curSizeRollBackups;

	private int m_countDirection = -1;

	private RollingMode m_rollingStyle = RollingMode.Composite;

	private bool m_rollDate = true;

	private bool m_rollSize = true;

	private bool m_staticLogFileName = true;

	private bool m_preserveLogFileNameExtension;

	private string m_baseFileName;

	private Mutex m_mutexForRolling;

	private static readonly DateTime s_date1970 = new DateTime(1970, 1, 1);

	public IDateTime DateTimeStrategy
	{
		get
		{
			return m_dateTime;
		}
		set
		{
			m_dateTime = value;
		}
	}

	public string DatePattern
	{
		get
		{
			return m_datePattern;
		}
		set
		{
			m_datePattern = value;
		}
	}

	public int MaxSizeRollBackups
	{
		get
		{
			return m_maxSizeRollBackups;
		}
		set
		{
			m_maxSizeRollBackups = value;
		}
	}

	public long MaxFileSize
	{
		get
		{
			return m_maxFileSize;
		}
		set
		{
			m_maxFileSize = value;
		}
	}

	public string MaximumFileSize
	{
		get
		{
			return m_maxFileSize.ToString(NumberFormatInfo.InvariantInfo);
		}
		set
		{
			m_maxFileSize = OptionConverter.ToFileSize(value, m_maxFileSize + 1);
		}
	}

	public int CountDirection
	{
		get
		{
			return m_countDirection;
		}
		set
		{
			m_countDirection = value;
		}
	}

	public RollingMode RollingStyle
	{
		get
		{
			return m_rollingStyle;
		}
		set
		{
			m_rollingStyle = value;
			switch (m_rollingStyle)
			{
			case RollingMode.Once:
				m_rollDate = false;
				m_rollSize = false;
				AppendToFile = false;
				break;
			case RollingMode.Size:
				m_rollDate = false;
				m_rollSize = true;
				break;
			case RollingMode.Date:
				m_rollDate = true;
				m_rollSize = false;
				break;
			case RollingMode.Composite:
				m_rollDate = true;
				m_rollSize = true;
				break;
			}
		}
	}

	public bool PreserveLogFileNameExtension
	{
		get
		{
			return m_preserveLogFileNameExtension;
		}
		set
		{
			m_preserveLogFileNameExtension = value;
		}
	}

	public bool StaticLogFileName
	{
		get
		{
			return m_staticLogFileName;
		}
		set
		{
			m_staticLogFileName = value;
		}
	}

	~RollingFileAppender()
	{
		if (m_mutexForRolling != null)
		{
			m_mutexForRolling.Close();
			m_mutexForRolling = null;
		}
	}

	protected override void SetQWForFiles(TextWriter writer)
	{
		QuietWriter = new CountingQuietTextWriter(writer, ErrorHandler);
	}

	protected override void Append(LoggingEvent loggingEvent)
	{
		AdjustFileBeforeAppend();
		base.Append(loggingEvent);
	}

	protected override void Append(LoggingEvent[] loggingEvents)
	{
		AdjustFileBeforeAppend();
		base.Append(loggingEvents);
	}

	protected virtual void AdjustFileBeforeAppend()
	{
		try
		{
			if (m_mutexForRolling != null)
			{
				m_mutexForRolling.WaitOne();
			}
			if (m_rollDate)
			{
				DateTime now = m_dateTime.Now;
				if (now >= m_nextCheck)
				{
					m_now = now;
					m_nextCheck = NextCheckDate(m_now, m_rollPoint);
					RollOverTime(fileIsOpen: true);
				}
			}
			if (m_rollSize && File != null && ((CountingQuietTextWriter)QuietWriter).Count >= m_maxFileSize)
			{
				RollOverSize();
			}
		}
		finally
		{
			if (m_mutexForRolling != null)
			{
				m_mutexForRolling.ReleaseMutex();
			}
		}
	}

	protected override void OpenFile(string fileName, bool append)
	{
		lock (this)
		{
			fileName = GetNextOutputFileName(fileName);
			long count = 0L;
			if (append)
			{
				using (SecurityContext.Impersonate(this))
				{
					if (System.IO.File.Exists(fileName))
					{
						count = new FileInfo(fileName).Length;
					}
				}
			}
			else if (LogLog.IsErrorEnabled && m_maxSizeRollBackups != 0 && FileExists(fileName))
			{
				LogLog.Error(declaringType, "RollingFileAppender: INTERNAL ERROR. Append is False but OutputFile [" + fileName + "] already exists.");
			}
			if (!m_staticLogFileName)
			{
				m_scheduledFilename = fileName;
			}
			base.OpenFile(fileName, append);
			((CountingQuietTextWriter)QuietWriter).Count = count;
		}
	}

	protected string GetNextOutputFileName(string fileName)
	{
		if (!m_staticLogFileName)
		{
			fileName = fileName.Trim();
			if (m_rollDate)
			{
				fileName = CombinePath(fileName, m_now.ToString(m_datePattern, DateTimeFormatInfo.InvariantInfo));
			}
			if (m_countDirection >= 0)
			{
				fileName = CombinePath(fileName, "." + m_curSizeRollBackups);
			}
		}
		return fileName;
	}

	private void DetermineCurSizeRollBackups()
	{
		m_curSizeRollBackups = 0;
		string text = null;
		string baseFile = null;
		using (SecurityContext.Impersonate(this))
		{
			text = Path.GetFullPath(m_baseFileName);
			baseFile = Path.GetFileName(text);
		}
		ArrayList existingFiles = GetExistingFiles(text);
		InitializeRollBackups(baseFile, existingFiles);
		LogLog.Debug(declaringType, "curSizeRollBackups starts at [" + m_curSizeRollBackups + "]");
	}

	private string GetWildcardPatternForFile(string baseFileName)
	{
		if (m_preserveLogFileNameExtension)
		{
			return Path.GetFileNameWithoutExtension(baseFileName) + "*" + Path.GetExtension(baseFileName);
		}
		return baseFileName + "*";
	}

	private ArrayList GetExistingFiles(string baseFilePath)
	{
		ArrayList arrayList = new ArrayList();
		string text = null;
		using (SecurityContext.Impersonate(this))
		{
			string fullPath = Path.GetFullPath(baseFilePath);
			text = Path.GetDirectoryName(fullPath);
			if (Directory.Exists(text))
			{
				string fileName = Path.GetFileName(fullPath);
				string[] files = Directory.GetFiles(text, GetWildcardPatternForFile(fileName));
				if (files != null)
				{
					for (int i = 0; i < files.Length; i++)
					{
						string fileName2 = Path.GetFileName(files[i]);
						if (fileName2.StartsWith(Path.GetFileNameWithoutExtension(fileName)))
						{
							arrayList.Add(fileName2);
						}
					}
				}
			}
		}
		LogLog.Debug(declaringType, "Searched for existing files in [" + text + "]");
		return arrayList;
	}

	private void RollOverIfDateBoundaryCrossing()
	{
		if (m_staticLogFileName && m_rollDate && FileExists(m_baseFileName))
		{
			DateTime dateTime;
			using (SecurityContext.Impersonate(this))
			{
				dateTime = ((!(DateTimeStrategy is UniversalDateTime)) ? System.IO.File.GetLastWriteTime(m_baseFileName) : System.IO.File.GetLastWriteTimeUtc(m_baseFileName));
			}
			LogLog.Debug(declaringType, "[" + dateTime.ToString(m_datePattern, DateTimeFormatInfo.InvariantInfo) + "] vs. [" + m_now.ToString(m_datePattern, DateTimeFormatInfo.InvariantInfo) + "]");
			if (!dateTime.ToString(m_datePattern, DateTimeFormatInfo.InvariantInfo).Equals(m_now.ToString(m_datePattern, DateTimeFormatInfo.InvariantInfo)))
			{
				m_scheduledFilename = CombinePath(m_baseFileName, dateTime.ToString(m_datePattern, DateTimeFormatInfo.InvariantInfo));
				LogLog.Debug(declaringType, "Initial roll over to [" + m_scheduledFilename + "]");
				RollOverTime(fileIsOpen: false);
				LogLog.Debug(declaringType, "curSizeRollBackups after rollOver at [" + m_curSizeRollBackups + "]");
			}
		}
	}

	protected void ExistingInit()
	{
		DetermineCurSizeRollBackups();
		RollOverIfDateBoundaryCrossing();
		if (AppendToFile)
		{
			return;
		}
		bool flag = false;
		string nextOutputFileName = GetNextOutputFileName(m_baseFileName);
		using (SecurityContext.Impersonate(this))
		{
			flag = System.IO.File.Exists(nextOutputFileName);
		}
		if (flag)
		{
			if (m_maxSizeRollBackups == 0)
			{
				LogLog.Debug(declaringType, "Output file [" + nextOutputFileName + "] already exists. MaxSizeRollBackups is 0; cannot roll. Overwriting existing file.");
				return;
			}
			LogLog.Debug(declaringType, "Output file [" + nextOutputFileName + "] already exists. Not appending to file. Rolling existing file out of the way.");
			RollOverRenameFiles(nextOutputFileName);
		}
	}

	private void InitializeFromOneFile(string baseFile, string curFileName)
	{
		if (!curFileName.StartsWith(Path.GetFileNameWithoutExtension(baseFile)) || curFileName.Equals(baseFile))
		{
			return;
		}
		if (m_rollDate && !m_staticLogFileName)
		{
			string text = m_dateTime.Now.ToString(m_datePattern, DateTimeFormatInfo.InvariantInfo);
			string value = (m_preserveLogFileNameExtension ? (Path.GetFileNameWithoutExtension(baseFile) + text) : (baseFile + text));
			string value2 = (m_preserveLogFileNameExtension ? Path.GetExtension(baseFile) : "");
			if (!curFileName.StartsWith(value) || !curFileName.EndsWith(value2))
			{
				LogLog.Debug(declaringType, "Ignoring file [" + curFileName + "] because it is from a different date period");
				return;
			}
		}
		try
		{
			int backUpIndex = GetBackUpIndex(curFileName);
			if (backUpIndex <= m_curSizeRollBackups)
			{
				return;
			}
			if (m_maxSizeRollBackups != 0)
			{
				if (-1 == m_maxSizeRollBackups)
				{
					m_curSizeRollBackups = backUpIndex;
				}
				else if (m_countDirection >= 0)
				{
					m_curSizeRollBackups = backUpIndex;
				}
				else if (backUpIndex <= m_maxSizeRollBackups)
				{
					m_curSizeRollBackups = backUpIndex;
				}
			}
			LogLog.Debug(declaringType, "File name [" + curFileName + "] moves current count to [" + m_curSizeRollBackups + "]");
		}
		catch (FormatException)
		{
			LogLog.Debug(declaringType, "Encountered a backup file not ending in .x [" + curFileName + "]");
		}
	}

	private int GetBackUpIndex(string curFileName)
	{
		int val = -1;
		string text = curFileName;
		if (m_preserveLogFileNameExtension)
		{
			text = Path.GetFileNameWithoutExtension(text);
		}
		int num = text.LastIndexOf(".");
		if (num > 0)
		{
			SystemInfo.TryParse(text.Substring(num + 1), out val);
		}
		return val;
	}

	private void InitializeRollBackups(string baseFile, ArrayList arrayFiles)
	{
		if (arrayFiles == null)
		{
			return;
		}
		string baseFile2 = baseFile.ToLower(CultureInfo.InvariantCulture);
		foreach (string arrayFile in arrayFiles)
		{
			InitializeFromOneFile(baseFile2, arrayFile.ToLower(CultureInfo.InvariantCulture));
		}
	}

	private RollPoint ComputeCheckPeriod(string datePattern)
	{
		string text = s_date1970.ToString(datePattern, DateTimeFormatInfo.InvariantInfo);
		for (int i = 0; i <= 5; i++)
		{
			string text2 = NextCheckDate(s_date1970, (RollPoint)i).ToString(datePattern, DateTimeFormatInfo.InvariantInfo);
			LogLog.Debug(declaringType, "Type = [" + i + "], r0 = [" + text + "], r1 = [" + text2 + "]");
			if (text != null && text2 != null && !text.Equals(text2))
			{
				return (RollPoint)i;
			}
		}
		return RollPoint.InvalidRollPoint;
	}

	public override void ActivateOptions()
	{
		if (m_dateTime == null)
		{
			m_dateTime = new LocalDateTime();
		}
		if (m_rollDate && m_datePattern != null)
		{
			m_now = m_dateTime.Now;
			m_rollPoint = ComputeCheckPeriod(m_datePattern);
			if (m_rollPoint == RollPoint.InvalidRollPoint)
			{
				throw new ArgumentException("Invalid RollPoint, unable to parse [" + m_datePattern + "]");
			}
			m_nextCheck = NextCheckDate(m_now, m_rollPoint);
		}
		else if (m_rollDate)
		{
			ErrorHandler.Error("Either DatePattern or rollingStyle options are not set for [" + Name + "].");
		}
		if (SecurityContext == null)
		{
			SecurityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
		}
		using (SecurityContext.Impersonate(this))
		{
			base.File = FileAppender.ConvertToFullPath(base.File.Trim());
			m_baseFileName = base.File;
		}
		m_mutexForRolling = new Mutex(initiallyOwned: false, m_baseFileName.Replace("\\", "_").Replace(":", "_").Replace("/", "_"));
		if (m_rollDate && File != null && m_scheduledFilename == null)
		{
			m_scheduledFilename = CombinePath(File, m_now.ToString(m_datePattern, DateTimeFormatInfo.InvariantInfo));
		}
		ExistingInit();
		base.ActivateOptions();
	}

	private string CombinePath(string path1, string path2)
	{
		string extension = Path.GetExtension(path1);
		if (m_preserveLogFileNameExtension && extension.Length > 0)
		{
			return Path.Combine(Path.GetDirectoryName(path1), Path.GetFileNameWithoutExtension(path1) + path2 + extension);
		}
		return path1 + path2;
	}

	protected void RollOverTime(bool fileIsOpen)
	{
		if (m_staticLogFileName)
		{
			if (m_datePattern == null)
			{
				ErrorHandler.Error("Missing DatePattern option in rollOver().");
				return;
			}
			string path = m_now.ToString(m_datePattern, DateTimeFormatInfo.InvariantInfo);
			if (m_scheduledFilename.Equals(CombinePath(File, path)))
			{
				ErrorHandler.Error("Compare " + m_scheduledFilename + " : " + CombinePath(File, path));
				return;
			}
			if (fileIsOpen)
			{
				CloseFile();
			}
			for (int i = 1; i <= m_curSizeRollBackups; i++)
			{
				string fromFile = CombinePath(File, "." + i);
				string toFile = CombinePath(m_scheduledFilename, "." + i);
				RollFile(fromFile, toFile);
			}
			RollFile(File, m_scheduledFilename);
		}
		m_curSizeRollBackups = 0;
		m_scheduledFilename = CombinePath(File, m_now.ToString(m_datePattern, DateTimeFormatInfo.InvariantInfo));
		if (fileIsOpen)
		{
			SafeOpenFile(m_baseFileName, append: false);
		}
	}

	protected void RollFile(string fromFile, string toFile)
	{
		if (FileExists(fromFile))
		{
			DeleteFile(toFile);
			try
			{
				LogLog.Debug(declaringType, "Moving [" + fromFile + "] -> [" + toFile + "]");
				using (SecurityContext.Impersonate(this))
				{
					System.IO.File.Move(fromFile, toFile);
					return;
				}
			}
			catch (Exception e)
			{
				ErrorHandler.Error("Exception while rolling file [" + fromFile + "] -> [" + toFile + "]", e, ErrorCode.GenericFailure);
				return;
			}
		}
		LogLog.Warn(declaringType, "Cannot RollFile [" + fromFile + "] -> [" + toFile + "]. Source does not exist");
	}

	protected bool FileExists(string path)
	{
		using (SecurityContext.Impersonate(this))
		{
			return System.IO.File.Exists(path);
		}
	}

	protected void DeleteFile(string fileName)
	{
		if (!FileExists(fileName))
		{
			return;
		}
		string text = fileName;
		string text2 = fileName + "." + Environment.TickCount + ".DeletePending";
		try
		{
			using (SecurityContext.Impersonate(this))
			{
				System.IO.File.Move(fileName, text2);
			}
			text = text2;
		}
		catch (Exception exception)
		{
			LogLog.Debug(declaringType, "Exception while moving file to be deleted [" + fileName + "] -> [" + text2 + "]", exception);
		}
		try
		{
			using (SecurityContext.Impersonate(this))
			{
				System.IO.File.Delete(text);
			}
			LogLog.Debug(declaringType, "Deleted file [" + fileName + "]");
		}
		catch (Exception ex)
		{
			if (text == fileName)
			{
				ErrorHandler.Error("Exception while deleting file [" + text + "]", ex, ErrorCode.GenericFailure);
			}
			else
			{
				LogLog.Debug(declaringType, "Exception while deleting temp file [" + text + "]", ex);
			}
		}
	}

	protected void RollOverSize()
	{
		CloseFile();
		LogLog.Debug(declaringType, "rolling over count [" + ((CountingQuietTextWriter)QuietWriter).Count + "]");
		LogLog.Debug(declaringType, "maxSizeRollBackups [" + m_maxSizeRollBackups + "]");
		LogLog.Debug(declaringType, "curSizeRollBackups [" + m_curSizeRollBackups + "]");
		LogLog.Debug(declaringType, "countDirection [" + m_countDirection + "]");
		RollOverRenameFiles(File);
		if (!m_staticLogFileName && m_countDirection >= 0)
		{
			m_curSizeRollBackups++;
		}
		SafeOpenFile(m_baseFileName, append: false);
	}

	protected void RollOverRenameFiles(string baseFileName)
	{
		if (m_maxSizeRollBackups == 0)
		{
			return;
		}
		if (m_countDirection < 0)
		{
			if (m_curSizeRollBackups == m_maxSizeRollBackups)
			{
				DeleteFile(CombinePath(baseFileName, "." + m_maxSizeRollBackups));
				m_curSizeRollBackups--;
			}
			for (int num = m_curSizeRollBackups; num >= 1; num--)
			{
				RollFile(CombinePath(baseFileName, "." + num), CombinePath(baseFileName, "." + (num + 1)));
			}
			m_curSizeRollBackups++;
			RollFile(baseFileName, CombinePath(baseFileName, ".1"));
			return;
		}
		if (m_curSizeRollBackups >= m_maxSizeRollBackups && m_maxSizeRollBackups > 0)
		{
			int num2 = m_curSizeRollBackups - m_maxSizeRollBackups;
			if (m_staticLogFileName)
			{
				num2++;
			}
			string text = baseFileName;
			if (!m_staticLogFileName)
			{
				int num3 = text.LastIndexOf(".");
				if (num3 >= 0)
				{
					text = text.Substring(0, num3);
				}
			}
			DeleteFile(CombinePath(text, "." + num2));
		}
		if (m_staticLogFileName)
		{
			m_curSizeRollBackups++;
			RollFile(baseFileName, CombinePath(baseFileName, "." + m_curSizeRollBackups));
		}
	}

	protected DateTime NextCheckDate(DateTime currentDateTime, RollPoint rollPoint)
	{
		DateTime result = currentDateTime;
		switch (rollPoint)
		{
		case RollPoint.TopOfMinute:
			result = result.AddMilliseconds(-result.Millisecond);
			result = result.AddSeconds(-result.Second).AddMinutes(1.0);
			break;
		case RollPoint.TopOfHour:
			result = result.AddMilliseconds(-result.Millisecond);
			result = result.AddSeconds(-result.Second);
			result = result.AddMinutes(-result.Minute).AddHours(1.0);
			break;
		case RollPoint.HalfDay:
			result = result.AddMilliseconds(-result.Millisecond);
			result = result.AddSeconds(-result.Second);
			result = result.AddMinutes(-result.Minute);
			result = ((result.Hour >= 12) ? result.AddHours(-result.Hour).AddDays(1.0) : result.AddHours(12 - result.Hour));
			break;
		case RollPoint.TopOfDay:
			result = result.AddMilliseconds(-result.Millisecond);
			result = result.AddSeconds(-result.Second);
			result = result.AddMinutes(-result.Minute);
			result = result.AddHours(-result.Hour).AddDays(1.0);
			break;
		case RollPoint.TopOfWeek:
			result = result.AddMilliseconds(-result.Millisecond);
			result = result.AddSeconds(-result.Second);
			result = result.AddMinutes(-result.Minute);
			result = result.AddHours(-result.Hour);
			result = result.AddDays((double)(7 - result.DayOfWeek));
			break;
		case RollPoint.TopOfMonth:
			result = result.AddMilliseconds(-result.Millisecond);
			result = result.AddSeconds(-result.Second);
			result = result.AddMinutes(-result.Minute);
			result = result.AddHours(-result.Hour);
			result = result.AddDays(1 - result.Day).AddMonths(1);
			break;
		}
		return result;
	}
}
