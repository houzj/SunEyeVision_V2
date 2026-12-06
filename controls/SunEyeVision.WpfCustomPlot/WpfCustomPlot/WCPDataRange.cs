using System;

namespace SunEyeVision.WpfCustomPlot;

public class WCPDataRange
{
	private int mBegin;

	private int mEnd;

	public WCPDataRange()
	{
		mBegin = 0;
		mEnd = 0;
	}

	public WCPDataRange(int begin, int end)
	{
		mBegin = begin;
		mEnd = end;
	}

	public override bool Equals(object obj)
	{
		return this == obj as WCPDataRange;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(WCPDataRange a, WCPDataRange b)
	{
		return a.mBegin == b.mBegin && a.mEnd == b.mEnd;
	}

	public static bool operator !=(WCPDataRange a, WCPDataRange b)
	{
		return !(a == b);
	}

	public WCPDataRange Bounded(WCPDataRange other)
	{
		WCPDataRange wCPDataRange = Intersection(other);
		if (wCPDataRange != null)
		{
			wCPDataRange = ((mEnd > other.mBegin) ? new WCPDataRange(other.mEnd, other.mEnd) : new WCPDataRange(other.mBegin, other.mBegin));
		}
		return wCPDataRange;
	}

	private bool Contains(WCPDataRange other)
	{
		return mBegin <= other.mBegin && mEnd >= other.mEnd;
	}

	public WCPDataRange Expanded(WCPDataRange other)
	{
		return new WCPDataRange(Math.Min(mBegin, other.mBegin), Math.Max(mEnd, other.mEnd));
	}

	public WCPDataRange Adjusted(int changeBegin, int changeEnd)
	{
		return new WCPDataRange(mBegin + changeBegin, mEnd + changeEnd);
	}

	public WCPDataRange Intersection(WCPDataRange other)
	{
		WCPDataRange wCPDataRange = new WCPDataRange(Math.Max(mBegin, other.mBegin), Math.Min(mEnd, other.mEnd));
		if (wCPDataRange.IsValid())
		{
			return wCPDataRange;
		}
		return null;
	}

	private int Begin()
	{
		return mBegin;
	}

	private int End()
	{
		return mEnd;
	}

	private void SetBegin(int begin)
	{
		mBegin = begin;
	}

	private void SetEed(int end)
	{
		mEnd = end;
	}

	private int Size()
	{
		return mEnd - mBegin;
	}

	private int Length()
	{
		return Size();
	}

	private bool IsValid()
	{
		return mEnd >= mBegin && mBegin >= 0;
	}

	public bool IsEmpty()
	{
		return Length() == 0;
	}
}
