using System.Collections.Generic;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.OutlineView;

public class OutlineTreeView : DragTreeView
{
	private List<IOutlineNode> _customOutlineNodes;

	protected override bool CanInsert(DragTreeViewItem target, DragTreeViewItem[] items, DragTreeViewItem after, bool copy)
	{
		UpdateCustomNodes(items);
		return (target.DataContext as IOutlineNode).CanInsert(_customOutlineNodes, (after == null) ? null : (after.DataContext as IOutlineNode), copy);
	}

	protected override void Insert(DragTreeViewItem target, DragTreeViewItem[] items, DragTreeViewItem after, bool copy)
	{
		UpdateCustomNodes(items);
		(target.DataContext as IOutlineNode).Insert(_customOutlineNodes, (after == null) ? null : (after.DataContext as IOutlineNode), copy);
	}

	private void UpdateCustomNodes(IEnumerable<DragTreeViewItem> items)
	{
		_customOutlineNodes = new List<IOutlineNode>();
		foreach (DragTreeViewItem item in items)
		{
			_customOutlineNodes.Add(item.DataContext as IOutlineNode);
		}
	}

	public override bool ShouldItemBeVisible(DragTreeViewItem dragTreeViewitem)
	{
		IOutlineNode outlineNode = dragTreeViewitem.DataContext as IOutlineNode;
		return string.IsNullOrEmpty(Filter) || outlineNode.DesignItem.Services.GetService<IOutlineNodeNameService>().GetOutlineNodeName(outlineNode.DesignItem).ToLower()
			.Contains(Filter.ToLower());
	}

	protected override void SelectOnly(DragTreeViewItem item)
	{
		base.SelectOnly(item);
		IOutlineNode outlineNode = item.DataContext as IOutlineNode;
		if (outlineNode.DesignItem != null)
		{
			outlineNode.DesignItem.View.TryFindParent<DesignSurface>()?.ScrollIntoView(outlineNode.DesignItem);
		}
	}
}
