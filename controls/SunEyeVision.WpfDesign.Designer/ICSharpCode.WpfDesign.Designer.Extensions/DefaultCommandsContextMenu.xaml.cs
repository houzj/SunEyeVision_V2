using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.Designer.themes;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// DefaultCommandsContextMenu
/// </summary>
public partial class DefaultCommandsContextMenu : ContextMenu, IComponentConnector
{
	private DesignItem designItem;

	public override string ToString()
	{
		return "0";
	}

	public DefaultCommandsContextMenu(DesignItem designItem)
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
}
