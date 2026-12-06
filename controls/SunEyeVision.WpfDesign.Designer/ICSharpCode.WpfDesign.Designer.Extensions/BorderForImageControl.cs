using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(Image))]
public class BorderForImageControl : PermanentAdornerProvider
{
	private AdornerPanel adornerPanel;

	private AdornerPanel cachedAdornerPanel;

	private Border border;

	protected override void OnInitialized()
	{
		base.OnInitialized();
		ExtendedItem.PropertyChanged += OnPropertyChanged;
		UpdateAdorner();
	}

	protected override void OnRemove()
	{
		ExtendedItem.PropertyChanged -= OnPropertyChanged;
		base.OnRemove();
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (sender == null || e.PropertyName == "Width" || e.PropertyName == "Height")
		{
			((DesignPanel)ExtendedItem.Services.DesignPanel).AdornerLayer.UpdateAdornersForElement(ExtendedItem.View, forceInvalidate: true);
		}
	}

	private void UpdateAdorner()
	{
		if (ExtendedItem.Component is UIElement)
		{
			CreateAdorner();
		}
	}

	private void CreateAdorner()
	{
		if (adornerPanel == null)
		{
			if (cachedAdornerPanel == null)
			{
				cachedAdornerPanel = new AdornerPanel();
				cachedAdornerPanel.Order = AdornerOrder.Background;
				border = new Border();
				border.BorderThickness = new Thickness(1.0);
				border.BorderBrush = new SolidColorBrush(Color.FromRgb(204, 204, 204));
				border.Background = Brushes.Transparent;
				border.IsHitTestVisible = true;
				border.MouseDown += border_MouseDown;
				border.MinWidth = 1.0;
				border.MinHeight = 1.0;
				AdornerPanel.SetPlacement(border, AdornerPlacement.FillContent);
				cachedAdornerPanel.Children.Add(border);
			}
			adornerPanel = cachedAdornerPanel;
			Adorners.Add(adornerPanel);
		}
	}

	private void border_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (!Keyboard.IsKeyDown(Key.LeftAlt) && ((Image)ExtendedItem.View).Source == null)
		{
			e.Handled = true;
			ExtendedItem.Services.Selection.SetSelectedComponents(new DesignItem[1] { ExtendedItem }, SelectionTypes.Auto);
			((DesignPanel)ExtendedItem.Services.DesignPanel).Focus();
		}
	}
}
