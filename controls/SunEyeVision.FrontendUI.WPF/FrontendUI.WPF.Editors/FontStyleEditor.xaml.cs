using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public partial class FontStyleEditor : UserControl, IComponentConnector
{
	public FontStyleEditor()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		object dataContext = DataContext;
		PropertyNode val = (PropertyNode)((dataContext is PropertyNode) ? dataContext : null);
		Font fontInstance = (Font)val.FirstProperty.ValueOnInstance;
		FontStyleEditorWindow fontStyleEditorWindow = new FontStyleEditorWindow(fontInstance);
		if (fontStyleEditorWindow.ShowDialog() ?? true)
		{
			val.FirstProperty.SetValue((object)new Font(fontStyleEditorWindow.fontInstance.FontFamily, fontStyleEditorWindow.fontInstance.Size, fontStyleEditorWindow.fontInstance.Style));
		}
	}
}
