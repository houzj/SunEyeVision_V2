using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.PropertyGrid.Editors.FormatedTextEditor;
using ICSharpCode.WpfDesign.Designer.themes;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// TextBlockRightClickContextMenu
/// </summary>
public partial class TextBlockRightClickContextMenu : ContextMenu, IComponentConnector
{
	private DesignItem designItem;

	public TextBlockRightClickContextMenu(DesignItem designItem)
	{
		this.designItem = designItem;
		SpecialInitializeComponent();
	}

	/// <summary>
	/// Fixes InitializeComponent with multiple Versions of same Assembly loaded
	/// </summary>
	public void SpecialInitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri(VersionedAssemblyResourceDictionary.GetXamlNameForType(GetType()), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
		InitializeComponent();
	}

	private void Click_EditFormatedText(object sender, RoutedEventArgs e)
	{
		Window window = new Window
		{
			Content = new FormatedTextEditor(designItem),
			Width = 440.0,
			Height = 200.0,
			WindowStyle = WindowStyle.ToolWindow,
			Owner = ((DesignPanel)designItem.Context.Services.DesignPanel).TryFindParent<Window>()
		};
		window.ShowDialog();
	}
}
