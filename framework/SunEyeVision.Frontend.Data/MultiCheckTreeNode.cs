namespace SunEyeVision.Frontend.Data;

public class MultiCheckTreeNode : SubTreeNode
{
	public bool isChecked;

	public bool IsChecked
	{
		get
		{
			return isChecked;
		}
		set
		{
			if (isChecked != value)
			{
				isChecked = value;
				OnPropertyChanged("IsChecked");
			}
		}
	}
}
