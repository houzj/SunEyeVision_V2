using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.Designer.Xaml;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Controls;

namespace ICSharpCode.WpfDesign.Designer;

/// <summary>
/// Surface hosting the WPF designer.
/// </summary>
[TemplatePart(Name = "PART_DesignContent", Type = typeof(ContentControl))]
[TemplatePart(Name = "PART_Zoom", Type = typeof(ZoomControl))]
[TemplatePart(Name = "PART_ScrollViewer", Type = typeof(ScrollViewer))]
[TemplatePart(Name = "PART_ZoomBorder", Type = typeof(Border))]
public class DesignSurface : ContentControl, INotifyPropertyChanged
{
	public class ComponentsDeletingArgs : CancelEventArgs
	{
		public ICollection<DesignItem> Items { get; internal set; }

		public bool Direct { get; internal set; }
	}

	private Border _zoomBorder;

	private ScrollViewer _scrollViewer;

	public static readonly DependencyProperty ScaleProperty;

	private FocusNavigator _focusNav;

	private System.Windows.Forms.PropertyGrid _propertyGrid;

	private Window curwindow;

	internal DesignPanel _designPanel;

	private ContentControl _partDesignContent;

	private Border _sceneContainer;

	private bool enableBringIntoView = false;

	private DesignContext _designContext;

	private readonly List<string> _errors = new List<string>();

	public static readonly DependencyProperty GridLineStyleProperty;

	public static readonly DependencyProperty GridLineSizeProperty;

	public static readonly DependencyProperty GridLineBrushProperty;

	public static readonly DependencyProperty GridLineThicknessProperty;

	public static readonly DependencyProperty ScrollViewerStyleProperty;

	public static readonly DependencyProperty ZoomBarVisibilityProperty;

	public int Scale
	{
		get
		{
			return (int)GetValue(ScaleProperty);
		}
		set
		{
			SetValue(ScaleProperty, value);
		}
	}

	public UndoService UnRedoService => GetService<UndoService>();

	private System.Windows.Forms.PropertyGrid PropertyGrid
	{
		get
		{
			if (_propertyGrid != null)
			{
				return _propertyGrid;
			}
			object service = GetService(typeof(System.Windows.Forms.PropertyGrid));
			if (service != null)
			{
				_propertyGrid = service as System.Windows.Forms.PropertyGrid;
			}
			return _propertyGrid;
		}
	}

	public ZoomControl ZoomControl { get; private set; }

	/// <summary>
	/// Gets the active design context.
	/// </summary>
	public DesignContext DesignContext => _designContext;

	/// <summary>
	/// Gets the DesignPanel
	/// </summary>
	public DesignPanel DesignPanel => _designPanel;

	public Style GridLineStyle
	{
		get
		{
			return (Style)GetValue(GridLineStyleProperty);
		}
		set
		{
			SetValue(GridLineStyleProperty, value);
		}
	}

	public Rect GridLineSize
	{
		get
		{
			return (Rect)GetValue(GridLineSizeProperty);
		}
		set
		{
			SetValue(GridLineSizeProperty, value);
		}
	}

	public Brush GridLineBrush
	{
		get
		{
			return (Brush)GetValue(GridLineBrushProperty);
		}
		set
		{
			SetValue(GridLineBrushProperty, value);
		}
	}

	public double GridLineThickness
	{
		get
		{
			return (double)GetValue(GridLineThicknessProperty);
		}
		set
		{
			SetValue(GridLineThicknessProperty, value);
		}
	}

	public Style ScrollViewerStyle
	{
		get
		{
			return (Style)GetValue(ScrollViewerStyleProperty);
		}
		set
		{
			SetValue(ScrollViewerStyleProperty, value);
		}
	}

	public Visibility ZoomBarVisibility
	{
		get
		{
			return (Visibility)GetValue(ZoomBarVisibilityProperty);
		}
		set
		{
			SetValue(ZoomBarVisibilityProperty, value);
		}
	}

	public event EventHandler DesignerLoaded;

	public event EventHandler DesignerUnLoading;

	public event EventHandler<ComponentsDeletingArgs> ComponentsDeleting;

	public event PropertyChangedEventHandler PropertyChanged;

	static DesignSurface()
	{
		ScaleProperty = DependencyProperty.Register("Scale", typeof(int), typeof(DesignSurface), new PropertyMetadata(100));
		GridLineStyleProperty = DependencyProperty.Register("GridLineStyle", typeof(Style), typeof(DesignSurface), new PropertyMetadata((object)null));
		GridLineSizeProperty = DependencyProperty.Register("GridLineSize", typeof(Rect), typeof(DesignSurface), new PropertyMetadata(new Rect(0.0, 0.0, 10.0, 10.0)));
		GridLineBrushProperty = DependencyProperty.Register("GridLineBrush", typeof(Brush), typeof(DesignSurface), new PropertyMetadata(new SolidColorBrush(Colors.Black)));
		GridLineThicknessProperty = DependencyProperty.Register("GridLineThickness", typeof(double), typeof(DesignSurface), new PropertyMetadata(1.0));
		ScrollViewerStyleProperty = DependencyProperty.Register("ScrollViewerStyle", typeof(Style), typeof(DesignSurface), new PropertyMetadata((object)null));
		ZoomBarVisibilityProperty = DependencyProperty.Register("ZoomBarVisibility", typeof(Visibility), typeof(DesignSurface), new PropertyMetadata(Visibility.Collapsed));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DesignSurface), new FrameworkPropertyMetadata(typeof(DesignSurface)));
	}

	public void AddService(Type serviceType, object instance)
	{
		if (_designContext != null)
		{
			_designContext.Services.AddService(serviceType, instance);
		}
	}

	public object GetService(Type serviceType)
	{
		if (_designContext == null)
		{
			return null;
		}
		return _designContext.Services.GetService(serviceType);
	}

	public DesignSurface()
	{
		DataContext = null;
		this.AddCommandHandler(ApplicationCommands.Undo, Undo, CanUndo);
		this.AddCommandHandler(ApplicationCommands.Redo, Redo, CanRedo);
		this.AddCommandHandler(ApplicationCommands.Copy, Copy, CanCopyOrCut);
		this.AddCommandHandler(ApplicationCommands.Delete, Delete, CanDelete);
		this.AddCommandHandler(ApplicationCommands.Paste, Paste, CanPaste);
		this.AddCommandHandler(ApplicationCommands.SelectAll, SelectAll, CanSelectAll);
		this.AddCommandHandler(Commands.AlignTopCommand, () =>
		{
			ModelTools.ArrangeItems(DesignContext.Services.Selection.SelectedItems, ArrangeDirection.Top);
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count > 1;
		});
		this.AddCommandHandler(Commands.AlignMiddleCommand, () =>
		{
			ModelTools.ArrangeItems(DesignContext.Services.Selection.SelectedItems, ArrangeDirection.VerticalMiddle);
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count > 1;
		});
		this.AddCommandHandler(Commands.AlignBottomCommand, () =>
		{
			ModelTools.ArrangeItems(DesignContext.Services.Selection.SelectedItems, ArrangeDirection.Bottom);
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count > 1;
		});
		this.AddCommandHandler(Commands.AlignLeftCommand, () =>
		{
			ModelTools.ArrangeItems(DesignContext.Services.Selection.SelectedItems, ArrangeDirection.Left);
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count > 1;
		});
		this.AddCommandHandler(Commands.AlignCenterCommand, () =>
		{
			ModelTools.ArrangeItems(DesignContext.Services.Selection.SelectedItems, ArrangeDirection.HorizontalMiddle);
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count > 1;
		});
		this.AddCommandHandler(Commands.AlignRightCommand, () =>
		{
			ModelTools.ArrangeItems(DesignContext.Services.Selection.SelectedItems, ArrangeDirection.Right);
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count > 1;
		});
		this.AddCommandHandler(Commands.HorizSpaceMakeEqual, () =>
		{
			ModelTools.ArrangeItems(DesignContext.Services.Selection.SelectedItems, ArrangeDirection.HorizSpaceMakeEqual);
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count > 1;
		});
		this.AddCommandHandler(Commands.VertSpaceMakeEqual, () =>
		{
			ModelTools.ArrangeItems(DesignContext.Services.Selection.SelectedItems, ArrangeDirection.VertSpaceMakeEqual);
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count > 1;
		});
		this.AddCommandHandler(Commands.BringToFrontCommand, () =>
		{
			DesignItem primarySelection = DesignContext.Services.Selection.PrimarySelection;
			if (primarySelection.ParentProperty != null && primarySelection.ParentProperty.IsCollection)
			{
				IObservableList<DesignItem> collectionElements = primarySelection.ParentProperty.CollectionElements;
				collectionElements.Remove(primarySelection);
				collectionElements.Add(primarySelection);
			}
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count == 1;
		});
		this.AddCommandHandler(Commands.SendToBackCommand, () =>
		{
			DesignItem primarySelection = DesignContext.Services.Selection.PrimarySelection;
			if (primarySelection.ParentProperty != null && primarySelection.ParentProperty.IsCollection)
			{
				IObservableList<DesignItem> collectionElements = primarySelection.ParentProperty.CollectionElements;
				collectionElements.Remove(primarySelection);
				collectionElements.Insert(0, primarySelection);
			}
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count == 1;
		});
		this.AddCommandHandler(Commands.ForwardCommand, () =>
		{
			DesignItem primarySelection = DesignContext.Services.Selection.PrimarySelection;
			if (primarySelection.ParentProperty != null && primarySelection.ParentProperty.IsCollection)
			{
				IObservableList<DesignItem> collectionElements = primarySelection.ParentProperty.CollectionElements;
				int num = collectionElements.IndexOf(primarySelection);
				collectionElements.RemoveAt(num);
				int count = collectionElements.Count;
				collectionElements.Insert((++num > count) ? count : num, primarySelection);
			}
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count == 1;
		});
		this.AddCommandHandler(Commands.BackwardCommand, () =>
		{
			DesignItem primarySelection = DesignContext.Services.Selection.PrimarySelection;
			if (primarySelection.ParentProperty != null && primarySelection.ParentProperty.IsCollection)
			{
				IObservableList<DesignItem> collectionElements = primarySelection.ParentProperty.CollectionElements;
				int num = collectionElements.IndexOf(primarySelection);
				collectionElements.RemoveAt(num);
				collectionElements.Insert((--num >= 0) ? num : 0, primarySelection);
			}
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count == 1;
		});
		this.AddCommandHandler(Commands.RotateLeftCommand, () =>
		{
			ModelTools.ApplyTransform(DesignContext.Services.Selection.PrimarySelection, new RotateTransform(-90.0));
		}, () => DesignContext?.Services.Selection.PrimarySelection != null);
		this.AddCommandHandler(Commands.RotateRightCommand, () =>
		{
			ModelTools.ApplyTransform(DesignContext.Services.Selection.PrimarySelection, new RotateTransform(90.0));
		}, () => DesignContext?.Services.Selection.PrimarySelection != null);
		this.AddCommandHandler(Commands.StretchToSameWidthCommand, () =>
		{
			ModelTools.StretchItems(DesignContext.Services.Selection.SelectedItems, StretchDirection.Width);
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count > 1;
		});
		this.AddCommandHandler(Commands.StretchToSameHeightCommand, () =>
		{
			ModelTools.StretchItems(DesignContext.Services.Selection.SelectedItems, StretchDirection.Height);
		}, () =>
		{
			DesignContext designContext = DesignContext;
			return designContext != null && designContext.Services.Selection.SelectedItems.Count > 1;
		});
		_sceneContainer = new Border
		{
			AllowDrop = false,
			UseLayoutRounding = true
		};
		_sceneContainer.SetValue(TextOptions.TextFormattingModeProperty, TextFormattingMode.Ideal);
		_designPanel = new DesignPanel
		{
			Child = _sceneContainer,
			DesignSurface = this
		};
		Loaded += DesignSurface_Loaded;
		Unloaded += DesignSurface_UnLoaded;
	}

	private void Window_StateChanged(object sender, EventArgs e)
	{
		AutoScale();
	}

	private void DesignSurface_UnLoaded(object sender, RoutedEventArgs e)
	{
		if (curwindow != null)
		{
			curwindow.StateChanged -= Window_StateChanged;
			curwindow = null;
		}
	}

	private void DesignSurface_Loaded(object sender, RoutedEventArgs e)
	{
		AutoScale();
		Window window = Window.GetWindow(this);
		if (window != null)
		{
			curwindow = window;
			window.StateChanged += Window_StateChanged;
		}
	}

	public override void OnApplyTemplate()
	{
		_zoomBorder = Template.FindName("PART_ZoomBorder", this) as Border;
		_scrollViewer = Template.FindName("PART_ScrollViewer", this) as ScrollViewer;
		_partDesignContent = Template.FindName("PART_DesignContent", this) as ContentControl;
		_partDesignContent.Content = _designPanel;
		_partDesignContent.RequestBringIntoView += _partDesignContent_RequestBringIntoView;
		ZoomControl = Template.FindName("PART_Zoom", this) as ZoomControl;
		OnPropertyChanged("ZoomControl");
		base.OnApplyTemplate();
	}

	public void ScrollIntoView(DesignItem designItem)
	{
		enableBringIntoView = true;
		LogicalTreeHelper.BringIntoView(designItem.View);
		enableBringIntoView = false;
	}

	private void _partDesignContent_RequestBringIntoView(object sender, RequestBringIntoViewEventArgs e)
	{
		if (!enableBringIntoView)
		{
			e.Handled = true;
		}
		enableBringIntoView = false;
	}

	protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
	{
		base.OnPreviewMouseWheel(e);
		if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
		{
			int num = e.Delta / 120 * 10;
			int num2 = Scale + num;
			if (num2 > 800)
			{
				num2 = 800;
			}
			if (num2 < 25)
			{
				num2 = 25;
			}
			Scale = num2;
		}
	}

	protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		Keyboard.Focus(DesignPanel);
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		Keyboard.Focus(DesignPanel);
	}

	/// <summary>
	/// Initializes the designer content from the specified XmlReader.
	/// </summary>
	public void LoadDesigner(XmlReader xamlReader, XamlLoadSettings loadSettings)
	{
		UnloadDesigner();
		try
		{
			loadSettings = loadSettings ?? new XamlLoadSettings();
			loadSettings.CustomServiceRegisterFunctions.Add((XamlDesignContext context) =>
			{
				context.Services.AddOrReplaceService(typeof(IDesignPanel), _designPanel);
			});
			InitializeDesigner(new XamlDesignContext(xamlReader, loadSettings));
			if (DesignerLoaded != null)
			{
				DesignerLoaded(this, new EventArgs());
			}
		}
		catch (Exception ex)
		{
			_errors.Add(ex.Message);
		}
		finally
		{
			if (_designContext != null && _designContext.Services.GetService<XamlErrorService>() != null)
			{
				XamlErrorService service = _designContext.Services.GetService<XamlErrorService>();
				foreach (XamlError error in service.Errors)
				{
					_errors.Add(error.Message);
				}
			}
		}
	}

	private void AutoScale()
	{
		Task.Run(() =>
		{
			int num = 0;
			bool scale = false;
			while (!scale)
			{
				Dispatcher.Invoke(() =>
				{
					if (!LoadDesignerFailed(showbox: false) && IsLoaded && _designContext != null)
					{
						try
						{
							if (_designContext.RootItem.Component is FrameworkElement frameworkElement)
							{
								Size renderSize = RenderSize;
								Size size = new Size(frameworkElement.Width, frameworkElement.Height);
								double val = renderSize.Width / size.Width;
								double val2 = renderSize.Height / size.Height;
								double num2 = Math.Min(val, val2);
								if (num2 < 1.0 && num2 != 0.0)
								{
									int num3 = (int)Math.Floor(20.0 * num2);
									Scale = 5 * num3 - 1;
								}
								else
								{
									Scale = 100;
								}
							}
						}
						catch (Exception)
						{
						}
						scale = true;
					}
				});
				num++;
				if (num > 200)
				{
					break;
				}
				Thread.Sleep(100);
			}
		});
	}

	public void DesignerAutoScale()
	{
		AutoScale();
	}

	public List<string> GetErrorsMessage(bool showbox = true)
	{
		return _errors;
	}

	public bool LoadDesignerFailed(bool showbox = true)
	{
		if (_errors == null || _errors.Count == 0)
		{
			return false;
		}
		if (showbox)
		{
			SevMessageBox.Show("设计器错误", string.Format("设计文件异常：{0}", string.Join("\r\n", _errors.ToArray())), MessageIcons.Error);
		}
		return true;
	}

	public string SaveDesignerToXamlCode()
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (XamlXmlWriter writer = new XamlXmlWriter(stringBuilder, new XmlWriterSettings
		{
			OmitXmlDeclaration = true
		}))
		{
			SaveDesigner(writer);
		}
		return stringBuilder.ToString();
	}

	public void Save(MemoryStream stream)
	{
		using XamlXmlWriter writer = new XamlXmlWriter(stream, new XmlWriterSettings
		{
			OmitXmlDeclaration = true
		});
		SaveDesigner(writer);
	}

	/// <summary>
	/// Saves the designer content into the specified XmlWriter.
	/// </summary>
	private void SaveDesigner(XmlWriter writer)
	{
		if (writer != null)
		{
			_designContext.Save(writer);
		}
	}

	private void SelectionChanged(object sender, DesignItemCollectionEventArgs e)
	{
		if (_designPanel != null && _designPanel.Context != null)
		{
			CommandManager.InvalidateRequerySuggested();
			if (PropertyGrid != null)
			{
				PropertyGrid.SelectedObject = ((_designPanel.Context.Services.Selection.SelectionCount != 1) ? null : _designPanel.Context.Services.Selection.PrimarySelection.Component);
			}
		}
	}

	private void UndoStackChanged(object sender, EventArgs e)
	{
		CommandManager.InvalidateRequerySuggested();
		if (PropertyGrid != null)
		{
			PropertyGrid.Refresh();
		}
	}

	public void InitializeDesigner(DesignContext context, UIElement designItem)
	{
		_designContext = context;
		OnPropertyChanged("UnRedoService");
		_designPanel.Context = context;
		_designPanel.ClearContextMenu();
		_sceneContainer.Child = designItem;
		context.Services.GetRequiredService<UndoService>().UndoStackChanged += UndoStackChanged;
		context.Services.Selection.SelectionChanged += SelectionChanged;
		_focusNav = new FocusNavigator(this);
		_focusNav.Start();
		OnPropertyChanged("DesignContext");
	}

	public void InitializeDesigner(DesignContext context)
	{
		_designContext = context;
		OnPropertyChanged("UnRedoService");
		_designPanel.Context = context;
		_designPanel.ClearContextMenu();
		if (context.RootItem != null)
		{
			if (context.RootItem.Parent != null)
			{
				_sceneContainer.Child = context.RootItem.Parent.View;
			}
			else
			{
				_sceneContainer.Child = context.RootItem.View;
			}
		}
		context.Services.GetRequiredService<UndoService>().UndoStackChanged += UndoStackChanged;
		context.Services.Selection.SelectionChanged += SelectionChanged;
		context.Services.AddService(typeof(IKeyBindingService), new DesignerKeyBindings(this));
		_focusNav = new FocusNavigator(this);
		_focusNav.Start();
		OnPropertyChanged("DesignContext");
		if (_designContext != null)
		{
			object firstSelectedContent = (context.RootItem.View as IFirstSelectedContent).GetFirstSelectedContent(context.RootItem);
			if (firstSelectedContent != null)
			{
				IComponentService componentService = _designContext.Services.GetService(typeof(IComponentService)) as IComponentService;
				_designContext.Services.Selection.SetSelectedComponents(new List<DesignItem> { componentService.GetDesignItem(firstSelectedContent) }, SelectionTypes.Primary);
			}
		}
	}

	/// <summary>
	/// Unloads the designer content.
	/// </summary>
	public void UnloadDesigner()
	{
		if (_designContext != null)
		{
			if (DesignerUnLoading != null)
			{
				DesignerUnLoading(this, new EventArgs());
			}
			_designContext.Services.GetRequiredService<UndoService>().UndoStackChanged -= UndoStackChanged;
			_designContext.Services.Selection.SelectionChanged -= SelectionChanged;
			if (PropertyGrid != null)
			{
				PropertyGrid.SelectedObject = null;
				_designContext.Services.RemoveService(typeof(System.Windows.Forms.PropertyGrid));
				_propertyGrid = null;
			}
			foreach (object allService in _designContext.Services.AllServices)
			{
				if (allService is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		_designContext = null;
		OnPropertyChanged("UnRedoService");
		_designPanel.Context = null;
		_sceneContainer.Child = null;
		_designPanel.Adorners.Clear();
		_errors.Clear();
		_designPanel.Dispose();
	}

	public bool CanUndo()
	{
		return GetService<UndoService>()?.CanUndo ?? false;
	}

	public void Undo()
	{
		UndoService service = GetService<UndoService>();
		if (service != null)
		{
			IUndoAction undoAction = service.UndoActions.First();
			bool flag = false;
			if (undoAction.Title == "Drop Control")
			{
				ComponentsDeletingArgs componentsDeletingArgs = new ComponentsDeletingArgs
				{
					Cancel = false,
					Direct = true,
					Items = undoAction.AffectedElements
				};
				OnComponentsDeleting(componentsDeletingArgs);
				flag = componentsDeletingArgs.Cancel;
			}
			if (!flag)
			{
				service.Undo();
				_designContext.Services.Selection.SetSelectedComponents(GetLiveElements(undoAction.AffectedElements));
			}
		}
	}

	public bool CanRedo()
	{
		return GetService<UndoService>()?.CanRedo ?? false;
	}

	public void Redo()
	{
		UndoService service = GetService<UndoService>();
		if (service != null)
		{
			IUndoAction undoAction = service.RedoActions.First();
			bool flag = false;
			if (undoAction.Title == "Delete Items")
			{
				ComponentsDeletingArgs componentsDeletingArgs = new ComponentsDeletingArgs
				{
					Cancel = false,
					Direct = true,
					Items = undoAction.AffectedElements
				};
				OnComponentsDeleting(componentsDeletingArgs);
				flag = componentsDeletingArgs.Cancel;
			}
			if (!flag)
			{
				service.Redo();
				_designContext.Services.Selection.SetSelectedComponents(GetLiveElements(undoAction.AffectedElements));
			}
		}
	}

	public bool CanCopyOrCut()
	{
		ISelectionService service = GetService<ISelectionService>();
		if (service != null)
		{
			if (service.SelectedItems.Count == 0)
			{
				return false;
			}
			if (service.SelectedItems.Count == 1 && service.PrimarySelection == DesignContext.RootItem)
			{
				return false;
			}
		}
		return true;
	}

	public void Copy()
	{
		XamlDesignContext xamlDesignContext = _designContext as XamlDesignContext;
		ISelectionService service = GetService<ISelectionService>();
		if (service != null && service.SelectedItems != null)
		{
			DesignItem designItem = service.SelectedItems.FirstOrDefault((DesignItem t) => t.View is ICopyable copyable && !copyable.IsCopyable);
			if (designItem != null)
			{
				SevMessageBox.Show("控件不支持复制操作！");
			}
			else if (xamlDesignContext != null && service != null)
			{
				xamlDesignContext.XamlEditAction.Copy(service.SelectedItems);
			}
		}
	}

	public void Cut()
	{
		XamlDesignContext xamlDesignContext = _designContext as XamlDesignContext;
		ISelectionService service = GetService<ISelectionService>();
		if (xamlDesignContext != null && service != null)
		{
			xamlDesignContext.XamlEditAction.Cut(service.SelectedItems);
		}
	}

	public bool CanDelete()
	{
		if (_designContext != null)
		{
			return ModelTools.CanDeleteComponents(_designContext.Services.Selection.SelectedItems);
		}
		return false;
	}

	public void Delete()
	{
		if (_designContext != null)
		{
			ComponentsDeletingArgs e = new ComponentsDeletingArgs
			{
				Direct = false,
				Items = _designContext.Services.Selection.SelectedItems
			};
			OnComponentsDeleting(e);
			ModelTools.DeleteComponents(_designContext.Services.Selection.SelectedItems);
		}
	}

	protected virtual void OnComponentsDeleting(ComponentsDeletingArgs e)
	{
		if (ComponentsDeleting != null)
		{
			ComponentsDeleting(this, e);
		}
	}

	public bool CanPaste()
	{
		ISelectionService service = GetService<ISelectionService>();
		if (service != null && service.SelectedItems.Count != 0)
		{
			try
			{
				string text = System.Windows.Clipboard.GetText(System.Windows.TextDataFormat.Xaml);
				if (text != "" && text != " ")
				{
					return true;
				}
			}
			catch (Exception)
			{
			}
		}
		return false;
	}

	public void Paste()
	{
		if (_designContext is XamlDesignContext xamlDesignContext)
		{
			xamlDesignContext.XamlEditAction.Paste();
		}
	}

	public bool CanSelectAll()
	{
		return DesignContext != null;
	}

	public void SelectAll()
	{
		DesignItem[] selectedComponents = (from item in Descendants(DesignContext.RootItem)
			where ModelTools.CanSelectComponent(item)
			select item).ToArray();
		DesignContext.Services.Selection.SetSelectedComponents(selectedComponents);
	}

	public void UnselectAll()
	{
		DesignContext.Services.Selection.SetSelectedComponents(null);
	}

	public static IEnumerable<DesignItem> DescendantsAndSelf(DesignItem item)
	{
		yield return item;
		foreach (DesignItem item2 in Descendants(item))
		{
			yield return item2;
		}
	}

	public static IEnumerable<DesignItem> Descendants(DesignItem item)
	{
		if (item.ContentPropertyName == null)
		{
			yield break;
		}
		DesignItemProperty content = item.ContentProperty;
		if (content.IsCollection)
		{
			foreach (DesignItem child in content.CollectionElements)
			{
				foreach (DesignItem item2 in DescendantsAndSelf(child))
				{
					yield return item2;
				}
			}
		}
		else
		{
			if (content.Value == null)
			{
				yield break;
			}
			foreach (DesignItem item3 in DescendantsAndSelf(content.Value))
			{
				yield return item3;
			}
		}
	}

	private static List<DesignItem> GetLiveElements(ICollection<DesignItem> items)
	{
		List<DesignItem> list = new List<DesignItem>(items.Count);
		foreach (DesignItem item in items)
		{
			if (ModelTools.IsInDocument(item) && ModelTools.CanSelectComponent(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private T GetService<T>() where T : class
	{
		if (_designContext != null)
		{
			return _designContext.Services.GetService<T>();
		}
		return null;
	}

	public void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
