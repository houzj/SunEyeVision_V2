using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// A control that displays adorner panels.
/// </summary>
public sealed class AdornerLayer : Panel, IAdornerLayer
{
	internal sealed class AdornerPanelCollection : ICollection<AdornerPanel>, IEnumerable<AdornerPanel>, IEnumerable, IReadOnlyCollection<AdornerPanel>
	{
		private readonly AdornerLayer _layer;

		public int Count => _layer.Children.Count;

		public bool IsReadOnly => false;

		public AdornerPanelCollection(AdornerLayer layer)
		{
			_layer = layer;
		}

		public void Add(AdornerPanel item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			_layer.AddAdorner(item);
		}

		public void Clear()
		{
			_layer.ClearAdorners();
		}

		public bool Contains(AdornerPanel item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			return VisualTreeHelper.GetParent(item) == _layer;
		}

		public void CopyTo(AdornerPanel[] array, int arrayIndex)
		{
			using IEnumerator<AdornerPanel> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				AdornerPanel current = enumerator.Current;
				array[arrayIndex++] = current;
			}
		}

		public bool Remove(AdornerPanel item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			return _layer.RemoveAdorner(item);
		}

		public IEnumerator<AdornerPanel> GetEnumerator()
		{
			foreach (AdornerPanel child in _layer.Children)
			{
				yield return child;
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	private sealed class AdornerInfo
	{
		internal readonly List<AdornerPanel> adorners = new List<AdornerPanel>();

		internal bool isVisible;

		internal Rect position;
	}

	private AdornerPanelCollection _adorners;

	private readonly UIElement _designPanel;

	private Dictionary<UIElement, AdornerInfo> _dict = new Dictionary<UIElement, AdornerInfo>();

	internal AdornerPanelCollection Adorners => _adorners;

	internal AdornerLayer(UIElement designPanel)
	{
		_designPanel = designPanel;
		LayoutUpdated += OnLayoutUpdated;
		_adorners = new AdornerPanelCollection(this);
	}

	private void OnLayoutUpdated(object sender, EventArgs e)
	{
		UpdateAllAdorners(forceInvalidate: false);
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		UpdateAllAdorners(forceInvalidate: true);
	}

	private void ClearAdorners()
	{
		if (_dict.Count != 0)
		{
			Children.Clear();
			_dict = new Dictionary<UIElement, AdornerInfo>();
		}
	}

	private AdornerInfo GetOrCreateAdornerInfo(UIElement adornedElement)
	{
		if (!_dict.TryGetValue(adornedElement, out var value))
		{
			AdornerInfo adornerInfo = (_dict[adornedElement] = new AdornerInfo());
			value = adornerInfo;
			value.isVisible = adornedElement.IsDescendantOf(_designPanel);
		}
		return value;
	}

	private AdornerInfo GetExistingAdornerInfo(UIElement adornedElement)
	{
		_dict.TryGetValue(adornedElement, out var value);
		return value;
	}

	private void AddAdorner(AdornerPanel adornerPanel)
	{
		if (adornerPanel.AdornedElement == null)
		{
			throw new DesignerException("adornerPanel.AdornedElement must be set");
		}
		AdornerInfo orCreateAdornerInfo = GetOrCreateAdornerInfo(adornerPanel.AdornedElement);
		orCreateAdornerInfo.adorners.Add(adornerPanel);
		if (orCreateAdornerInfo.isVisible)
		{
			AddAdornerToChildren(adornerPanel);
		}
	}

	private void AddAdornerToChildren(AdornerPanel adornerPanel)
	{
		UIElementCollection children = Children;
		int num = 0;
		for (num = 0; num < children.Count; num++)
		{
			AdornerPanel adornerPanel2 = (AdornerPanel)children[num];
			if (adornerPanel2.Order > adornerPanel.Order)
			{
				break;
			}
		}
		children.Insert(num, adornerPanel);
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		Size availableSize2 = new Size(double.PositiveInfinity, double.PositiveInfinity);
		foreach (AdornerPanel child in Children)
		{
			child.Measure(availableSize2);
		}
		return new Size(0.0, 0.0);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		foreach (AdornerPanel child in Children)
		{
			if (child.AdornedElement.IsDescendantOf(_designPanel))
			{
				GeneralTransform generalTransform = child.AdornedElement.TransformToAncestor(_designPanel);
				MatrixTransform matrixTransform = generalTransform as MatrixTransform;
				if (matrixTransform != null && child.AdornedDesignItem != null && child.AdornedDesignItem.Parent != null && child.AdornedDesignItem.Parent.View is Canvas && child.AdornedElement.RenderSize.Height == 0.0 && child.AdornedElement.RenderSize.Width == 0.0)
				{
					double width = ((FrameworkElement)child.AdornedElement).Width;
					width = ((width > 0.0) ? width : 2.0);
					double height = ((FrameworkElement)child.AdornedElement).Height;
					height = ((height > 0.0) ? height : 2.0);
					double offsetX = matrixTransform.Matrix.OffsetX - width / 2.0;
					double offsetY = matrixTransform.Matrix.OffsetY - height / 2.0;
					matrixTransform = new MatrixTransform(new Matrix(matrixTransform.Matrix.M11, matrixTransform.Matrix.M12, matrixTransform.Matrix.M21, matrixTransform.Matrix.M22, offsetX, offsetY));
				}
				else if (generalTransform is GeneralTransformGroup)
				{
					matrixTransform = ((GeneralTransformGroup)generalTransform).Children.OfType<MatrixTransform>().LastOrDefault();
				}
				child.RenderTransform = matrixTransform;
			}
			child.Arrange(new Rect(new Point(0.0, 0.0), child.DesiredSize));
		}
		return finalSize;
	}

	private bool RemoveAdorner(AdornerPanel adornerPanel)
	{
		if (adornerPanel.AdornedElement == null)
		{
			return false;
		}
		AdornerInfo existingAdornerInfo = GetExistingAdornerInfo(adornerPanel.AdornedElement);
		if (existingAdornerInfo == null)
		{
			return false;
		}
		if (existingAdornerInfo.adorners.Remove(adornerPanel))
		{
			if (existingAdornerInfo.isVisible)
			{
				Children.Remove(adornerPanel);
			}
			if (existingAdornerInfo.adorners.Count == 0)
			{
				_dict.Remove(adornerPanel.AdornedElement);
			}
			return true;
		}
		return false;
	}

	public void UpdateAdornersForElement(UIElement element, bool forceInvalidate)
	{
		AdornerInfo existingAdornerInfo = GetExistingAdornerInfo(element);
		if (existingAdornerInfo != null)
		{
			UpdateAdornersForElement(element, existingAdornerInfo, forceInvalidate);
		}
	}

	private Rect GetPositionCache(UIElement element)
	{
		if (element == null)
		{
			return Rect.Empty;
		}
		GeneralTransform generalTransform = element.TransformToAncestor(_designPanel);
		if (generalTransform == null)
		{
			return Rect.Empty;
		}
		Point location = generalTransform.Transform(new Point(0.0, 0.0));
		return new Rect(location, element.RenderSize);
	}

	private void UpdateAdornersForElement(UIElement element, AdornerInfo info, bool forceInvalidate)
	{
		if (element.IsDescendantOf(_designPanel))
		{
			if (!info.isVisible)
			{
				info.isVisible = true;
				info.adorners.ForEach(AddAdornerToChildren);
			}
			Rect positionCache = GetPositionCache(element);
			if (!forceInvalidate && info.position.Equals(positionCache))
			{
				return;
			}
			info.position = positionCache;
			foreach (AdornerPanel adorner in info.adorners)
			{
				adorner.InvalidateMeasure();
			}
			InvalidateArrange();
		}
		else if (info.isVisible)
		{
			info.isVisible = false;
			info.adorners.ForEach(Children.Remove);
		}
	}

	private void UpdateAllAdorners(bool forceInvalidate)
	{
		foreach (KeyValuePair<UIElement, AdornerInfo> item in _dict)
		{
			UpdateAdornersForElement(item.Key, item.Value, forceInvalidate);
		}
	}
}
