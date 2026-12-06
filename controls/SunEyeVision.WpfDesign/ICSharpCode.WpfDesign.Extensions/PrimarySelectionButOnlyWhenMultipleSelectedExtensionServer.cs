using System;

namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// Applies an extension to the primary selection, but only when multiple Items are selected!
/// </summary>
public class PrimarySelectionButOnlyWhenMultipleSelectedExtensionServer : PrimarySelectionExtensionServer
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
		ReapplyExtensions(Services.Selection.SelectedItems);
	}

	/// <inheritdoc />
	public override bool ShouldBeReApplied()
	{
		return true;
	}

	/// <summary>
	/// Gets if the item is in the secondary selection.
	/// </summary>
	public override bool ShouldApplyExtensions(DesignItem extendedItem)
	{
		return Services.Selection.PrimarySelection == extendedItem && Services.Selection.SelectionCount > 1;
	}
}
