using SunEyeVision.Data;

namespace SunEyeVision.FrontendUI.Design;

public class FrontendEditData : NotifyPropertyChangedBase
{
	private object selectedObject;

	public object SelectedObject
	{
		get
		{
			return selectedObject;
		}
		set
		{
			if (selectedObject != value)
			{
				selectedObject = value;
				OnPropertyChanged("SelectedObject");
			}
		}
	}
}
