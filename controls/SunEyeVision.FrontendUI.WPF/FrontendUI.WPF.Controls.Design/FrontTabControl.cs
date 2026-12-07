using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ICSharpCode.WpfDesign.Designer;

namespace SunEyeVision.FrontendUI.WPF.Controls.Design;

public class FrontTabControl : TabControl
{
	public static readonly DependencyProperty LockedProperty;

	private const string SelectedContentHostTemplateName = "PART_SelectedContentHost";

	private ContentPresenter _contentPresenter;

	public bool Locked
	{
		get
		{
			return (bool)GetValue(LockedProperty);
		}
		set
		{
			SetValue(LockedProperty, value);
		}
	}

	public DesignSurface MainDesignSurface
	{
		get
		{
			if (Items.Count == 0)
			{
				return null;
			}
			return (!(Items[0] is FrontTabItem frontTabItem)) ? null : frontTabItem.DesignSurface;
		}
	}

	public DesignSurface CurrentDesignSurface
	{
		get
		{
			if (Items.Count == 0)
			{
				return null;
			}
			if (SelectedIndex < 0)
			{
				return null;
			}
			if (SelectedIndex > Items.Count - 1)
			{
				return null;
			}
			return (!(Items[SelectedIndex] is FrontTabItem frontTabItem)) ? null : frontTabItem.DesignSurface;
		}
	}

	public FrontTabItem CurTabItem => SelectedItem as FrontTabItem;

	static FrontTabControl()
	{
		LockedProperty = DependencyProperty.Register("Locked", typeof(bool), typeof(FrontTabControl), new PropertyMetadata(false));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FrontTabControl), new FrameworkPropertyMetadata(typeof(FrontTabControl)));
	}

	private ContentPresenter GetSelectedContentPresenter()
	{
		return _contentPresenter ?? (_contentPresenter = GetTemplateChild("PART_SelectedContentHost") as ContentPresenter);
	}

	public void FocusDesigner()
	{
		GetSelectedContentPresenter()?.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
	}

	private void SetTabItemsHighLight(IList tabs, bool highLight = false)
	{
	}

	private void SetParentHighLight(FrontTabItem tabItem, bool highLight = false)
	{
	}

	private void SetChildHighLight(FrontTabItem tabItem, bool highLight = false)
	{
	}

	private void Navigate(FrontTabItem tabItem)
	{
		int selectedIndex = -1;
		for (int i = 0; i < Items.Count; i++)
		{
			if (Items[i] is FrontTabItem frontTabItem && frontTabItem == tabItem)
			{
				selectedIndex = i;
				break;
			}
		}
		SelectedIndex = selectedIndex;
	}

	public void Navigate(object datacontext)
	{
		if (datacontext is FrontTabItem tabItem)
		{
			Navigate(tabItem);
			return;
		}
		int itemIndex = GetItemIndex(datacontext);
		if (itemIndex >= 0)
		{
			SelectedIndex = itemIndex;
		}
	}

	public FrontTabItem GetItem(object datacontext)
	{
		int itemIndex = GetItemIndex(datacontext);
		if (itemIndex < 0)
		{
			return null;
		}
		return Items[itemIndex] as FrontTabItem;
	}

	public int GetItemIndex(object datacontext)
	{
		int result = -1;
		for (int i = 0; i < Items.Count; i++)
		{
			if (Items[i] is FrontTabItem frontTabItem && frontTabItem.DataContext == datacontext)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public void Remove(object datacontext, bool direct = false)
	{
		GetItem(datacontext)?.RemoveSelf(direct);
	}
}
