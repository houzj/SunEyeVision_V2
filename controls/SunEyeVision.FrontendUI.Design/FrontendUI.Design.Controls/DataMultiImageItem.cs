using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Input;
using SunEyeVision.FrontendUI.Design.Convert;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Utility;
using SunEyeVision.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Controls;

[TypeConverter(typeof(ExpandableObjectConverter))]
public class DataMultiImageItem : INotifyPropertyChanged, IDisposable, INotifyPropertyChanging, ICustomTypeDescriptor
{
	public class ColumnArg : EventArgs
	{
		public object Value { get; private set; }

		public ColumnArg(object value)
		{
			Value = value;
		}
	}

	internal ExpandableCollection<DataMultiImageItem> Parent;

	internal Dictionary<int, ImageControl> DictPanel;

	private bool _mdispose;

	[NonSerialized]
	private bool isSaveXmlFile = true;

	private const int MaxLen = 28;

	private const double MinThickness = 0.6;

	private const int MaxThickness = 999;

	private string _imageName = Guid.NewGuid().ToString("N");

	private static readonly char[] InvalidChar = new char[9] { '^', '(', ')', '.', '/', '[', ']', '{', '}' };

	private const string NamePattern = "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$";

	private string _valueType = "image";

	private string _bindpath;

	private bool _ShowCross;

	private double _CrossThickness = 1.0;

	private double _HorizontalOffset;

	private double _VerticalOffset;

	private static PropertyDescriptorCollection _properties;

	private string _ImageSourceInfo;

	private string _ShapeObjectPath;

	private string layerOverlayInfo1;

	private string layerOverlayInfo2;

	private string layerOverlayInfo3;

	private bool keepLastResult = true;

	private DelegateCommand _ImageBindingPathCommand = null;

	private DelegateCommand _ImageClearPathCommand = null;

	private DelegateCommand _ShapeBindingPathCommand = null;

	private DelegateCommand _LayerOverlayInfo1BindingPathCommand = null;

	private DelegateCommand _LayerOverlayInfo2BindingPathCommand = null;

	private DelegateCommand _LayerOverlayInfo3BindingPathCommand = null;

	private DelegateCommand _LayerOverlayInfo1ClearPathCommand = null;

	private DelegateCommand _LayerOverlayInfo2ClearPathCommand = null;

	private DelegateCommand _LayerOverlayInfo3ClearPathCommand = null;

	[Browsable(false)]
	public bool IsRegister => ValueChanged != null && ValueChanged.GetInvocationList().Length != 0;

	[Browsable(false)]
	public string Name => ImageName;

	public string ImageName
	{
		get
		{
			return _imageName;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			if (value.Length > 28)
			{
				SevMessageBox.Show("Lang_ParamErr", "Lang_OutOfRang", MessageIcons.Warning, isTranslate: true);
			}
			else if (!Regex.IsMatch(value, "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$"))
			{
				SevMessageBox.Show("Lang_ParamErr", "Lang_IlgChar", MessageIcons.Error, isTranslate: true);
			}
			else if (!(_imageName == value) && (Parent == null || !Parent.Any((DataMultiImageItem p) => p.ImageName == value)))
			{
				if (PropertyChanging != null)
				{
					PropertyChanging(this, new PropertyChangingEventArgs(""));
				}
				_imageName = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs(""));
				}
			}
		}
	}

	public string ValueType
	{
		get
		{
			return _valueType;
		}
		set
		{
			if (_valueType == null || !(_valueType == value))
			{
				BindingPath = null;
				if (PropertyChanging != null)
				{
					PropertyChanging(this, new PropertyChangingEventArgs(""));
				}
				_valueType = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs(""));
				}
			}
		}
	}

	[DisplayName("绑定路径")]
	public string BindingPath
	{
		get
		{
			return _bindpath;
		}
		set
		{
			if (PropertyChanging != null)
			{
				PropertyChanging(this, new PropertyChangingEventArgs(""));
			}
			_bindpath = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("BindingPath"));
			}
		}
	}

	public bool ShowCross
	{
		get
		{
			return _ShowCross;
		}
		set
		{
			if (_ShowCross != value)
			{
				_ShowCross = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs(""));
				}
			}
		}
	}

	[TypeConverter(typeof(CrossWidthConverter))]
	public double CrossThickness
	{
		get
		{
			return _CrossThickness;
		}
		set
		{
			if (_CrossThickness != value)
			{
				if (value > 999.0)
				{
					value = 999.0;
				}
				if (value < 0.6)
				{
					value = 0.6;
				}
				_CrossThickness = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs(""));
				}
			}
		}
	}

	public double HorizontalOffset
	{
		get
		{
			return _HorizontalOffset;
		}
		set
		{
			if (_HorizontalOffset != value)
			{
				if (value > 10000.0)
				{
					value = 10000.0;
				}
				if (value < -10000.0)
				{
					value = -10000.0;
				}
				_HorizontalOffset = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs(""));
				}
			}
		}
	}

	public double VerticalOffset
	{
		get
		{
			return _VerticalOffset;
		}
		set
		{
			if (_VerticalOffset != value)
			{
				if (value > 10000.0)
				{
					value = 10000.0;
				}
				if (value < -10000.0)
				{
					value = -10000.0;
				}
				_VerticalOffset = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs(""));
				}
			}
		}
	}

	public string ImageSourceInfo
	{
		get
		{
			return _ImageSourceInfo;
		}
		set
		{
			if (_ImageSourceInfo == value)
			{
				return;
			}
			_ImageSourceInfo = value;
			OnPropertyChanged("ImageSourceInfo");
			int num = 0;
			if (Parent != null)
			{
				num = Parent.IndexOf(this);
				if (num == -1)
				{
					return;
				}
			}
			if (DictPanel != null && DictPanel.Count >= num)
			{
				ImageControl imageControl = DictPanel[num];
				imageControl.BindingPath = _ImageSourceInfo;
				imageControl.ImageSourceInfo = _ImageSourceInfo;
			}
		}
	}

	public string ShapeObjectPath
	{
		get
		{
			return _ShapeObjectPath;
		}
		set
		{
			if (_ShapeObjectPath == value)
			{
				return;
			}
			_ShapeObjectPath = value;
			OnPropertyChanged("ShapeObjectPath");
			int num = 0;
			if (Parent != null)
			{
				num = Parent.IndexOf(this);
				if (num == -1)
				{
					return;
				}
			}
			if (DictPanel != null && DictPanel.Count >= num)
			{
				ImageControl imageControl = DictPanel[num];
				imageControl.ShapeObjectPath = _ShapeObjectPath;
			}
		}
	}

	public string LayerOverlayInfo1
	{
		get
		{
			return layerOverlayInfo1;
		}
		set
		{
			if (layerOverlayInfo1 == value)
			{
				return;
			}
			string text = layerOverlayInfo1;
			layerOverlayInfo1 = value;
			OnPropertyChanged("LayerOverlayInfo1");
			int num = 0;
			if (Parent != null)
			{
				num = Parent.IndexOf(this);
				if (num == -1)
				{
					return;
				}
			}
			if (DictPanel != null && DictPanel.Count >= num)
			{
				ImageControl imageControl = DictPanel[num];
				imageControl.LayerOverlayInfo1 = layerOverlayInfo1;
			}
		}
	}

	public string LayerOverlayInfo2
	{
		get
		{
			return layerOverlayInfo2;
		}
		set
		{
			if (layerOverlayInfo2 == value)
			{
				return;
			}
			string text = layerOverlayInfo2;
			layerOverlayInfo2 = value;
			OnPropertyChanged("LayerOverlayInfo2");
			int num = 0;
			if (Parent != null)
			{
				num = Parent.IndexOf(this);
				if (num == -1)
				{
					return;
				}
			}
			if (DictPanel != null && DictPanel.Count >= num)
			{
				ImageControl imageControl = DictPanel[num];
				imageControl.LayerOverlayInfo2 = layerOverlayInfo2;
			}
		}
	}

	public string LayerOverlayInfo3
	{
		get
		{
			return layerOverlayInfo3;
		}
		set
		{
			if (layerOverlayInfo3 == value)
			{
				return;
			}
			string text = layerOverlayInfo3;
			layerOverlayInfo3 = value;
			OnPropertyChanged("LayerOverlayInfo3");
			int num = 0;
			if (Parent != null)
			{
				num = Parent.IndexOf(this);
				if (num == -1)
				{
					return;
				}
			}
			if (DictPanel != null && DictPanel.Count >= num)
			{
				ImageControl imageControl = DictPanel[num];
				imageControl.LayerOverlayInfo3 = layerOverlayInfo3;
			}
		}
	}

	public bool KeepLastResult
	{
		get
		{
			return keepLastResult;
		}
		set
		{
			if (keepLastResult == value)
			{
				return;
			}
			bool flag = keepLastResult;
			keepLastResult = value;
			OnPropertyChanged("KeepLastResult");
			int num = 0;
			if (Parent != null)
			{
				num = Parent.IndexOf(this);
				if (num == -1)
				{
					return;
				}
			}
			if (DictPanel != null && DictPanel.Count >= num)
			{
				ImageControl imageControl = DictPanel[num];
				imageControl.KeepLastResult = keepLastResult;
			}
		}
	}

	public ICommand ImageBindingPathCommand
	{
		get
		{
			if (_ImageBindingPathCommand == null)
			{
				_ImageBindingPathCommand = new DelegateCommand(ImageBindingPathCmdExecute);
			}
			return _ImageBindingPathCommand;
		}
	}

	public ICommand ImageClearPathCommand
	{
		get
		{
			if (_ImageClearPathCommand == null)
			{
				_ImageClearPathCommand = new DelegateCommand(ImageClearPathCmdExecute);
			}
			return _ImageClearPathCommand;
		}
	}

	public ICommand ShapeBindingPathCommand
	{
		get
		{
			if (_ShapeBindingPathCommand == null)
			{
				_ShapeBindingPathCommand = new DelegateCommand(ShapeBindingPathCmdExecute);
			}
			return _ShapeBindingPathCommand;
		}
	}

	public ICommand LayerOverlayInfo1BindingPathCommand
	{
		get
		{
			if (_LayerOverlayInfo1BindingPathCommand == null)
			{
				_LayerOverlayInfo1BindingPathCommand = new DelegateCommand(LayerOverlayInfo1BindingPathCmdExecute);
			}
			return _LayerOverlayInfo1BindingPathCommand;
		}
	}

	public ICommand LayerOverlayInfo2BindingPathCommand
	{
		get
		{
			if (_LayerOverlayInfo2BindingPathCommand == null)
			{
				_LayerOverlayInfo2BindingPathCommand = new DelegateCommand(LayerOverlayInfo2BindingPathCmdExecute);
			}
			return _LayerOverlayInfo2BindingPathCommand;
		}
	}

	public ICommand LayerOverlayInfo3BindingPathCommand
	{
		get
		{
			if (_LayerOverlayInfo3BindingPathCommand == null)
			{
				_LayerOverlayInfo3BindingPathCommand = new DelegateCommand(LayerOverlayInfo3BindingPathCmdExecute);
			}
			return _LayerOverlayInfo3BindingPathCommand;
		}
	}

	public ICommand LayerOverlayInfo1ClearPathCommand
	{
		get
		{
			if (_LayerOverlayInfo1ClearPathCommand == null)
			{
				_LayerOverlayInfo1ClearPathCommand = new DelegateCommand(LayerOverlayInfo1ClearPathCmdExecute);
			}
			return _LayerOverlayInfo1ClearPathCommand;
		}
	}

	public ICommand LayerOverlayInfo2ClearPathCommand
	{
		get
		{
			if (_LayerOverlayInfo2ClearPathCommand == null)
			{
				_LayerOverlayInfo2ClearPathCommand = new DelegateCommand(LayerOverlayInfo2ClearPathCmdExecute);
			}
			return _LayerOverlayInfo2ClearPathCommand;
		}
	}

	public ICommand LayerOverlayInfo3ClearPathCommand
	{
		get
		{
			if (_LayerOverlayInfo3ClearPathCommand == null)
			{
				_LayerOverlayInfo3ClearPathCommand = new DelegateCommand(LayerOverlayInfo3ClearPathCmdExecute);
			}
			return _LayerOverlayInfo3ClearPathCommand;
		}
	}

	[field: NonSerialized]
	public event PropertyChangedEventHandler PropertyChanged;

	[field: NonSerialized]
	public event PropertyChangingEventHandler PropertyChanging;

	[field: NonSerialized]
	public event EventHandler BindingDataContextChanged;

	[field: NonSerialized]
	public event EventHandler<ColumnArg> ValueChanged;

	public void Dispose()
	{
		Dispose(dispose: true);
		GC.SuppressFinalize(this);
	}

	~DataMultiImageItem()
	{
		Dispose(dispose: false);
	}

	private void Dispose(bool dispose)
	{
		if (!_mdispose)
		{
			_mdispose = true;
			this.RemoveEvents();
		}
	}

	public void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		if (isSaveXmlFile)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public override string ToString()
	{
		return _bindpath;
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
		return _properties ?? (_properties = GetType().Properties());
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
	{
		return OnGetProperties();
	}

	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
	{
		return this;
	}

	private void ImageBindingPathCmdExecute()
	{
		BindingPathCollectionTreeView bindingPathCollectionTreeView = new BindingPathCollectionTreeView(ValueType, isDisplayParamsAreRequired: true, isInputAndOutputParametersAreRequired: false, isTabParamsDataAreRequired: false, showGlobalVar: false, showSolutionPath: false);
		if (!(bindingPathCollectionTreeView.ShowDialog() ?? true))
		{
			return;
		}
		ImageSourceInfo = bindingPathCollectionTreeView.SelectedItem?.BindingPathString;
		string value = string.Empty;
		int num = ImageSourceInfo.IndexOf('.');
		if (num > -1)
		{
			value = ImageSourceInfo.Substring(0, num);
		}
		if (!string.IsNullOrWhiteSpace(value))
		{
			if (!string.IsNullOrWhiteSpace(ShapeObjectPath) && !ShapeObjectPath.StartsWith(value))
			{
				ShapeObjectPath = null;
			}
			if (!string.IsNullOrWhiteSpace(LayerOverlayInfo1) && !LayerOverlayInfo1.StartsWith(value))
			{
				LayerOverlayInfo1 = null;
			}
			if (!string.IsNullOrWhiteSpace(LayerOverlayInfo2) && !LayerOverlayInfo2.StartsWith(value))
			{
				LayerOverlayInfo2 = null;
			}
			if (!string.IsNullOrWhiteSpace(LayerOverlayInfo3) && !LayerOverlayInfo3.StartsWith(value))
			{
				LayerOverlayInfo3 = null;
			}
		}
	}

	private void ImageClearPathCmdExecute()
	{
		ClearInfo(isNoticePropertyChanged: true);
	}

	internal void ClearInfo(bool isNoticePropertyChanged = false)
	{
		isSaveXmlFile = false;
		LayerOverlayInfo3ClearPathCmdExecute();
		LayerOverlayInfo2ClearPathCmdExecute();
		LayerOverlayInfo1ClearPathCmdExecute();
		ShapeClearPathCmdExecute();
		if (!string.IsNullOrEmpty(ImageSourceInfo))
		{
			ImageSourceInfo = null;
		}
		isSaveXmlFile = true;
		if (isNoticePropertyChanged)
		{
			OnPropertyChanged("ClearInfo");
		}
	}

	private void ShapeBindingPathCmdExecute()
	{
		int num = 0;
		if (Parent != null)
		{
			num = Parent.IndexOf(this);
			if (num == -1)
			{
				return;
			}
		}
		if (DictPanel == null || DictPanel.Count < num)
		{
			return;
		}
		ImageControl imageControl = DictPanel[num];
		if (imageControl != null)
		{
			if (string.IsNullOrWhiteSpace(imageControl?.ImageSourceInfo) && !string.IsNullOrWhiteSpace(ImageSourceInfo))
			{
				imageControl.BindingPath = ImageSourceInfo;
				imageControl.ImageSourceInfo = ImageSourceInfo;
			}
			ShapesConfig shapesConfig = new ShapesConfig();
			shapesConfig.SetBinding(ShapesConfig.ConfigCommandProperty, "ShapesConfigCommand");
			shapesConfig.SetBinding(ShapesConfig.ItemsSourceProperty, "ShapeSourceList");
			shapesConfig.DataContext = imageControl;
			shapesConfig.ShowDialog();
			ShapeObjectPath = imageControl?.ShapeObjectPath;
		}
	}

	private void ShapeClearPathCmdExecute()
	{
		if (!string.IsNullOrWhiteSpace(ShapeObjectPath))
		{
			ShapeObjectPath = null;
		}
	}

	private void LayerOverlayInfo1BindingPathCmdExecute()
	{
		if (!CheckBindingPath())
		{
			return;
		}
		BindingPathCollectionTreeView bindingPathCollectionTreeView = new BindingPathCollectionTreeView(ValueType, isDisplayParamsAreRequired: true, isInputAndOutputParametersAreRequired: false, isTabParamsDataAreRequired: false, showGlobalVar: false, showSolutionPath: false);
		if (bindingPathCollectionTreeView.ShowDialog() ?? true)
		{
			string inputName = bindingPathCollectionTreeView.SelectedItem?.BindingPathString;
			if (CheckNameRepeat(inputName) && CheckDataUnderTheSameFlow(inputName))
			{
				LayerOverlayInfo1 = inputName;
			}
		}
	}

	private void LayerOverlayInfo2BindingPathCmdExecute()
	{
		if (!CheckBindingPath())
		{
			return;
		}
		BindingPathCollectionTreeView bindingPathCollectionTreeView = new BindingPathCollectionTreeView(ValueType, isDisplayParamsAreRequired: true, isInputAndOutputParametersAreRequired: false, isTabParamsDataAreRequired: false, showGlobalVar: false, showSolutionPath: false);
		if (bindingPathCollectionTreeView.ShowDialog() ?? true)
		{
			string inputName = bindingPathCollectionTreeView.SelectedItem?.BindingPathString;
			if (CheckNameRepeat(inputName) && CheckDataUnderTheSameFlow(inputName))
			{
				LayerOverlayInfo2 = inputName;
			}
		}
	}

	private void LayerOverlayInfo3BindingPathCmdExecute()
	{
		if (!CheckBindingPath())
		{
			return;
		}
		BindingPathCollectionTreeView bindingPathCollectionTreeView = new BindingPathCollectionTreeView(ValueType, isDisplayParamsAreRequired: true, isInputAndOutputParametersAreRequired: false, isTabParamsDataAreRequired: false, showGlobalVar: false, showSolutionPath: false);
		if (bindingPathCollectionTreeView.ShowDialog() ?? true)
		{
			string inputName = bindingPathCollectionTreeView.SelectedItem?.BindingPathString;
			if (CheckNameRepeat(inputName) && CheckDataUnderTheSameFlow(inputName))
			{
				LayerOverlayInfo3 = inputName;
			}
		}
	}

	private bool CheckBindingPath()
	{
		bool result = true;
		int num = 0;
		if (Parent != null)
		{
			num = Parent.IndexOf(this);
			if (num == -1)
			{
				return false;
			}
		}
		if (DictPanel == null || DictPanel.Count < num)
		{
			return false;
		}
		ImageControl imageControl = DictPanel[num];
		if (string.IsNullOrWhiteSpace(imageControl.BindingPath))
		{
			SevMessageBox.Show("Lang_InfoTips", "Lang_CheckImageEmptyTip", MessageIcons.Warning, isTranslate: true);
			return false;
		}
		return result;
	}

	private bool CheckNameRepeat(string inputName)
	{
		if (string.IsNullOrWhiteSpace(inputName))
		{
			return false;
		}
		bool result = true;
		int num = 0;
		if (Parent != null)
		{
			num = Parent.IndexOf(this);
			if (num == -1)
			{
				return false;
			}
		}
		if (DictPanel == null || DictPanel.Count < num)
		{
			return false;
		}
		ImageControl imageControl = DictPanel[num];
		if (imageControl.checkImageList.Any((Image a) => a.Uid == inputName))
		{
			SevMessageBox.Show("Lang_InfoTips", "Lang_NameRepeat", MessageIcons.Warning, isTranslate: true);
			return false;
		}
		return result;
	}

	private bool CheckDataUnderTheSameFlow(string inputName)
	{
		if (string.IsNullOrWhiteSpace(inputName))
		{
			return false;
		}
		bool result = true;
		int num = 0;
		if (Parent != null)
		{
			num = Parent.IndexOf(this);
			if (num == -1)
			{
				return false;
			}
		}
		if (DictPanel == null || DictPanel.Count < num)
		{
			return false;
		}
		ImageControl imageControl = DictPanel[num];
		string[] array = imageControl.BindingPath?.Split('.');
		string[] array2 = inputName?.Split('.');
		if (array != null && array.Count() == 4 && array2 != null && array2.Count() == 4 && array[0] != array2[0])
		{
			SevMessageBox.Show("Lang_InfoTips", "Lang_DataUnderTheSameFlow", MessageIcons.Warning, isTranslate: true);
			return false;
		}
		return result;
	}

	private void LayerOverlayInfo1ClearPathCmdExecute()
	{
		if (!string.IsNullOrEmpty(LayerOverlayInfo1))
		{
			LayerOverlayInfo1 = null;
		}
	}

	private void LayerOverlayInfo2ClearPathCmdExecute()
	{
		if (!string.IsNullOrEmpty(LayerOverlayInfo2))
		{
			LayerOverlayInfo2 = null;
		}
	}

	private void LayerOverlayInfo3ClearPathCmdExecute()
	{
		if (!string.IsNullOrEmpty(LayerOverlayInfo3))
		{
			LayerOverlayInfo3 = null;
		}
	}
}
