using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern;


namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;
using SunEyeVision.Plugin.Wpf.Native.Display.PresentationControls.Core.Utilities;

public class AdornerLayer : Panel
{
	public sealed class AdornerPanelCollection : ICollection<AdornerPanel>, IEnumerable<AdornerPanel>, IEnumerable, IReadOnlyCollection<AdornerPanel>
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

	public AdornerPanelCollection Adorners => _adorners;

	public AdornerLayer(UIElement designPanel)
	{
		_designPanel = designPanel;
		LayoutUpdated += OnLayoutUpdated;
		_adorners = new AdornerPanelCollection(this);
	}

	private void OnLayoutUpdated(object sender, EventArgs e)
	{
		UpdateAllAdorners(forceInvalidate: false);
	}

	private void UpdateAllAdorners(bool forceInvalidate)
	{
		foreach (KeyValuePair<UIElement, AdornerInfo> item in _dict)
		{
			UpdateAdornersForElement(item.Key, item.Value, forceInvalidate);
		}
	}

	private void UpdateAdornersForElement(UIElement element, AdornerInfo info, bool forceInvalidate)
	{
		if (TreeHelper.IsDescendantOf(element, _designPanel))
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

	private void AddAdornerToChildren(AdornerPanel adornerPanel)
	{
		UIElementCollection children = Children;
		int num = 0;
		for (num = 0; num < children.Count; num++)
		{
			AdornerPanel adornerPanel2 = (AdornerPanel)children[num];
		}
		children.Insert(num, adornerPanel);
	}

	private Rect GetPositionCache(UIElement element)
	{
		try
		{
			GeneralTransform generalTransform = element.TransformToAncestor(_designPanel);
			Point location = generalTransform.Transform(new Point(0.0, 0.0));
			return new Rect(location, element.RenderSize);
		}
		catch (Exception ex)
		{
			return Rect.Empty;
		}
	}

	private void AddAdorner(AdornerPanel adornerPanel)
	{
		if (adornerPanel.AdornedElement == null)
		{
			throw new Exception("adornerPanel.AdornedElement must be set");
		}
		AdornerInfo orCreateAdornerInfo = GetOrCreateAdornerInfo(adornerPanel.AdornedElement);
		orCreateAdornerInfo.adorners.Add(adornerPanel);
		if (orCreateAdornerInfo.isVisible)
		{
			AddAdornerToChildren(adornerPanel);
		}
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		Size availableSize2 = new Size(double.PositiveInfinity, double.PositiveInfinity);
		foreach (UIElement child in Children)
		{
			child.Measure(availableSize2);
		}
		return new Size(0.0, 0.0);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		foreach (UIElement child in Children)
		{
			if (child is AdornerPanel adornerPanel)
			{
				if (adornerPanel.WorkAreaElement != null)
				{
					if (TreeHelper.IsDescendantOf(adornerPanel.AdornedElement, adornerPanel.WorkAreaElement) && TreeHelper.IsDescendantOf(adornerPanel.WorkAreaElement, _designPanel))
					{
						GeneralTransform generalTransform = adornerPanel.WorkAreaElement.TransformToAncestor(_designPanel);
						MatrixTransform matrixTransform = generalTransform as MatrixTransform;
						GeneralTransformGroup generalTransformGroup = new GeneralTransformGroup();
						string[] array = matrixTransform.ToString().Split(',');
						double num = 1.0;
						double num2 = 1.0;
						if (array.Length > 4)
						{
							num = double.Parse(array[0]);
							num2 = double.Parse(array[3]);
						}
						generalTransformGroup.Children.Add(generalTransform);
						generalTransformGroup.Children.Add(new TranslateTransform(adornerPanel.offsetLeft * num, adornerPanel.offsetTop * num2));
						child.RenderTransform = generalTransformGroup.ToTransform();
					}
				}
				else if (TreeHelper.IsDescendantOf(adornerPanel.AdornedElement, _designPanel))
				{
					GeneralTransform generalTransform2 = adornerPanel.AdornedElement.TransformToAncestor(_designPanel);
					MatrixTransform matrixTransform2 = generalTransform2 as MatrixTransform;
					GeneralTransformGroup generalTransformGroup2 = new GeneralTransformGroup();
					string[] array2 = matrixTransform2.ToString().Split(',');
					double num3 = 1.0;
					double num4 = 1.0;
					if (array2.Length > 4)
					{
						num3 = double.Parse(array2[0]);
						num4 = double.Parse(array2[3]);
					}
					generalTransformGroup2.Children.Add(generalTransform2);
					generalTransformGroup2.Children.Add(new TranslateTransform(adornerPanel.offsetLeft * num3, adornerPanel.offsetTop * num4));
					child.RenderTransform = generalTransformGroup2.ToTransform();
				}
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

	private AdornerInfo GetExistingAdornerInfo(UIElement adornedElement)
	{
		_dict.TryGetValue(adornedElement, out var value);
		return value;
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
			value.isVisible = TreeHelper.IsDescendantOf(adornedElement, _designPanel);
		}
		return value;
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		UpdateAllAdorners(forceInvalidate: true);
	}
}
