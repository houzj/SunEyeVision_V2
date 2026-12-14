namespace Script.Methods;

public class FixtureConfig : ShapeConfig
{
	private ShapeColor _initColor = ShapeColor.LightGreen;

	private ShapeColor _runColor = ShapeColor.Red;

	public ShapeColor InitColor
	{
		get
		{
			return _initColor;
		}
		set
		{
			if (value != _initColor)
			{
				_initColor = value;
			}
		}
	}

	public ShapeColor RunColor
	{
		get
		{
			return _runColor;
		}
		set
		{
			if (value != _runColor)
			{
				_runColor = value;
			}
		}
	}
}
