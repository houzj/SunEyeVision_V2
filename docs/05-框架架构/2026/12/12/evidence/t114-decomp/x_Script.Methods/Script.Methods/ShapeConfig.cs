namespace Script.Methods;

public class ShapeConfig
{
	private ShapeColor _color;

	private ShapeColor _fillColor;

	private double _thickness = 2.0;

	private int _opacity = 100;

	public ShapeColor Color
	{
		get
		{
			return _color;
		}
		set
		{
			if (value != _color)
			{
				_color = value;
			}
		}
	}

	public ShapeColor FillColor
	{
		get
		{
			return _fillColor;
		}
		set
		{
			if (value != _fillColor)
			{
				_fillColor = value;
			}
		}
	}

	public double Thickness
	{
		get
		{
			return _thickness;
		}
		set
		{
			if (value != _thickness)
			{
				_thickness = value;
			}
		}
	}

	public int Opacity
	{
		get
		{
			return _opacity;
		}
		set
		{
			if (value != _opacity)
			{
				_opacity = value;
			}
		}
	}
}
