using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace SunEyeVision.WpfCustomPlot.PlotBaseData;

public class WCPAxisRect
{
	private Dictionary<WCPAxis.AxisType, List<WCPAxis>> mAxes = new Dictionary<WCPAxis.AxisType, List<WCPAxis>>();

	public List<WCPAxis> mRangeDragHorzAxis = new List<WCPAxis>();

	public List<WCPAxis> mRangeDragVertAxis = new List<WCPAxis>();

	public List<WCPAxis> mRangeZoomHorzAxis = new List<WCPAxis>();

	public List<WCPAxis> mRangeZoomVertAxis = new List<WCPAxis>();

	public List<WCPRange> mDragStartHorzRange = new List<WCPRange>();

	public List<WCPRange> mDragStartVertRange = new List<WCPRange>();

	public double mRangeZoomFactorHorz = 0.85;

	public double mRangeZoomFactorVert = 0.85;

	public const double iTop = 15.0;

	public const double iLeft = 15.0;

	public const double iBottom = 25.0;

	public const double iRight = 15.0;

	public Rect mRect;

	private Rect mOuterRect;

	public Rect iRect;

	public WCPAxisRect(WCustomPolt parentPlot, bool setupDefaultAxes)
	{
		mAxes.Add(WCPAxis.AxisType.atLeft, new List<WCPAxis>());
		mAxes.Add(WCPAxis.AxisType.atRight, new List<WCPAxis>());
		mAxes.Add(WCPAxis.AxisType.atTop, new List<WCPAxis>());
		mAxes.Add(WCPAxis.AxisType.atBottom, new List<WCPAxis>());
		WCPAxis horizontal = AddAxis(WCPAxis.AxisType.atBottom);
		WCPAxis vertical = AddAxis(WCPAxis.AxisType.atLeft);
		SetRangeDragAxes(horizontal, vertical);
		SetRangeZoomAxes(horizontal, vertical);
		mRect = new Rect(15.0, 15.0, 600.0, 300.0);
		iRect = new Rect(15.0, 15.0, 600.0, 300.0);
	}

	private void SetRangeDragAxes(WCPAxis horizontal, WCPAxis vertical)
	{
		List<WCPAxis> list = new List<WCPAxis>(1);
		List<WCPAxis> list2 = new List<WCPAxis>(1);
		if (horizontal != null)
		{
			list.Add(horizontal);
		}
		if (vertical != null)
		{
			list2.Add(vertical);
		}
		SetRangeDragAxes(list, list2);
	}

	private void SetRangeDragAxes(List<WCPAxis> horizontal, List<WCPAxis> vertical)
	{
		mRangeDragHorzAxis.Clear();
		foreach (WCPAxis item in horizontal)
		{
			mRangeDragHorzAxis.Add(item);
		}
		mRangeDragVertAxis.Clear();
		foreach (WCPAxis item2 in vertical)
		{
			mRangeDragVertAxis.Add(item2);
		}
	}

	private void SetRangeZoomAxes(WCPAxis horizontal, WCPAxis vertical)
	{
		List<WCPAxis> list = new List<WCPAxis>(1);
		List<WCPAxis> list2 = new List<WCPAxis>(1);
		if (horizontal != null)
		{
			list.Add(horizontal);
		}
		if (vertical != null)
		{
			list2.Add(vertical);
		}
		SetRangeZoomAxes(list, list2);
	}

	private void SetRangeZoomAxes(List<WCPAxis> horizontal, List<WCPAxis> vertical)
	{
		mRangeZoomHorzAxis.Clear();
		foreach (WCPAxis item in horizontal)
		{
			mRangeZoomHorzAxis.Add(item);
		}
		mRangeZoomVertAxis.Clear();
		foreach (WCPAxis item2 in vertical)
		{
			mRangeZoomVertAxis.Add(item2);
		}
	}

	private WCPAxis AddAxis(WCPAxis.AxisType axisType)
	{
		WCPAxis wCPAxis = new WCPAxis(this, axisType);
		mAxes[axisType].Add(wCPAxis);
		return wCPAxis;
	}

	public List<WCPAxis> Axis()
	{
		return mAxes.Values.SelectMany((List<WCPAxis> p) => p).ToList();
	}

	public WCPAxis Axis(WCPAxis.AxisType type, int index = 0)
	{
		List<WCPAxis> list = mAxes[type];
		if (index >= 0 && index < list.Count)
		{
			return list[index];
		}
		return null;
	}

	public void Update()
	{
		foreach (WCPAxis item in Axis())
		{
			item.SetupTickVectors();
		}
	}

	public void SetiRect(Size size)
	{
		iRect.Height = size.Height;
		iRect.Width = size.Width;
	}

	public void SetmRect(Size size)
	{
		mRect.Height = size.Height;
		mRect.Width = size.Width;
	}

	public double Left()
	{
		return mRect.Left;
	}

	public double Right()
	{
		return mRect.Right;
	}

	public double Top()
	{
		return mRect.Top;
	}

	public double Bottom()
	{
		return mRect.Bottom;
	}

	public double Width()
	{
		return mRect.Width;
	}

	public double Height()
	{
		return mRect.Height;
	}

	public Size Size()
	{
		return mRect.Size;
	}

	public void SetOrigonX(double x)
	{
		mRect.X = x;
	}

	public void SetOrigonY(double y)
	{
		mRect.Y = y;
	}
}
