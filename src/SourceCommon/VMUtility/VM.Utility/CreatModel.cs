namespace SunEyeVision.SourceCommon.VMUtility;

public sealed class CreatModel
{
	private static readonly CreatModel instance;

	private bool _isCreatingModel = false;

	public static CreatModel Instance => instance;

	public bool IsCreatingModel
	{
		get
		{
			return _isCreatingModel;
		}
		set
		{
			if (_isCreatingModel != value)
			{
				_isCreatingModel = value;
			}
		}
	}

	static CreatModel()
	{
		instance = new CreatModel();
	}

	private CreatModel()
	{
	}
}
