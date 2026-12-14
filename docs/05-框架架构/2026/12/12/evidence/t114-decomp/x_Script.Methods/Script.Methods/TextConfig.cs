namespace Script.Methods;

public class TextConfig : ShapeConfig
{
	private float _positionX;

	private float _positionY;

	private int _fontSize = 10;

	public float PositionX
	{
		get
		{
			return _positionX;
		}
		set
		{
			if (value != _positionX)
			{
				_positionX = value;
			}
		}
	}

	public float PositionY
	{
		get
		{
			return _positionY;
		}
		set
		{
			if (value != _positionY)
			{
				_positionY = value;
			}
		}
	}

	public int FontSize
	{
		get
		{
			return _fontSize;
		}
		set
		{
			if (value != _fontSize)
			{
				_fontSize = value;
			}
		}
	}
}
