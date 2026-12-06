using System;

namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// Applies an extension to the primary selection if Only One Item is Selected.
/// </summary>
public class OnlyOneItemSelectedExtensionServer : PrimarySelectionExtensionServer
{
	/// <summary>
	/// Is called after the extension server is initialized and the Context property has been set.
	/// </summary>
	protected override void OnInitialized()
	{
		base.OnInitialized();
		Services.Selection.SelectionChanged += OnSelectionChanged;
	}

	private void OnSelectionChanged(object sender, EventArgs e)
	{
		if (Services.Selection.SelectedItems.Count > 1)
		{
			ReapplyExtensions(Services.Selection.SelectedItems);
		}
	}

	/// <summary>
	/// Gets if the item is the primary selection.
	/// </summary>
	public override bool ShouldApplyExtensions(DesignItem extendedItem)
	{
		return Services.Selection.PrimarySelection == extendedItem && Services.Selection.SelectionCount < 2;
	}
}
