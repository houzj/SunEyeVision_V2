using System;
using System.Windows.Controls;
using ICSharpCode.WpfDesign.Interfaces;

namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// Applies an extension to the parent of the primary selection.
/// </summary>
public class PrimarySelectionParentExtensionServer : DefaultExtensionServer
{
	private DesignItem primarySelection;

	private DesignItem primarySelectionParent;

	/// <summary>
	/// Is called after the extension server is initialized and the Context property has been set.
	/// </summary>
	protected override void OnInitialized()
	{
		base.OnInitialized();
		Services.Selection.PrimarySelectionChanged += OnPrimarySelectionChanged;
	}

	private void OnPrimarySelectionChanged(object sender, EventArgs e)
	{
		DesignItem designItem = Services.Selection.PrimarySelection;
		if (primarySelection != designItem)
		{
			if (primarySelection != null)
			{
				primarySelection.ParentChanged -= OnParentChanged;
			}
			if (designItem != null)
			{
				designItem.ParentChanged += OnParentChanged;
			}
			primarySelection = designItem;
			OnParentChanged(sender, e);
		}
	}

	private DesignItem getControlContainerDesignItem(DesignItem di, bool bContainCanvas = true)
	{
		if (di == null)
		{
			return null;
		}
		if (di.View is IControlContainer)
		{
			return di;
		}
		if (bContainCanvas && (di.View is Canvas || di.View is Grid))
		{
			return di;
		}
		for (DesignItem parent = di.Parent; parent != null; parent = parent.Parent)
		{
			if (parent.View is IControlContainer)
			{
				return parent;
			}
			if (bContainCanvas && (di.View is Canvas || di.View is Grid))
			{
				return parent;
			}
		}
		return null;
	}

	private void OnParentChanged(object sender, EventArgs e)
	{
		DesignItem designItem = ((primarySelection != null) ? primarySelection.Parent : null);
		if (designItem != null && (designItem.View is Canvas || designItem.View is Grid))
		{
			DesignItem controlContainerDesignItem = getControlContainerDesignItem(designItem, bContainCanvas: false);
			if (controlContainerDesignItem != null)
			{
				designItem = controlContainerDesignItem;
			}
		}
		if (primarySelectionParent != designItem)
		{
			DesignItem designItem2 = primarySelectionParent;
			primarySelectionParent = designItem;
			ReapplyExtensions(new DesignItem[2] { designItem2, designItem });
		}
	}

	/// <summary>
	/// Gets if the item is the primary selection.
	/// </summary>
	public override bool ShouldApplyExtensions(DesignItem extendedItem)
	{
		return primarySelectionParent == extendedItem;
	}
}
