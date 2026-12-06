using System;

namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// Applies an extension to the primary selection.
/// </summary>
public class PrimarySelectionExtensionServer : DefaultExtensionServer
{
	private DesignItem oldPrimarySelection;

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
		DesignItem primarySelection = Services.Selection.PrimarySelection;
		if (oldPrimarySelection != primarySelection)
		{
			if (oldPrimarySelection == null)
			{
				ReapplyExtensions(new DesignItem[1] { primarySelection });
			}
			else if (primarySelection == null)
			{
				ReapplyExtensions(new DesignItem[1] { oldPrimarySelection });
			}
			else
			{
				ReapplyExtensions(new DesignItem[2] { oldPrimarySelection, primarySelection });
			}
			oldPrimarySelection = primarySelection;
		}
	}

	/// <summary>
	/// Gets if the item is the primary selection.
	/// </summary>
	public override bool ShouldApplyExtensions(DesignItem extendedItem)
	{
		return Services.Selection.PrimarySelection == extendedItem;
	}
}
