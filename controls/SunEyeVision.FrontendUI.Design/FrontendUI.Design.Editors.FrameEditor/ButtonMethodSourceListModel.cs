using ICSharpCode.WpfDesign;

namespace SunEyeVision.FrontendUI.Design.Editors.FrameEditor;

public class ButtonMethodSourceListModel : ItemControlDataModel
{
	private DesignContext _dc;

	public DesignContext DC
	{
		get
		{
			return _dc;
		}
		set
		{
			_dc = value;
		}
	}

	public ButtonMethodSourceListModel(DesignContext dc)
	{
		DC = dc;
	}

	protected override SingleItemDataModel createNewItemData()
	{
		return new ButtonMethodSourceModel(DC);
	}
}
