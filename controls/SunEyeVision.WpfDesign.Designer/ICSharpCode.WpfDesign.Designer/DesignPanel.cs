using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Designer.Xaml;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.UIExtensions;

namespace ICSharpCode.WpfDesign.Designer;

public sealed class DesignPanel : Decorator, IDesignPanel, IInputElement, INotifyPropertyChanged
{
	/// <summary>
	/// this element is always hit (unless HitTestVisible is set to false)
	/// </summary>
	private sealed class EatAllHitTestRequests : UIElement
	{
		protected override GeometryHitTestResult HitTestCore(GeometryHitTestParameters hitTestParameters)
		{
			return new GeometryHitTestResult(this, IntersectionDetail.FullyContains);
		}

		protected override HitTestResult HitTestCore(PointHitTestParameters hitTestParameters)
		{
			return new PointHitTestResult(this, hitTestParameters.HitPoint);
		}
	}

	private List<DesignItem> hitTestElements = new List<DesignItem>();

	private List<DesignItem> skippedHitTestElements = new List<DesignItem>();

	private DesignContext _context;

	private readonly EatAllHitTestRequests _eatAllHitTestRequests;

	private readonly AdornerLayer _adornerLayer;

	/// <summary>
	/// Enables / Disables the Snapline Placement
	/// </summary>
	private bool _useSnaplinePlacement = true;

	/// <summary>
	/// Enables / Disables the Raster Placement
	/// </summary>
	private bool _useRasterPlacement = false;

	/// <summary>
	/// Sets the with of the Raster when using Raster Placement
	/// </summary>
	private int _rasterWidth = 5;

	private PlacementOperation placementOp;

	private int dx = 0;

	private int dy = 0;

	private Dictionary<ContextMenu, Tuple<int, List<object>>> contextMenusAndEntries = new Dictionary<ContextMenu, Tuple<int, List<object>>>();

	private static Style _contextmenuStyle;

	private static Style _separatorStyle;

	public DesignSurface DesignSurface { get; internal set; }

	public HitTestFilterCallback CustomHitTestFilterBehavior { get; set; }

	public AdornerLayer AdornerLayer => _adornerLayer;

	/// <summary>
	/// Gets/Sets the design context.
	/// </summary>
	public DesignContext Context
	{
		get
		{
			return _context;
		}
		set
		{
			_context = value;
		}
	}

	public ICollection<AdornerPanel> Adorners => _adornerLayer.Adorners;

	/// <summary>
	/// Gets/Sets if the design content is visible for hit-testing purposes.
	/// </summary>
	public bool IsContentHitTestVisible
	{
		get
		{
			return !_eatAllHitTestRequests.IsHitTestVisible;
		}
		set
		{
			_eatAllHitTestRequests.IsHitTestVisible = !value;
		}
	}

	/// <summary>
	/// Gets/Sets if the adorner layer is visible for hit-testing purposes.
	/// </summary>
	public bool IsAdornerLayerHitTestVisible
	{
		get
		{
			return _adornerLayer.IsHitTestVisible;
		}
		set
		{
			_adornerLayer.IsHitTestVisible = value;
		}
	}

	public bool UseSnaplinePlacement
	{
		get
		{
			return _useSnaplinePlacement;
		}
		set
		{
			if (_useSnaplinePlacement != value)
			{
				_useSnaplinePlacement = value;
				OnPropertyChanged("UseSnaplinePlacement");
			}
		}
	}

	public bool UseRasterPlacement
	{
		get
		{
			return _useRasterPlacement;
		}
		set
		{
			if (_useRasterPlacement != value)
			{
				_useRasterPlacement = value;
				OnPropertyChanged("UseRasterPlacement");
			}
		}
	}

	public int RasterWidth
	{
		get
		{
			return _rasterWidth;
		}
		set
		{
			if (_rasterWidth != value)
			{
				_rasterWidth = value;
				OnPropertyChanged("RasterWidth");
			}
		}
	}

	public override UIElement Child
	{
		get
		{
			return base.Child;
		}
		set
		{
			if (base.Child != value)
			{
				if (value == null)
				{
					RemoveVisualChild(_adornerLayer);
					RemoveVisualChild(_eatAllHitTestRequests);
				}
				else if (base.Child == null)
				{
					AddVisualChild(_adornerLayer);
					AddVisualChild(_eatAllHitTestRequests);
				}
				base.Child = value;
			}
		}
	}

	protected override int VisualChildrenCount
	{
		get
		{
			if (base.Child != null)
			{
				return 3;
			}
			return base.VisualChildrenCount;
		}
	}

	public Action<ContextMenu> ContextMenuHandler { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	private void RunHitTest(Visual reference, Point point, HitTestFilterCallback filterCallback, HitTestResultCallback resultCallback)
	{
		if (!Keyboard.IsKeyDown(Key.LeftAlt))
		{
			hitTestElements.Clear();
			skippedHitTestElements.Clear();
		}
		VisualTreeHelper.HitTest(reference, filterCallback, resultCallback, new PointHitTestParameters(point));
	}

	public void Dispose()
	{
		hitTestElements.Clear();
		skippedHitTestElements.Clear();
	}

	private HitTestFilterBehavior FilterHitTestInvisibleElements(DependencyObject potentialHitTestTarget, HitTestType hitTestType)
	{
		if (potentialHitTestTarget is UIElement uIElement)
		{
			if (!uIElement.IsHitTestVisible || uIElement.Visibility != Visibility.Visible)
			{
				return HitTestFilterBehavior.ContinueSkipSelfAndChildren;
			}
			XamlDesignItem xamlDesignItem = Context.Services.Component.GetDesignItem(uIElement) as XamlDesignItem;
			if (hitTestType == HitTestType.ElementSelection)
			{
				if (Keyboard.IsKeyDown(Key.LeftAlt) && xamlDesignItem != null && (skippedHitTestElements.LastOrDefault() == xamlDesignItem || (hitTestElements.Contains(xamlDesignItem) && !skippedHitTestElements.Contains(xamlDesignItem))))
				{
					skippedHitTestElements.Remove(xamlDesignItem);
					return HitTestFilterBehavior.ContinueSkipSelfAndChildren;
				}
			}
			else
			{
				hitTestElements.Clear();
				skippedHitTestElements.Clear();
			}
			if (xamlDesignItem != null && xamlDesignItem.IsDesignTimeLocked)
			{
				return HitTestFilterBehavior.ContinueSkipSelfAndChildren;
			}
			if (xamlDesignItem != null && !hitTestElements.Contains(xamlDesignItem))
			{
				hitTestElements.Add(xamlDesignItem);
				skippedHitTestElements.Add(xamlDesignItem);
			}
		}
		return HitTestFilterBehavior.Continue;
	}

	/// <summary>
	/// Performs a custom hit testing lookup for the specified mouse event args.
	/// </summary>
	public DesignPanelHitTestResult HitTest(Point mousePosition, bool testAdorners, bool testDesignSurface, HitTestType hitTestType)
	{
		DesignPanelHitTestResult result = DesignPanelHitTestResult.NoHit;
		HitTest(mousePosition, testAdorners, testDesignSurface, (DesignPanelHitTestResult r) =>
		{
			result = r;
			return false;
		}, hitTestType);
		return result;
	}

	/// <summary>
	/// Performs a hit test on the design surface, raising <paramref name="callback" /> for each match.
	/// Hit testing continues while the callback returns true.
	/// </summary>
	public void HitTest(Point mousePosition, bool testAdorners, bool testDesignSurface, Predicate<DesignPanelHitTestResult> callback, HitTestType hitTestType)
	{
		if (mousePosition.X < 0.0 || mousePosition.Y < 0.0 || mousePosition.X > RenderSize.Width || mousePosition.Y > RenderSize.Height)
		{
			return;
		}
		bool continueHitTest = true;
		HitTestFilterCallback filterCallback = CustomHitTestFilterBehavior ?? ((HitTestFilterCallback)((DependencyObject x) => FilterHitTestInvisibleElements(x, hitTestType)));
		CustomHitTestFilterBehavior = null;
		if (testAdorners)
		{
			RunHitTest(_adornerLayer, mousePosition, filterCallback, (HitTestResult result) =>
			{
				if (result != null && result.VisualHit != null && result.VisualHit is Visual)
				{
					DependencyObject visualHit = result.VisualHit;
					DesignPanelHitTestResult obj = new DesignPanelHitTestResult((Visual)visualHit);
					DependencyObject dependencyObject = visualHit;
					while (dependencyObject != null && dependencyObject != _adornerLayer)
					{
						if (dependencyObject is AdornerPanel adornerHit)
						{
							obj.AdornerHit = adornerHit;
						}
						dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
					}
					continueHitTest = callback(obj);
					return continueHitTest ? HitTestResultBehavior.Continue : HitTestResultBehavior.Stop;
				}
				return HitTestResultBehavior.Continue;
			});
		}
		if (!(continueHitTest & testDesignSurface))
		{
			return;
		}
		RunHitTest(Child, mousePosition, filterCallback, (HitTestResult result) =>
		{
			if (result != null && result.VisualHit != null && result.VisualHit is Visual)
			{
				DependencyObject visualHit = result.VisualHit;
				DesignPanelHitTestResult obj = new DesignPanelHitTestResult((Visual)visualHit);
				ViewService view = _context.Services.View;
				for (DependencyObject dependencyObject = visualHit; dependencyObject != null; dependencyObject = VisualTreeHelper.GetParent(dependencyObject))
				{
					DesignItem designItem = (obj.ModelHit = view.GetModel(dependencyObject));
					if (designItem != null)
					{
						break;
					}
				}
				if (obj.ModelHit == null)
				{
					obj.ModelHit = _context.RootItem;
				}
				continueHitTest = callback(obj);
				return continueHitTest ? HitTestResultBehavior.Continue : HitTestResultBehavior.Stop;
			}
			return HitTestResultBehavior.Continue;
		});
	}

	public DesignPanel()
	{
		Focusable = true;
		DesignerProperties.SetIsInDesignMode(this, value: true);
		_eatAllHitTestRequests = new EatAllHitTestRequests();
		_eatAllHitTestRequests.MouseDown += delegate
		{
			Focus();
		};
		_eatAllHitTestRequests.AllowDrop = true;
		_adornerLayer = new AdornerLayer(this);
		PreviewKeyUp += DesignPanel_KeyUp;
		PreviewKeyDown += DesignPanel_KeyDown;
	}

	protected override Visual GetVisualChild(int index)
	{
		if (base.Child != null)
		{
			switch (index)
			{
			case 0:
				return base.Child;
			case 1:
				return _eatAllHitTestRequests;
			case 2:
				return _adornerLayer;
			}
		}
		return base.GetVisualChild(index);
	}

	protected override Size MeasureOverride(Size constraint)
	{
		Size result = base.MeasureOverride(constraint);
		if (Child != null)
		{
			_adornerLayer.Measure(constraint);
			_eatAllHitTestRequests.Measure(constraint);
		}
		return result;
	}

	protected override Size ArrangeOverride(Size arrangeSize)
	{
		Size result = base.ArrangeOverride(arrangeSize);
		if (Child != null)
		{
			Rect finalRect = new Rect(new Point(0.0, 0.0), arrangeSize);
			_adornerLayer.Arrange(finalRect);
			_eatAllHitTestRequests.Arrange(finalRect);
		}
		return result;
	}

	/// <summary>
	/// If interface implementing class sets this to false defaultkeyaction will be 
	/// </summary>
	/// <param name="e"></param>
	/// <returns></returns>
	private bool InvokeDefaultKeyDownAction(Extension e)
	{
		if (!(e is IKeyDown { InvokeDefaultAction: var invokeDefaultAction }))
		{
			return true;
		}
		return invokeDefaultAction;
	}

	private void DesignPanel_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Left || e.Key == Key.Right || e.Key == Key.Up || e.Key == Key.Down)
		{
			e.Handled = true;
			if (placementOp != null)
			{
				placementOp.Commit();
				placementOp = null;
			}
		}
		foreach (DesignItem item in Context.Services.Selection.SelectedItems.Reverse())
		{
			foreach (Extension extension in item.Extensions)
			{
				if (extension is IKeyUp keyUp)
				{
					keyUp.KeyUpAction(sender, e);
				}
			}
		}
	}

	private List<DesignItem> getMovableItems(List<DesignItem> srcItems)
	{
		if (srcItems == null)
		{
			return null;
		}
		List<DesignItem> list = srcItems.Where((DesignItem t) => t.Parent != null).ToList();
		List<DesignItem> list2 = new List<DesignItem>();
		foreach (DesignItem item in list)
		{
			if (item.Component is IAutoStretchBehavior autoStretchBehavior)
			{
				if (!autoStretchBehavior.AutoStrechA)
				{
					list2.Add(item);
				}
			}
			else
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	private void DesignPanel_KeyDown(object sender, KeyEventArgs e)
	{
		foreach (DesignItem selectedItem in Context.Services.Selection.SelectedItems)
		{
			foreach (Extension extension in selectedItem.Extensions)
			{
				if (extension is IKeyDown keyDown)
				{
					keyDown.KeyDownAction(sender, e);
				}
			}
		}
		if (e.Key != Key.Left && e.Key != Key.Right && e.Key != Key.Up && e.Key != Key.Down)
		{
			return;
		}
		e.Handled = true;
		PlacementType placementType = (Keyboard.IsKeyDown(Key.LeftCtrl) ? PlacementType.Resize : PlacementType.MoveAndIgnoreOtherContainers);
		if (placementOp != null && placementOp.Type != placementType)
		{
			placementOp.Commit();
			placementOp = null;
		}
		if (placementOp == null)
		{
			List<DesignItem> srcItems = Context.Services.Selection.SelectedItems.Where((DesignItem x) => x.Extensions.All(InvokeDefaultKeyDownAction)).ToList();
			List<DesignItem> movableItems = getMovableItems(srcItems);
			if (movableItems.Count < 1)
			{
				return;
			}
			dx = 0;
			dy = 0;
			placementOp = PlacementOperation.Start(movableItems, placementType);
		}
		switch (e.Key)
		{
		case Key.Left:
			dx += (Keyboard.IsKeyDown(Key.LeftShift) ? (-10) : (-1));
			break;
		case Key.Up:
			dy += (Keyboard.IsKeyDown(Key.LeftShift) ? (-10) : (-1));
			break;
		case Key.Right:
			dx += ((!Keyboard.IsKeyDown(Key.LeftShift)) ? 1 : 10);
			break;
		case Key.Down:
			dy += ((!Keyboard.IsKeyDown(Key.LeftShift)) ? 1 : 10);
			break;
		}
		foreach (PlacementInformation placedItem in placementOp.PlacedItems)
		{
			Rect originalBounds = placedItem.OriginalBounds;
			if (placementType == PlacementType.Move || placedItem.Operation.Type == PlacementType.MoveAndIgnoreOtherContainers)
			{
				placedItem.Bounds = new Rect(originalBounds.Left + (double)dx, originalBounds.Top + (double)dy, originalBounds.Width, originalBounds.Height);
			}
			else if (placementType == PlacementType.Resize && originalBounds.Width + (double)dx >= 0.0 && originalBounds.Height + (double)dy >= 0.0)
			{
				placedItem.Bounds = new Rect(originalBounds.Left, originalBounds.Top, originalBounds.Width + (double)dx, originalBounds.Height + (double)dy);
			}
			placementOp.CurrentContainerBehavior.SetPosition(placedItem);
		}
	}

	private static bool IsPropertySet(UIElement element, DependencyProperty d)
	{
		return element.ReadLocalValue(d) != DependencyProperty.UnsetValue;
	}

	protected override void OnQueryCursor(QueryCursorEventArgs e)
	{
		base.OnQueryCursor(e);
		if (_context != null)
		{
			Cursor cursor = _context.Services.Tool.CurrentTool.Cursor;
			if (cursor != null)
			{
				e.Cursor = cursor;
				e.Handled = true;
			}
		}
	}

	private void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public void AddContextMenu(ContextMenu contextMenu)
	{
		contextMenusAndEntries.Add(contextMenu, new Tuple<int, List<object>>(contextMenusAndEntries.Count, new List<object>(contextMenu.Items.Cast<object>())));
		contextMenu.Items.Clear();
		UpdateContextMenu();
	}

	public void RemoveContextMenu(ContextMenu contextMenu)
	{
		contextMenusAndEntries.Remove(contextMenu);
		UpdateContextMenu();
	}

	public void ClearContextMenu()
	{
		contextMenusAndEntries.Clear();
		ContextMenu = null;
	}

	static DesignPanel()
	{
		try
		{
			ResourceDictionary resourceDictionary = new ResourceDictionary
			{
				Source = new Uri("/SunEyeVision.WpfDesign.Designer;component/themes/Generic.xaml", UriKind.Relative)
			};
			_contextmenuStyle = (Style)resourceDictionary["ContextMenuStyle"];
			_separatorStyle = (Style)resourceDictionary["SeparatorStyle"];
		}
		catch (Exception)
		{
		}
	}

	private void UpdateContextMenu()
	{
		if (ContextMenu != null)
		{
			ContextMenu.Items.Clear();
			ContextMenu = null;
		}
		ContextMenu contextMenu = new ContextMenu();
		if (_contextmenuStyle != null)
		{
			contextMenu.Style = _contextmenuStyle;
		}
		IOrderedEnumerable<ContextMenu> orderedEnumerable = contextMenusAndEntries.Keys.OrderBy((ContextMenu p) => p.ToString());
		foreach (ContextMenu item2 in orderedEnumerable)
		{
			List<object> item = contextMenusAndEntries[item2].Item2;
			foreach (object item3 in item)
			{
				((FrameworkElement)item3).TryFindParent<ItemsControl>()?.Items.Remove(item3);
				contextMenu.Items.Add(item3);
			}
			if (item.Count > 0)
			{
				Separator separator = new Separator();
				if (_separatorStyle != null)
				{
					separator.Style = _separatorStyle;
				}
				contextMenu.Items.Add(separator);
			}
		}
		if (ContextMenuHandler != null)
		{
			ContextMenuHandler(contextMenu);
		}
		else
		{
			ContextMenu = contextMenu;
		}
	}
}
