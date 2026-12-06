namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// 拖拽区域服务
/// </summary>
public class DragMulSelectionExtensionServer : DefaultExtensionServer
{
	/// <summary>
	/// Is called after the extension server is initialized and the Context property has been set.
	/// </summary>
	protected override void OnInitialized()
	{
		base.OnInitialized();
		Services.DragSelection.SelectionChanged += OnSelectionChanged;
		Services.Selection.SelectionChanged += OnSelectionChanged1;
	}

	private void OnSelectionChanged1(object sender, DesignItemCollectionEventArgs e)
	{
		if (Services.DragSelection.PrimarySelection != Services.Selection.PrimarySelection)
		{
			Services.DragSelection.ClearSelected(e);
		}
		ReapplyExtensions(e.Items);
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
		return Services.DragSelection.IsComponentSelected(extendedItem);
	}
}
