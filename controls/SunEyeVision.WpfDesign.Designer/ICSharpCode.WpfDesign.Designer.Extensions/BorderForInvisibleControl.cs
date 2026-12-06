using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

public class BorderForInvisibleControl : PermanentAdornerProvider
{
	private AdornerPanel adornerPanel;

	private AdornerPanel cachedAdornerPanel;

	protected override void OnInitialized()
	{
		base.OnInitialized();
		if (ExtendedItem.Component is Border)
		{
			ExtendedItem.PropertyChanged += (object s, PropertyChangedEventArgs e) =>
			{
				UpdateAdorner();
			};
		}
		if (ExtendedItem.Component is ContentControl && !(ExtendedItem.Component.GetType() == typeof(ContentControl)))
		{
			return;
		}
		UpdateAdorner();
		if (ExtendedItem.Component is UIElement uIElement)
		{
			uIElement.IsVisibleChanged += (object s, DependencyPropertyChangedEventArgs e) =>
			{
				UpdateAdorner();
			};
		}
	}

	private void UpdateAdorner()
	{
		if (!(ExtendedItem.Component is UIElement uIElement))
		{
			return;
		}
		Border border = uIElement as Border;
		if (uIElement.IsVisible && (border == null || IsAnyBorderEdgeInvisible(border)))
		{
			CreateAdorner();
			if (border != null)
			{
				Border border2 = (Border)adornerPanel.Children[0];
				if (IsBorderBrushInvisible(border))
				{
					border2.BorderThickness = new Thickness(1.0);
				}
				else
				{
					border2.BorderThickness = new Thickness((!(border.BorderThickness.Left > 0.0)) ? 1 : 0, (!(border.BorderThickness.Top > 0.0)) ? 1 : 0, (!(border.BorderThickness.Right > 0.0)) ? 1 : 0, (!(border.BorderThickness.Bottom > 0.0)) ? 1 : 0);
				}
			}
		}
		else
		{
			RemoveAdorner();
		}
	}

	private bool IsAnyBorderEdgeInvisible(Border border)
	{
		return IsBorderBrushInvisible(border) || border.BorderThickness.Left == 0.0 || border.BorderThickness.Top == 0.0 || border.BorderThickness.Right == 0.0 || border.BorderThickness.Bottom == 0.0;
	}

	private bool IsBorderBrushInvisible(Border border)
	{
		return border.BorderBrush == null || border.BorderBrush == Brushes.Transparent;
	}

	private void CreateAdorner()
	{
		if (adornerPanel == null)
		{
			if (cachedAdornerPanel == null)
			{
				cachedAdornerPanel = new AdornerPanel();
				cachedAdornerPanel.Order = AdornerOrder.Background;
				Border border = new Border();
				border.BorderThickness = new Thickness(1.0);
				border.BorderBrush = new SolidColorBrush(Color.FromRgb(204, 204, 204));
				border.IsHitTestVisible = false;
				AdornerPanel.SetPlacement(border, AdornerPlacement.FillContent);
				cachedAdornerPanel.Children.Add(border);
			}
			adornerPanel = cachedAdornerPanel;
			Adorners.Add(adornerPanel);
		}
	}

	private void RemoveAdorner()
	{
		if (adornerPanel != null)
		{
			Adorners.Remove(adornerPanel);
			adornerPanel = null;
		}
	}
}
