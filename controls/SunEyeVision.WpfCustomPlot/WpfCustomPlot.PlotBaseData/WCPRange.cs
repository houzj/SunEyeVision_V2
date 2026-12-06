using System;

namespace SunEyeVision.WpfCustomPlot.PlotBaseData;

public class WCPRange
{
	public double Lower;

	public double Upper;

	public const double minRange = 1E-280;

	public const double maxRange = 1E+250;

	public double Size => Upper - Lower;

	public double Center => (Upper + Lower) * 0.5;

	public WCPRange()
	{
	}

	public WCPRange(double lower, double upper)
	{
		Lower = lower;
		Upper = upper;
	}

	public override bool Equals(object obj)
	{
		return this == obj as WCPRange;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(WCPRange a, WCPRange b)
	{
		return a.Lower == b.Lower && a.Upper == b.Upper;
	}

	public static bool operator !=(WCPRange a, WCPRange b)
	{
		return !(a == b);
	}

	public static WCPRange operator +(WCPRange a, double value)
	{
		a.Lower += value;
		a.Upper += value;
		return a;
	}

	public static WCPRange operator +(double value, WCPRange a)
	{
		return a + value;
	}

	public static WCPRange operator -(WCPRange a, double value)
	{
		a.Lower -= value;
		a.Upper -= value;
		return a;
	}

	public static WCPRange operator *(WCPRange a, double value)
	{
		a.Lower *= value;
		a.Upper *= value;
		return a;
	}

	public static WCPRange operator *(double value, WCPRange a)
	{
		return a * value;
	}

	public static WCPRange operator /(WCPRange a, double value)
	{
		a.Lower /= value;
		a.Upper /= value;
		return a;
	}

	public void Normalize()
	{
		if (Lower > Upper)
		{
			double upper = Upper;
			Upper = Lower;
			Lower = upper;
		}
	}

	public void Expend(WCPRange range)
	{
		if (Lower > range.Lower || double.IsNaN(Lower))
		{
			Lower = range.Lower;
		}
		if (Upper < range.Upper || double.IsNaN(Upper))
		{
			Upper = range.Upper;
		}
	}

	public void Expend(double includeCoord)
	{
		if (Lower > includeCoord || double.IsNaN(Lower))
		{
			Lower = includeCoord;
		}
		if (Upper < includeCoord || double.IsNaN(Upper))
		{
			Upper = includeCoord;
		}
	}

	public WCPRange Expended(WCPRange range)
	{
		Expend(range);
		return this;
	}

	public WCPRange Expended(double includeCoord)
	{
		Expend(includeCoord);
		return this;
	}

	public WCPRange Bounded(double lowerBound, double upperBound)
	{
		if (lowerBound > upperBound)
		{
			double num = upperBound;
			upperBound = lowerBound;
			lowerBound = num;
		}
		WCPRange wCPRange = new WCPRange(Lower, Upper);
		if (wCPRange.Lower < lowerBound)
		{
			wCPRange.Lower = lowerBound;
			wCPRange.Upper = lowerBound + Size;
			if (wCPRange.Upper > upperBound || FuzzyCompare(Size, upperBound - lowerBound))
			{
				wCPRange.Upper = upperBound;
			}
		}
		else if (wCPRange.Upper > upperBound)
		{
			wCPRange.Upper = upperBound;
			wCPRange.Lower = upperBound - Size;
			if (wCPRange.Lower > lowerBound || FuzzyCompare(Size, upperBound - lowerBound))
			{
				wCPRange.Lower = lowerBound;
			}
		}
		return wCPRange;
	}

	public WCPRange SanitizedForLogScale()
	{
		double num = 0.001;
		WCPRange wCPRange = new WCPRange(Lower, Upper);
		wCPRange.Normalize();
		if (wCPRange.Lower == 0.0 && wCPRange.Upper != 0.0)
		{
			if (num < wCPRange.Upper * num)
			{
				wCPRange.Lower = num;
			}
			else
			{
				wCPRange.Lower = wCPRange.Upper * num;
			}
		}
		else if (wCPRange.Lower != 0.0 && wCPRange.Upper == 0.0)
		{
			if (0.0 - num > wCPRange.Lower * num)
			{
				wCPRange.Upper = 0.0 - num;
			}
			else
			{
				wCPRange.Upper *= num;
			}
		}
		else if (wCPRange.Lower < 0.0 && wCPRange.Upper > 0.0)
		{
			if (0.0 - wCPRange.Lower > wCPRange.Upper)
			{
				if (0.0 - num > wCPRange.Lower * num)
				{
					wCPRange.Upper = 0.0 - num;
				}
				else
				{
					wCPRange.Upper = wCPRange.Lower * num;
				}
			}
			else if (num < wCPRange.Upper * num)
			{
				wCPRange.Lower = num;
			}
			else
			{
				wCPRange.Lower = wCPRange.Upper * num;
			}
		}
		return wCPRange;
	}

	public WCPRange SanitizedForLinScale()
	{
		WCPRange wCPRange = new WCPRange(Lower, Upper);
		wCPRange.Normalize();
		return wCPRange;
	}

	public bool Contains(double value)
	{
		return value >= Lower && value <= Upper;
	}

	public static bool FuzzyCompare(double p1, double p2)
	{
		return Math.Abs(p1 - p2) * 1000000000000.0 <= Math.Min(Math.Abs(p1), Math.Abs(p2));
	}

	public static bool ValidRange(double lower, double upper)
	{
		return lower > -1E+250 && upper < 1E+250 && Math.Abs(lower - upper) > 1E-280 && Math.Abs(lower - upper) < 1E+250 && (!(lower > 0.0) || !double.IsInfinity(upper / lower)) && (!(upper < 0.0) || !double.IsInfinity(lower / upper));
	}

	public static bool ValidRange(WCPRange range)
	{
		return range.Lower > -1E+250 && range.Upper < 1E+250 && Math.Abs(range.Lower - range.Upper) > 1E-280 && Math.Abs(range.Lower - range.Upper) < 1E+250 && (!(range.Lower > 0.0) || !double.IsInfinity(range.Upper / range.Lower)) && (!(range.Upper < 0.0) || !double.IsInfinity(range.Lower / range.Upper));
	}
}
