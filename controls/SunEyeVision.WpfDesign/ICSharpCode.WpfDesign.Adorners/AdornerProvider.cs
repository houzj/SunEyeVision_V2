using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Adorners;

/// <summary>
/// Base class for extensions that present adorners on the screen.
/// </summary>
/// <remarks>
/// Cider adorner introduction:
/// http://blogs.msdn.com/jnak/archive/2006/04/24/580393.aspx
/// <quote>
/// Adorners are WPF elements that float on top of the design surface and track the
/// size and location of the elements they are adorning. All of the UI the designer
/// presents to the user, including snap lines, grab handles and grid rulers,
/// is composed of these adorners.
/// </quote>
/// About design-time adorners and their placement:
/// read http://myfun.spaces.live.com/blog/cns!AC1291870308F748!240.entry
/// and http://myfun.spaces.live.com/blog/cns!AC1291870308F748!242.entry
/// </remarks>
public abstract class AdornerProvider : DefaultExtension
{
	/// <summary>
	/// Describes a collection of adorner visuals.
	/// </summary>
	private sealed class AdornerPanelCollection : Collection<AdornerPanel>
	{
		private readonly AdornerProvider _provider;

		internal AdornerPanelCollection(AdornerProvider provider)
		{
			_provider = provider;
		}

		/// <summary />
		protected override void InsertItem(int index, AdornerPanel item)
		{
			base.InsertItem(index, item);
			_provider.OnAdornerAdd(item);
		}

		/// <summary />
		protected override void RemoveItem(int index)
		{
			_provider.OnAdornerRemove(base[index]);
			base.RemoveItem(index);
		}

		/// <summary />
		protected override void SetItem(int index, AdornerPanel item)
		{
			_provider.OnAdornerRemove(base[index]);
			base.SetItem(index, item);
			_provider.OnAdornerAdd(item);
		}

		/// <summary />
		protected override void ClearItems()
		{
			using (IEnumerator<AdornerPanel> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AdornerPanel current = enumerator.Current;
					_provider.OnAdornerRemove(current);
				}
			}
			base.ClearItems();
		}
	}

	private readonly AdornerPanelCollection _adorners;

	private bool isVisible;

	/// <summary>
	/// Gets the list of adorners displayed by this AdornerProvider.
	/// </summary>
	public Collection<AdornerPanel> Adorners => _adorners;

	/// <summary>
	/// Creates a new AdornerProvider instance.
	/// </summary>
	protected AdornerProvider()
	{
		_adorners = new AdornerPanelCollection(this);
	}

	/// <summary>
	/// Is called after the ExtendedItem was set.
	/// This methods displays the registered adorners
	/// </summary>
	protected override void OnInitialized()
	{
		base.OnInitialized();
		isVisible = true;
		foreach (AdornerPanel adorner in _adorners)
		{
			OnAdornerAdd(adorner);
		}
	}

	/// <summary>
	/// Is called when the extension is removed.
	/// This method hides the registered adorners.
	/// </summary>
	protected override void OnRemove()
	{
		base.OnRemove();
		foreach (AdornerPanel adorner in _adorners)
		{
			OnAdornerRemove(adorner);
		}
		isVisible = false;
	}

	/// <summary>
	/// Adds an UIElement as adorner with the specified placement.
	/// </summary>
	protected void AddAdorner(AdornerPlacement placement, AdornerOrder order, UIElement adorner)
	{
		AdornerPanel adornerPanel = new AdornerPanel();
		adornerPanel.Order = order;
		AdornerPanel.SetPlacement(adorner, placement);
		adornerPanel.Children.Add(adorner);
		Adorners.Add(adornerPanel);
	}

	/// <summary>
	/// Adds several UIElements as adorners with the specified placement.
	/// </summary>
	protected void AddAdorners(AdornerPlacement placement, params UIElement[] adorners)
	{
		AdornerPanel adornerPanel = new AdornerPanel();
		foreach (UIElement uIElement in adorners)
		{
			AdornerPanel.SetPlacement(uIElement, placement);
			adornerPanel.Children.Add(uIElement);
		}
		Adorners.Add(adornerPanel);
	}

	protected void AddAdornersToTop(AdornerPlacement placement, params UIElement[] adorners)
	{
		AdornerPanel adornerPanel = new AdornerPanel();
		foreach (UIElement uIElement in adorners)
		{
			AdornerPanel.SetPlacement(uIElement, placement);
			adornerPanel.Children.Add(uIElement);
		}
		Panel.SetZIndex(adornerPanel, 100);
		Adorners.Add(adornerPanel);
	}

	internal void OnAdornerAdd(AdornerPanel item)
	{
		if (isVisible)
		{
			item.SetAdornedElement(ExtendedItem.View, ExtendedItem);
			IDesignPanel service = Services.GetService<IDesignPanel>();
			service.Adorners.Add(item);
		}
	}

	internal void OnAdornerRemove(AdornerPanel item)
	{
		if (isVisible)
		{
			IDesignPanel service = Services.GetService<IDesignPanel>();
			service.Adorners.Remove(item);
		}
	}
}
