using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using System.Xml.Linq;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.Variable;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.FrontendUI.Design.Convert;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Utility;
using SunEyeVision.PropertyGrid.CustomAttribute;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("表格", "Chart", IndexGroup = 1)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Title", DisplayNameA = "Title", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleTextColor", DisplayNameA = "Lang_TitleBarContent", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleColor", DisplayNameA = "Lang_TitleBar", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ShowTitleBar", DisplayNameA = "Lang_DisplayTileBar", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Font", DisplayNameA = "Font", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Foreground", DisplayNameA = "Foreground", SortNumberA = 5)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Background", DisplayNameA = "Background", SortNumberA = 6)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "DataGridColumnHeaderBackgroundColor", DisplayNameA = "Lang_ColumnHeaderBackground", SortNumberA = 7)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "RowBackgroundColor", DisplayNameA = "Lang_RowBackground", SortNumberA = 8)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "AlternatingRowBackgroundColor", DisplayNameA = "Lang_AlternatingRowBackground", SortNumberA = 9)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "BorderBrush", DisplayNameA = "BorderBrush", SortNumberA = 10)]
public partial class TableControl : BaseControl, IComponentConnector
{
	private object _lock = new object();

	private ExpandableCollection<DataColumnItem> _columns = new ExpandableCollection<DataColumnItem>();

	private ObservableCollection<DynamicRow> _rows;

	private int _columenCount = 2;

	private const int MaxColumnOrRowCount = 128;

	private int _rowCount = 2;

	private bool _isInit;

	private string _BindingPathTableControlSources;

	private Brush _titleColor = new SolidColorBrush(Color.FromRgb(89, 89, 89));

	private Brush _titleTextColor = new SolidColorBrush(Color.FromRgb(217, 217, 217));

	public static readonly DependencyProperty ShowTitleBarProperty = DependencyProperty.Register("ShowTitleBar", typeof(bool), typeof(TableControl), new PropertyMetadata(true));

	private string _title = AppLocalizationService.GetLang("表格");

	private string _ColumnsData;

	private const int MaxLen = 28;

	private const string NamePattern = "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$";

	private string _rowTitleName = SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("行号");

	private Brush _RowBackgroundColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF454545"));

	private Brush _AlternatingRowBackgroundColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF525252"));

	private Brush _DataGridColumnHeaderBackgroundColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF707070"));

	public static readonly DependencyProperty ColumnsDataSourceProperty = DependencyProperty.Register("ColumnsDataSource", typeof(object), typeof(TableControl), new PropertyMetadata(null, OnColumnsDataSourceChanged));

	public static readonly DependencyProperty ColumnCountSourceProperty = DependencyProperty.Register("ColumnCountSource", typeof(object), typeof(TableControl), new PropertyMetadata(null, OnColumnCountSourceChanged));

	public static readonly DependencyProperty RowCountSourceProperty = DependencyProperty.Register("RowCountSource", typeof(object), typeof(TableControl), new PropertyMetadata(null, OnRowCountSourceChanged));

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "BindingPathTableControlSources", DisplayNameA = "BindingPathTableControlSources", SortNumberA = 0)]
	[CustomEditor(typeof(TableControlSourcesEditor))]
	public string BindingPathTableControlSources
	{
		get
		{
			return _BindingPathTableControlSources;
		}
		set
		{
			if (!(_BindingPathTableControlSources == value))
			{
				_BindingPathTableControlSources = value;
				if (!FrontendWindowData.Instance.IsInitDesigner && IsDesignMode)
				{
					_isInit = false;
					_ColumnsData = _BindingPathTableControlSources;
					Init(isReset: false, isColumenCountChanged: true);
				}
			}
		}
	}

	public Brush TitleColor
	{
		get
		{
			return _titleColor;
		}
		set
		{
			_titleColor = value;
			OnPropertyChanged("TitleColor");
		}
	}

	public Brush TitleTextColor
	{
		get
		{
			return _titleTextColor;
		}
		set
		{
			_titleTextColor = value;
			OnPropertyChanged("TitleTextColor");
		}
	}

	public bool ShowTitleBar
	{
		get
		{
			return (bool)GetValue(ShowTitleBarProperty);
		}
		set
		{
			SetValue(ShowTitleBarProperty, value);
		}
	}

	[MaxLengthStringValidationRuleAttributes(0.0, 128.0, false, false, "", IsAllowedEmpty = true)]
	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			if (_title != value)
			{
				_title = value;
				OnPropertyChanged("Title");
			}
		}
	}

	public string ColumnsData
	{
		get
		{
			return _ColumnsData;
		}
		set
		{
			if (!(_ColumnsData == value))
			{
				_ColumnsData = value;
				Init(isReset: true);
			}
		}
	}

	public ExpandableCollection<DataColumnItem> Columns
	{
		get
		{
			return _columns;
		}
		set
		{
			if (_columns == null || _columns != value)
			{
				_columns = value;
			}
		}
	}

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "RowCount", DisplayNameA = "RowCount", SortNumberA = 1)]
	[MinMaxValidationRule(1.0, 128.0)]
	public int RowCount
	{
		get
		{
			return _rowCount;
		}
		set
		{
			if (_rowCount != value)
			{
				_rowCount = value;
				BuildItems();
				OnPropertyChanged("RowCount");
			}
		}
	}

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "ColumnCout", DisplayNameA = "ColumnCout", SortNumberA = 2)]
	[MinMaxValidationRule(1.0, 128.0)]
	public int ColumnCout
	{
		get
		{
			return _columenCount;
		}
		set
		{
			if (_columenCount != value)
			{
				_columenCount = value;
				BuildItems(isColumenCountChanged: true);
				OnPropertyChanged("ColumnCout");
			}
		}
	}

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "RowTitleName", DisplayNameA = "RowTitleName", SortNumberA = 3)]
	[MaxLengthStringValidationRuleAttributes(1.0, 28.0, false, false, "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$")]
	public string RowTitleName
	{
		get
		{
			return _rowTitleName;
		}
		set
		{
			if (!(_rowTitleName == value) && !(_rowTitleName == value))
			{
				_rowTitleName = value;
				BuildItems();
				OnPropertyChanged("RowTitleName");
			}
		}
	}

	public Brush RowBackgroundColor
	{
		get
		{
			return _RowBackgroundColor;
		}
		set
		{
			if (_RowBackgroundColor != value)
			{
				_RowBackgroundColor = value;
				OnPropertyChanged("RowBackgroundColor");
			}
		}
	}

	public Brush AlternatingRowBackgroundColor
	{
		get
		{
			return _AlternatingRowBackgroundColor;
		}
		set
		{
			if (_AlternatingRowBackgroundColor != value)
			{
				_AlternatingRowBackgroundColor = value;
				OnPropertyChanged("AlternatingRowBackgroundColor");
			}
		}
	}

	public Brush DataGridColumnHeaderBackgroundColor
	{
		get
		{
			return _DataGridColumnHeaderBackgroundColor;
		}
		set
		{
			if (_DataGridColumnHeaderBackgroundColor != value)
			{
				_DataGridColumnHeaderBackgroundColor = value;
				OnPropertyChanged("DataGridColumnHeaderBackgroundColor");
			}
		}
	}

	public object ColumnsDataSource
	{
		get
		{
			return GetValue(ColumnsDataSourceProperty);
		}
		set
		{
			SetValue(ColumnsDataSourceProperty, value);
		}
	}

	public object ColumnCountSource
	{
		get
		{
			return GetValue(ColumnCountSourceProperty);
		}
		set
		{
			SetValue(ColumnCountSourceProperty, value);
		}
	}

	public object RowCountSource
	{
		get
		{
			return GetValue(RowCountSourceProperty);
		}
		set
		{
			SetValue(RowCountSourceProperty, value);
		}
	}

	public TableControl()
	{
		InitializeComponent();
		SetAutoStrechADefaultValue();
	}

	private static void OnColumnsDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TableControl tableControl = (TableControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			tableControl._isInit = false;
			tableControl.ColumnsData = newValue.ToString();
			tableControl.OnLoaded();
		}
		else
		{
			tableControl.ColumnsData = null;
		}
	}

	private static void OnColumnCountSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TableControl tableControl = (TableControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			tableControl._columenCount = int.Parse(newValue.ToString());
		}
		else
		{
			tableControl._columenCount = 2;
		}
	}

	private static void OnRowCountSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TableControl tableControl = (TableControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			tableControl._rowCount = int.Parse(newValue.ToString());
		}
		else
		{
			tableControl._rowCount = 2;
		}
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		DeInit();
	}

	private void UpdateColumnsSources()
	{
		if (IsDesignMode || Columns == null)
		{
			return;
		}
		foreach (DataColumnItem column in Columns)
		{
			if (column != null)
			{
				DataColumnItem columnItem = column;
				UpdateColumnItem(columnItem);
			}
		}
	}

	private void UpdateColumnItem(DataColumnItem columnItem)
	{
		if (columnItem == null || string.IsNullOrWhiteSpace(columnItem.BindingPath))
		{
			return;
		}
		if (columnItem.BindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
		{
			if (SevSolution.Instance?[columnItem.BindingPath] is ISevIO source)
			{
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
				WeakEventManager<ISevIO, EventArgs>.AddHandler(source, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
				FrontendWindowData.Instance.OpenGlobaleVarReport();
			}
			GetGlobalVarParamUnit(columnItem);
			return;
		}
		string bindingPath = columnItem.BindingPath;
		string[] array = bindingPath.Split('.');
		if (array == null || array.Length < 2)
		{
			return;
		}
		string text = array[array.Length - 1];
		string localVariableModuleFullName = bindingPath.Replace($".{text}", "");
		ISevModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
		if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
		{
			if (SevSolution.Instance?[columnItem.BindingPath] is ISevIO source2)
			{
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source2, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
				WeakEventManager<ISevIO, EventArgs>.AddHandler(source2, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
				FrontendWindowData.Instance.OpenLocalVarReport(loaclVariableFromFullNamePath);
				GetLoackVarParamUnit(columnItem, loaclVariableFromFullNamePath, text);
			}
			return;
		}
		Dispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
		{
			if (SevSolution.Instance?[columnItem.BindingPath] is ISevIO { Owner: not null, Owner: var owner } vmIO)
			{
				owner.SubscribeCount++;
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
				WeakEventManager<ISevIO, EventArgs>.AddHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
			}
		}));
	}

	private void RemoveColumnsSources()
	{
		if (IsDesignMode || Columns == null)
		{
			return;
		}
		foreach (DataColumnItem column in Columns)
		{
			if (column != null)
			{
				DataColumnItem columnItem = column;
				RemoveColumnItem(columnItem);
			}
		}
	}

	private void RemoveColumnItem(DataColumnItem columnItem)
	{
		if (columnItem == null || string.IsNullOrWhiteSpace(columnItem.BindingPath))
		{
			return;
		}
		string tempBindingPath = columnItem.BindingPath;
		if (tempBindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
		{
			if (SevSolution.Instance?[tempBindingPath] is ISevIO source)
			{
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
				FrontendWindowData.Instance.CloseGlobaleVarReport();
			}
			return;
		}
		string[] array = tempBindingPath.Split('.');
		if (array == null || array.Length < 2)
		{
			return;
		}
		string arg = array[array.Length - 1];
		string localVariableModuleFullName = tempBindingPath.Replace($".{arg}", "");
		ISevModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
		if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
		{
			if (SevSolution.Instance?[tempBindingPath] is ISevIO source2)
			{
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source2, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
				FrontendWindowData.Instance.CloseLocalVarReport(loaclVariableFromFullNamePath);
			}
			return;
		}
		Task.Run(() =>
		{
			if (SevSolution.Instance?[tempBindingPath] is ISevIO { Owner: not null } vmIO)
			{
				if (vmIO.Owner.SubscribeCount > 0)
				{
					vmIO.Owner.SubscribeCount--;
				}
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
			}
		});
	}

	private void SevIO_OnGetAllData(object sender, EventArgs e)
	{
		if (sender == null)
		{
			return;
		}
		ISevFullPath vmIO = sender as ISevFullPath;
		if (vmIO == null || string.IsNullOrWhiteSpace(vmIO.FullPath) || Columns == null)
		{
			return;
		}
		IEnumerable<DataColumnItem> needShowItems = Columns.Where((DataColumnItem w) => w.BindingPath == vmIO.FullPath || w.BindingPath == vmIO.FullPath.Replace("(", "").Replace(")", ""));
		ValueEventArgs valueEventArgs;
		if (needShowItems == null || needShowItems.Count() == 0 || (valueEventArgs = e as ValueEventArgs) == null || valueEventArgs == null || valueEventArgs.Value == null || string.IsNullOrWhiteSpace(valueEventArgs.ValueType))
		{
			return;
		}
		Dispatcher.BeginInvoke((Action)(() =>
		{
			object value = valueEventArgs.Value;
			string valueType = valueEventArgs.ValueType;
			if (value != null && valueType != null)
			{
				if (valueType == "string")
				{
					if (value is ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] array)
					{
						ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[] array2 = array;
						for (int i = 0; i < array2.Length; i++)
						{
							ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX iMVS_MODULE_STRING_VALUE_EX = array2[i];
							string value2 = iMVS_MODULE_STRING_VALUE_EX.strValue?.ToString();
							foreach (DataColumnItem item in needShowItems)
							{
								DataColumnItem dataColumnItem = item;
								UpdateRow(dataColumnItem.ColumnName, value2);
							}
						}
					}
				}
				else if (valueType == "int" || valueType == "float")
				{
					foreach (object item2 in value as Array)
					{
						if (item2 != null)
						{
							string value3 = item2.ToString();
							foreach (DataColumnItem item3 in needShowItems)
							{
								DataColumnItem dataColumnItem2 = item3;
								UpdateRow(dataColumnItem2.ColumnName, value3);
							}
						}
					}
				}
			}
		}));
	}

	private void GlobaleVarDynamicSevIO_ValueChanged(object sender, EventArgs args)
	{
		if (sender == null)
		{
			return;
		}
		ISevFullPath vmIO = sender as ISevFullPath;
		if (vmIO == null || string.IsNullOrWhiteSpace(vmIO.FullPath) || Columns == null)
		{
			return;
		}
		IEnumerable<DataColumnItem> needShowItems = Columns.Where((DataColumnItem w) => w.BindingPath == vmIO.FullPath || w.BindingPath == vmIO.FullPath.Replace("(", "").Replace(")", ""));
		if (needShowItems == null || needShowItems.Count() == 0 || !(args is ValueEventArgs e))
		{
			return;
		}
		if (e.Value == null)
		{
			return;
		}
		VarItem varItem = e.Value as VarItem;
		if (varItem == null)
		{
			return;
		}
		Task.Run(() =>
		{
			try
			{
				string value = GetAllGlobaleVarDynamicSevIOValue(varItem.ValueArray, varItem.Type);
				Dispatcher.BeginInvoke((Action)(() =>
				{
					foreach (DataColumnItem item in needShowItems)
					{
						DataColumnItem dataColumnItem = item;
						UpdateRow(dataColumnItem.ColumnName, value);
					}
				}));
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
		});
	}

	private void BuildItems(bool isColumenCountChanged = false, bool isColumnsDataChanged = false)
	{
		try
		{
			if (Columns == null)
			{
				Columns = new ExpandableCollection<DataColumnItem>();
			}
			lock (_lock)
			{
				_rows = new ObservableCollection<DynamicRow>();
			}
			if ((isColumenCountChanged || (_columenCount == 2 && Columns.Count == 0)) && !isColumnsDataChanged)
			{
				while (_columenCount > Columns.Count)
				{
					Columns.Add(new DataColumnItem
					{
						ColumnName = string.Format("{0}{1}", SunEyeVision.FrontendUI.Design.Helper.ResourceBinding.FindResoure("列名"), Columns.Count + 1)
					});
				}
				while (_columenCount < Columns.Count)
				{
					DataColumnItem dataColumnItem = Columns[Columns.Count - 1];
					Columns.RemoveAt(Columns.Count - 1);
					dataColumnItem.Dispose();
				}
			}
			foreach (DataColumnItem column in Columns)
			{
				DataColumnItem dataColumnItem2 = column;
				if (dataColumnItem2 != null)
				{
					dataColumnItem2.Parent = _columns;
					if (!dataColumnItem2.IsRegister)
					{
						WeakEventManager<DataColumnItem, DataColumnItem.ColumnArg>.AddHandler(dataColumnItem2, "ValueChanged", ColumnValueChanged);
					}
				}
			}
			UpdateTable();
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private void UpdateRow(string clname, object value)
	{
		lock (_lock)
		{
			if (_rows != null && _rows.Count != 0)
			{
				DynamicRow dynamicRow = _rows[0];
				List<object> list = _rows.Select((DynamicRow p) => p.GetPropertyValue(clname)).ToList();
				dynamicRow.SetPropertyValue(clname, value);
				for (int num = 0; num < RowCount - 1; num++)
				{
					_rows[num + 1].SetPropertyValue(clname, list[num]);
				}
			}
		}
	}

	private void UpdateTable()
	{
		try
		{
			if (DataGrid == null)
			{
				return;
			}
			lock (_lock)
			{
				DataGrid.Columns.Clear();
				DataGrid.Columns.Add(new DataGridTextColumn
				{
					Header = _rowTitleName,
					Binding = new Binding(_rowTitleName)
				});
				if (_columns == null)
				{
					return;
				}
				for (int i = 0; i < _columns.Count; i++)
				{
					DataColumnItem dataColumnItem = _columns[i];
					DataGridTemplateColumn dataGridTemplateColumn = new DataGridTemplateColumn();
					dataGridTemplateColumn.Header = dataColumnItem.ColumnName;
					Binding binding = new Binding
					{
						Path = new PropertyPath(dataColumnItem.ColumnName),
						Mode = BindingMode.OneWay,
						UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
						Converter = new TableColorConverter(),
						ConverterParameter = dataColumnItem
					};
					DataTemplate dataTemplate = new DataTemplate();
					FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(TextBlock));
					frameworkElementFactory.SetBinding(TextBlock.ForegroundProperty, binding);
					Binding binding2 = new Binding
					{
						Path = new PropertyPath(dataColumnItem.ColumnName),
						Mode = BindingMode.OneWay
					};
					frameworkElementFactory.SetBinding(TextBlock.TextProperty, binding2);
					dataTemplate.VisualTree = frameworkElementFactory;
					dataGridTemplateColumn.CellTemplate = dataTemplate;
					DataGrid.Columns.Add(dataGridTemplateColumn);
				}
				_rows.Clear();
				for (int j = 0; j < RowCount; j++)
				{
					DynamicRow dynamicRow = new DynamicRow();
					dynamicRow.SetPropertyValue(_rowTitleName, j);
					for (int k = 0; k < _columns.Count; k++)
					{
						dynamicRow.SetPropertyValue(_columns[k].ColumnName, string.Empty);
					}
					_rows.Add(dynamicRow);
				}
				DataGrid.ItemsSource = _rows;
				AutoSizeColumn();
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	protected override void OnLoaded()
	{
		base.OnLoaded();
		if (string.IsNullOrEmpty(ColumnsData))
		{
			Init();
		}
	}

	private void Init(bool isReset = false, bool isColumenCountChanged = false)
	{
		if (!_isInit)
		{
			_isInit = true;
			try
			{
				Columns = ((!string.IsNullOrEmpty(ColumnsData)) ? XElement.Parse(ColumnsData.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<DataColumnItem>>() : new ExpandableCollection<DataColumnItem>());
			}
			catch
			{
				Columns = new ExpandableCollection<DataColumnItem>();
			}
			if (Columns == null)
			{
				Columns = new ExpandableCollection<DataColumnItem>();
			}
			Columns.PropertyChanged -= ColumnItemChanged;
			Columns.PropertyChanged += ColumnItemChanged;
			Columns.CollectionChanged -= ColumnsChanged;
			Columns.CollectionChanged += ColumnsChanged;
			BuildItems(isColumenCountChanged, isReset);
			UpdateColumnsSources();
		}
	}

	protected override void OnUnLoaded()
	{
		base.OnUnLoaded();
	}

	private void DeInit()
	{
		if (Columns == null)
		{
			return;
		}
		RemoveColumnsSources();
		Columns.PropertyChanged -= ColumnItemChanged;
		Columns.CollectionChanged -= ColumnsChanged;
		foreach (DataColumnItem column in Columns)
		{
			DataColumnItem dataColumnItem = column;
			if (dataColumnItem != null)
			{
				column.Dispose();
			}
		}
		Columns.Dispose();
		Columns = null;
	}

	private void ColumnValueChanged(object sender, DataColumnItem.ColumnArg arg)
	{
		Dispatcher.Invoke(() =>
		{
			object value = arg.Value;
			if (sender is DataColumnItem dataColumnItem && _rows != null)
			{
				if (value == null)
				{
					UpdateRow(dataColumnItem.ColumnName, string.Empty);
				}
				else if (value is InvalidValue)
				{
					UpdateRow(dataColumnItem.ColumnName, value);
				}
				else if (value is Array { Length: var length } array)
				{
					for (int i = 0; i < length; i++)
					{
						object value2 = array.GetValue(i);
						if (value2 != null)
						{
							UpdateRow(dataColumnItem.ColumnName, value2);
						}
					}
				}
			}
		});
	}

	private void ColumnsChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (_columns == null)
		{
			return;
		}
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			int count = e.NewItems.Count;
			for (int i = 0; i < count; i++)
			{
				if (e.NewItems[i] is DataColumnItem dataColumnItem)
				{
					dataColumnItem.Parent = _columns;
					if (!dataColumnItem.IsRegister)
					{
						WeakEventManager<DataColumnItem, DataColumnItem.ColumnArg>.AddHandler(dataColumnItem, "ValueChanged", ColumnValueChanged);
					}
				}
			}
		}
		if (IsDesignMode)
		{
			ColumnsData = Columns.ToXml(omitXmlDeclaration: true).String2Base64();
			if (XamlObject != null)
			{
				XamlObject.XmlElement.SetAttribute("ColumnsData", string.Empty, ColumnsData);
			}
		}
	}

	private void ColumnItemChanged(object sender, PropertyChangedEventArgs e)
	{
		UpdateTable();
		if (IsDesignMode)
		{
			ColumnsData = Columns.ToXml(omitXmlDeclaration: true).String2Base64();
			if (XamlObject != null)
			{
				XamlObject.XmlElement.SetAttribute("ColumnsData", string.Empty, ColumnsData);
			}
		}
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		AutoSizeColumn();
	}

	private void AutoSizeColumn()
	{
		try
		{
			if (DataGrid == null)
			{
				return;
			}
			int count = DataGrid.Columns.Count;
			if (count == 0)
			{
				return;
			}
			DataGrid.Width = ActualWidth;
			double pixels = ActualWidth / (double)count;
			for (int i = 0; i < DataGrid.Columns.Count; i++)
			{
				DataGridColumn dataGridColumn = DataGrid.Columns[i];
				dataGridColumn.Width = new DataGridLength(pixels);
			}
			if (_columns != null)
			{
				for (int j = 0; j < _columns.Count; j++)
				{
					DataGrid.Columns[j + 1].Width = new DataGridLength(_columns[j].ColumnWith);
				}
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private void GetGlobalVarParamUnit(DataColumnItem item)
	{
		try
		{
			if (item == null || string.IsNullOrWhiteSpace(item.BindingPath) || !item.BindingPath.Contains(GlobalVariableModuleKey) || string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				return;
			}
			string[] array = item.BindingPath.Split('.');
			if (array != null && array.Length == 2)
			{
				string value = string.Empty;
				value = GrobalVariableHelper.GetArray2StringGloabalVar(array[1]);
				Dispatcher.BeginInvoke((Action)(() =>
				{
					UpdateRow(item.ColumnName, value);
				}));
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private void GetLoackVarParamUnit(DataColumnItem item, ISevModule localVarModule, string varName)
	{
		if (item == null || localVarModule == null || string.IsNullOrWhiteSpace(varName))
		{
			return;
		}
		string value = string.Empty;
		try
		{
			value = GrobalVariableHelper.GetArray2StringLocalVar(localVarModule, varName);
			Dispatcher.BeginInvoke((Action)(() =>
			{
				UpdateRow(item.ColumnName, value);
			}));
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	public override void CleanBindingInfo()
	{
		if (!IsDesignMode || Columns == null)
		{
			return;
		}
		foreach (DataColumnItem column in Columns)
		{
			if (!string.IsNullOrWhiteSpace(column.BindingPath))
			{
				column.BindingPath = null;
			}
		}
		SetValueToXaml("ColumnsData", ColumnsData);
	}

}
