using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Xml.Serialization;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Utility;
using SunEyeVision.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Controls;

[TypeConverter(typeof(ExpandableObjectConverter))]
public class DataColumnItem : IBinding, INotifyPropertyChanged, IDisposable, INotifyPropertyChanging, ICustomTypeDescriptor
{
	public class ColumnArg : EventArgs
	{
		public object Value { get; private set; }

		public ColumnArg(object value)
		{
			Value = value;
		}
	}

	internal ExpandableCollection<DataColumnItem> Parent;

	private bool _mdispose;

	private const int MaxLen = 28;

	private string _cname = Guid.NewGuid().ToString("N");

	private static readonly char[] InvalidChar = new char[9] { '^', '(', ')', '.', '/', '[', ']', '{', '}' };

	private const string NamePattern = "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$";

	private double _columnWith = 100.0;

	[NonSerialized]
	private IDataSource _source;

	private string _valueType = "string";

	private string _bindpath;

	private ObservableCollection<ColorConditionInfo> _colorConditionList = new ObservableCollection<ColorConditionInfo>();

	private DelegateCommand _BindingPathCommand = null;

	private DelegateCommand _colorConditionListCommand = null;

	private static PropertyDescriptorCollection _properties;

	[Browsable(false)]
	public bool IsRegister => ValueChanged != null && ValueChanged.GetInvocationList().Length != 0;

	[Browsable(false)]
	public string Name => ColumnName;

	[DisplayName("列名")]
	public string ColumnName
	{
		get
		{
			return _cname;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			if (value.Length > 28)
			{
				SevMessageBox.Show("Lang_ParamErr", "Lang_ClmHeadLong", MessageIcons.Warning, isTranslate: true);
			}
			else
			{
				if (value == ResourceBinding.FindResoure("行号"))
				{
					return;
				}
				if (!Regex.IsMatch(value, "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$"))
				{
					SevMessageBox.Show("Lang_ParamErr", "Lang_IlgChar", MessageIcons.Error, isTranslate: true);
				}
				else if (!(_cname == value) && (Parent == null || !Parent.Any((DataColumnItem p) => p.ColumnName == value)))
				{
					if (PropertyChanging != null)
					{
						PropertyChanging(this, new PropertyChangingEventArgs(""));
					}
					_cname = value;
					if (PropertyChanged != null)
					{
						PropertyChanged(this, new PropertyChangedEventArgs(""));
					}
				}
			}
		}
	}

	public double ColumnWith
	{
		get
		{
			return _columnWith;
		}
		set
		{
			if (_columnWith == value)
			{
				return;
			}
			if (value > 1000.0 || value <= 0.0)
			{
				SevMessageBox.Show("Lang_ParamErr", "Lang_OutOfRang", MessageIcons.Warning, isTranslate: true);
				return;
			}
			_columnWith = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs(""));
			}
		}
	}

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
			if (_source == value)
			{
				return;
			}
			if (_source != null)
			{
				WeakEventManager<IDataSource, EventArgs>.RemoveHandler(_source, "ValueChanged", OnValueChanged);
			}
			_source = value;
			OnValueChanged(this, new EventArgs());
			if (_source != null)
			{
				WeakEventManager<IDataSource, EventArgs>.AddHandler(_source, "ValueChanged", OnValueChanged);
				if (BindingDataContextChanged != null)
				{
					BindingDataContextChanged(this, new EventArgs());
				}
			}
		}
	}

	public string[] ValueTypeSources => new string[3] { "string", "int", "float" };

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
				ColorConditionList = null;
				ColorConditionList = new ObservableCollection<ColorConditionInfo>();
				_valueType = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs("ValueType"));
				}
			}
		}
	}

	public string BindingPath
	{
		get
		{
			return _bindpath;
		}
		set
		{
			_bindpath = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("BindingPath"));
			}
		}
	}

	public ObservableCollection<ColorConditionInfo> ColorConditionList
	{
		get
		{
			return _colorConditionList;
		}
		set
		{
			_colorConditionList = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("ColorConditionList"));
			}
		}
	}

	public ICommand BindingPathCommand
	{
		get
		{
			if (_BindingPathCommand == null)
			{
				_BindingPathCommand = new DelegateCommand(BindingPathCmdExecute);
			}
			return _BindingPathCommand;
		}
	}

	public ICommand ColorConditionListCommand
	{
		get
		{
			if (_colorConditionListCommand == null)
			{
				_colorConditionListCommand = new DelegateCommand(ColorConditionListCmdExecute);
			}
			return _colorConditionListCommand;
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

	~DataColumnItem()
	{
		Dispose(dispose: false);
	}

	private void Dispose(bool dispose)
	{
		if (!_mdispose)
		{
			_mdispose = true;
			this.RemoveEvents();
			if (_source != null)
			{
				WeakEventManager<IDataSource, EventArgs>.RemoveHandler(_source, "ValueChanged", OnValueChanged);
			}
		}
	}

	public override string ToString()
	{
		return _bindpath;
	}

	protected void OnValueChanged(object sender, EventArgs e)
	{
		if (ValueChanged != null)
		{
			ValueChanged(this, new ColumnArg((BindingDataContext == null || BindingDataContext.Value == null) ? null : BindingDataContext.Value));
		}
	}

	private void BindingPathCmdExecute()
	{
		BindingPathCollectionTreeView bindingPathCollectionTreeView = new BindingPathCollectionTreeView(ValueType, isDisplayParamsAreRequired: false, isInputAndOutputParametersAreRequired: true, isTabParamsDataAreRequired: false, showGlobalVar: true, showSolutionPath: false, showLocalVar: true);
		if (bindingPathCollectionTreeView.ShowDialog() ?? true)
		{
			string bindingPathString = bindingPathCollectionTreeView.SelectedItem.BindingPathString;
			if (!bindingPathString.EndsWith("."))
			{
				BindingPath = bindingPathString;
			}
		}
	}

	private void ColorConditionListCmdExecute()
	{
		ColorConditionEditorDialog colorConditionEditorDialog = new ColorConditionEditorDialog(ColorConditionList, ValueType);
		if ((colorConditionEditorDialog.ShowDialog() ?? true) && PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs("ColorConditionList"));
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
}
