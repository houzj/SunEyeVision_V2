using SunEyeVision.SourceCommon.GateWay.Data;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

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
