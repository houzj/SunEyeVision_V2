using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace SunEyeVision.LogService;

/// <summary>
/// 按大小轮转的日志写入器。轮转阈值取 <c>LogConfig.ini</c> 的 <c>FileSize</c>（MB，原厂同名键）。
/// 当前文件固定名 <c>SunEyeLog.log</c>；超限时改名为 <c>SunEyeLog_yyyyMMddHHmmss.log</c> 后新建。
/// </summary>
internal sealed class RotatingLogWriter : IDisposable
{
	private readonly object _sync = new object();

	private readonly string _directory;

	private readonly long _maxBytes;

	private StreamWriter _writer;

	private string _currentPath;

	private long _currentBytes;

	public RotatingLogWriter(string directory, int maxSizeMb)
	{
		_directory = directory;
		_maxBytes = Math.Max(1, maxSizeMb) * 1024L * 1024L;
		OpenNew();
	}

	public void Write(string line)
	{
		if (string.IsNullOrEmpty(line))
		{
			return;
		}
		lock (_sync)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(line + Environment.NewLine);
			if (_currentBytes + bytes.Length > _maxBytes)
			{
				Rotate();
			}
			_writer.BaseStream.Write(bytes, 0, bytes.Length);
			_writer.Flush();
			_currentBytes += bytes.Length;
		}
	}

	private void Rotate()
	{
		_writer.Flush();
		_writer.Dispose();
		string archived = Path.Combine(
			_directory,
			"SunEyeLog_" + DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + ".log");
		try
		{
			// net48 的 File.Move 无 overwrite 重载：先删目标再移动
			if (File.Exists(archived)) { File.Delete(archived); }
			File.Move(_currentPath, archived);
		}
		catch (IOException)
		{
			// 归档失败不能丢日志：改用带序号的归档名再试一次，仍失败则让异常抛出。
			string fallback = archived + ".1";
			if (File.Exists(fallback)) { File.Delete(fallback); }
			File.Move(_currentPath, fallback);
		}
		OpenNew();
	}

	private void OpenNew()
	{
		_currentPath = Path.Combine(_directory, "SunEyeLog.log");
		FileStream stream = new FileStream(_currentPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
		_currentBytes = stream.Length;
		_writer = new StreamWriter(stream, new UTF8Encoding(false));
	}

	public void Dispose()
	{
		lock (_sync)
		{
			_writer?.Flush();
			_writer?.Dispose();
			_writer = null;
		}
	}
}
