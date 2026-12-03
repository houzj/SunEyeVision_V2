using SunEyeVision.GateWay.Data;

namespace GateWayFramework;

public class GwModule : NotifyPropertyChangedBaseNode
{
	private bool canOperate = true;

	private bool isRuning = true;

	public bool CanOperate
	{
		get
		{
			return canOperate;
		}
		set
		{
			if (canOperate != value)
			{
				canOperate = value;
				OnPropertyChanged("CanOperate");
			}
		}
	}

	public bool IsRuning
	{
		get
		{
			return isRuning;
		}
		set
		{
			if (isRuning != value)
			{
				isRuning = value;
				OnPropertyChanged("IsRuning");
			}
		}
	}
}
