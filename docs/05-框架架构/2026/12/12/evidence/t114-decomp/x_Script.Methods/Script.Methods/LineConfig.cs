namespace Script.Methods;

public class LineConfig : ShapeConfig
{
	private bool _isThroughLine;

	public bool IsThroughLine
	{
		get
		{
			return _isThroughLine;
		}
		set
		{
			if (value != _isThroughLine)
			{
				_isThroughLine = value;
			}
		}
	}
}
