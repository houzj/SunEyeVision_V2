using System.Linq;
using System.Windows.Input;
using ICSharpCode.WpfDesign.Designer.Controls;

namespace ICSharpCode.WpfDesign.Designer;

/// <summary>
/// Manages the Focus/Primary Selection using TAB for down-the-tree navigation and Shift+TAB for up-the-tree navigation. 
/// </summary>
internal class FocusNavigator
{
	private readonly DesignSurface _surface;

	private KeyBinding _tabBinding;

	private KeyBinding _shiftTabBinding;

	public FocusNavigator(DesignSurface surface)
	{
		_surface = surface;
	}

	/// <summary>
	/// Starts the navigator on the Design surface and add bindings.
	/// </summary>
	public void Start()
	{
		RelayCommand command = new RelayCommand(MoveFocusForward, CanMoveFocusForward);
		RelayCommand command2 = new RelayCommand(MoveFocusBack, CanMoveFocusBack);
		_tabBinding = new KeyBinding(command, new KeyGesture(Key.Tab));
		_shiftTabBinding = new KeyBinding(command2, new KeyGesture(Key.Tab, ModifierKeys.Shift));
		if (_surface.DesignContext.Services.GetService(typeof(IKeyBindingService)) is IKeyBindingService keyBindingService)
		{
			keyBindingService.RegisterBinding(_tabBinding);
			keyBindingService.RegisterBinding(_shiftTabBinding);
		}
	}

	/// <summary>
	/// De-register the bindings from the Design Surface
	/// </summary>
	public void End()
	{
		if (_surface.DesignContext.Services.GetService(typeof(IKeyBindingService)) is IKeyBindingService keyBindingService)
		{
			keyBindingService.DeregisterBinding(_tabBinding);
			keyBindingService.DeregisterBinding(_shiftTabBinding);
		}
	}

	/// <summary>
	/// Moves the Foucus down the tree.
	/// </summary>        
	private void MoveFocusForward()
	{
		DesignSurface surface = _surface;
		if (surface == null)
		{
			return;
		}
		DesignContext designContext = surface.DesignContext;
		ISelectionService selection = designContext.Services.Selection;
		DesignItem primarySelection = selection.PrimarySelection;
		selection.SetSelectedComponents(selection.SelectedItems, SelectionTypes.Remove);
		if (primarySelection != GetLastElement())
		{
			if (primarySelection.ContentProperty != null)
			{
				if (primarySelection.ContentProperty.IsCollection)
				{
					if (primarySelection.ContentProperty.CollectionElements.Count != 0)
					{
						if (ModelTools.CanSelectComponent(primarySelection.ContentProperty.CollectionElements.First()))
						{
							selection.SetSelectedComponents(new DesignItem[1] { primarySelection.ContentProperty.CollectionElements.First() }, SelectionTypes.Primary);
						}
						else
						{
							SelectNextInPeers(primarySelection);
						}
					}
					else
					{
						SelectNextInPeers(primarySelection);
					}
				}
				else if (primarySelection.ContentProperty.Value != null)
				{
					if (ModelTools.CanSelectComponent(primarySelection.ContentProperty.Value))
					{
						selection.SetSelectedComponents(new DesignItem[1] { primarySelection.ContentProperty.Value }, SelectionTypes.Primary);
					}
					else
					{
						SelectNextInPeers(primarySelection);
					}
				}
				else
				{
					SelectNextInPeers(primarySelection);
				}
			}
			else
			{
				SelectNextInPeers(primarySelection);
			}
		}
		else
		{
			selection.SetSelectedComponents(new DesignItem[1] { designContext.RootItem }, SelectionTypes.Primary);
		}
	}

	/// <summary>
	/// Checks if focus navigation should be for down-the-tree be done.
	/// </summary>
	private bool CanMoveFocusForward()
	{
		DesignSurface surface = _surface;
		if (surface != null && Keyboard.FocusedElement == surface._designPanel)
		{
			return true;
		}
		return false;
	}

	/// <summary>
	/// Moves focus up-the-tree.
	/// </summary>        
	private void MoveFocusBack()
	{
		DesignSurface surface = _surface;
		if (surface == null)
		{
			return;
		}
		DesignContext designContext = surface.DesignContext;
		ISelectionService selection = designContext.Services.Selection;
		DesignItem primarySelection = selection.PrimarySelection;
		if (primarySelection != designContext.RootItem)
		{
			if (primarySelection.Parent != null && primarySelection.Parent.ContentProperty.IsCollection)
			{
				int num = primarySelection.Parent.ContentProperty.CollectionElements.IndexOf(primarySelection);
				if (num != 0)
				{
					if (ModelTools.CanSelectComponent(primarySelection.Parent.ContentProperty.CollectionElements.ElementAt(num - 1)))
					{
						selection.SetSelectedComponents(new DesignItem[1] { primarySelection.Parent.ContentProperty.CollectionElements.ElementAt(num - 1) }, SelectionTypes.Primary);
					}
				}
				else if (ModelTools.CanSelectComponent(primarySelection.Parent))
				{
					selection.SetSelectedComponents(new DesignItem[1] { primarySelection.Parent }, SelectionTypes.Primary);
				}
			}
			else if (ModelTools.CanSelectComponent(primarySelection.Parent))
			{
				selection.SetSelectedComponents(new DesignItem[1] { primarySelection.Parent }, SelectionTypes.Primary);
			}
		}
		else
		{
			selection.SetSelectedComponents(new DesignItem[1] { GetLastElement() }, SelectionTypes.Primary);
		}
	}

	/// <summary>
	/// Checks if focus navigation for the up-the-tree should be done.
	/// </summary>
	private bool CanMoveFocusBack()
	{
		DesignSurface surface = _surface;
		if (surface != null && Keyboard.FocusedElement == surface._designPanel)
		{
			return true;
		}
		return false;
	}

	/// <summary>
	/// Gets the last element in the element hierarchy.
	/// </summary>        
	private DesignItem GetLastElement()
	{
		DesignItem designItem = _surface.DesignContext.RootItem;
		while (designItem != null && designItem.ContentProperty != null)
		{
			if (designItem.ContentProperty.IsCollection)
			{
				if (designItem.ContentProperty.CollectionElements.Count == 0 || !ModelTools.CanSelectComponent(designItem.ContentProperty.CollectionElements.Last()))
				{
					break;
				}
				designItem = designItem.ContentProperty.CollectionElements.Last();
			}
			else
			{
				if (designItem.ContentProperty.Value == null)
				{
					break;
				}
				designItem = designItem.ContentProperty.Value;
			}
		}
		return designItem;
	}

	/// <summary>
	/// Select the next element in the element collection if <paramref name="item" /> parent's had it's content property as collection.
	/// </summary>        
	private void SelectNextInPeers(DesignItem item)
	{
		ISelectionService selection = _surface.DesignContext.Services.Selection;
		if (item.Parent != null && item.Parent.ContentProperty != null && item.Parent.ContentProperty.IsCollection)
		{
			int num = item.Parent.ContentProperty.CollectionElements.IndexOf(item);
			if (num != item.Parent.ContentProperty.CollectionElements.Count)
			{
				selection.SetSelectedComponents(new DesignItem[1] { item.Parent.ContentProperty.CollectionElements.ElementAt(num + 1) }, SelectionTypes.Primary);
			}
		}
	}
}
