using System.Collections.Generic;

namespace SunEyeVision.WpfCustomPlot.PlotBaseData;

public class WCPAxis
{
	public enum AxisType
	{
		atLeft = 1,
		atRight,
		atTop,
		atBottom
	}

	public WCPAxisRect mAxisRect;

	private AxisType mAxisType;

	public List<double> mTickVector = new List<double>();

	public List<double> mSubTickVector = new List<double>();

	public List<string> mTickVectorLabels;

	public WCPRange mRange;

	public WCPRange iRange = new WCPRange(-1.5, 5.5);

	public WCPAxisTicker mTicker;

	public WCPAxis(WCPAxisRect parent, AxisType axisType)
	{
		mTicker = new WCPAxisTicker();
		mAxisRect = parent;
		mAxisType = axisType;
		mRange = new WCPRange(iRange.Lower, iRange.Upper);
	}

	internal void SetupTickVectors()
	{
		mTicker.Generate(mRange, ref mTickVector, ref mSubTickVector, ref mTickVectorLabels);
	}

	internal double CoordToPixel(double value)
	{
		return mAxisType switch
		{
			AxisType.atBottom => (value - mRange.Lower) / mRange.Size * mAxisRect.Width() + mAxisRect.Left(), 
			AxisType.atLeft => (0.0 - (value - mRange.Lower)) / mRange.Size * mAxisRect.Height() + mAxisRect.Bottom(), 
			AxisType.atRight => (0.0 - (value - mRange.Lower)) / mRange.Size * mAxisRect.Height() + mAxisRect.Bottom(), 
			_ => (value - mRange.Lower) / mRange.Size * mAxisRect.Width() + mAxisRect.Left(), 
		};
	}

	internal double PixelToCoord(double value)
	{
		return mAxisType switch
		{
			AxisType.atBottom => (value - mAxisRect.Left()) / mAxisRect.Width() * mRange.Size + mRange.Lower, 
			AxisType.atLeft => (0.0 - (value - mAxisRect.Bottom())) / mAxisRect.Height() * mRange.Size + mRange.Lower, 
			AxisType.atRight => (0.0 - (value - mAxisRect.Bottom())) / mAxisRect.Height() * mRange.Size + mRange.Lower, 
			_ => (value - mAxisRect.Left()) / mAxisRect.Width() * mRange.Size + mRange.Lower, 
		};
	}

	internal void SetRange(double lower, double upper)
	{
		if ((lower != mRange.Lower || upper != mRange.Upper) && WCPRange.ValidRange(lower, upper))
		{
			WCPRange wCPRange = mRange;
			mRange.Lower = lower;
			mRange.Upper = upper;
			mRange = mRange.SanitizedForLinScale();
		}
	}

	internal void ScaleRange(double factor, double center)
	{
		WCPRange wCPRange = mRange;
		WCPRange wCPRange2 = new WCPRange();
		wCPRange2.Lower = (mRange.Lower - center) * factor + center;
		wCPRange2.Upper = (mRange.Upper - center) * factor + center;
		if (WCPRange.ValidRange(wCPRange2))
		{
			mRange = wCPRange2.SanitizedForLinScale();
		}
	}
}
