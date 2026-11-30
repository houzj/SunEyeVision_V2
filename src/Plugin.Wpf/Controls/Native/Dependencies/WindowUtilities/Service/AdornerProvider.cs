using System.Collections.ObjectModel;
using System.Windows;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public abstract class AdornerProvider : DefaultExtension
{
	private readonly Collection<AdornerPanel> _adorners;

	private bool isVisible;

	public Collection<AdornerPanel> Adorners => _adorners;

	protected AdornerProvider()
	{
		_adorners = new Collection<AdornerPanel>();
	}

	protected override void OnInitialized()
	{
		base.OnInitialized();
		isVisible = true;
		foreach (AdornerPanel adorner in _adorners)
		{
			OnAdornerAdd(adorner);
		}
	}

	internal void OnAdornerAdd(AdornerPanel item)
	{
		if (isVisible)
		{
			item.SetAdornedElement(ExtendedItem as UIElement, ExtendedItem);
			Services.GetService<IExtensionProvidePanel>()?.Adorners.Add(item);
		}
	}

	protected override void OnRemove()
	{
		base.OnRemove();
		foreach (AdornerPanel adorner in _adorners)
		{
			OnAdornerRemove(adorner);
		}
		isVisible = false;
	}

	internal void OnAdornerRemove(AdornerPanel item)
	{
		if (isVisible)
		{
			Services.GetService<IExtensionProvidePanel>()?.Adorners.Remove(item);
		}
	}
}
