using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Documents.Serialization;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Xps.Serialization;
using ICSharpCode.WpfDesign.Designer.Xaml;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer;

/// <summary>
/// Static helper methods for working with the designer DOM.
/// </summary>
public static class ModelTools
{
	public delegate void AfterDeleteComponents(ICollection<DesignItem> deleteItems, DesignItem parentDeleteItem);

	private class ItemPos
	{
		public HorizontalAlignment HorizontalAlignment { get; set; }

		public VerticalAlignment VerticalAlignment { get; set; }

		public double Xmin { get; set; }

		public double Xmax { get; set; }

		public double Ymin { get; set; }

		public double Ymax { get; set; }

		public DesignItem DesignItem { get; set; }

		public double Width { get; internal set; }

		public double Height { get; internal set; }
	}

	private class ComponentLeftCompare : IComparer
	{
		public int Compare(object p, object q)
		{
			ItemPos itemPos = p as ItemPos;
			ItemPos itemPos2 = q as ItemPos;
			if (itemPos.Xmin == itemPos2.Xmin)
			{
				return (int)(itemPos.Ymin - itemPos2.Ymin);
			}
			return (int)(itemPos.Xmin - itemPos2.Xmin);
		}
	}

	private class ComponentTopCompare : IComparer
	{
		public int Compare(object p, object q)
		{
			ItemPos itemPos = p as ItemPos;
			ItemPos itemPos2 = q as ItemPos;
			if (itemPos.Ymin == itemPos2.Ymin)
			{
				return (int)(itemPos.Xmin - itemPos2.Xmin);
			}
			return (int)(itemPos.Ymin - itemPos2.Ymin);
		}
	}

	public static event AfterDeleteComponents AfterDeleteComponentsEvent;

	/// <summary>
	/// Compares the positions of a and b in the model file.
	/// </summary>
	public static int ComparePositionInModelFile(DesignItem a, DesignItem b)
	{
		HashSet<DesignItemProperty> hashSet = new HashSet<DesignItemProperty>();
		for (DesignItem designItem = a; designItem != null; designItem = designItem.Parent)
		{
			hashSet.Add(designItem.ParentProperty);
		}
		for (DesignItem designItem = b; designItem != null; designItem = designItem.Parent)
		{
			DesignItemProperty parentProperty = designItem.ParentProperty;
			if (hashSet.Contains(parentProperty))
			{
				if (parentProperty.IsCollection)
				{
					return parentProperty.CollectionElements.IndexOf(a).CompareTo(parentProperty.CollectionElements.IndexOf(b));
				}
				return 0;
			}
		}
		return 0;
	}

	public static DesignItem GetControlContainerDesignItem(DesignItem di, bool bContainCanvas = true)
	{
		if (di == null)
		{
			return null;
		}
		if (di.View is IControlContainer)
		{
			XamlDesignItem obj = di as XamlDesignItem;
			if (obj != null && obj.XamlObject.CanBeContained)
			{
				return di;
			}
		}
		if (bContainCanvas && (di.View is Canvas || di.View is Grid))
		{
			return di;
		}
		for (DesignItem parent = di.Parent; parent != null; parent = parent.Parent)
		{
			if (parent.View is IControlContainer)
			{
				XamlDesignItem obj2 = parent as XamlDesignItem;
				if (obj2 != null && obj2.XamlObject.CanBeContained)
				{
					return parent;
				}
			}
			if (bContainCanvas && (parent.View is Canvas || parent.View is Grid))
			{
				return parent;
			}
		}
		return null;
	}

	public static DesignItem GetGridContainerDesignItem(DesignItem di)
	{
		if (di == null)
		{
			return null;
		}
		if (di.View is IControlContainer && di.View is Grid)
		{
			return di;
		}
		for (DesignItem parent = di.Parent; parent != null; parent = parent.Parent)
		{
			if (parent.View is IControlContainer && parent.View is Grid)
			{
				return parent;
			}
		}
		return null;
	}

	public static DesignItem GetIContainerDesignItem(DesignItem di)
	{
		if (di == null)
		{
			return null;
		}
		if (di.View is IControlContainer)
		{
			return di;
		}
		for (DesignItem parent = di.Parent; parent != null; parent = parent.Parent)
		{
			if (parent.View is IControlContainer)
			{
				return parent;
			}
		}
		return null;
	}

	/// <summary>
	/// Gets if the specified design item is in the document it belongs to.
	/// </summary>
	/// <returns>True for live objects, false for deleted objects.</returns>
	public static bool IsInDocument(DesignItem item)
	{
		DesignItem rootItem = item.Context.RootItem;
		while (item != null)
		{
			if (item == rootItem)
			{
				return true;
			}
			item = item.Parent;
		}
		return false;
	}

	public static List<DesignItem> GetAllDesignItems(DesignContext dc)
	{
		return dc?.Services?.Component?.GetAllDesignItems();
	}

	/// <summary>
	/// Gets if the specified components can be deleted.
	/// </summary>
	public static bool CanDeleteComponents(ICollection<DesignItem> items)
	{
		return PlacementOperation.GetPlacementBehavior(items)?.CanPlace(items, PlacementType.Delete, PlacementAlignment.Center) ?? false;
	}

	public static bool CanSelectComponent(DesignItem item)
	{
		return item.View != null;
	}

	public static void CancelSelectComponent(ISelectionService selection)
	{
		selection.SetSelectedComponents(null);
	}

	/// <summary>
	/// Deletes the specified components from their parent containers.
	/// If the deleted components are currently selected, they are deselected before they are deleted.
	/// </summary>
	public static void DeleteComponents(ICollection<DesignItem> deleteItems, bool ExcuteEvent = true)
	{
		if (deleteItems.Count <= 0)
		{
			return;
		}
		ChangeGroup changeGroup = deleteItems.First().OpenGroup("Delete Items");
		try
		{
			IEnumerable<IGrouping<DesignItem, DesignItem>> enumerable = from x in deleteItems
				group x by x.Parent;
			foreach (IGrouping<DesignItem, DesignItem> item in enumerable)
			{
				List<DesignItem> list = item.ToList();
				DesignItem parent = list.First().Parent;
				if (parent == null)
				{
					continue;
				}
				PlacementOperation placementOperation = PlacementOperation.Start(list, PlacementType.Delete);
				try
				{
					ISelectionService selection = list.First().Services.Selection;
					selection.SetSelectedComponents(list, SelectionTypes.Remove);
					foreach (DesignItem item2 in list)
					{
						item2.Name = null;
					}
					XamlComponentService xamlComponentService = parent.Services.Component as XamlComponentService;
					foreach (DesignItem item3 in list)
					{
						xamlComponentService.RaiseComponentRemoved(item3);
					}
					placementOperation.DeleteItemsAndCommit();
					if ((AfterDeleteComponentsEvent != null) & ExcuteEvent)
					{
						AfterDeleteComponentsEvent(deleteItems, parent);
					}
				}
				catch
				{
					placementOperation.Abort();
					throw;
				}
			}
			changeGroup.Commit();
		}
		catch
		{
			changeGroup.Abort();
			throw;
		}
	}

	public static void CreateVisualTree(this UIElement element)
	{
		try
		{
			FixedDocument fixedDocument = new FixedDocument();
			PageContent pageContent = new PageContent();
			FixedPage fixedPage = new FixedPage();
			fixedPage.Children.Add(element);
			((IAddChild)pageContent).AddChild((object)fixedPage);
			fixedDocument.Pages.Add(pageContent);
			XpsSerializerFactory xpsSerializerFactory = new XpsSerializerFactory();
			SerializerWriter serializerWriter = xpsSerializerFactory.CreateSerializerWriter(new MemoryStream());
			serializerWriter.Write(fixedDocument);
			fixedPage.Children.Remove(element);
		}
		catch (Exception)
		{
		}
	}

	internal static Size GetDefaultSize(DesignItem createdItem)
	{
		Size? defaultSize = Metadata.GetDefaultSize(createdItem.ComponentType, checkBasetype: false);
		if (defaultSize.HasValue)
		{
			return defaultSize.Value;
		}
		createdItem.View.CreateVisualTree();
		Size desiredSize = createdItem.View.DesiredSize;
		Size? defaultSize2 = Metadata.GetDefaultSize(createdItem.ComponentType);
		if (defaultSize2.HasValue)
		{
			if (!(desiredSize.Width > 5.0) && defaultSize2.Value.Width > 0.0)
			{
				desiredSize.Width = defaultSize2.Value.Width;
			}
			if (!(desiredSize.Height > 5.0) && defaultSize2.Value.Height > 0.0)
			{
				desiredSize.Height = defaultSize2.Value.Height;
			}
		}
		double width = GetWidth(createdItem.View);
		if (double.IsNaN(desiredSize.Width) && width > 0.0)
		{
			desiredSize.Width = width;
		}
		double height = GetHeight(createdItem.View);
		if (double.IsNaN(desiredSize.Height) && height > 0.0)
		{
			desiredSize.Height = height;
		}
		return desiredSize;
	}

	public static double GetWidth(UIElement element)
	{
		double num = (double)element.GetValue(FrameworkElement.WidthProperty);
		if (double.IsNaN(num))
		{
			return element.RenderSize.Width;
		}
		return num;
	}

	public static double GetHeight(UIElement element)
	{
		double num = (double)element.GetValue(FrameworkElement.HeightProperty);
		if (double.IsNaN(num))
		{
			return element.RenderSize.Height;
		}
		return num;
	}

	public static void Resize(DesignItem item, double newWidth, double newHeight)
	{
		if (newWidth != GetWidth(item.View))
		{
			if (double.IsNaN(newWidth))
			{
				item.Properties.GetProperty(FrameworkElement.WidthProperty).Reset();
			}
			else
			{
				item.Properties.GetProperty(FrameworkElement.WidthProperty).SetValue(newWidth);
			}
		}
		if (newHeight != GetHeight(item.View))
		{
			if (double.IsNaN(newHeight))
			{
				item.Properties.GetProperty(FrameworkElement.HeightProperty).Reset();
			}
			else
			{
				item.Properties.GetProperty(FrameworkElement.HeightProperty).SetValue(newHeight);
			}
		}
	}

	public static ICollection<DesignItem> GetGridCellDesignItems(DesignItem gridItem, int nCol, int nRow)
	{
		ICollection<DesignItem> collection = new List<DesignItem>();
		foreach (DesignItem collectionElement in gridItem.Properties["Children"].CollectionElements)
		{
			int num = (int)collectionElement.Properties.GetAttachedProperty(Grid.RowProperty).ValueOnInstance;
			int num2 = (int)collectionElement.Properties.GetAttachedProperty(Grid.ColumnProperty).ValueOnInstance;
			if (num == nRow && num2 == nCol)
			{
				collection.Add(collectionElement);
			}
		}
		return collection;
	}

	public static ICollection<DesignItem> GetRowGridCellDesignItems(DesignItem gridItem, int nRow, int nNum = 1, bool containThrough = true)
	{
		ICollection<DesignItem> result = new List<DesignItem>();
		foreach (DesignItem collectionElement in gridItem.Properties["Children"].CollectionElements)
		{
			int col = (int)collectionElement.Properties.GetAttachedProperty(Grid.RowProperty).ValueOnInstance;
			int colSpan = (int)collectionElement.Properties.GetAttachedProperty(Grid.RowSpanProperty).ValueOnInstance;
			GetGridCellDesignItemsLogic(nRow, nNum, containThrough, col, colSpan, collectionElement, result);
		}
		return result;
	}

	/// <summary>
	///
	/// </summary>
	/// <param name="gridItem"></param>
	/// <param name="nCol"></param>
	/// <param name="nNum"></param>
	/// <param name="containThrough">包含穿过</param>
	/// <returns></returns>
	public static ICollection<DesignItem> GetColumnGridCellDesignItems(DesignItem gridItem, int nCol, int nNum = 1, bool containThrough = true)
	{
		ICollection<DesignItem> result = new List<DesignItem>();
		foreach (DesignItem collectionElement in gridItem.Properties["Children"].CollectionElements)
		{
			int col = (int)collectionElement.Properties.GetAttachedProperty(Grid.ColumnProperty).ValueOnInstance;
			int colSpan = (int)collectionElement.Properties.GetAttachedProperty(Grid.ColumnSpanProperty).ValueOnInstance;
			GetGridCellDesignItemsLogic(nCol, nNum, containThrough, col, colSpan, collectionElement, result);
		}
		return result;
	}

	private static void GetGridCellDesignItemsLogic(int nCol, int nNum, bool containThrough, int col, int colSpan, DesignItem child, ICollection<DesignItem> result)
	{
		if (nCol + nNum - 1 >= col && nCol <= col + colSpan - 1 && !result.Contains(child))
		{
			if (containThrough)
			{
				result.Add(child);
			}
			else if (col >= nCol && col <= nCol + nNum - 1)
			{
				result.Add(child);
			}
		}
	}

	public static ICollection<DesignItem> GetRowOrColumnGridCellDesignItems(bool isRow, DesignItem gridItem, int nCol, int nNum = 1, bool containThrough = true)
	{
		return isRow ? GetRowGridCellDesignItems(gridItem, nCol, nNum, containThrough) : GetColumnGridCellDesignItems(gridItem, nCol, nNum, containThrough);
	}

	public static ICollection<DesignItem> GetThroughGridCellDesignItems(DesignItem gridItem, int index, bool isRow, bool isRight)
	{
		ICollection<DesignItem> collection = new List<DesignItem>();
		foreach (DesignItem collectionElement in gridItem.Properties["Children"].CollectionElements)
		{
			if (isRow)
			{
				int num = (int)collectionElement.Properties.GetAttachedProperty(Grid.RowProperty).ValueOnInstance;
				int num2 = (int)collectionElement.Properties.GetAttachedProperty(Grid.RowSpanProperty).ValueOnInstance;
				if (index < num || index > num + num2 - 1)
				{
					continue;
				}
				if (isRight)
				{
					if (index != num + num2 - 1)
					{
						collection.Add(collectionElement);
					}
				}
				else if (index != num)
				{
					collection.Add(collectionElement);
				}
				continue;
			}
			int num3 = (int)collectionElement.Properties.GetAttachedProperty(Grid.ColumnProperty).ValueOnInstance;
			int num4 = (int)collectionElement.Properties.GetAttachedProperty(Grid.ColumnSpanProperty).ValueOnInstance;
			if (index < num3 || index > num3 + num4 - 1)
			{
				continue;
			}
			if (isRight)
			{
				if (index != num3 + num4 - 1)
				{
					collection.Add(collectionElement);
				}
			}
			else if (index != num3)
			{
				collection.Add(collectionElement);
			}
		}
		return collection;
	}

	/// <summary>
	/// 返回di所在表格行列除了di的所有designitems
	/// </summary>
	/// <param name="di"></param>
	/// <returns></returns>
	public static ICollection<DesignItem> GetGridCellAutoStretchDesignItemsExcept(DesignItem di)
	{
		int nRow = (int)di.Properties.GetAttachedProperty(Grid.RowProperty).ValueOnInstance;
		int nCol = (int)di.Properties.GetAttachedProperty(Grid.ColumnProperty).ValueOnInstance;
		if (di.Parent != null)
		{
			List<DesignItem> list = GetGridCellDesignItems(di.Parent, nCol, nRow)?.Where((DesignItem t) => t.View is IAutoStretchBehavior && (t.View as IAutoStretchBehavior).AutoStrechA && !(t.View is ISubBorder)).ToList();
			list.Remove(di);
			return list;
		}
		return new List<DesignItem>();
	}

	private static ItemPos GetItemPos(PlacementOperation operation, DesignItem designItem)
	{
		ItemPos itemPos = new ItemPos
		{
			DesignItem = designItem
		};
		Rect position = operation.CurrentContainerBehavior.GetPosition(operation, designItem);
		itemPos.Xmin = position.X;
		itemPos.Xmax = position.X + position.Width;
		itemPos.Ymin = position.Y;
		itemPos.Ymax = position.Y + position.Height;
		itemPos.Width = position.Width;
		itemPos.Height = position.Height;
		return itemPos;
	}

	public static Tuple<DesignItem, Rect> WrapItemsNewContainer(IEnumerable<DesignItem> items, Type containerType, bool doInsert = true)
	{
		XamlDesignContext xamlDesignContext = items.First().Context as XamlDesignContext;
		DesignItem container = items.First().Parent;
		if (items.Any((DesignItem x) => x.Parent != container))
		{
			return null;
		}
		IPlacementBehavior placementBehavior = container.Extensions.OfType<IPlacementBehavior>().FirstOrDefault();
		if (placementBehavior == null)
		{
			return null;
		}
		PlacementOperation placementOperation = PlacementOperation.Start(items.ToList(), PlacementType.Move);
		object component = xamlDesignContext.Services.ExtensionManager.CreateInstanceWithCustomInstanceFactory(containerType, null);
		DesignItem designItem = xamlDesignContext.Services.Component.RegisterComponentForDesigner(component);
		List<ItemPos> list = new List<ItemPos>();
		foreach (DesignItem item in items)
		{
			list.Add(GetItemPos(placementOperation, item));
			if (container.Component is Canvas)
			{
				item.Properties.GetAttachedProperty(Canvas.RightProperty).Reset();
				item.Properties.GetAttachedProperty(Canvas.LeftProperty).Reset();
				item.Properties.GetAttachedProperty(Canvas.TopProperty).Reset();
				item.Properties.GetAttachedProperty(Canvas.BottomProperty).Reset();
			}
			else if (container.Component is Grid)
			{
				item.Properties.GetProperty(FrameworkElement.HorizontalAlignmentProperty).Reset();
				item.Properties.GetProperty(FrameworkElement.VerticalAlignmentProperty).Reset();
				item.Properties.GetProperty(FrameworkElement.MarginProperty).Reset();
			}
			IObservableList<DesignItem> collectionElements = item.ParentProperty.CollectionElements;
			collectionElements.Remove(item);
		}
		double num = list.Min((ItemPos x) => x.Xmin);
		double num2 = list.Max((ItemPos x) => x.Xmax);
		double num3 = list.Min((ItemPos x) => x.Ymin);
		double num4 = list.Max((ItemPos x) => x.Ymax);
		foreach (ItemPos item2 in list)
		{
			if (designItem.Component is Canvas)
			{
				if (item2.HorizontalAlignment == HorizontalAlignment.Right)
				{
					item2.DesignItem.Properties.GetAttachedProperty(Canvas.RightProperty).SetValue(num2 - item2.Xmax);
				}
				else
				{
					item2.DesignItem.Properties.GetAttachedProperty(Canvas.LeftProperty).SetValue(item2.Xmin - num);
				}
				if (item2.VerticalAlignment == VerticalAlignment.Bottom)
				{
					item2.DesignItem.Properties.GetAttachedProperty(Canvas.BottomProperty).SetValue(num4 - item2.Ymax);
				}
				else
				{
					item2.DesignItem.Properties.GetAttachedProperty(Canvas.TopProperty).SetValue(item2.Ymin - num3);
				}
				designItem.ContentProperty.CollectionElements.Add(item2.DesignItem);
			}
			else if (designItem.Component is Grid)
			{
				Thickness thickness = new Thickness(0.0);
				if (item2.HorizontalAlignment == HorizontalAlignment.Right)
				{
					item2.DesignItem.Properties.GetProperty(FrameworkElement.HorizontalAlignmentProperty).SetValue(HorizontalAlignment.Right);
					thickness.Right = num2 - item2.Xmax;
				}
				else
				{
					item2.DesignItem.Properties.GetProperty(FrameworkElement.HorizontalAlignmentProperty).SetValue(HorizontalAlignment.Left);
					thickness.Left = item2.Xmin - num;
				}
				if (item2.VerticalAlignment == VerticalAlignment.Bottom)
				{
					item2.DesignItem.Properties.GetProperty(FrameworkElement.VerticalAlignmentProperty).SetValue(VerticalAlignment.Bottom);
					thickness.Bottom = num4 - item2.Ymax;
				}
				else
				{
					item2.DesignItem.Properties.GetProperty(FrameworkElement.VerticalAlignmentProperty).SetValue(VerticalAlignment.Top);
					thickness.Top = item2.Ymin - num3;
				}
				item2.DesignItem.Properties.GetProperty(FrameworkElement.MarginProperty).SetValue(thickness);
				designItem.ContentProperty.CollectionElements.Add(item2.DesignItem);
			}
			else if (designItem.Component is Viewbox)
			{
				designItem.ContentProperty.SetValue(item2.DesignItem);
			}
		}
		if (doInsert)
		{
			PlacementOperation placementOperation2 = PlacementOperation.TryStartInsertNewComponents(container, new DesignItem[1] { designItem }, new Rect[1] { new Rect(num, num3, num2 - num, num4 - num3).Round() }, PlacementType.AddItem);
			placementOperation2.Commit();
			xamlDesignContext.Services.Selection.SetSelectedComponents(new DesignItem[1] { designItem });
		}
		placementOperation.Commit();
		return new Tuple<DesignItem, Rect>(designItem, new Rect(num, num3, num2 - num, num4 - num3).Round());
	}

	public static void ApplyTransform(DesignItem designItem, Transform transform, bool relative = true)
	{
		ChangeGroup changeGroup = designItem.OpenGroup("Apply Transform");
		Transform transform2 = null;
		if (designItem.Properties.GetProperty(UIElement.RenderTransformProperty).IsSet)
		{
			transform2 = designItem.Properties.GetProperty(UIElement.RenderTransformProperty).ValueOnInstance as Transform;
		}
		if (transform2 is MatrixTransform)
		{
			MatrixTransform matrixTransform = transform2 as MatrixTransform;
			TransformGroup transformGroup = new TransformGroup();
			if (matrixTransform.Matrix.OffsetX != 0.0 && matrixTransform.Matrix.OffsetY != 0.0)
			{
				transformGroup.Children.Add(new TranslateTransform
				{
					X = matrixTransform.Matrix.OffsetX,
					Y = matrixTransform.Matrix.OffsetY
				});
			}
			if (matrixTransform.Matrix.M11 != 0.0 && matrixTransform.Matrix.M22 != 0.0)
			{
				transformGroup.Children.Add(new ScaleTransform
				{
					ScaleX = matrixTransform.Matrix.M11,
					ScaleY = matrixTransform.Matrix.M22
				});
			}
			double num = Math.Atan2(matrixTransform.Matrix.M21, matrixTransform.Matrix.M11) * 180.0 / Math.PI;
			if (num != 0.0)
			{
				transformGroup.Children.Add(new RotateTransform
				{
					Angle = num
				});
			}
		}
		else if (transform2 != null && transform2.GetType() != transform.GetType())
		{
			TransformGroup transformGroup2 = new TransformGroup();
			DesignItem designItem2 = designItem.Services.Component.RegisterComponentForDesigner(transformGroup2);
			designItem2.ContentProperty.CollectionElements.Add(designItem.Services.Component.GetDesignItem(transform2));
			designItem.Properties.GetProperty(UIElement.RenderTransformProperty).SetValue(transformGroup2);
			transform2 = transformGroup2;
		}
		if (transform is RotateTransform)
		{
			RotateTransform rotateTransform = transform as RotateTransform;
			if (transform2 is RotateTransform || transform2 == null)
			{
				if (rotateTransform.Angle != 0.0)
				{
					designItem.Properties.GetProperty(UIElement.RenderTransformProperty).SetValue(transform);
					double num2 = rotateTransform.Angle;
					if (relative && transform2 != null)
					{
						num2 = rotateTransform.Angle + ((RotateTransform)transform2).Angle;
					}
					designItem.Properties.GetProperty(UIElement.RenderTransformProperty).Value?.Properties.GetProperty(RotateTransform.AngleProperty).SetValue(num2);
					if (rotateTransform.CenterX != 0.0)
					{
						designItem.Properties.GetProperty(UIElement.RenderTransformProperty).Value?.Properties.GetProperty(RotateTransform.CenterXProperty).SetValue(rotateTransform.CenterX);
					}
					if (rotateTransform.CenterY != 0.0)
					{
						designItem.Properties.GetProperty(UIElement.RenderTransformProperty).Value?.Properties.GetProperty(RotateTransform.CenterYProperty).SetValue(rotateTransform.CenterY);
					}
					if (transform2 == null)
					{
						designItem.Properties.GetProperty(UIElement.RenderTransformOriginProperty).SetValue(new Point(0.5, 0.5));
					}
				}
				else
				{
					designItem.Properties.GetProperty(UIElement.RenderTransformProperty).Reset();
					designItem.Properties.GetProperty(UIElement.RenderTransformOriginProperty).Reset();
				}
			}
			else if (transform2 is TransformGroup)
			{
				TransformGroup transformGroup3 = transform2 as TransformGroup;
				Transform transform3 = transformGroup3.Children.FirstOrDefault((Transform x) => x is RotateTransform);
				if (transform3 != null)
				{
					designItem.Services.Component.GetDesignItem(transformGroup3).ContentProperty.CollectionElements.Remove(designItem.Services.Component.GetDesignItem(transform3));
				}
				if (rotateTransform.Angle != 0.0)
				{
					DesignItem designItem3 = designItem.Services.Component.GetDesignItem(transform);
					if (designItem3 == null)
					{
						designItem3 = designItem.Services.Component.RegisterComponentForDesigner(transform);
					}
					designItem.Services.Component.GetDesignItem(transformGroup3).ContentProperty.CollectionElements.Add(designItem3);
				}
			}
			else if (rotateTransform.Angle != 0.0)
			{
				designItem.Properties.GetProperty(UIElement.RenderTransformProperty).SetValue(transform);
			}
		}
		((DesignPanel)designItem.Services.DesignPanel).AdornerLayer.UpdateAdornersForElement(designItem.View, forceInvalidate: true);
		changeGroup.Commit();
	}

	public static void StretchItems(IEnumerable<DesignItem> items, StretchDirection stretchDirection)
	{
		DesignItem container = items.First().Parent;
		if (items.Any((DesignItem x) => x.Parent != container))
		{
			return;
		}
		IPlacementBehavior placementBehavior = container.Extensions.OfType<IPlacementBehavior>().FirstOrDefault();
		if (placementBehavior == null)
		{
			return;
		}
		ChangeGroup changeGroup = container.OpenGroup("StretchItems");
		double width = GetWidth(items.First().View);
		double height = GetHeight(items.First().View);
		foreach (DesignItem item in items.Skip(1))
		{
			switch (stretchDirection)
			{
			case StretchDirection.Width:
				if (!double.IsNaN(width))
				{
					item.Properties.GetProperty(FrameworkElement.WidthProperty).SetValue(width);
				}
				break;
			case StretchDirection.Height:
				if (!double.IsNaN(height))
				{
					item.Properties.GetProperty(FrameworkElement.HeightProperty).SetValue(height);
				}
				break;
			}
		}
		changeGroup.Commit();
	}

	public static void ArrangeItems(IEnumerable<DesignItem> items, ArrangeDirection arrangeDirection)
	{
		XamlDesignContext xamlDesignContext = items.First().Context as XamlDesignContext;
		DesignItem container = items.First().Parent;
		if (items.Any((DesignItem x) => x.Parent != container))
		{
			return;
		}
		PlacementOperation placementOperation = PlacementOperation.Start(items.ToList(), PlacementType.Move);
		ItemPos[] array = new ItemPos[items.Count()];
		int num = 0;
		foreach (DesignItem item in items)
		{
			array[num] = GetItemPos(placementOperation, item);
			num++;
		}
		placementOperation.Abort();
		double num2 = array.Min((ItemPos x) => x.Xmin);
		double num3 = array.Max((ItemPos x) => x.Xmax);
		double num4 = (num3 - num2) / 2.0 + num2;
		double num5 = array.Min((ItemPos x) => x.Ymin);
		double num6 = array.Max((ItemPos x) => x.Ymax);
		double num7 = (num6 - num5) / 2.0 + num5;
		double num8 = 5.0;
		PlacementType moveAndIgnoreOtherContainers = PlacementType.MoveAndIgnoreOtherContainers;
		PlacementOperation placementOperation2 = PlacementOperation.Start(array.Select((ItemPos p) => p.DesignItem).ToList(), moveAndIgnoreOtherContainers);
		double num9 = 0.0;
		double num10 = 0.0;
		if (arrangeDirection == ArrangeDirection.VertSpaceMakeEqual || arrangeDirection == ArrangeDirection.HorizSpaceMakeEqual)
		{
			bool flag = arrangeDirection == ArrangeDirection.VertSpaceMakeEqual;
			object[] selectedObjects = array;
			SortSelection(selectedObjects, flag);
			num9 = (flag ? num5 : num2);
			if (arrangeDirection == ArrangeDirection.VertSpaceMakeEqual)
			{
				double num11 = placementOperation2.PlacedItems.Sum((PlacementInformation p) => p.OriginalBounds.Height);
				double num12 = placementOperation2.PlacedItems.Max((PlacementInformation p) => p.OriginalBounds.Bottom) - placementOperation2.PlacedItems.Min((PlacementInformation p) => p.OriginalBounds.Top);
				if (placementOperation2.PlacedItems.Count > 1)
				{
					num8 = Math.Max(num8, (num12 - num11) / (double)(placementOperation2.PlacedItems.Count - 1));
				}
				num10 = placementOperation2.PlacedItems.Average((PlacementInformation p) => p.OriginalBounds.Left);
			}
			else
			{
				double num13 = placementOperation2.PlacedItems.Sum((PlacementInformation p) => p.OriginalBounds.Width);
				double num14 = placementOperation2.PlacedItems.Max((PlacementInformation p) => p.OriginalBounds.Right) - placementOperation2.PlacedItems.Min((PlacementInformation p) => p.OriginalBounds.Left);
				if (placementOperation2.PlacedItems.Count > 1)
				{
					num8 = Math.Max(num8, (num14 - num13) / (double)(placementOperation2.PlacedItems.Count - 1));
				}
				num10 = placementOperation2.PlacedItems.Average((PlacementInformation p) => p.OriginalBounds.Top);
			}
		}
		for (int num15 = placementOperation2.PlacedItems.Count - 1; num15 >= 0; num15--)
		{
			PlacementInformation placementInformation = placementOperation2.PlacedItems[num15];
			Rect originalBounds = placementInformation.OriginalBounds;
			switch (arrangeDirection)
			{
			case ArrangeDirection.VertSpaceMakeEqual:
				placementInformation.Bounds = new Rect(num10, num9, originalBounds.Width, originalBounds.Height);
				num9 = num9 + originalBounds.Height + num8;
				break;
			case ArrangeDirection.HorizSpaceMakeEqual:
				placementInformation.Bounds = new Rect(num9, num10, originalBounds.Width, originalBounds.Height);
				num9 = num9 + originalBounds.Width + num8;
				break;
			case ArrangeDirection.Left:
				placementInformation.Bounds = new Rect(num2, originalBounds.Y, originalBounds.Width, originalBounds.Height);
				break;
			case ArrangeDirection.HorizontalMiddle:
				placementInformation.Bounds = new Rect(num4 - originalBounds.Width / 2.0, originalBounds.Y, originalBounds.Width, originalBounds.Height);
				break;
			case ArrangeDirection.Right:
				placementInformation.Bounds = new Rect(num3 - originalBounds.Width, originalBounds.Y, originalBounds.Width, originalBounds.Height);
				break;
			case ArrangeDirection.Top:
				placementInformation.Bounds = new Rect(originalBounds.X, num5, originalBounds.Width, originalBounds.Height);
				break;
			case ArrangeDirection.VerticalMiddle:
				placementInformation.Bounds = new Rect(originalBounds.X, num7 - originalBounds.Height / 2.0, originalBounds.Width, originalBounds.Height);
				break;
			case ArrangeDirection.Bottom:
				placementInformation.Bounds = new Rect(originalBounds.X, num6 - originalBounds.Height, originalBounds.Width, originalBounds.Height);
				break;
			}
			placementOperation2.CurrentContainerBehavior.SetPosition(placementInformation);
		}
		placementOperation2.Commit();
	}

	private static void SortSelection(object[] selectedObjects, bool nSortBy)
	{
		IComparer comparer = null;
		comparer = ((!nSortBy) ? ((IComparer)new ComponentLeftCompare()) : ((IComparer)new ComponentTopCompare()));
		Array.Sort(selectedObjects, comparer);
	}

	private static PropertyInfo GetProperty(object comp, string propName)
	{
		return comp.GetType().GetProperty(propName);
	}
}
