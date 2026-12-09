using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Windows.Media;
using System.Xml.Serialization;
using SunEyeVision.Data;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.Frontend.Base;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.FrontendUI.WPF.Editors;
using SunEyeVision.FrontendUI.WPF.Helper;
using ICSharpCode.WpfDesign.Designer.PropertyGrid;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.User;
using SunEyeVision.Utility;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.WPF.Controls;

public class BaseControl : ContentControl, ICustomTypeDescriptor, IXamlObjectOwner, INotifyPropertyChanged, IBinding, IFitSize, IDisposable
{
	private RootControl _rootControl;

	private bool? _isDesignMode;

	public System.Windows.Size _size = System.Windows.Size.Empty;

	private IntPtr _hwnd = IntPtr.Zero;

	private HwndSource _hwndSource;

	private Font _font;

	protected const string ReadOnly = "readonly";

	private PropertyDescriptorCollection _properties;

	protected string[] _propertyFilters;

	private IDataSource _source;

	protected string _bingdingPath;

	private string _bindGlobalVariable;

	private bool disposedValue = false;

	private static System.Windows.Size _maxSize;

	private bool _IsNeedLoadOrUnLoad = true;

	public static readonly DependencyProperty FitSizeProperty;

	public static readonly DependencyProperty UserCostomerProperty;

	public static readonly DependencyProperty CornerRadiusProperty;

	public bool IsNeedLoadOrUnLoad
	{
		get
		{
			return _IsNeedLoadOrUnLoad;
		}
		set
		{
			_IsNeedLoadOrUnLoad = value;
		}
	}

	public RootControl RootControl => _rootControl ?? (_rootControl = SunEyeVision.UIHelper.Extern.UIHelper.GetParent<RootControl>(this));

	public bool FitSize
	{
		get
		{
			return (bool)GetValue(FitSizeProperty);
		}
		set
		{
			SetValue(FitSizeProperty, value);
		}
	}

	public bool IsDesignMode => _isDesignMode.HasValue && _isDesignMode.Value;

	public XamlObject XamlObject { get; set; }

	public string UserCostomer
	{
		get
		{
			return (string)GetValue(UserCostomerProperty);
		}
		set
		{
			SetValue(UserCostomerProperty, value);
		}
	}

	public virtual System.Windows.Size Size
	{
		get
		{
			if (_size == System.Windows.Size.Empty && !double.IsNaN(Width) && !double.IsNaN(Height))
			{
				_size = new System.Windows.Size((int)Width, (int)Height);
			}
			return _size;
		}
		set
		{
			System.Windows.Size size = GenrateRenderSize(value);
			System.Windows.Size size2 = _size;
			if (size2 == System.Windows.Size.Empty)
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
			_size = new System.Windows.Size((int)Width, (int)Height);
			SetValueToXaml("Width", Width);
			SetValueToXaml("Height", Height);
		}
	}

	public IntPtr Hwnd => _hwnd;

	[Editor(typeof(FontStyleEditor), typeof(Font))]
	public Font Font
	{
		get
		{
			return _font ?? (_font = new Font(FontFamily.ToString(), (float)FontSize, GetFontStyle(), GraphicsUnit.Pixel));
		}
		set
		{
			if (_font != null)
			{
				_font.Dispose();
			}
			_font = value;
			FontSize = _font.Size;
			FontWeight = (_font.Bold ? FontWeights.Bold : FontWeights.Normal);
			FontStyle = (_font.Italic ? FontStyles.Italic : FontStyles.Normal);
			FontFamily = new System.Windows.Media.FontFamily(_font.FontFamily.Name);
		}
	}

	public virtual bool IsOperatorEnabled => CodeManager.Instance.GetLoginUser() != AccessUser.Operator || !(ConfigurationHelper.GetConfig("IsOperatorEnabled") == "0");

	public uint CornerRadius
	{
		get
		{
			return (uint)GetValue(CornerRadiusProperty);
		}
		set
		{
			SetValue(CornerRadiusProperty, value);
		}
	}

	[XmlIgnore]
	public virtual string ValueType { get; set; }

	[XmlIgnore]
	[Browsable(false)]
	public IDataSource BindingDataContext
	{
		get
		{
			return _source;
		}
		internal set
		{
			if (_source != value)
			{
				if (_source != null)
				{
					WeakEventManager<IDataSource, EventArgs>.RemoveHandler(_source, "ValueChanged", Source_OnValueChanged);
				}
				_source = value;
				if (_source != null)
				{
					WeakEventManager<IDataSource, EventArgs>.AddHandler(_source, "ValueChanged", Source_OnValueChanged);
					Dispatcher.Invoke(OnDataContextChanged);
				}
			}
		}
	}

	[Editor(typeof(BindingPathCollectionEditor), typeof(string))]
	public virtual string BindingPath
	{
		get
		{
			return _bingdingPath;
		}
		set
		{
			_bingdingPath = value;
		}
	}

	public virtual string BindGlobalVariable
	{
		get
		{
			return _bindGlobalVariable;
		}
		set
		{
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	[field: NonSerialized]
	public event EventHandler<EventArgs> ValueChanged;

	[field: NonSerialized]
	public event EventHandler BindingDataContextChanged;

	[field: NonSerialized]
	public event EventHandler BindingPathChanged;

	[field: NonSerialized]
	public event EventHandler<ProcessStatusArgs> WorkStatusChanged;

	static BaseControl()
	{
		_maxSize = System.Windows.Size.Empty;
		FitSizeProperty = DependencyProperty.Register("FitSize", typeof(bool), typeof(BaseControl), new PropertyMetadata(true));
		UserCostomerProperty = DependencyProperty.Register("UserCostomer", typeof(string), typeof(BaseControl), new PropertyMetadata(""));
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(uint), typeof(BaseControl), new PropertyMetadata(0u));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(BaseControl), new FrameworkPropertyMetadata(typeof(BaseControl)));
	}

	public BaseControl()
	{
		PreInit();
		_properties = GetType().FilterProperties(_propertyFilters);
		Loaded += this_Loaded;
		Unloaded += this_UnLoaded;
		try
		{
			if (ServerSDKManager.serverSDKManager != null && ServerSDKManager.serverSDKManager.mProcessManager != null)
			{
				ServerSDKManager.serverSDKManager.mProcessManager.OnWorkStatusCallBack += MProcessManager_OnWorkStatusCallBack;
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	public virtual void Dispose(bool disposing)
	{
		if (disposedValue)
		{
			return;
		}
		if (disposing)
		{
			try
			{
				if (ServerSDKManager.serverSDKManager != null && ServerSDKManager.serverSDKManager.mProcessManager != null)
				{
					ServerSDKManager.serverSDKManager.mProcessManager.OnWorkStatusCallBack -= MProcessManager_OnWorkStatusCallBack;
				}
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
			}
		}
		disposedValue = true;
	}

	void IDisposable.Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public static System.Windows.Size GetMaxSize()
	{
		if (_maxSize != System.Windows.Size.Empty)
		{
			return _maxSize;
		}
		Screen screen = Screen.AllScreens.OrderBy((Screen p) => p.Bounds.Width * p.Bounds.Height).LastOrDefault();
		int num = 3840;
		if (screen != null)
		{
			num = ((screen.Bounds.Width > screen.Bounds.Height) ? screen.Bounds.Width : screen.Bounds.Height);
		}
		_maxSize = new System.Windows.Size(num, num);
		return _maxSize;
	}

	public static System.Windows.Size GenrateRenderSize(SizeChangedInfo sizeInfo)
	{
		System.Windows.Size newSize = new System.Windows.Size(sizeInfo.NewSize.Width, sizeInfo.NewSize.Height);
		return GenrateRenderSize(newSize);
	}

	public static System.Windows.Size GenrateRenderSize(System.Windows.Size newSize)
	{
		System.Windows.Size size = GetMaxSize();
		if (size.Width < SystemParameters.PrimaryScreenWidth || size.Width < SystemParameters.PrimaryScreenHeight)
		{
			double num = ((SystemParameters.PrimaryScreenWidth > SystemParameters.PrimaryScreenHeight) ? SystemParameters.PrimaryScreenWidth : SystemParameters.PrimaryScreenHeight);
			size = new System.Windows.Size(num, num);
		}
		if (newSize.Width > size.Width)
		{
			newSize.Width = size.Width;
		}
		if (newSize.Height > size.Height)
		{
			newSize.Height = size.Height;
		}
		if (newSize.Width < 1.0)
		{
			newSize.Width = 1.0;
		}
		if (newSize.Height < 1.0)
		{
			newSize.Height = 1.0;
		}
		return newSize;
	}

	protected void SetValueToXaml(string property, object value)
	{
		if (IsDesignMode && XamlObject != null)
		{
			if (value == null)
			{
				XamlObject.XmlElement.RemoveAttribute(property);
			}
			else
			{
				XamlObject.XmlElement.SetAttribute(property, string.Empty, value.ToString());
			}
		}
	}

	public void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
		try
		{
			bool isRunning = (SevSolution.Instance?[""] as ISevRun).IsRunning;
			if (!IsDesignMode || isRunning)
			{
				return;
			}
			Dispatcher.BeginInvoke((Action)(() =>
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
			}));
		}
		catch
		{
		}
	}

	protected virtual IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		return (IntPtr)0;
	}

	protected virtual void OnLoaded()
	{
		if (_hwnd != IntPtr.Zero)
		{
			if (_hwndSource != null)
			{
				_hwndSource.AddHook(WndProc);
			}
			return;
		}
		_hwndSource = PresentationSource.FromVisual(this) as HwndSource;
		if (_hwndSource != null)
		{
			_hwnd = _hwndSource.Handle;
			_hwndSource.AddHook(WndProc);
		}
	}

	protected virtual void OnUnLoaded()
	{
		if (!(_hwnd == IntPtr.Zero) && _hwndSource != null)
		{
			_hwndSource.RemoveHook(WndProc);
		}
	}

	protected virtual void OnValueChanged()
	{
		if (ValueChanged != null)
		{
			ValueChanged(this, new EventArgs());
		}
	}

	private void this_Loaded(object sender, RoutedEventArgs e)
	{
		_isDesignMode = this.IsInDesignMode();
		OnLoaded();
	}

	private void this_UnLoaded(object sender, RoutedEventArgs e)
	{
		OnUnLoaded();
	}

	private void MProcessManager_OnWorkStatusCallBack(ImvsSdkDefine.IMVS_MODULE_WORK_STAUS workStatusInfo)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			WorkStatusChanged?.Invoke(this, new ProcessStatusArgs((WORKSTATUS)workStatusInfo.nWorkStatus, workStatusInfo.nProcessID));
		}));
	}

	private System.Drawing.FontStyle GetFontStyle()
	{
		System.Drawing.FontStyle fontStyle = System.Drawing.FontStyle.Regular;
		if (FontWeight == FontWeights.Bold)
		{
			fontStyle = System.Drawing.FontStyle.Bold;
		}
		if (FontStyle == FontStyles.Italic)
		{
			fontStyle |= System.Drawing.FontStyle.Italic;
		}
		return fontStyle;
	}

	private void Source_OnValueChanged(object sender, EventArgs e)
	{
		Dispatcher.Invoke(() =>
		{
			if (_source != null && IsLoaded)
			{
				OnValueChanged();
			}
		});
	}

	protected virtual void OnDataContextChanged()
	{
		if (BindingDataContextChanged != null)
		{
			BindingDataContextChanged(this, new EventArgs());
		}
	}

	protected virtual void OnBindingPathChanged()
	{
		if (BindingPathChanged != null)
		{
			BindingPathChanged(this, new EventArgs());
		}
	}

	protected virtual void PreInit()
	{
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		_size = GenrateRenderSize(sizeInfo);
		if (!IsDesignMode || XamlObject == null)
		{
			return;
		}
		XamlObject.XmlElement.SetAttribute("Size", string.Empty, _size.ToString());
		if (!IsDesignMode)
		{
			return;
		}
		FrontendWindow frontendWindow = FrontendWindowInstanceHelper.GetFrontendWindow();
		if (frontendWindow == null)
		{
			return;
		}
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

	protected string GetSevIOValue(object Value, string ValueType)
	{
		if (Value == null || string.IsNullOrWhiteSpace(ValueType))
		{
			return string.Empty;
		}
		try
		{
			switch (ValueType)
			{
			case "string":
				if (Value is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] array2)
				{
					return array2[0].strValue.ToString();
				}
				break;
			case "int":
				if (Value is int?[] array3)
				{
					return array3[0].ToString();
				}
				break;
			case "float":
				if (Value is float?[] array)
				{
					return System.Convert.ToDouble(array[0]).ToString();
				}
				break;
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
		return string.Empty;
	}

	protected string GetAllSevIOValue(object value, string ValueType)
	{
		if (value == null || string.IsNullOrWhiteSpace(ValueType))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (ValueType == "string")
		{
			if (value is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] array)
			{
				ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] array2 = array;
				foreach (ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX iMVS_MODULE_STRING_VALUE_EX in array2)
				{
					ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX iMVS_MODULE_STRING_VALUE_EX2 = iMVS_MODULE_STRING_VALUE_EX;
					if (true && !string.IsNullOrWhiteSpace(iMVS_MODULE_STRING_VALUE_EX2.strValue))
					{
						stringBuilder.Append(iMVS_MODULE_STRING_VALUE_EX2.strValue).Append(";");
					}
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
				return stringBuilder.ToString();
			}
		}
		else if (ValueType == "int" || ValueType == "float")
		{
			if (value is Array array3)
			{
				foreach (object item in array3)
				{
					if (item != null)
					{
						stringBuilder.Append(item.ToString()).Append(";");
					}
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}
		return string.Empty;
	}
}
