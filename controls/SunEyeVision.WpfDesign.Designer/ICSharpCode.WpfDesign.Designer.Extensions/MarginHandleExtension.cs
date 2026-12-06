using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(FrameworkElement))]
[ExtensionServer(typeof(PrimarySelectionExtensionServer))]
public class MarginHandleExtension : AdornerProvider
{
	private MarginHandle[] _handles;

	private MarginHandle _leftHandle;

	private MarginHandle _topHandle;

	private MarginHandle _rightHandle;

	private MarginHandle _bottomHandle;

	private Grid _grid;

	private bool IsGrid(Type t)
	{
		if (t == typeof(Grid))
		{
			return true;
		}
		Type baseType = t.BaseType;
		return baseType != null && IsGrid(baseType);
	}

	protected override void OnInitialized()
	{
		base.OnInitialized();
		if (ExtendedItem.Parent == null || !IsGrid(ExtendedItem.Parent.ComponentType))
		{
			return;
		}
		FrameworkElement frameworkElement = (FrameworkElement)ExtendedItem.Component;
		AdornerPanel adornerPanel = new AdornerPanel();
		if (frameworkElement.LayoutTransform.Value == Matrix.Identity && frameworkElement.RenderTransform.Value == Matrix.Identity)
		{
			_grid = ExtendedItem.Parent.View as Grid;
			_handles = new MarginHandle[4]
			{
				(_leftHandle = new MarginHandle(ExtendedItem, adornerPanel, HandleOrientation.Left)),
				(_topHandle = new MarginHandle(ExtendedItem, adornerPanel, HandleOrientation.Top)),
				(_rightHandle = new MarginHandle(ExtendedItem, adornerPanel, HandleOrientation.Right)),
				(_bottomHandle = new MarginHandle(ExtendedItem, adornerPanel, HandleOrientation.Bottom))
			};
			MarginHandle[] handles = _handles;
			foreach (MarginHandle marginHandle in handles)
			{
				marginHandle.IsHitTestVisible = false;
			}
		}
		if (adornerPanel != null)
		{
			Adorners.Add(adornerPanel);
		}
	}

	private void OnMouseDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
		int num = (int)ExtendedItem.Properties.GetAttachedProperty(Grid.RowProperty).ValueOnInstance;
		int num2 = (int)ExtendedItem.Properties.GetAttachedProperty(Grid.RowSpanProperty).ValueOnInstance;
		int num3 = (int)ExtendedItem.Properties.GetAttachedProperty(Grid.ColumnProperty).ValueOnInstance;
		int num4 = (int)ExtendedItem.Properties.GetAttachedProperty(Grid.ColumnSpanProperty).ValueOnInstance;
		Thickness thickness = (Thickness)ExtendedItem.Properties[FrameworkElement.MarginProperty].ValueOnInstance;
		Point location = ExtendedItem.View.TranslatePoint(default, _grid);
		Rect rect = new Rect(location, PlacementOperation.GetRealElementSize(ExtendedItem.View));
		MarginHandle marginHandle = null;
		if (sender is MarginHandle)
		{
			marginHandle = sender as MarginHandle;
		}
		if (sender is MarginStub)
		{
			marginHandle = ((MarginStub)sender).Handle;
		}
		if (marginHandle != null)
		{
			switch (marginHandle.Orientation)
			{
			case HandleOrientation.Left:
				if (_rightHandle.Visibility == Visibility.Visible)
				{
					if (_leftHandle.Visibility == Visibility.Visible)
					{
						thickness.Left = 0.0;
						ExtendedItem.Properties[FrameworkElement.WidthProperty].SetValue(rect.Width);
						ExtendedItem.Properties[FrameworkElement.HorizontalAlignmentProperty].SetValue(HorizontalAlignment.Right);
					}
					else
					{
						double left = rect.Left - GetColumnOffset(num3);
						thickness.Left = left;
						ExtendedItem.Properties[FrameworkElement.HorizontalAlignmentProperty].Reset();
						ExtendedItem.Properties[FrameworkElement.WidthProperty].Reset();
					}
				}
				else if (_leftHandle.Visibility == Visibility.Visible)
				{
					thickness.Left = 0.0;
					double right = GetColumnOffset(num3 + num4) - rect.Right;
					thickness.Right = right;
					ExtendedItem.Properties[FrameworkElement.WidthProperty].SetValue(rect.Width);
					ExtendedItem.Properties[FrameworkElement.HorizontalAlignmentProperty].SetValue(HorizontalAlignment.Right);
				}
				else
				{
					double left2 = rect.Left - GetColumnOffset(num3);
					thickness.Left = left2;
					ExtendedItem.Properties[FrameworkElement.HorizontalAlignmentProperty].SetValue(HorizontalAlignment.Left);
				}
				break;
			case HandleOrientation.Top:
				if (_bottomHandle.Visibility == Visibility.Visible)
				{
					if (_topHandle.Visibility == Visibility.Visible)
					{
						thickness.Top = 0.0;
						ExtendedItem.Properties[FrameworkElement.HeightProperty].SetValue(rect.Height);
						ExtendedItem.Properties[FrameworkElement.VerticalAlignmentProperty].SetValue(VerticalAlignment.Bottom);
					}
					else
					{
						double top2 = rect.Top - GetRowOffset(num);
						thickness.Top = top2;
						ExtendedItem.Properties[FrameworkElement.VerticalAlignmentProperty].Reset();
						ExtendedItem.Properties[FrameworkElement.HeightProperty].Reset();
					}
				}
				else if (_topHandle.Visibility == Visibility.Visible)
				{
					thickness.Top = 0.0;
					double bottom3 = GetRowOffset(num + num2) - rect.Bottom;
					thickness.Bottom = bottom3;
					ExtendedItem.Properties[FrameworkElement.HeightProperty].SetValue(rect.Height);
					ExtendedItem.Properties[FrameworkElement.VerticalAlignmentProperty].SetValue(VerticalAlignment.Bottom);
				}
				else
				{
					double top3 = rect.Top - GetRowOffset(num);
					thickness.Top = top3;
					ExtendedItem.Properties[FrameworkElement.VerticalAlignmentProperty].SetValue(VerticalAlignment.Top);
				}
				break;
			case HandleOrientation.Right:
				if (_leftHandle.Visibility == Visibility.Visible)
				{
					if (_rightHandle.Visibility == Visibility.Visible)
					{
						thickness.Right = 0.0;
						ExtendedItem.Properties[FrameworkElement.WidthProperty].SetValue(rect.Width);
						ExtendedItem.Properties[FrameworkElement.HorizontalAlignmentProperty].SetValue(HorizontalAlignment.Left);
					}
					else
					{
						double right2 = GetColumnOffset(num3 + num4) - rect.Right;
						thickness.Right = right2;
						ExtendedItem.Properties[FrameworkElement.HorizontalAlignmentProperty].Reset();
						ExtendedItem.Properties[FrameworkElement.WidthProperty].Reset();
					}
				}
				else if (_rightHandle.Visibility == Visibility.Visible)
				{
					thickness.Right = 0.0;
					double left3 = rect.Left - GetColumnOffset(num3);
					thickness.Left = left3;
					ExtendedItem.Properties[FrameworkElement.WidthProperty].SetValue(rect.Width);
					ExtendedItem.Properties[FrameworkElement.HorizontalAlignmentProperty].SetValue(HorizontalAlignment.Left);
				}
				else
				{
					double right3 = GetColumnOffset(num3 + num4) - rect.Right;
					thickness.Right = right3;
					ExtendedItem.Properties[FrameworkElement.HorizontalAlignmentProperty].SetValue(HorizontalAlignment.Right);
				}
				break;
			case HandleOrientation.Bottom:
				if (_topHandle.Visibility == Visibility.Visible)
				{
					if (_bottomHandle.Visibility == Visibility.Visible)
					{
						thickness.Bottom = 0.0;
						ExtendedItem.Properties[FrameworkElement.HeightProperty].SetValue(rect.Height);
						ExtendedItem.Properties[FrameworkElement.VerticalAlignmentProperty].SetValue(VerticalAlignment.Top);
					}
					else
					{
						double bottom = GetRowOffset(num + num2) - rect.Bottom;
						thickness.Bottom = bottom;
						ExtendedItem.Properties[FrameworkElement.VerticalAlignmentProperty].Reset();
						ExtendedItem.Properties[FrameworkElement.HeightProperty].Reset();
					}
				}
				else if (_bottomHandle.Visibility == Visibility.Visible)
				{
					thickness.Bottom = 0.0;
					double top = rect.Top - GetRowOffset(num);
					thickness.Top = top;
					ExtendedItem.Properties[FrameworkElement.HeightProperty].SetValue(rect.Height);
					ExtendedItem.Properties[FrameworkElement.VerticalAlignmentProperty].SetValue(VerticalAlignment.Top);
				}
				else
				{
					double bottom2 = GetRowOffset(num + num2) - rect.Bottom;
					thickness.Bottom = bottom2;
					ExtendedItem.Properties[FrameworkElement.VerticalAlignmentProperty].SetValue(VerticalAlignment.Bottom);
				}
				break;
			}
		}
		ExtendedItem.Properties[FrameworkElement.MarginProperty].SetValue(thickness);
	}

	private double GetColumnOffset(int index)
	{
		if (_grid != null)
		{
			if (index == 0)
			{
				return 0.0;
			}
			if (index < _grid.ColumnDefinitions.Count)
			{
				return _grid.ColumnDefinitions[index].Offset;
			}
			return _grid.ActualWidth;
		}
		return 0.0;
	}

	private double GetRowOffset(int index)
	{
		if (_grid != null)
		{
			if (index == 0)
			{
				return 0.0;
			}
			if (index < _grid.RowDefinitions.Count)
			{
				return _grid.RowDefinitions[index].Offset;
			}
			return _grid.ActualHeight;
		}
		return 0.0;
	}

	public void HideHandles()
	{
		if (_handles != null)
		{
			MarginHandle[] handles = _handles;
			foreach (MarginHandle marginHandle in handles)
			{
				marginHandle.ShouldBeVisible = false;
				marginHandle.Visibility = Visibility.Hidden;
			}
		}
	}

	public void ShowHandles()
	{
		if (_handles != null)
		{
			MarginHandle[] handles = _handles;
			foreach (MarginHandle marginHandle in handles)
			{
				marginHandle.ShouldBeVisible = true;
				marginHandle.Visibility = Visibility.Visible;
				marginHandle.DecideVisiblity(marginHandle.HandleLength);
			}
		}
	}
}
