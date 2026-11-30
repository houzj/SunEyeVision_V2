using System.ComponentModel;
using SunEyeVision.SourceCommon.GateWay.BaseXml;

namespace SunEyeVision.SourceCommon.GateWay.Data.ShapeDefine;

public class Shape : BaseNode, INotifyPropertyChanged
{
	public float CenterX;

	public float CenterY;

	public float Opacity;

	public int Color;

	public float StrokeThickness = 1f;

	public string Tips;

	public string HighLightIndex = "";

	public float CenterXA
	{
		get
		{
			return CenterX;
		}
		set
		{
			if (CenterX != value)
			{
				CenterX = value;
				OnPropertyChanged("CenterXA");
			}
		}
	}

	public float CenterYA
	{
		get
		{
			return CenterY;
		}
		set
		{
			if (CenterY != value)
			{
				CenterY = value;
				OnPropertyChanged("CenterYA");
			}
		}
	}

	public float OpacityA
	{
		get
		{
			return Opacity;
		}
		set
		{
			if (Opacity != value)
			{
				Opacity = value;
				OnPropertyChanged("OpacityA");
			}
		}
	}

	public int ColorA
	{
		get
		{
			return Color;
		}
		set
		{
			if (Color != value)
			{
				Color = value;
				OnPropertyChanged("ColorA");
			}
		}
	}

	public float StrokeThicknessA
	{
		get
		{
			return StrokeThickness;
		}
		set
		{
			if (StrokeThickness != value)
			{
				StrokeThickness = value;
				OnPropertyChanged("StrokeThicknessA");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
