using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;

namespace ICSharpCode.WpfDesign.Designer.OutlineView;

public class OutlineNode : OutlineNodeBase
{
	private static Dictionary<DesignItem, IOutlineNode> outlineNodes;

	protected OutlineNode(DesignItem designitem)
		: base(designitem)
	{
		UpdateChildren();
		if (SelectionService != null)
		{
			SelectionService.SelectionChanged += Selection_SelectionChanged;
		}
	}

	protected OutlineNode(string name)
		: base(name)
	{
	}

	static OutlineNode()
	{
		outlineNodes = new Dictionary<DesignItem, IOutlineNode>();
		OutlineNodeBase.DummyPlacementType = PlacementType.Register("DummyPlacement");
	}

	public static IOutlineNode Create(DesignItem designItem)
	{
		IOutlineNode value = null;
		if (designItem != null && !outlineNodes.TryGetValue(designItem, out value))
		{
			value = new OutlineNode(designItem);
			outlineNodes[designItem] = value;
		}
		return value;
	}

	private void Selection_SelectionChanged(object sender, DesignItemCollectionEventArgs e)
	{
		IsSelected = DesignItem.Services.Selection.IsComponentSelected(DesignItem);
	}

	protected override void UpdateChildren()
	{
		Children.Clear();
		foreach (DesignItemProperty allSetProperty in DesignItem.AllSetProperties)
		{
			if (allSetProperty.Name != DesignItem.ContentPropertyName && allSetProperty.Value != null)
			{
				IOutlineNode outlineNode = PropertyOutlineNode.Create(allSetProperty.Name);
				IOutlineNode item = Create(allSetProperty.Value);
				outlineNode.Children.Add(item);
				Children.Add(outlineNode);
			}
		}
		if (DesignItem.ContentPropertyName != null)
		{
			DesignItemProperty contentProperty = DesignItem.ContentProperty;
			if (contentProperty.IsCollection)
			{
				UpdateChildrenCore(contentProperty.CollectionElements);
			}
			else if (contentProperty.Value != null && !UpdateChildrenCore(new DesignItem[1] { contentProperty.Value }))
			{
				IOutlineNode outlineNode2 = PropertyOutlineNode.Create(contentProperty.Name);
				IOutlineNode item2 = Create(contentProperty.Value);
				outlineNode2.Children.Add(item2);
				Children.Add(outlineNode2);
			}
		}
	}

	protected override void UpdateChildrenCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Remove)
		{
			foreach (object oldItem in e.OldItems)
			{
				IOutlineNode outlineNode = Children.FirstOrDefault((IOutlineNode x) => x.DesignItem == oldItem);
				if (outlineNode != null)
				{
					Children.Remove(outlineNode);
				}
			}
			return;
		}
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			UpdateChildrenCore(e.NewItems.Cast<DesignItem>(), e.NewStartingIndex);
		}
	}

	private bool UpdateChildrenCore(IEnumerable<DesignItem> items, int index = -1)
	{
		bool result = false;
		foreach (DesignItem item in items)
		{
			if (ModelTools.CanSelectComponent(item))
			{
				if (Children.All((IOutlineNode x) => x.DesignItem != item))
				{
					IOutlineNode item2 = Create(item);
					if (index > -1)
					{
						Children.Insert(index++, item2);
						result = true;
					}
					else
					{
						Children.Add(item2);
						result = true;
					}
				}
				continue;
			}
			DesignItemProperty contentProperty = item.ContentProperty;
			if (contentProperty != null)
			{
				if (contentProperty.IsCollection)
				{
					UpdateChildrenCore(contentProperty.CollectionElements);
					result = true;
				}
				else if (contentProperty.Value != null)
				{
					UpdateChildrenCore(new DesignItem[1] { contentProperty.Value });
					result = true;
				}
			}
		}
		return result;
	}
}
