using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.FrontendUI.WPF.Controls;
using SunEyeVision.FrontendUI.WPF.Utility;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace SunEyeVision.FrontendUI.WPF.Editors;

[TypeEditor(typeof(ExpandableCollection<DataColumnItem>))]
public partial class OpenItemsCollectionEditor : UserControl, IComponentConnector
{
	public OpenItemsCollectionEditor()
	{
		SpecialInitializeComponent();
	}

	public void SpecialInitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
		}
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		object dataContext = DataContext;
		PropertyNode val = (PropertyNode)((dataContext is PropertyNode) ? dataContext : null);
	}
}
