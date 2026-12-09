using SunEyeVision.DesignerModifyDataSource;

namespace SunEyeVision.FrontendUI.Design.TestDesigner;

public class DesignerContext : SingletonBase<DesignerContext>
{
	private string _strDisplayString = "";

	public string DisplayStringA
	{
		get
		{
			return _strDisplayString;
		}
		set
		{
			_strDisplayString = value;
			OnPropertyChanged("DisplayStringA");
		}
	}
}
