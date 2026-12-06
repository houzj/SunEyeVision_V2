using System.ComponentModel;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionServer(typeof(OnlyOneItemSelectedExtensionServer))]
public sealed class SkewThumbExtension : SelectionAdornerProvider
{
	private readonly AdornerPanel adornerPanel;

	private readonly DesignItem[] extendedItemArray = new DesignItem[1];

	private AdornerLayer _adornerLayer;

	private Point startPoint;

	private UIElement parent;

	private SkewTransform skewTransform;

	private double skewX;

	private double skewY;

	private DesignItem rtTransform;

	private Thumb thumb1;

	private Thumb thumb2;

	private PlacementOperation operation;

	public SkewThumbExtension()
	{
		adornerPanel = new AdornerPanel();
		adornerPanel.Order = AdornerOrder.BeforeForeground;
		Adorners.Add(adornerPanel);
	}

	private void dragX_Started(DragListener drag)
	{
		_adornerLayer = adornerPanel.TryFindParent<AdornerLayer>();
		FrameworkElement reference = ExtendedItem.Component as FrameworkElement;
		parent = VisualTreeHelper.GetParent(reference) as UIElement;
		startPoint = Mouse.GetPosition(parent);
		if (skewTransform == null)
		{
			skewX = 0.0;
			skewY = 0.0;
		}
		else
		{
			skewX = skewTransform.AngleX;
			skewY = skewTransform.AngleY;
		}
		rtTransform = ExtendedItem.Properties[UIElement.RenderTransformProperty].Value;
		operation = PlacementOperation.Start(extendedItemArray, PlacementType.Resize);
	}

	private void dragX_Changed(DragListener drag)
	{
		Point position = Mouse.GetPosition(parent);
		double num = -0.5 * Point.Subtract(position, startPoint).X + skewX;
		if (num == 0.0 && skewY == 0.0)
		{
			ExtendedItem.Properties.GetProperty(UIElement.RenderTransformProperty).Reset();
			rtTransform = null;
			skewTransform = null;
		}
		else
		{
			if (rtTransform == null || !(rtTransform.Component is SkewTransform))
			{
				if (!ExtendedItem.Properties.GetProperty(UIElement.RenderTransformOriginProperty).IsSet)
				{
					ExtendedItem.Properties.GetProperty(UIElement.RenderTransformOriginProperty).SetValue(new Point(0.5, 0.5));
				}
				if (skewTransform == null)
				{
					skewTransform = new SkewTransform(0.0, 0.0);
				}
				ExtendedItem.Properties.GetProperty(UIElement.RenderTransformProperty).SetValue(skewTransform);
				rtTransform = ExtendedItem.Properties[UIElement.RenderTransformProperty].Value;
			}
			rtTransform?.Properties["AngleX"].SetValue(num);
		}
		_adornerLayer.UpdateAdornersForElement(ExtendedItem.View, forceInvalidate: true);
	}

	private void dragX_Completed(DragListener drag)
	{
		operation.Commit();
	}

	private void dragY_Started(DragListener drag)
	{
		_adornerLayer = adornerPanel.TryFindParent<AdornerLayer>();
		FrameworkElement reference = ExtendedItem.Component as FrameworkElement;
		parent = VisualTreeHelper.GetParent(reference) as UIElement;
		startPoint = Mouse.GetPosition(parent);
		if (skewTransform == null)
		{
			skewX = 0.0;
			skewY = 0.0;
		}
		else
		{
			skewX = skewTransform.AngleX;
			skewY = skewTransform.AngleY;
		}
		rtTransform = ExtendedItem.Properties[UIElement.RenderTransformProperty].Value;
		operation = PlacementOperation.Start(extendedItemArray, PlacementType.Resize);
	}

	private void dragY_Changed(DragListener drag)
	{
		Point position = Mouse.GetPosition(parent);
		double num = -0.5 * Point.Subtract(position, startPoint).Y + skewY;
		if (num == 0.0 && skewX == 0.0)
		{
			ExtendedItem.Properties.GetProperty(UIElement.RenderTransformProperty).Reset();
			rtTransform = null;
			skewTransform = null;
		}
		else
		{
			if (rtTransform == null)
			{
				if (!ExtendedItem.Properties.GetProperty(UIElement.RenderTransformOriginProperty).IsSet)
				{
					ExtendedItem.Properties.GetProperty(UIElement.RenderTransformOriginProperty).SetValue(new Point(0.5, 0.5));
				}
				if (skewTransform == null)
				{
					skewTransform = new SkewTransform(0.0, 0.0);
				}
				ExtendedItem.Properties.GetProperty(UIElement.RenderTransformProperty).SetValue(skewTransform);
				rtTransform = ExtendedItem.Properties[UIElement.RenderTransformProperty].Value;
			}
			rtTransform?.Properties["AngleY"].SetValue(num);
		}
		_adornerLayer.UpdateAdornersForElement(ExtendedItem.View, forceInvalidate: true);
	}

	private void dragY_Completed(DragListener drag)
	{
		operation.Commit();
	}

	protected override void OnInitialized()
	{
		if (!(ExtendedItem.Component is WindowClone))
		{
			base.OnInitialized();
			extendedItemArray[0] = ExtendedItem;
			ExtendedItem.PropertyChanged += OnPropertyChanged;
			FrameworkElement frameworkElement = ExtendedItem.Component as FrameworkElement;
			skewTransform = frameworkElement.RenderTransform as SkewTransform;
			if (skewTransform != null)
			{
				skewX = skewTransform.AngleX;
				skewY = skewTransform.AngleY;
			}
			thumb1 = new Thumb
			{
				Cursor = Cursors.ScrollWE,
				Height = 14.0,
				Width = 4.0,
				Opacity = 1.0
			};
			thumb2 = new Thumb
			{
				Cursor = Cursors.ScrollNS,
				Width = 14.0,
				Height = 4.0,
				Opacity = 1.0
			};
			OnPropertyChanged(null, null);
			adornerPanel.Children.Add(thumb1);
			adornerPanel.Children.Add(thumb2);
			DragListener dragListener = new DragListener(thumb1);
			dragListener.Started += dragX_Started;
			dragListener.Changed += dragX_Changed;
			dragListener.Completed += dragX_Completed;
			DragListener dragListener2 = new DragListener(thumb2);
			dragListener2.Started += dragY_Started;
			dragListener2.Changed += dragY_Changed;
			dragListener2.Completed += dragY_Completed;
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (sender == null || e.PropertyName == "Width" || e.PropertyName == "Height")
		{
			AdornerPanel.SetPlacement(thumb1, new RelativePlacement(HorizontalAlignment.Center, VerticalAlignment.Top)
			{
				YOffset = 0.0,
				XOffset = -1.0 * PlacementOperation.GetRealElementSize(ExtendedItem.View).Width / 4.0
			});
			AdornerPanel.SetPlacement(thumb2, new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Center)
			{
				YOffset = -1.0 * PlacementOperation.GetRealElementSize(ExtendedItem.View).Height / 4.0,
				XOffset = 0.0
			});
			if (ExtendedItem.Services.DesignPanel is DesignPanel designPanel)
			{
				designPanel.AdornerLayer.UpdateAdornersForElement(ExtendedItem.View, forceInvalidate: true);
			}
		}
	}

	protected override void OnRemove()
	{
		ExtendedItem.PropertyChanged -= OnPropertyChanged;
		base.OnRemove();
	}
}
