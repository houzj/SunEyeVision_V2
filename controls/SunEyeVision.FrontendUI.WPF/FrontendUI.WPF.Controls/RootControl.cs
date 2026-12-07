using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.WPF.Controls.Design;
using SunEyeVision.FrontendUI.WPF.Extension;
using SunEyeVision.FrontendUI.WPF.Helper;
using ICSharpCode.WpfDesign.Designer;
using ICSharpCode.WpfDesign.Designer.PropertyGrid;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.WPF.Controls;

public class RootControl : Grid, ICustomTypeDescriptor, IXamlObjectOwner, IDisposable
{
	private bool disposedValue = false;

	private bool? _isDesignMode;

	private FrontTabControl _curTabControl;

	private int index = 1;

	private Size _size = Size.Empty;

	protected string[] _propertyFilters = new string[3] { "Size", "Background", "HeaderBrush" };

	private PropertyDescriptorCollection _properties;

	public static readonly DependencyProperty HeaderBrushProperty;

	public bool Render => Dispatcher.Invoke(() =>
	{
		if (!IsLoaded || !IsVisible)
		{
			return false;
		}
		if (!IsDesignMode)
		{
			return true;
		}
		if (TabControl == null)
		{
			return false;
		}
		object selectedContent = TabControl.SelectedContent;
		DesignSurface val = (DesignSurface)((selectedContent is DesignSurface) ? selectedContent : null);
		return val != null && val.DesignContext.RootItem.Component == this;
	});

	public FrontTabControl TabControl => _curTabControl ?? (_curTabControl = FrontendWindowInstanceHelper.GetInstance().GetTabControl());

	public XamlObject XamlObject { get; set; }

	public bool IsDesignMode => _isDesignMode.HasValue && _isDesignMode.Value;

	public Size Size
	{
		get
		{
			if (_size == Size.Empty)
			{
				_size = new Size((int)Width, (int)Height);
			}
			return _size;
		}
		set
		{
			Size size = value;
			Size maxSize = BaseControl.GetMaxSize();
			if (size.Width > maxSize.Width)
			{
				size.Width = maxSize.Width;
			}
			if (size.Height > maxSize.Height)
			{
				size.Height = maxSize.Height;
			}
			if (size.Width < 1.0)
			{
				size.Width = 1.0;
			}
			if (size.Height < 1.0)
			{
				size.Height = 1.0;
			}
			Size size2 = _size;
			if (size2 == Size.Empty)
			{
				Width = size.Width;
				Height = size.Height;
			}
			else
			{
				double num = Math.Abs(size.Width - size2.Width) / size2.Width;
				double num2 = Math.Abs(size.Height - size2.Height) / size2.Height;
				if (num == 0.0 && num2 > 0.0)
				{
					Height = size.Height;
				}
				else if (num > 0.0 && num2 == 0.0)
				{
					Width = size.Width;
				}
				else if (num > 0.0 && num2 > 0.0)
				{
					if (num > num2)
					{
						Width = size.Width;
						Height = size.Height;
					}
					else
					{
						Height = size.Height;
						Width = size.Width;
					}
				}
			}
			_size = new Size((int)Width, (int)Height);
		}
	}

	public Brush HeaderBrush
	{
		get
		{
			return (Brush)GetValue(HeaderBrushProperty);
		}
		set
		{
			SetValue(HeaderBrushProperty, value);
		}
	}

	private static string ChildInterface => ResourceBinding.FindResoure("Lang_ChildInterface");

	public RootControl()
	{
		Loaded += (object s, RoutedEventArgs e) =>
		{
			_isDesignMode = this.IsInDesignMode();
		};
		Unloaded += (object s, RoutedEventArgs e) =>
		{
			if (IsDesignMode)
			{
				return;
			}
			IEnumerable<SubWindow> enumerable = Children.OfType<SubWindow>();
			foreach (SubWindow item in enumerable)
			{
				if (item._dialog != null && !item._dialog.IsClosing)
				{
					item._dialog.Close();
				}
			}
		};
	}

	static RootControl()
	{
		HeaderBrushProperty = DependencyProperty.Register("HeaderBrush", typeof(Brush), typeof(RootControl), new PropertyMetadata(null));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(RootControl));
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposedValue)
		{
			return;
		}
		if (disposing)
		{
			List<object> allUIElementList = GetAllUIElementList();
			foreach (object item in allUIElementList)
			{
				if (item is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			allUIElementList = null;
		}
		disposedValue = true;
	}

	void IDisposable.Dispose()
	{
		Dispose(disposing: true);
	}

	internal string GenrateSubWindowName()
	{
		string text = $"{ChildInterface}{index}";
		if (ExistSubWindow(text))
		{
			index++;
			return GenrateSubWindowName();
		}
		index++;
		return text;
	}

	internal bool ExistSubWindow(string name)
	{
		return Children.OfType<SubWindow>().Any((SubWindow p) => p.Text == name);
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		base.OnMouseDown(e);
		Keyboard.ClearFocus();
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		_size = BaseControl.GenrateRenderSize(sizeInfo);
		if (IsDesignMode)
		{
			FrontendWindow frontendWindow = FrontendWindowInstanceHelper.GetFrontendWindow();
			if (frontendWindow != null)
			{
				PropertyGridView propertyGrid = frontendWindow.GetPropertyGrid();
				if (propertyGrid != null)
				{
					IPropertyGrid propertyGrid2 = propertyGrid.PropertyGrid;
					if (propertyGrid2 != null)
					{
						propertyGrid2.Reload();
					}
				}
			}
			if (XamlObject != null)
			{
				XamlObject.XmlElement.SetAttribute("Size", string.Empty, _size.ToString());
			}
		}
		else
		{
			if (!IsLoaded || (sizeInfo.NewSize.Width <= 0.0 && sizeInfo.NewSize.Height <= 0.0))
			{
				return;
			}
			Size previousSize = sizeInfo.PreviousSize;
			if (previousSize.Width <= 0.0 && previousSize.Height <= 0.0)
			{
				return;
			}
			Size size = _size;
			double scale1 = size.Width / previousSize.Width;
			double scale2 = size.Height / previousSize.Height;
			if (double.IsInfinity(scale1) || double.IsInfinity(scale2))
			{
				return;
			}
			Task.Run(() =>
			{
				Dispatcher.BeginInvoke((Action)(() =>
				{
					List<object> list = new List<object>();
					list = GetAllUIElementList();
					foreach (object item in list)
					{
						AutoChangeSize(item, scale1, scale2);
					}
				}));
			});
		}
	}

	internal List<object> GetAllChildrenUIElementList(object uIElement)
	{
		List<object> list = new List<object>();
		if (uIElement is IFitSize && uIElement is System.Windows.Controls.GroupBox)
		{
			list.Add(uIElement);
			if ((uIElement as System.Windows.Controls.GroupBox).Content is Grid)
			{
				foreach (object child in ((uIElement as System.Windows.Controls.GroupBox).Content as Grid).Children)
				{
					list.AddRange(GetAllChildrenUIElementList(child));
				}
			}
		}
		else if (uIElement is IFitSize && uIElement is TabControl)
		{
			list.Add(uIElement);
			TabControl tabControl = uIElement as TabControl;
			foreach (object item in (IEnumerable)tabControl.Items)
			{
				if (!(item is TabItem tabItem) || tabItem == null || tabItem.Content == null || !(tabItem.Content is Grid grid))
				{
					continue;
				}
				foreach (object child2 in grid.Children)
				{
					list.AddRange(GetAllChildrenUIElementList(child2));
				}
			}
		}
		else
		{
			list.Add(uIElement);
		}
		return list;
	}

	internal List<object> GetAllUIElementList()
	{
		List<object> list = new List<object>();
		foreach (object child in Children)
		{
			list.AddRange(GetAllChildrenUIElementList(child));
		}
		return list;
	}

	private void AutoChangeSize(object child, double scale1, double scale2)
	{
		if (!(child is Control control))
		{
			return;
		}
		Point point = new Point(control.Margin.Left * scale1, control.Margin.Top * scale2);
		control.Margin = new Thickness(point.X, point.Y, 0.0, 0.0);
		IFitSize fitSize = child as IFitSize;
		IFitSize fitSize2 = (child as ContentControl)?.Content as IFitSize;
		if (fitSize == null && fitSize2 == null)
		{
			return;
		}
		if (fitSize != null)
		{
			if (fitSize.FitSize)
			{
				control.Width *= scale1;
				control.Height *= scale2;
			}
		}
		else if (fitSize2 != null && fitSize2.FitSize)
		{
			control.Width *= scale1;
			control.Height *= scale2;
			if ((child as ContentControl).Content is ContentControl contentControl)
			{
				contentControl.Width *= scale1;
				contentControl.Height *= scale2;
			}
		}
	}

	internal void AutoChangeSize(Size oldsize, Size newsize)
	{
		double num = newsize.Width / oldsize.Width;
		double num2 = newsize.Height / oldsize.Height;
		if (double.IsInfinity(num) || double.IsInfinity(num2))
		{
			return;
		}
		List<object> list = new List<object>();
		list = GetAllUIElementList();
		foreach (object item in list)
		{
			AutoChangeSize(item, num, num2);
		}
	}

	public AttributeCollection GetAttributes()
	{
		return TypeDescriptor.GetAttributes(GetType());
	}

	string ICustomTypeDescriptor.GetClassName()
	{
		return TypeDescriptor.GetClassName(GetType());
	}

	string ICustomTypeDescriptor.GetComponentName()
	{
		return TypeDescriptor.GetComponentName(GetType());
	}

	TypeConverter ICustomTypeDescriptor.GetConverter()
	{
		return TypeDescriptor.GetConverter(GetType());
	}

	EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
	{
		return TypeDescriptor.GetDefaultEvent(GetType());
	}

	PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
	{
		return TypeDescriptor.GetDefaultProperty(GetType());
	}

	object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
	{
		return TypeDescriptor.GetEditor(GetType(), editorBaseType);
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
	{
		return TypeDescriptor.GetEvents(GetType(), attributes);
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
	{
		return TypeDescriptor.GetEvents(GetType());
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
	{
		return OnGetProperties();
	}

	protected virtual PropertyDescriptorCollection OnGetProperties()
	{
		return _properties ?? (_properties = GetType().FilterProperties(_propertyFilters));
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
	{
		return OnGetProperties();
	}

	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
	{
		return this;
	}
}
