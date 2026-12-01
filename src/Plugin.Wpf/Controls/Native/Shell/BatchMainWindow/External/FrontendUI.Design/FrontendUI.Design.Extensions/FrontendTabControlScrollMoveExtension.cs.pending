using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Extensions;

namespace FrontendUI.Design.Extensions;

[ExtensionFor(typeof(FrontendTabControl))]
[ExtensionFor(typeof(StatusBar))]
public class FrontendTabControlScrollMoveExtension : PermanentAdornerProvider
{
	private Border selectionRect = null;

	private ScrollViewer headerControl = null;

	private bool isHorizontalScrollBarDisplay = false;

	private ScrollBar PART_HorizontalScrollBar = null;

	private Track PART_Track = null;

	private Point? startPoint = null;

	public FrontendTabControlScrollMoveExtension()
	{
		selectionRect = new Border
		{
			Background = Brushes.Transparent
		};
	}

	protected override void OnInitialized()
	{
		((AdornerProvider)this).OnInitialized();
		(((DefaultExtension)this).ExtendedItem.View as IFrontendTabControlScrollMoveExtension).ScrollViewerLoaded += FrontendTabControlAddExtension_AddButtonLoaded;
	}

	protected override void OnRemove()
	{
		((AdornerProvider)this).OnRemove();
		(((DefaultExtension)this).ExtendedItem.View as IFrontendTabControlScrollMoveExtension).ScrollViewerLoaded -= FrontendTabControlAddExtension_AddButtonLoaded;
		headerControl.SizeChanged -= HeaderControl_SizeChanged;
		if (PART_Track != null)
		{
			PART_Track.Thumb.SizeChanged -= PART_HorizontalScrollBar_SizeChanged;
		}
	}

	private void FrontendTabControlAddExtension_AddButtonLoaded(object sender, ScrollViewer e)
	{
		headerControl = e;
		headerControl.SizeChanged += HeaderControl_SizeChanged;
		(((DefaultExtension)this).ExtendedItem.View as IFrontendTabControlScrollMoveExtension).ScrollViewerLoaded -= FrontendTabControlAddExtension_AddButtonLoaded;
	}

	private void HeaderControl_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		if (!isHorizontalScrollBarDisplay)
		{
			if (headerControl.ComputedHorizontalScrollBarVisibility == Visibility.Visible)
			{
				isHorizontalScrollBarDisplay = true;
				if (PART_HorizontalScrollBar == null)
				{
					PART_HorizontalScrollBar = headerControl.Template.FindName("PART_HorizontalScrollBar", headerControl) as ScrollBar;
					PART_Track = PART_HorizontalScrollBar.Template.FindName("PART_Track", PART_HorizontalScrollBar) as Track;
					PART_Track.Thumb.SizeChanged += PART_HorizontalScrollBar_SizeChanged;
					RelativePlacement val = new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Top);
					selectionRect.Width = PART_Track.Thumb.ActualWidth;
					selectionRect.Height = PART_Track.Thumb.ActualHeight;
					selectionRect.PreviewMouseLeftButtonDown += SelectionRect_PreviewMouseLeftButtonDown;
					selectionRect.PreviewMouseMove += SelectionRect_PreviewMouseMove;
					selectionRect.PreviewMouseLeftButtonUp += SelectionRect_PreviewMouseLeftButtonUp;
					((AdornerProvider)this).AddAdornersToTop((AdornerPlacement)(object)val, new UIElement[1] { selectionRect });
				}
				selectionRect.Visibility = Visibility.Visible;
			}
		}
		else if (headerControl.ComputedHorizontalScrollBarVisibility != Visibility.Visible)
		{
			isHorizontalScrollBarDisplay = false;
			selectionRect.Visibility = Visibility.Collapsed;
			UIElement uIElement = (UIElement)VisualTreeHelper.GetParent(selectionRect);
			uIElement.InvalidateArrange();
		}
	}

	private void PART_HorizontalScrollBar_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		Point point = PART_Track.Thumb.TranslatePoint(default, ((DefaultExtension)this).ExtendedItem.View);
		AdornerPlacement placement = AdornerPanel.GetPlacement((UIElement)selectionRect);
		RelativePlacement val = (RelativePlacement)(object)((placement is RelativePlacement) ? placement : null);
		selectionRect.Width = PART_Track.Thumb.ActualWidth;
		selectionRect.Height = PART_Track.Thumb.ActualHeight;
		val.XOffset = point.X + selectionRect.Width;
		val.YOffset = point.Y + selectionRect.Height;
		((UIElement)VisualTreeHelper.GetParent(selectionRect))?.InvalidateArrange();
	}

	private void SelectionRect_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		selectionRect.CaptureMouse();
		startPoint = Mouse.GetPosition(((DefaultExtension)this).ExtendedItem.View);
		e.Handled = true;
	}

	private void SelectionRect_PreviewMouseMove(object sender, MouseEventArgs e)
	{
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			SelectionRect_PreviewMouseLeftButtonUp(null, null);
		}
		else if (startPoint.HasValue)
		{
			Point position = Mouse.GetPosition(((DefaultExtension)this).ExtendedItem.View);
			headerControl.ScrollToHorizontalOffset(headerControl.HorizontalOffset + (position.X - startPoint.Value.X) * 2.0);
			startPoint = position;
		}
	}

	private void SelectionRect_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (startPoint.HasValue)
		{
			selectionRect.ReleaseMouseCapture();
			startPoint = null;
			PART_HorizontalScrollBar_SizeChanged(null, null);
		}
	}
}
