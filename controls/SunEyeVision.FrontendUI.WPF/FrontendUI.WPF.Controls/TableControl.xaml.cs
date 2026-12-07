using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Xml.Linq;
using System.Xml.Serialization;
using SunEyeVision.Data;
using SunEyeVision.Log;
using Frontend.Base;
using SunEyeVision.FrontendUI.WPF.Convert;
using SunEyeVision.FrontendUI.WPF.Editors;
using SunEyeVision.FrontendUI.WPF.Helper;
using SunEyeVision.FrontendUI.WPF.Utility;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.WPF.Controls;

public partial class TableControl : BaseControl, IComponentConnector
{
	private object _lock = new object();

	private ExpandableCollection<DataColumnItem> _columns = new ExpandableCollection<DataColumnItem>();

	private ObservableCollection<DynamicRow> _rows;

	private int _columenCount = 2;

	private const int MaxColumnOrRowCount = 128;

	private int _rowCount = 2;

	private const int _globalVariableModulenNode = 13000;

	private const string _globalSciptKey = "GlobalScipt-";

	private bool _isInit;

	private string _BindingPathTableControlSources;

	private string _ColumnsData;

	private const int MaxLen = 28;

	private const string NamePattern = "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$";

	private string _rowTitleName = SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("行号");

	private string _globalVariableModuleKey = string.Empty;

	public static readonly DependencyProperty ColumnsDataSourceProperty = DependencyProperty.Register("ColumnsDataSource", typeof(object), typeof(TableControl), new PropertyMetadata(null, OnColumnsDataSourceChanged));

	public static readonly DependencyProperty ColumnCountSourceProperty = DependencyProperty.Register("ColumnCountSource", typeof(object), typeof(TableControl), new PropertyMetadata(null, OnColumnCountSourceChanged));

	public static readonly DependencyProperty RowCountSourceProperty = DependencyProperty.Register("RowCountSource", typeof(object), typeof(TableControl), new PropertyMetadata(null, OnRowCountSourceChanged));

	[XmlIgnore]
	[Editor(typeof(TableControlSourcesEditor), typeof(string))]
	public string BindingPathTableControlSources
	{
		get
		{
			return _BindingPathTableControlSources;
		}
		set
		{
			_BindingPathTableControlSources = value;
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

	public int RowCount
	{
		get
		{
			return _rowCount;
		}
		set
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Expected Obj, but got Unknown
			if (value <= 0)
			{
				XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("RowCount"));
				SevMessageBox.Show("Lang_ParamErr", "Lang_OutOfRang", MessageIcons.Warning, isTranslate: true);
			}
			else if (value > 128)
			{
				XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("RowCount"));
				SevMessageBox.Show("Lang_ParamErr", "Lang_OutOfRang", MessageIcons.Warning, isTranslate: true);
			}
			else if (_rowCount != value)
			{
				_rowCount = value;
				BuildItems();
			}
		}
	}

	public int ColumnCout
	{
		get
		{
			return _columenCount;
		}
		set
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Expected Obj, but got Unknown
			if (value <= 0)
			{
				XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("ColumnCout"));
				SevMessageBox.Show("Lang_ParamErr", "Lang_OutOfRang", MessageIcons.Warning, isTranslate: true);
			}
			else if (value > 128)
			{
				XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("ColumnCout"));
				SevMessageBox.Show("Lang_ParamErr", "Lang_OutOfRang", MessageIcons.Warning, isTranslate: true);
			}
			else if (_columenCount != value)
			{
				_columenCount = value;
				BuildItems(isColumenCountChanged: true);
			}
		}
	}

	public string RowTitleName
	{
		get
		{
			return _rowTitleName;
		}
		set
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected Obj, but got Unknown
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Expected Obj, but got Unknown
			if (!(_rowTitleName == value))
			{
				if (string.IsNullOrEmpty(value))
				{
					XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("RowTitleName"));
					SevMessageBox.Show("Lang_InfoTips", "Lang_PmValueEptErr", MessageIcons.Warning, isTranslate: true);
				}
				else if (value.Length > 28)
				{
					XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("RowTitleName"));
					SevMessageBox.Show("Lang_ParamErr", "Lang_OutOfRang", MessageIcons.Warning, isTranslate: true);
				}
				else if (!Regex.IsMatch(value, "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$"))
				{
					XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("RowTitleName"));
					SevMessageBox.Show("Lang_ParamErr", "Lang_IlgChar", MessageIcons.Error, isTranslate: true);
				}
				else
				{
					_rowTitleName = value;
					BuildItems();
				}
			}
		}
	}

	public string GlobalVariableModuleKey
	{
		get
		{
			if (string.IsNullOrWhiteSpace(_globalVariableModuleKey))
			{
				List<ISevModule> allModule = ((ISevSolution)SevSolution.Instance).GetAllModule();
				ISevModule vmModule = allModule.FirstOrDefault((ISevModule f) => f.ID == 13000);
				if (vmModule != null)
				{
					_globalVariableModuleKey = vmModule.Name;
				}
			}
			return _globalVariableModuleKey;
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
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		DeInit();
	}

	private void UpdateColumnsSources()
	{
		if (Columns == null)
		{
			return;
		}
		foreach (DataColumnItem column in Columns)
		{
			if (column != null)
			{
				DataColumnItem dataColumnItem = column;
				if (dataColumnItem != null && !string.IsNullOrWhiteSpace(dataColumnItem.BindingPath) && (!dataColumnItem.BindingPath.Contains(GlobalVariableModuleKey) || string.IsNullOrWhiteSpace(GlobalVariableModuleKey)) && SevSolution.Instance?[dataColumnItem.BindingPath] is ISevIO { Owner: not null, Owner: var owner } vmIO)
				{
					owner.SubscribeCount++;
					WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
					WeakEventManager<ISevIO, EventArgs>.AddHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
				}
			}
		}
	}

	private void RemoveColumnsSources()
	{
		if (Columns == null)
		{
			return;
		}
		foreach (DataColumnItem column in Columns)
		{
			if (column == null)
			{
				continue;
			}
			DataColumnItem dataColumnItem = column;
			if (dataColumnItem != null && !string.IsNullOrWhiteSpace(dataColumnItem.BindingPath) && (!dataColumnItem.BindingPath.Contains(GlobalVariableModuleKey) || string.IsNullOrWhiteSpace(GlobalVariableModuleKey)) && SevSolution.Instance?[dataColumnItem.BindingPath] is ISevIO { Owner: not null } vmIO)
			{
				if (vmIO.Owner.SubscribeCount > 0)
				{
					vmIO.Owner.SubscribeCount--;
				}
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
			}
		}
	}

	private void SevIO_OnGetAllData(object sender, EventArgs e)
	{
		if (sender == null)
		{
			return;
		}
		SevIO vmIO = sender as SevIO;
		if (vmIO == null || string.IsNullOrWhiteSpace(vmIO.FullName) || Columns == null)
		{
			return;
		}
		IEnumerable<DataColumnItem> needShowItems = Columns.Where((DataColumnItem w) => w.BindingPath == vmIO.FullName || w.BindingPath == vmIO.FullName.Replace("(", "").Replace(")", ""));
		ValueEventArgs valueEventArgs;
		if (needShowItems == null || needShowItems.Count() == 0 || (valueEventArgs = e as ValueEventArgs) == null || valueEventArgs == null || valueEventArgs.Value == null || string.IsNullOrWhiteSpace(valueEventArgs.ValueType))
		{
			return;
		}
		Dispatcher.Invoke(() =>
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
							string value2 = iMVS_MODULE_STRING_VALUE_EX.strValue.ToString();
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
		});
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[11]
		{
			"Margin", "Size", "Background", "BorderBrush", "ColumnCout", "RowCount", "BindingPathTableControlSources", "Font", "Foreground", "FitSize",
			"RowTitleName"
		};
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
						ColumnName = string.Format("{0}{1}", SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("列名"), Columns.Count + 1)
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
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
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
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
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

	private void Init(bool isReset = false)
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
			if (isReset)
			{
				BuildItems(isColumenCountChanged: false, isReset);
			}
			else
			{
				BuildItems();
			}
			UpdateColumnsSources();
			WorkStatusChanged -= TableControl_WorkStatusChanged;
			WorkStatusChanged += TableControl_WorkStatusChanged;
		}
	}

	protected override void OnUnLoaded()
	{
		base.OnUnLoaded();
	}

	private void DeInit()
	{
		WorkStatusChanged -= TableControl_WorkStatusChanged;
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
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private void TableControl_WorkStatusChanged(object sender, ProcessStatusArgs e)
	{
		switch (e.Workstatus)
		{
		case WORKSTATUS.FREE:
			GetGlobalVarParamUnit();
			break;
		case WORKSTATUS.STOP:
			break;
		case WORKSTATUS.BUSY:
			break;
		}
	}

	private void GetGlobalVarParamUnit()
	{
		try
		{
			if (Columns == null)
			{
				return;
			}
			List<DataColumnItem> list = Columns.ToList();
			if (list == null)
			{
				return;
			}
			foreach (DataColumnItem item in list)
			{
				if (!string.IsNullOrWhiteSpace(item.BindingPath) && item.BindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
				{
					string[] array = item.BindingPath.Split('.');
					if (array != null && array.Length == 2)
					{
						string strValue = string.Empty;
						ServerSDKManager.serverSDKManager.mModuleManager.GetParamValue(13000u, "GlobalScipt-" + array[1], ref strValue);
						UpdateRow(item.ColumnName, strValue);
					}
				}
			}
			list = null;
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
