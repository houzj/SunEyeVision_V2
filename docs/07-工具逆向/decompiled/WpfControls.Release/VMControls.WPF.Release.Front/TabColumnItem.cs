using System.ComponentModel;
using System.Windows;
using FrontendUI.Design.Controls;

namespace VMControls.WPF.Release.Front;

[TypeConverter(typeof(ExpandableObjectConverter))]
public class TabColumnItem : FrontendUI.Design.Controls.TabColumnItem
{
	private string _tabItemname;

	public new string TabItemName
	{
		get
		{
			return _tabItemname;
		}
		set
		{
			if (_tabItemname != value)
			{
				_tabItemname = value;
				Header = _tabItemname;
			}
		}
	}

	static TabColumnItem()
	{
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(TabColumnItem));
	}
}
