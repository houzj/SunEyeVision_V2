using SunEyeVision.Data;

namespace SunEyeVision.FrontendUI.Design.ConfigWin;

internal class LayoutSetData : NotifyPropertyChangedBase
{
	private string name;

	private bool isChecked;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (name != value)
			{
				name = value;
				OnPropertyChanged("Name");
			}
		}
	}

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
