using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Interop;
using System.Windows.Media;
using System.Xml.Serialization;
using SunEyeVision.Log;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.User;
using SunEyeVision.Utility;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "AutoStrechA", DisplayNameA = "RunParam_AutoFill", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "Size", DisplayNameA = "Size", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "Margin", DisplayNameA = "Margin", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "CellAlign", DisplayNameA = "Lang_Align", SortNumberA = 3)]
public class BaseControl : ContentControl, IDataSourceType, IBinding, INotifyPropertyChanged, IXamlObjectOwner, ISetValveControl, IDesignerBaseControl, IShowPropertyFilter, IDisposable, IAutoStretchBehavior, ISetPropertyBehaviorObj, ICleanBindingInfo
{
	private RootControl _rootControl;

	private bool? _isDesignMode;

	private IntPtr _hwnd = IntPtr.Zero;

	private HwndSource _hwndSource;

	private Font _font;

	protected const string ReadOnly = "readonly";

	private IDataSource _source;

	protected string _bingdingPath;

	private bool _isInitDesignerSurfaceEnd = false;

	public static readonly DependencyProperty FitSizeProperty;

	private System.Windows.Size _size;

	private DesignItem _designItem;

	private int _nRowSpan = 1;

	private int _nColSpan = 1;

	private SetPropertyBehavior _bhObjA;

	public static readonly DependencyProperty AutoStrechAProperty;

	private bool _IsNeedLoadOrUnLoad = true;

	private string _globalVariableModuleKey = string.Empty;

	public static readonly DependencyProperty CellAlignProperty;

	public static readonly DependencyProperty CornerRadiusProperty;

	public static readonly DependencyProperty UserCostomerProperty;

	private bool disposedValue = false;

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

	public RootControl RootControl => _rootControl ?? (_rootControl = Parent as RootControl);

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

	public bool IsDesignMode
	{
		get
		{
			if (!_isDesignMode.HasValue)
			{
				return this.IsInDesignMode();
			}
			return _isDesignMode.HasValue && _isDesignMode.Value;
		}
	}

	public XamlObject XamlObject { get; set; }

	[ReadOnlyCondition(typeof(SizeReadOnlyCondition))]
	public System.Windows.Size Size
	{
		get
		{
			if (_size.Width != ActualWidth || _size.Height != ActualHeight)
			{
				_size.Width = ActualWidth;
				_size.Height = ActualHeight;
			}
			return _size;
		}
		set
		{
			if (!(_size == value))
			{
				_size = value;
				Width = _size.Width;
				Height = _size.Height;
			}
		}
	}

	public IntPtr Hwnd => _hwnd;

	public Font Font
	{
		get
		{
			return _font ?? (_font = new Font(FontFamily.ToString(), (float)FontSize, GetFontStyle(), GraphicsUnit.Pixel));
		}
		set
		{
			_font = value;
			FontSize = _font.Size;
			FontWeight = (_font.Bold ? FontWeights.Bold : FontWeights.Normal);
			FontStyle = (_font.Italic ? FontStyles.Italic : FontStyles.Normal);
			FontFamily = new System.Windows.Media.FontFamily(_font.FontFamily.Name);
		}
	}

	public virtual bool IsOperatorEnabled => CodeManager.Instance.GetLoginUser() != AccessUser.Operator || !(ConfigurationHelper.GetConfig("IsOperatorEnabled") == "0");

	public DesignItem DesignItemA
	{
		get
		{
			if (_designItem == null && XamlObject != null)
			{
				XamlDocument ownerDocument = XamlObject.OwnerDocument;
				object service = ownerDocument.ServiceProvider.GetService(typeof(IComponentService));
				IComponentService val = (IComponentService)((service is IComponentService) ? service : null);
				_designItem = val.GetDesignItem((object)this);
			}
			return _designItem;
		}
		set
		{
			_designItem = value;
		}
	}

	public int RowSpan
	{
		get
		{
			return _nRowSpan;
		}
		set
		{
			if (_nRowSpan == value)
			{
				return;
			}
			if (this.IsInDesignMode())
			{
				if (BhObjA.SetRowSpan(value))
				{
					_nRowSpan = value;
				}
				else if (BhObjA.DesignItemA == null)
				{
					_nRowSpan = value;
				}
				if (_nRowSpan >= 2 || _nColSpan >= 2)
				{
					Panel.SetZIndex(this, 2);
				}
				else
				{
					Panel.SetZIndex(this, 0);
				}
			}
			else
			{
				_nRowSpan = value;
			}
		}
	}

	public int ColumnSpan
	{
		get
		{
			return _nColSpan;
		}
		set
		{
			if (_nColSpan == value)
			{
				return;
			}
			if (this.IsInDesignMode())
			{
				if (BhObjA.SetColSpan(value))
				{
					_nColSpan = value;
				}
				else if (BhObjA.DesignItemA == null)
				{
					_nColSpan = value;
				}
				if (_nRowSpan >= 2 || _nColSpan >= 2)
				{
					Panel.SetZIndex(this, 2);
				}
				else
				{
					Panel.SetZIndex(this, 0);
				}
			}
			else
			{
				_nColSpan = value;
			}
		}
	}

	public SetPropertyBehavior BhObjA
	{
		get
		{
			return _bhObjA;
		}
		set
		{
			_bhObjA = value;
		}
	}

	public bool AutoStrechA
	{
		get
		{
			return (bool)GetValue(AutoStrechAProperty);
		}
		set
		{
			SetValue(AutoStrechAProperty, value);
		}
	}

	[ShowInPropertyGrid("Lang_Type", "Lang_Identity", true, true, null, 99, 99, true, CategorySortNumberA = 0)]
	public virtual string Type => this.GetContorlType();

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

	public string GlobalVariableModuleKey
	{
		get
		{
			if (string.IsNullOrWhiteSpace(_globalVariableModuleKey))
			{
				SevModuleCollection<SevModule> modules = SevSolution.Instance.Modules;
				ISevModule vmModule = modules.FirstOrDefault((SevModule f) => f.ID == 13000);
				if (vmModule != null)
				{
					_globalVariableModuleKey = vmModule.Name;
				}
			}
			return _globalVariableModuleKey;
		}
	}

	[CustomEditor(typeof(CellAlignEditor))]
	public string CellAlign
	{
		get
		{
			return (string)GetValue(CellAlignProperty);
		}
		set
		{
			SetValue(CellAlignProperty, value);
		}
	}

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

	public virtual string BindingPath
	{
		get
		{
			return _bingdingPath;
		}
		set
		{
			if (BindingDataContext == null || (BindingDataContext.Type != null && !(BindingDataContext.Type == "readonly")))
			{
				_bingdingPath = value;
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	[field: NonSerialized]
	public event EventHandler<EventArgs> ValueChanged;

	[field: NonSerialized]
	public event EventHandler BindingDataContextChanged;

	[field: NonSerialized]
	public event EventHandler BindingPathChanged;

	static BaseControl()
	{
		FitSizeProperty = DependencyProperty.Register("FitSize", typeof(bool), typeof(BaseControl), new PropertyMetadata(true));
		AutoStrechAProperty = DependencyProperty.Register("AutoStrechA", typeof(bool), typeof(Control), new PropertyMetadata(false, OnAutoStrechAChanged));
		CellAlignProperty = DependencyProperty.Register("CellAlign", typeof(string), typeof(FrameworkElement), new PropertyMetadata(null, OnCellAlignChanged));
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(uint), typeof(BaseControl), new PropertyMetadata(0u));
		UserCostomerProperty = DependencyProperty.Register("UserCostomer", typeof(string), typeof(BaseControl), new PropertyMetadata(""));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(BaseControl), new FrameworkPropertyMetadata(typeof(BaseControl)));
	}

	public BaseControl()
	{
		PreInit();
		BhObjA = new SetPropertyBehavior((IXamlObjectOwner)(object)this);
		Loaded += this_Loaded;
		Unloaded += this_UnLoaded;
		WeakEventManager<FrontendWindowData, EventArgs>.RemoveHandler(FrontendWindowData.Instance, "InitDesignerSurfaceEndEvnetChangedCallBack", Instance_InitDesignerSurfaceEndEvnetChangedCallBack);
		WeakEventManager<FrontendWindowData, EventArgs>.AddHandler(FrontendWindowData.Instance, "InitDesignerSurfaceEndEvnetChangedCallBack", Instance_InitDesignerSurfaceEndEvnetChangedCallBack);
	}

	~BaseControl()
	{
	}

	protected void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	protected virtual IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		return (IntPtr)0;
	}

	protected virtual void OnLoaded()
	{
	}

	protected virtual void OnUnLoaded()
	{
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

	protected System.Drawing.FontStyle GetFontStyle()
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
			if (_source != null && RootControl != null && IsLoaded)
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
		OnPropertyChanged("Size");
		if (IsDesignMode)
		{
			SizeChangeHelper.SizeChanged(this, Size);
		}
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
				if (Value is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] array5)
				{
					return array5[0].strValue.ToString();
				}
				if (!(Value is Array array6))
				{
					break;
				}
				foreach (object item in array6)
				{
					if (item is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX iMVS_MODULE_STRING_VALUE_EX && true && !string.IsNullOrWhiteSpace(iMVS_MODULE_STRING_VALUE_EX.strValue))
					{
						return iMVS_MODULE_STRING_VALUE_EX.strValue;
					}
				}
				break;
			case "int":
				if (Value is int?[] array3)
				{
					return array3[0].ToString();
				}
				if (!(Value is Array array4))
				{
					break;
				}
				foreach (object item2 in array4)
				{
					if (item2 != null)
					{
						return item2.ToString();
					}
				}
				break;
			case "float":
				if (Value is float?[] array)
				{
					return System.Convert.ToDouble(array[0]).ToString();
				}
				if (!(Value is Array array2))
				{
					break;
				}
				foreach (object item3 in array2)
				{
					if (item3 != null)
					{
						return System.Convert.ToDouble(item3).ToString();
					}
				}
				break;
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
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
			if (value is Array array)
			{
				foreach (object item in array)
				{
					if (item is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX iMVS_MODULE_STRING_VALUE_EX && true && !string.IsNullOrWhiteSpace(iMVS_MODULE_STRING_VALUE_EX.strValue))
					{
						stringBuilder.Append(iMVS_MODULE_STRING_VALUE_EX.strValue).Append(";");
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
			if (value is Array array2)
			{
				foreach (object item2 in array2)
				{
					if (item2 != null)
					{
						stringBuilder.Append(item2.ToString()).Append(";");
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

	protected string GetAllGlobaleVarDynamicSevIOValue(object value, string ValueType)
	{
		if (value == null || string.IsNullOrWhiteSpace(ValueType))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (ValueType == "string")
		{
			if (value is string[] array)
			{
				string[] array2 = array;
				foreach (string text in array2)
				{
					string value2;
					if ((value2 = text) != null && !string.IsNullOrWhiteSpace(value2))
					{
						stringBuilder.Append(value2).Append(";");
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
			if (value is string[] array3)
			{
				string[] array4 = array3;
				foreach (string text2 in array4)
				{
					string value3 = string.Empty;
					if (text2 == null)
					{
						continue;
					}
					if (!(ValueType == "int"))
					{
						if (ValueType == "float")
						{
							if (!float.TryParse(text2, out var result))
							{
								continue;
							}
							value3 = result.ToString();
						}
					}
					else
					{
						if (!int.TryParse(text2, out var result2))
						{
							continue;
						}
						value3 = result2.ToString("D");
					}
					stringBuilder.Append(value3).Append(";");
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

	protected string GetFirstGlobaleVarDynamicSevIOValue(object value, string ValueType)
	{
		string result = string.Empty;
		if (value == null || string.IsNullOrWhiteSpace(ValueType))
		{
			return result;
		}
		if (value is string[] array && array.Length != 0)
		{
			string text = array[0];
			if (text == null)
			{
				return result;
			}
			switch (ValueType)
			{
			case "int":
			{
				if (!int.TryParse(text, out var result3))
				{
					return result;
				}
				result = result3.ToString("D");
				break;
			}
			case "float":
			{
				if (!float.TryParse(text, out var result2))
				{
					return result;
				}
				result = result2.ToString();
				break;
			}
			case "string":
				result = text;
				break;
			}
		}
		return result;
	}

	protected void SetAutoStrechADefaultValue()
	{
		if (string.IsNullOrWhiteSpace(GetValueFromXaml("AutoStrechA")))
		{
			SetCurrentValue(AutoStrechAProperty, true);
		}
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

	protected string GetValueFromXaml(string property)
	{
		if (!IsDesignMode || XamlObject == null)
		{
			return string.Empty;
		}
		return XamlObject.XmlElement.GetAttribute(property);
	}

	public virtual void CleanBindingInfo()
	{
		if (IsDesignMode && BindingPath != null)
		{
			BindingPath = null;
			SetValueToXaml("BindingPath", null);
		}
	}

	internal virtual bool ValidationPropertyValue(string propertyName, string propertyValue)
	{
		return true;
	}

	internal virtual void Instance_InitDesignerSurfaceEndEvnetChangedCallBack(object sender, EventArgs e)
	{
		if (!_isInitDesignerSurfaceEnd)
		{
			_isInitDesignerSurfaceEnd = true;
		}
	}

	private void _designItem_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "Margin"))
		{
		}
	}

	public void AutoStrech(int nColSpan, int nRowSpan)
	{
		CommonMethod.AutoStrech(nColSpan, nRowSpan, Parent, DesignItemA, BhObjA, RowSpan, ColumnSpan);
	}

	public void CancelAutoStrech()
	{
		BhObjA?.CancelAutoStrech();
	}

	private static void OnAutoStrechAChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Control ic = d as Control;
		bool newValue = (bool)e.NewValue;
		DoAutoStrechAChanged(ic, newValue);
	}

	internal static void DoAutoStrechAChanged(Control ic, bool newValue)
	{
		if (newValue)
		{
			if (ic.IsInDesignMode())
			{
				ic.DisablePropertyGridProperty("Size");
				((IAutoStretchBehavior)((ic is IAutoStretchBehavior) ? ic : null)).AutoStrech(-1, -1);
			}
			return;
		}
		if (ic.IsInDesignMode())
		{
			ic.EnalbePropertyGridProperty("Size");
			((IAutoStretchBehavior)((ic is IAutoStretchBehavior) ? ic : null)).CancelAutoStrech();
		}
		DoCellAlignChanged(ic, ic.GetValue(CellAlignProperty) as string);
	}

	private static void OnCellAlignChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FrameworkElement frameworkElement = d as FrameworkElement;
		string align = e.NewValue as string;
		IAutoStretchBehavior val;
		if ((val = (IAutoStretchBehavior)(object)((frameworkElement is IAutoStretchBehavior) ? frameworkElement : null)) == null || !val.AutoStrechA)
		{
			DoCellAlignChanged(frameworkElement, align);
		}
	}

	internal static void DoCellAlignChanged(FrameworkElement ic, string align)
	{
		if (align == null)
		{
			ic.VerticalAlignment = VerticalAlignment.Top;
			ic.HorizontalAlignment = HorizontalAlignment.Left;
		}
		else
		{
			IEnumerable<string> source = align.Split(';').Take(2);
			if (Enum.TryParse<VerticalAlignment>(source.First(), out var result))
			{
				ic.VerticalAlignment = result;
			}
			if (Enum.TryParse<HorizontalAlignment>(source.Last(), out var result2))
			{
				ic.HorizontalAlignment = result2;
			}
		}
		Thickness margin = ic.Margin;
		if (ic.HorizontalAlignment == HorizontalAlignment.Center)
		{
			double left = (margin.Right = 0.0);
			margin.Left = left;
		}
		if (ic.VerticalAlignment == VerticalAlignment.Center)
		{
			double left = (margin.Bottom = 0.0);
			margin.Top = left;
		}
		if (ic is ISetPropertyBehaviorObj { BhObjA: not null } setPropertyBehaviorObj)
		{
			setPropertyBehaviorObj.BhObjA.SetMargin(margin);
			setPropertyBehaviorObj.BhObjA.SetHorizontalAlignment(ic.HorizontalAlignment);
			setPropertyBehaviorObj.BhObjA.SetVerticalAlignment(ic.VerticalAlignment);
		}
	}

	public virtual void SetValveNames(string names)
	{
	}

	public virtual void Dispose(bool disposing)
	{
		if (!disposedValue)
		{
			if (disposing)
			{
				BindingOperations.ClearAllBindings(this);
				((IDisposable)BhObjA)?.Dispose();
				BhObjA = null;
				WeakEventManager<FrontendWindowData, EventArgs>.RemoveHandler(FrontendWindowData.Instance, "InitDesignerSurfaceEndEvnetChangedCallBack", Instance_InitDesignerSurfaceEndEvnetChangedCallBack);
				Loaded -= this_Loaded;
				Unloaded -= this_UnLoaded;
			}
			disposedValue = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}
}
