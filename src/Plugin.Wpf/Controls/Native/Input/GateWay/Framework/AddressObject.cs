using SunEyeVision.SourceCommon.GateWay.Data;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class AddressObject : NotifyPropertyChangedBaseNode
{
	private string Name;

	private string CurrentMsg = "";

	private int Index;

	private int nodeID;

	public string NameA
	{
		get
		{
			return Name;
		}
		set
		{
			if (Name != value)
			{
				Name = value;
				OnPropertyChanged("NameA");
			}
		}
	}

	public string CurrentMsgA
	{
		get
		{
			return CurrentMsg;
		}
		set
		{
			if (value != CurrentMsg)
			{
				CurrentMsg = value;
				OnPropertyChanged("CurrentMsgA");
			}
		}
	}

	public int IndexA
	{
		get
		{
			return Index;
		}
		set
		{
			if (value != Index)
			{
				Index = value;
				OnPropertyChanged("IndexA");
			}
		}
	}

	public int nNodeID
	{
		get
		{
			return nodeID;
		}
		set
		{
			if (value != nodeID)
			{
				nodeID = value;
				OnPropertyChanged("nNodeID");
			}
		}
	}
}
