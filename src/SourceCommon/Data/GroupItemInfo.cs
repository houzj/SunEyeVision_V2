namespace SunEyeVision.SourceCommon.Data;

public class GroupItemInfo : NotifyPropertyChangedBaseNode
{
	public string groupName;

	public int priority;

	public string GroupName
	{
		get
		{
			return groupName;
		}
		set
		{
			if (groupName != value)
			{
				groupName = value;
				OnPropertyChanged("GroupName");
			}
		}
	}

	public int Priority
	{
		get
		{
			return priority;
		}
		set
		{
			if (priority != value)
			{
				priority = value;
				OnPropertyChanged("Priority");
			}
		}
	}
}
