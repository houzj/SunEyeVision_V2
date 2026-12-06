namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// Applies an extension to the selected components.
/// </summary>
public class SelectionExtensionServer : DefaultExtensionServer
{
	/// <summary>
	/// Is called after the extension server is initialized and the Context property has been set.
	/// </summary>
	protected override void OnInitialized()
	{
		base.OnInitialized();
		Services.Selection.SelectionChanged += OnSelectionChanged;
	}

	private void OnSelectionChanged(object sender, DesignItemCollectionEventArgs e)
	{
		ReapplyExtensions(e.Items);
	}

	/// <summary>
	/// Gets if the item is selected.
	/// </summary>
	public override bool ShouldApplyExtensions(DesignItem extendedItem)
	{
		return Services.Selection.IsComponentSelected(extendedItem);
	}
}
