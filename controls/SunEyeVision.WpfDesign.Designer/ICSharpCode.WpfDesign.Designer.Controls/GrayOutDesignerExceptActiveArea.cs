using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Services;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Gray out everything except a specific area.
/// </summary>
public sealed class GrayOutDesignerExceptActiveArea : FrameworkElement
{
	private Geometry designSurfaceRectangle;

	private Geometry activeAreaGeometry;

	private Geometry combinedGeometry;

	private Brush grayOutBrush;

	private AdornerPanel adornerPanel;

	private IDesignPanel designPanel;

	private const double MaxOpacity = 0.4;

	private Rect currentAnimateActiveAreaRectToTarget;

	private static readonly TimeSpan animationTime = new TimeSpan(2000000L);

	public Brush GrayOutBrush
	{
		get
		{
			return grayOutBrush;
		}
		set
		{
			grayOutBrush = value;
		}
	}

	public Geometry ActiveAreaGeometry
	{
		get
		{
			return activeAreaGeometry;
		}
		set
		{
			activeAreaGeometry = value;
			combinedGeometry = new CombinedGeometry(GeometryCombineMode.Exclude, designSurfaceRectangle, activeAreaGeometry);
		}
	}

	public GrayOutDesignerExceptActiveArea()
	{
		GrayOutBrush = new SolidColorBrush(SystemColors.GrayTextColor);
		GrayOutBrush.Opacity = 0.4;
		IsHitTestVisible = false;
	}

	protected override void OnRender(DrawingContext drawingContext)
	{
		drawingContext.DrawGeometry(grayOutBrush, null, combinedGeometry);
	}

	public void AnimateActiveAreaRectTo(Rect newRect)
	{
		if (!newRect.Equals(currentAnimateActiveAreaRectToTarget))
		{
			activeAreaGeometry.BeginAnimation(RectangleGeometry.RectProperty, new RectAnimation(newRect, new Duration(new TimeSpan(0, 0, 0, 0, 100))), HandoffBehavior.SnapshotAndReplace);
			currentAnimateActiveAreaRectToTarget = newRect;
		}
	}

	public static void Start(ref GrayOutDesignerExceptActiveArea grayOut, ServiceContainer services, UIElement activeContainer)
	{
		Start(ref grayOut, services, activeContainer, new Rect(activeContainer.RenderSize));
	}

	public static void Start(ref GrayOutDesignerExceptActiveArea grayOut, ServiceContainer services, UIElement activeContainer, Rect activeRectInActiveContainer)
	{
		DesignPanel designPanel = services.GetService<IDesignPanel>() as DesignPanel;
		OptionService service = services.GetService<OptionService>();
		if (designPanel != null && grayOut == null && service != null && service.GrayOutDesignSurfaceExceptParentContainerWhenDragging)
		{
			grayOut = new GrayOutDesignerExceptActiveArea();
			if ((Border)designPanel.Child != null && ((Border)designPanel.Child).Child != null)
			{
				grayOut.designSurfaceRectangle = new RectangleGeometry(new Rect(0.0, 0.0, ((Border)designPanel.Child).Child.RenderSize.Width, ((Border)designPanel.Child).Child.RenderSize.Height));
			}
			grayOut.designPanel = designPanel;
			grayOut.adornerPanel = new AdornerPanel();
			grayOut.adornerPanel.Order = AdornerOrder.BehindForeground;
			grayOut.adornerPanel.SetAdornedElement(designPanel.Context.RootItem.View, null);
			grayOut.adornerPanel.Children.Add(grayOut);
			grayOut.ActiveAreaGeometry = new RectangleGeometry(activeRectInActiveContainer, 0.0, 0.0, (Transform)activeContainer.TransformToVisual(grayOut.adornerPanel.AdornedElement));
			Animate(grayOut.GrayOutBrush, Brush.OpacityProperty, 0.4);
			designPanel.Adorners.Add(grayOut.adornerPanel);
		}
	}

	private static void Animate(Animatable element, DependencyProperty property, double to)
	{
		element.BeginAnimation(property, new DoubleAnimation(to, new Duration(animationTime), FillBehavior.HoldEnd), HandoffBehavior.SnapshotAndReplace);
	}

	public static void Stop(ref GrayOutDesignerExceptActiveArea grayOut)
	{
		if (grayOut != null)
		{
			Animate(grayOut.GrayOutBrush, Brush.OpacityProperty, 0.0);
			IDesignPanel designPanel = grayOut.designPanel;
			AdornerPanel adornerPanelToRemove = grayOut.adornerPanel;
			DispatcherTimer timer = new DispatcherTimer();
			timer.Interval = animationTime;
			timer.Tick += delegate
			{
				timer.Stop();
				designPanel.Adorners.Remove(adornerPanelToRemove);
			};
			timer.Start();
			grayOut = null;
		}
	}
}
