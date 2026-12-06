using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Extends In-Place editor to edit any text in the designer which is wrapped in the Visual tree under TexBlock
/// </summary>
[ExtensionFor(typeof(TextBlock))]
public class InPlaceEditorExtension : PrimarySelectionAdornerProvider
{
	private sealed class BorderPlacement : AdornerPlacement
	{
		private readonly FrameworkElement _element;

		public BorderPlacement(FrameworkElement element)
		{
			_element = element;
		}

		public override void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize)
		{
			Point location = _element.TranslatePoint(default, panel.AdornedElement);
			Rect finalRect = new Rect(location, _element.RenderSize);
			finalRect.Inflate(3.0, 1.0);
			adorner.Arrange(finalRect);
		}
	}

	private AdornerPanel adornerPanel;

	private RelativePlacement placement;

	private InPlaceEditor editor;

	/// <summary> Is the element in the Visual tree of the extended element which is being edited. </summary>
	private TextBlock textBlock;

	private FrameworkElement element;

	private DesignPanel designPanel;

	private bool isGettingDragged;

	private bool isMouseDown;

	private int numClicks;

	private DesignPanelHitTestResult result;

	private Point Current;

	private Point Start;

	private Border _border;

	private bool eventsAdded;

	public InPlaceEditorExtension()
	{
		adornerPanel = new AdornerPanel();
		isGettingDragged = false;
		isMouseDown = Mouse.LeftButton == MouseButtonState.Pressed;
		numClicks = 0;
	}

	protected override void OnInitialized()
	{
		base.OnInitialized();
		element = ExtendedItem.Component as FrameworkElement;
		editor = new InPlaceEditor(ExtendedItem);
		editor.DataContext = element;
		editor.Visibility = Visibility.Hidden;
		placement = new RelativePlacement(HorizontalAlignment.Left, VerticalAlignment.Top);
		adornerPanel.Children.Add(editor);
		Adorners.Add(adornerPanel);
		designPanel = ExtendedItem.Services.GetService<IDesignPanel>() as DesignPanel;
		designPanel.PreviewMouseLeftButtonDown += MouseDown;
		designPanel.MouseLeftButtonUp += MouseUp;
		designPanel.PreviewMouseMove += MouseMove;
		ExtendedItem.PropertyChanged += PropertyChanged;
		eventsAdded = true;
	}

	/// <summary>
	/// Checks whether heigth/width have changed and updates the position of editor
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	private void PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (textBlock != null)
		{
			if (e.PropertyName == "Width")
			{
				placement.XOffset = Mouse.GetPosition(element).X - Mouse.GetPosition(textBlock).X - 2.8;
				editor.MaxWidth = Math.Max(ModelTools.GetWidth(element) - placement.XOffset, 0.0);
			}
			if (e.PropertyName == "Height")
			{
				placement.YOffset = Mouse.GetPosition(element).Y - Mouse.GetPosition(textBlock).Y - 1.0;
				editor.MaxHeight = Math.Max(ModelTools.GetHeight(element) - placement.YOffset, 0.0);
			}
			AdornerPanel.SetPlacement(editor, placement);
		}
	}

	/// <summary>
	/// Places the handle from a calculated offset using Mouse Positon
	/// </summary>
	/// <param name="text"></param>
	/// <param name="e"></param>
	private void PlaceEditor(Visual text, MouseEventArgs e)
	{
		textBlock = text as TextBlock;
		placement.XOffset = e.GetPosition(element).X - e.GetPosition(textBlock).X - 2.8;
		placement.YOffset = e.GetPosition(element).Y - e.GetPosition(textBlock).Y - 1.0;
		placement.XRelativeToAdornerWidth = 0.0;
		placement.XRelativeToContentWidth = 0.0;
		placement.YRelativeToAdornerHeight = 0.0;
		placement.YRelativeToContentHeight = 0.0;
		editor.DataContext = textBlock;
		editor.SetBinding(FrameworkElement.WidthProperty, new Binding("ActualWidth"));
		editor.SetBinding(FrameworkElement.HeightProperty, new Binding("ActualHeight"));
		textBlock.Visibility = Visibility.Hidden;
		AdornerPanel.SetPlacement(editor, placement);
		RemoveBorder();
	}

	/// <summary>
	/// Aborts the editing. This aborts the underlying change group of the editor
	/// </summary>
	public void AbortEdit()
	{
		editor.AbortEditing();
	}

	/// <summary>
	/// Starts editing once again. This aborts the underlying change group of the editor
	/// </summary>
	public void StartEdit()
	{
		editor.StartEditing();
	}

	private void MouseDown(object sender, MouseEventArgs e)
	{
		result = designPanel.HitTest(e.GetPosition(designPanel), testAdorners: false, testDesignSurface: true, HitTestType.Default);
		if (result.ModelHit == ExtendedItem && result.VisualHit is TextBlock)
		{
			Start = Mouse.GetPosition(null);
			Current = Start;
			isMouseDown = true;
		}
		numClicks++;
	}

	private void MouseMove(object sender, MouseEventArgs e)
	{
		Current += e.GetPosition(null) - Start;
		result = designPanel.HitTest(e.GetPosition(designPanel), testAdorners: false, testDesignSurface: true, HitTestType.Default);
		if (result.ModelHit == ExtendedItem && result.VisualHit is TextBlock)
		{
			if (numClicks > 0 && isMouseDown && ((Current - Start).X > SystemParameters.MinimumHorizontalDragDistance || (Current - Start).Y > SystemParameters.MinimumVerticalDragDistance))
			{
				isGettingDragged = true;
				editor.Focus();
			}
			DrawBorder((FrameworkElement)result.VisualHit);
		}
		else
		{
			RemoveBorder();
		}
	}

	private void MouseUp(object sender, MouseEventArgs e)
	{
		result = designPanel.HitTest(e.GetPosition(designPanel), testAdorners: true, testDesignSurface: true, HitTestType.Default);
		if (((result.ModelHit == ExtendedItem && result.VisualHit is TextBlock) || (result.VisualHit != null && result.VisualHit.TryFindParent<InPlaceEditor>() == editor)) && numClicks > 0)
		{
			if (!isGettingDragged)
			{
				PlaceEditor(ExtendedItem.View, e);
				foreach (Extension extension in ExtendedItem.Extensions)
				{
					if (!(extension is InPlaceEditorExtension) && !(extension is SelectedElementRectangleExtension))
					{
						ExtendedItem.RemoveExtension(extension);
					}
				}
				editor.Visibility = Visibility.Visible;
			}
		}
		else
		{
			RemoveEventsAndShowControl();
			ExtendedItem.ReapplyAllExtensions();
		}
		isMouseDown = false;
		isGettingDragged = false;
	}

	private void DrawBorder(FrameworkElement item)
	{
		if (editor != null && editor.Visibility != Visibility.Visible)
		{
			if (adornerPanel.Children.Contains(_border))
			{
				adornerPanel.Children.Remove(_border);
			}
			_border = new Border
			{
				BorderBrush = Brushes.Gray,
				BorderThickness = new Thickness(1.4),
				ToolTip = "Edit this Text",
				SnapsToDevicePixels = true
			};
			DropShadowEffect effect = new DropShadowEffect
			{
				Color = Colors.LightGray,
				ShadowDepth = 3.0
			};
			_border.Effect = effect;
			BorderPlacement borderPlacement = new BorderPlacement(item);
			AdornerPanel.SetPlacement(_border, borderPlacement);
			adornerPanel.Children.Add(_border);
		}
	}

	private void RemoveBorder()
	{
		if (adornerPanel.Children.Contains(_border))
		{
			adornerPanel.Children.Remove(_border);
		}
	}

	protected override void OnRemove()
	{
		RemoveEventsAndShowControl();
		base.OnRemove();
	}

	private void RemoveEventsAndShowControl()
	{
		editor.Visibility = Visibility.Hidden;
		if (textBlock != null)
		{
			textBlock.Visibility = Visibility.Visible;
		}
		if (eventsAdded)
		{
			eventsAdded = false;
			ExtendedItem.PropertyChanged -= PropertyChanged;
			designPanel.PreviewMouseLeftButtonDown -= MouseDown;
			designPanel.PreviewMouseMove -= MouseMove;
			designPanel.MouseLeftButtonUp -= MouseUp;
		}
	}
}
