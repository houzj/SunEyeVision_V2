using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Services;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

public class SnaplinePlacementBehavior : RasterPlacementBehavior
{
	[DebuggerDisplay("Snapline: {Offset}")]
	protected class Snapline
	{
		public double Offset;

		public double Start;

		public double End;

		public bool RequireOverlap;

		public int Group;

		public double DrawOffset = 0.0;
	}

	public static readonly DependencyProperty DisableSnaplinesProperty = DependencyProperty.RegisterAttached("DisableSnaplines", typeof(bool), typeof(SnaplinePlacementBehavior), new PropertyMetadata(false));

	private AdornerPanel adornerPanel;

	private Canvas surface;

	private List<Snapline> horizontalMap;

	private List<Snapline> verticalMap;

	private double? baseline;

	private static double _snaplineMargin = 8.0;

	private static double _snaplineAccuracy = 5.0;

	public static double SnaplineMargin
	{
		get
		{
			return _snaplineMargin;
		}
		set
		{
			_snaplineMargin = value;
		}
	}

	public static double SnaplineAccuracy
	{
		get
		{
			return _snaplineAccuracy;
		}
		set
		{
			_snaplineAccuracy = value;
		}
	}

	public static bool GetDisableSnaplines(DependencyObject obj)
	{
		return (bool)obj.GetValue(DisableSnaplinesProperty);
	}

	public static void SetDisableSnaplines(DependencyObject obj, bool value)
	{
		obj.SetValue(DisableSnaplinesProperty, value);
	}

	public override void BeginPlacement(PlacementOperation operation)
	{
		base.BeginPlacement(operation);
		CreateSurface(operation);
	}

	public override void EndPlacement(PlacementOperation operation)
	{
		base.EndPlacement(operation);
		DeleteSurface();
	}

	public override void EnterContainer(PlacementOperation operation)
	{
		base.EnterContainer(operation);
		CreateSurface(operation);
	}

	public override void LeaveContainer(PlacementOperation operation)
	{
		base.LeaveContainer(operation);
		DeleteSurface();
	}

	public override Point PlacePoint(Point point)
	{
		if (surface == null)
		{
			return base.PlacePoint(point);
		}
		if (!(ExtendedItem.Services.DesignPanel is DesignPanel { UseSnaplinePlacement: not false }))
		{
			return base.PlacePoint(point);
		}
		surface.Children.Clear();
		if (Keyboard.IsKeyDown(Key.LeftCtrl))
		{
			return base.PlacePoint(point);
		}
		Rect r = new Rect(point.X, point.Y, 0.0, 0.0);
		List<Snapline> list = new List<Snapline>();
		List<Snapline> list2 = new List<Snapline>();
		AddLines(r, 0.0, requireOverlap: false, list, list2, null);
		if (baseline.HasValue)
		{
			double offset = r.Top + baseline.Value;
			list.Add(new Snapline
			{
				Group = 1,
				Offset = offset,
				Start = r.Left,
				End = r.Right
			});
		}
		Point point2 = base.PlacePoint(point);
		if (Snap(list, horizontalMap, SnaplineAccuracy, out var drawLines, out var delta))
		{
			foreach (Snapline item in drawLines)
			{
				DrawLine(item.Start, item.Offset + item.DrawOffset, item.End, item.Offset + item.DrawOffset);
			}
			point.Y += delta;
		}
		else
		{
			point.Y = point2.Y;
		}
		if (Snap(list2, verticalMap, SnaplineAccuracy, out drawLines, out delta))
		{
			foreach (Snapline item2 in drawLines)
			{
				DrawLine(item2.Offset + item2.DrawOffset, item2.Start, item2.Offset + item2.DrawOffset, item2.End);
			}
			point.X += delta;
		}
		else
		{
			point.X = point2.X;
		}
		return point;
	}

	public override void BeforeSetPosition(PlacementOperation operation)
	{
		base.BeforeSetPosition(operation);
		if (surface == null || !(ExtendedItem.Services.DesignPanel is DesignPanel { UseSnaplinePlacement: not false }))
		{
			return;
		}
		surface.Children.Clear();
		if (Keyboard.IsKeyDown(Key.LeftCtrl))
		{
			return;
		}
		Rect empty = Rect.Empty;
		foreach (PlacementInformation placedItem in operation.PlacedItems)
		{
			empty.Union(placedItem.Bounds);
		}
		List<Snapline> list = new List<Snapline>();
		List<Snapline> list2 = new List<Snapline>();
		PlacementInformation placementInformation = operation.PlacedItems[0];
		if (operation.Type == PlacementType.Resize)
		{
			AddLines(empty, 0.0, requireOverlap: false, list, list2, placementInformation.ResizeThumbAlignment);
		}
		else
		{
			AddLines(empty, 0.0, requireOverlap: false, list, list2, null);
			if (baseline.HasValue)
			{
				double offset = empty.Top + baseline.Value;
				list.Add(new Snapline
				{
					Group = 1,
					Offset = offset,
					Start = empty.Left,
					End = empty.Right
				});
			}
		}
		if (Snap(list, horizontalMap, SnaplineAccuracy, out var drawLines, out var delta))
		{
			if (operation.Type == PlacementType.Resize)
			{
				if (placementInformation.ResizeThumbAlignment.HasValue && placementInformation.ResizeThumbAlignment.Value.Vertical == VerticalAlignment.Top)
				{
					empty.Y += delta;
					empty.Height = Math.Max(0.0, empty.Height - delta);
					if (operation.CurrentContainer.Services.GetService<OptionService>().SnaplinePlacementRoundValues)
					{
						empty.Y = Math.Round(empty.Y);
						empty.Height = Math.Round(empty.Height);
					}
				}
				else
				{
					empty.Height = Math.Max(0.0, empty.Height + delta);
					if (operation.CurrentContainer.Services.GetService<OptionService>().SnaplinePlacementRoundValues)
					{
						empty.Height = Math.Round(empty.Height);
					}
				}
				placementInformation.Bounds = empty;
			}
			else
			{
				foreach (PlacementInformation placedItem2 in operation.PlacedItems)
				{
					Rect bounds = placedItem2.Bounds;
					bounds.Y += delta;
					if (operation.CurrentContainer.Services.GetService<OptionService>().SnaplinePlacementRoundValues)
					{
						bounds.Y = Math.Round(bounds.Y);
					}
					placedItem2.Bounds = bounds;
				}
			}
			foreach (Snapline item in drawLines)
			{
				DrawLine(item.Start, item.Offset + item.DrawOffset, item.End, item.Offset + item.DrawOffset);
			}
		}
		if (!Snap(list2, verticalMap, SnaplineAccuracy, out drawLines, out delta))
		{
			return;
		}
		if (operation.Type == PlacementType.Resize)
		{
			if (placementInformation.ResizeThumbAlignment.HasValue && placementInformation.ResizeThumbAlignment.Value.Horizontal == HorizontalAlignment.Left)
			{
				empty.X += delta;
				empty.Width = Math.Max(0.0, empty.Width - delta);
				if (operation.CurrentContainer.Services.GetService<OptionService>().SnaplinePlacementRoundValues)
				{
					empty.X = Math.Round(empty.X);
					empty.Width = Math.Round(empty.Width);
				}
			}
			else
			{
				empty.Width = Math.Max(0.0, empty.Width + delta);
				if (operation.CurrentContainer.Services.GetService<OptionService>().SnaplinePlacementRoundValues)
				{
					empty.Width = Math.Round(empty.Width);
				}
			}
			placementInformation.Bounds = empty;
		}
		else
		{
			foreach (PlacementInformation placedItem3 in operation.PlacedItems)
			{
				Rect bounds2 = placedItem3.Bounds;
				bounds2.X += delta;
				if (operation.CurrentContainer.Services.GetService<OptionService>().SnaplinePlacementRoundValues)
				{
					bounds2.X = Math.Round(bounds2.X);
				}
				placedItem3.Bounds = bounds2;
			}
		}
		foreach (Snapline item2 in drawLines)
		{
			DrawLine(item2.Offset + item2.DrawOffset, item2.Start, item2.Offset + item2.DrawOffset, item2.End);
		}
	}

	private void CreateSurface(PlacementOperation operation)
	{
		if (ExtendedItem.Services.GetService<IDesignPanel>() != null)
		{
			surface = new Canvas();
			adornerPanel = new AdornerPanel();
			adornerPanel.SetAdornedElement(ExtendedItem.View, ExtendedItem);
			AdornerPanel.SetPlacement(surface, AdornerPlacement.FillContent);
			adornerPanel.Children.Add(surface);
			ExtendedItem.Services.DesignPanel.Adorners.Add(adornerPanel);
			BuildMaps(operation);
			if (operation.Type != PlacementType.Resize && operation.PlacedItems.Count == 1)
			{
				baseline = GetBaseline(operation.PlacedItems[0].Item.View);
			}
		}
	}

	private IEnumerable<DesignItem> AllDesignItems(DesignItem designItem = null)
	{
		if (designItem == null && ExtendedItem.Services.DesignPanel is DesignPanel)
		{
			designItem = ExtendedItem.Services.DesignPanel.Context.RootItem;
		}
		if (designItem == null)
		{
			yield return null;
		}
		if (designItem == null || designItem.ContentProperty == null)
		{
			yield break;
		}
		if (designItem.ContentProperty.IsCollection)
		{
			foreach (DesignItem collectionElement in designItem.ContentProperty.CollectionElements)
			{
				if (collectionElement != null)
				{
					yield return collectionElement;
				}
				foreach (DesignItem el in AllDesignItems(collectionElement))
				{
					if (el != null)
					{
						yield return el;
					}
				}
			}
		}
		else
		{
			if (designItem.ContentProperty.Value == null)
			{
				yield break;
			}
			yield return designItem.ContentProperty.Value;
			foreach (DesignItem el2 in AllDesignItems(designItem.ContentProperty.Value))
			{
				if (el2 != null)
				{
					yield return el2;
				}
			}
		}
	}

	private void BuildMaps(PlacementOperation operation)
	{
		horizontalMap = new List<Snapline>();
		verticalMap = new List<Snapline>();
		Rect rect = new Rect(0.0, 0.0, ModelTools.GetWidth(ExtendedItem.View), ModelTools.GetHeight(ExtendedItem.View));
		if (SnaplineMargin > 0.0)
		{
			AddLines(rect, 0.0 - SnaplineMargin, requireOverlap: false);
		}
		AddLines(rect, 0.0, requireOverlap: false);
		AddContainerSnaplines(rect, horizontalMap, verticalMap);
		if (!CanPlace(operation.PlacedItems.Select((PlacementInformation x) => x.Item), operation.Type, PlacementAlignment.Center))
		{
			return;
		}
		foreach (DesignItem item in from x in AllDesignItems().Except(operation.PlacedItems.Select((PlacementInformation f) => f.Item))
			where x.View != null && !GetDisableSnaplines(x.View)
			select x)
		{
			if (item != null)
			{
				Rect positionRelativeToContainer = GetPositionRelativeToContainer(operation, item);
				AddLines(positionRelativeToContainer, 0.0, requireOverlap: false);
				if (SnaplineMargin > 0.0)
				{
					AddLines(positionRelativeToContainer, SnaplineMargin, requireOverlap: true);
				}
				AddBaseline(item, positionRelativeToContainer, horizontalMap);
			}
		}
	}

	protected virtual void AddContainerSnaplines(Rect containerRect, List<Snapline> horizontalMap, List<Snapline> verticalMap)
	{
	}

	private void AddLines(Rect r, double inflate, bool requireOverlap)
	{
		AddLines(r, inflate, requireOverlap, horizontalMap, verticalMap, null);
	}

	private void AddLines(Rect r, double inflate, bool requireOverlap, List<Snapline> h, List<Snapline> v, PlacementAlignment? filter)
	{
		if (r != Rect.Empty)
		{
			Rect rect = r;
			rect.Inflate(inflate, inflate);
			if (!filter.HasValue || filter.Value.Vertical == VerticalAlignment.Top)
			{
				h.Add(new Snapline
				{
					RequireOverlap = requireOverlap,
					Offset = rect.Top - 1.0,
					Start = r.Left,
					End = r.Right
				});
			}
			if (!filter.HasValue || filter.Value.Vertical == VerticalAlignment.Bottom)
			{
				h.Add(new Snapline
				{
					RequireOverlap = requireOverlap,
					Offset = rect.Bottom - 1.0,
					Start = r.Left,
					End = r.Right
				});
			}
			if (!filter.HasValue || filter.Value.Horizontal == HorizontalAlignment.Left)
			{
				v.Add(new Snapline
				{
					RequireOverlap = requireOverlap,
					Offset = rect.Left - 1.0,
					Start = r.Top,
					End = r.Bottom
				});
			}
			if (!filter.HasValue || filter.Value.Horizontal == HorizontalAlignment.Right)
			{
				v.Add(new Snapline
				{
					RequireOverlap = requireOverlap,
					Offset = rect.Right - 1.0,
					Start = r.Top,
					End = r.Bottom
				});
			}
			if (!filter.HasValue)
			{
				h.Add(new Snapline
				{
					RequireOverlap = requireOverlap,
					Offset = rect.Top + Math.Abs((rect.Top - rect.Bottom) / 2.0) - 1.0,
					DrawOffset = 1.0,
					Start = r.Left,
					End = r.Right
				});
				v.Add(new Snapline
				{
					RequireOverlap = requireOverlap,
					Offset = rect.Left + Math.Abs((rect.Left - rect.Right) / 2.0) - 1.0,
					DrawOffset = 1.0,
					Start = r.Top,
					End = r.Bottom
				});
			}
		}
	}

	private void AddBaseline(DesignItem item, Rect bounds, List<Snapline> list)
	{
		double? num = GetBaseline(item.View);
		if (num.HasValue)
		{
			double y = item.View.TranslatePoint(new Point(0.0, num.Value), ExtendedItem.View).Y;
			list.Add(new Snapline
			{
				Group = 1,
				Offset = y,
				Start = bounds.Left,
				End = bounds.Right
			});
		}
	}

	private void DeleteSurface()
	{
		if (surface != null)
		{
			ExtendedItem.Services.DesignPanel.Adorners.Remove(adornerPanel);
			adornerPanel = null;
			surface = null;
			horizontalMap = null;
			verticalMap = null;
		}
	}

	private void DrawLine(double x1, double y1, double x2, double y2)
	{
		if (!double.IsInfinity(x1) && !double.IsNaN(x1) && !double.IsInfinity(y1) && !double.IsNaN(y1) && !double.IsInfinity(x2) && !double.IsNaN(x2) && !double.IsInfinity(y2) && !double.IsNaN(y2))
		{
			Line element = new Line
			{
				X1 = x1,
				Y1 = y1,
				X2 = x2,
				Y2 = y2,
				StrokeThickness = 1.0,
				Stroke = Brushes.White
			};
			surface.Children.Add(element);
			Line line = new Line();
			line.X1 = x1;
			line.Y1 = y1;
			line.X2 = x2;
			line.Y2 = y2;
			line.StrokeThickness = 1.0;
			line.Stroke = Brushes.Orange;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 5.0, 2.0 });
			line.StrokeDashOffset = x1 + y1;
			Line element2 = line;
			surface.Children.Add(element2);
		}
	}

	private static double? GetBaseline(UIElement element)
	{
		if (element is TextBox textBox)
		{
			double bottom = textBox.GetRectFromCharacterIndex(0).Bottom;
			return textBox.TranslatePoint(new Point(0.0, bottom), element).Y;
		}
		if (element is TextBlock textBlock)
		{
			return textBlock.TranslatePoint(new Point(0.0, textBlock.ActualHeight), element).Y;
		}
		return null;
	}

	private static bool Snap(List<Snapline> input, List<Snapline> map, double accuracy, out List<Snapline> drawLines, out double delta)
	{
		delta = double.MaxValue;
		drawLines = null;
		foreach (Snapline item in input)
		{
			foreach (Snapline item2 in map)
			{
				if (Math.Abs(item2.Offset - item.Offset) <= accuracy && ((!item.RequireOverlap && !item2.RequireOverlap) || Math.Max(item.Start, item2.Start) < Math.Min(item.End, item2.End)) && item2.Group == item.Group)
				{
					delta = item2.Offset - item.Offset;
				}
			}
		}
		if (delta == double.MaxValue)
		{
			return false;
		}
		Dictionary<double, Snapline> dictionary = new Dictionary<double, Snapline>();
		foreach (Snapline item3 in input)
		{
			item3.Offset += delta;
			foreach (Snapline item4 in map)
			{
				if (item3.Offset == item4.Offset)
				{
					double offset = item4.Offset;
					if (!dictionary.TryGetValue(offset, out var value))
					{
						value = new Snapline();
						value.Start = double.MaxValue;
						value.End = double.MinValue;
						value.DrawOffset = item4.DrawOffset;
						dictionary[offset] = value;
					}
					value.Offset = offset;
					value.Start = Math.Min(value.Start, Math.Min(item3.Start, item4.Start));
					value.End = Math.Max(value.End, Math.Max(item3.End, item4.End));
				}
			}
		}
		drawLines = dictionary.Values.ToList();
		return true;
	}
}
