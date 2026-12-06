using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.Interfaces;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Provides <see cref="T:ICSharpCode.WpfDesign.IPlacementBehavior" /> for <see cref="T:System.Windows.Controls.StackPanel" />.
/// </summary>
[ExtensionFor(typeof(StackPanel), OverrideExtension = typeof(DefaultPlacementBehavior))]
public class StackPanelPlacementSupport : DefaultPlacementBehavior
{
	private StackPanel _stackPanel;

	private AdornerPanel _adornerPanel;

	private Rectangle _rectangle = new Rectangle();

	private readonly List<Rect> _rects = new List<Rect>();

	private bool _isItemGettingResized;

	private int _indexToInsert;

	protected override void OnInitialized()
	{
		base.OnInitialized();
		_stackPanel = ExtendedItem.View as StackPanel;
		IObservableList<DesignItem> collectionElements = ExtendedItem.ContentProperty.CollectionElements;
		foreach (DesignItem item in collectionElements)
		{
			Point location = item.View.TranslatePoint(new Point(0.0, 0.0), ExtendedItem.View);
			_rects.Add(new Rect(location, item.View.RenderSize));
		}
	}

	public override void BeginPlacement(PlacementOperation operation)
	{
		base.BeginPlacement(operation);
		if (_rects.Count > 0)
		{
			_rects.Clear();
		}
		IObservableList<DesignItem> collectionElements = ExtendedItem.ContentProperty.CollectionElements;
		foreach (DesignItem item in collectionElements)
		{
			Point location = item.View.TranslatePoint(new Point(0.0, 0.0), ExtendedItem.View);
			_rects.Add(new Rect(location, item.View.RenderSize));
		}
		if (_adornerPanel != null && ExtendedItem.Services.DesignPanel.Adorners.Contains(_adornerPanel))
		{
			ExtendedItem.Services.DesignPanel.Adorners.Remove(_adornerPanel);
		}
		_adornerPanel = new AdornerPanel();
		_rectangle = new Rectangle();
		_adornerPanel.SetAdornedElement(ExtendedItem.View, ExtendedItem);
		_adornerPanel.Children.Add(_rectangle);
		ExtendedItem.Services.DesignPanel.Adorners.Add(_adornerPanel);
	}

	public override void EndPlacement(PlacementOperation operation)
	{
		base.EndPlacement(operation);
		if (_adornerPanel != null && ExtendedItem.Services.DesignPanel.Adorners.Contains(_adornerPanel))
		{
			ExtendedItem.Services.DesignPanel.Adorners.Remove(_adornerPanel);
		}
	}

	public override void EnterContainer(PlacementOperation operation)
	{
		base.EnterContainer(operation);
		_rectangle.Visibility = Visibility.Visible;
	}

	public override void LeaveContainer(PlacementOperation operation)
	{
		base.LeaveContainer(operation);
		_rectangle.Visibility = Visibility.Hidden;
	}

	public override void SetPosition(PlacementInformation info)
	{
		base.SetPosition(info);
		IEnumerable<ResizeThumbExtension> enumerable = info.Item.Extensions.OfType<ResizeThumbExtension>();
		if (enumerable != null && enumerable.Count() != 0)
		{
			ResizeThumbExtension resizeThumbExtension = enumerable.First();
			_isItemGettingResized = resizeThumbExtension.IsResizing;
		}
		if (_stackPanel != null && !_isItemGettingResized)
		{
			if (_stackPanel.Orientation == Orientation.Vertical)
			{
				double offset = FindHorizontalRectanglePlacementOffset(info.Bounds);
				DrawHorizontalRectangle(offset);
			}
			else
			{
				double offset2 = FindVerticalRectanglePlacementOffset(info.Bounds);
				DrawVerticalRectangle(offset2);
			}
			ChangePositionTo(info.Item, _indexToInsert);
		}
	}

	private void ChangePositionTo(DesignItem element, int index)
	{
		if (ExtendedItem.ContentProperty != null && ExtendedItem.ContentProperty.IsCollection)
		{
			IObservableList<DesignItem> collectionElements = ExtendedItem.ContentProperty.CollectionElements;
			int num = collectionElements.IndexOf(element);
			if (num >= 0 && index > num)
			{
				index--;
			}
			collectionElements.Remove(element);
			collectionElements.Insert(index, element);
		}
	}

	private double FindHorizontalRectanglePlacementOffset(Rect rect)
	{
		_rects.Sort((Rect r1, Rect r2) => r1.Top.CompareTo(r2.Top));
		double num = (rect.Top + rect.Bottom) / 2.0;
		for (int num2 = 0; num2 < _rects.Count; num2++)
		{
			double num3 = (_rects[num2].Top + _rects[num2].Bottom) / 2.0;
			if (num3 >= num)
			{
				_indexToInsert = num2;
				return _rects[num2].Top;
			}
		}
		_indexToInsert = _rects.Count;
		return (_rects.Count > 0) ? _rects.Last().Bottom : 0.0;
	}

	private double FindVerticalRectanglePlacementOffset(Rect rect)
	{
		_rects.Sort((Rect r1, Rect r2) => r1.Left.CompareTo(r2.Left));
		double num = (rect.Left + rect.Right) / 2.0;
		for (int num2 = 0; num2 < _rects.Count; num2++)
		{
			double num3 = (_rects[num2].Left + _rects[num2].Top) / 2.0;
			if (num3 >= num)
			{
				_indexToInsert = num2;
				return _rects[num2].Left;
			}
		}
		_indexToInsert = _rects.Count;
		return (_rects.Count > 0) ? _rects.Last().Right : 0.0;
	}

	private void DrawHorizontalRectangle(double offset)
	{
		_rectangle.Height = 2.0;
		_rectangle.Fill = Brushes.Black;
		RelativePlacement placement = new RelativePlacement(HorizontalAlignment.Stretch, VerticalAlignment.Top)
		{
			YOffset = offset
		};
		AdornerPanel.SetPlacement(_rectangle, placement);
	}

	private void DrawVerticalRectangle(double offset)
	{
		_rectangle.Width = 2.0;
		_rectangle.Fill = Brushes.Black;
		RelativePlacement placement = new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Stretch)
		{
			XOffset = offset
		};
		AdornerPanel.SetPlacement(_rectangle, placement);
	}
}
