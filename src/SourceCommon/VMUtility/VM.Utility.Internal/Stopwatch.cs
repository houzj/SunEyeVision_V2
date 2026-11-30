using System;

namespace SunEyeVision.SourceCommon.VMUtility.Internal;

internal class Stopwatch
{
	private long _elapsed;

	private bool _isRunning;

	private long _startTimeStamp;

	public TimeSpan Elapsed => new TimeSpan(GetElapsedDateTimeTicks());

	public long ElapsedMilliseconds => GetElapsedDateTimeTicks() / 10000;

	public long ElapsedTicks => GetRawElapsedTicks();

	public bool IsRunning => _isRunning;

	public Stopwatch()
	{
		Reset();
	}

	private long GetElapsedDateTimeTicks()
	{
		return GetRawElapsedTicks();
	}

	private long GetRawElapsedTicks()
	{
		long num = _elapsed;
		if (_isRunning)
		{
			long num2 = GetTimestamp() - _startTimeStamp;
			num += num2;
		}
		return num;
	}

	public static long GetTimestamp()
	{
		return DateTime.UtcNow.Ticks;
	}

	public void Reset()
	{
		_elapsed = 0L;
		_isRunning = false;
		_startTimeStamp = 0L;
	}

	public void Start()
	{
		if (!_isRunning)
		{
			_startTimeStamp = GetTimestamp();
			_isRunning = true;
		}
	}

	public static Stopwatch StartNew()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		return stopwatch;
	}

	public void Stop()
	{
		if (_isRunning)
		{
			long num = GetTimestamp() - _startTimeStamp;
			_elapsed += num;
			_isRunning = false;
		}
	}
}
