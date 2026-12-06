namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// Applies an extension to the selected components, but not to the primary selection.
/// </summary>
public class SecondarySelectionExtensionServer : SelectionExtensionServer
{
	/// <summary>
	/// Gets if the item is in the secondary selection.
	/// </summary>
	public override bool ShouldApplyExtensions(DesignItem extendedItem)
	{
		return base.ShouldApplyExtensions(extendedItem) && Services.Selection.PrimarySelection != extendedItem;
	}
}
