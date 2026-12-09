using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.FrontendUI.Design.Convert;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;

namespace SunEyeVision.FrontendUI.Design.Controls;

public partial class DataGrid : BaseControl, IUIDegisnCheckDataSouce, IShowPropertyFilter, IComponentConnector, IStyleConnector
{
	private bool _bInit = true;

	private System.Windows.Controls.DataGrid _dataGrid = null;

	private Border _dattaSourceBorder = null;

	private string _strDataColumnInfoes;

	private DataGridColoumInfos _columnInfos = new DataGridColoumInfos();

	private string _strDataPath;

	private PropInfo _propInfo = null;

	public PropInfo _MbingdingPath;

	public new List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public new List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

	public string DataColumnInfoes
	{
		get
		{
			return _strDataColumnInfoes;
		}
		set
		{
			_strDataColumnInfoes = value;
		}
	}

	[CustomEditor(typeof(DataGridColumnInfoEditor))]
	[XMALIgnore]
	[ShowInPropertyGrid("列信息编辑", "数据源", false, true, null, 99, 99, true)]
	public DataGridColoumInfos ColumnInfos
	{
		get
		{
			return _columnInfos;
		}
		set
		{
			_columnInfos = value;
			if (IsDesignMode && XamlObject != null)
			{
				string value2 = ColumnInfos?.ToXmlStringWithHead(IsShort: true);
				XamlObject.XmlElement.SetAttribute("DataColumnInfoes", string.Empty, value2);
			}
			if (!_bInit)
			{
				updateBinding(_propInfo, _columnInfos);
			}
		}
	}

	public string DataPathA
	{
		get
		{
			return _strDataPath;
		}
		set
		{
			_strDataPath = value;
		}
	}

	[ShowInPropertyGrid("类型", "标识", true, true, null, 99, 99, true)]
	public new string Type => this.GetContorlType();

	[CustomEditor(typeof(DataSourceEditor))]
	[ShowInPropertyGrid("数据源", "数据源", false, true, null, 99, 99, true)]
	public PropInfo MBindingPath
	{
		get
		{
			return _MbingdingPath;
		}
		set
		{
			if (_MbingdingPath == value)
			{
				return;
			}
			_MbingdingPath = value;
			_propInfo = value;
			OnPropertyChanged("MBindingPath");
			if (!_bInit || ColumnInfos.Infoes.Count == 0)
			{
				initColumnInfoes(_propInfo);
			}
			updateBinding(_propInfo, _columnInfos);
			if (IsDesignMode)
			{
				if (value != null)
				{
					DataPathA = value.DataPathA;
				}
				else
				{
					DataPathA = "";
				}
				if (XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("DataPathA", string.Empty, DataPathA);
				}
			}
		}
	}

	public DataGrid()
	{
		InitializeComponent();
		ValueType = "list";
		if (!IsDesignMode)
		{
			SingletonBase<PermissionControlHepler>.Instance.OnPermissionControl(this);
		}
		ShowPropertyLstA.Add(new FilterProperty("Margin", "位置", "Lang_Appearance"));
	}

	public void CheckDataSouce()
	{
		MBindingPath = SingletonBase<DesignerDataSourceHelper>.Instance.GetPropInfoByDataPath(DataPathA);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ControlTemplate template = Template;
		_dataGrid = (System.Windows.Controls.DataGrid)template.FindName("PropsDataGrid", this);
		_dattaSourceBorder = (Border)template.FindName("DataSourceBorder", this);
		_dataGrid.LoadingRow += (object s, DataGridRowEventArgs e) =>
		{
			e.Row.Header = e.Row.GetIndex();
		};
		_bInit = true;
		if (DataColumnInfoes != null)
		{
			ColumnInfos.loadXmlByString(DataColumnInfoes);
		}
		MBindingPath = SingletonBase<DesignerDataSourceHelper>.Instance.GetPropInfoByDataPath(DataPathA);
		_bInit = false;
	}

	protected override void OnLoaded()
	{
	}

	protected override void PreInit()
	{
		base.PreInit();
	}

	private void updateBinding(PropInfo propInfo, DataGridColoumInfos columInfos)
	{
		Application.Current.Dispatcher.Invoke(() =>
		{
			if (_dataGrid != null)
			{
				_dataGrid.Columns.Clear();
				if (propInfo != null)
				{
					_dataGrid.ItemsSource = propInfo.GetValue() as IEnumerable;
					if (propInfo.SelfCR != null)
					{
						ClassReflection selfCR = propInfo.SelfCR;
						updateBinding(selfCR, columInfos, getListObjType(_dataGrid.ItemsSource?.GetType()));
					}
				}
			}
		});
	}

	private void initColumnInfoes(PropInfo propInfo)
	{
		if (propInfo != null && propInfo.SelfCR != null)
		{
			ClassReflection selfCR = propInfo.SelfCR;
			ColumnInfos.ClearData();
			initColumnInfoes(selfCR);
			if (IsDesignMode && XamlObject != null)
			{
				string value = ColumnInfos?.ToXmlStringWithHead(IsShort: true);
				XamlObject.XmlElement.SetAttribute("BindingPath", string.Empty, value);
			}
		}
	}

	private void initColumnInfoes(ClassReflection cr)
	{
		if (cr == null || (cr.ClassMemberA.Count == 0 && cr.PropsLstA.Count == 0))
		{
			return;
		}
		foreach (PropInfo propsLstum in cr.PropsLstA)
		{
			ColumnInfos.AddData(new DataGridColoumInfo(propsLstum.DisplayNameA, bIsVisible: true, bIsReadOnly: false));
		}
		foreach (ClassReflection item in cr.ClassMemberA)
		{
			initColumnInfoes(item);
		}
	}

	private Type getListObjType(Type t)
	{
		if (t == null)
		{
			return null;
		}
		if (t.GenericTypeArguments.Length != 0)
		{
			return t.GenericTypeArguments[0];
		}
		return null;
	}

	private void updateBinding(ClassReflection cr, DataGridColoumInfos columInfos, Type sourceType)
	{
		if (cr == null || (cr.ClassMemberA.Count == 0 && cr.PropsLstA.Count == 0))
		{
			return;
		}
		bool flag = ColumnInfos.Count == 0;
		foreach (PropInfo prop in cr.PropsLstA)
		{
			if (sourceType.GetProperty(prop.TA.Name) == null)
			{
				continue;
			}
			bool flag2 = true;
			bool isReadOnly = false;
			DataGridColoumInfo dataGridColoumInfo = columInfos.Infoes.FirstOrDefault((DataGridColoumInfo t) => t.ColumnName == prop.DisplayNameA);
			if (dataGridColoumInfo != null)
			{
				flag2 = dataGridColoumInfo.IsVisible;
				isReadOnly = dataGridColoumInfo.IsReadOnly;
			}
			if (flag2)
			{
				Binding binding = new Binding(prop.TA.Name)
				{
					Mode = BindingMode.TwoWay,
					UpdateSourceTrigger = UpdateSourceTrigger.LostFocus,
					Converter = new ValueConverter(),
					ConverterParameter = prop.ValueDisplayNameA
				};
				RangeValidationRule item = new RangeValidationRule(prop)
				{
					ValidatesOnTargetUpdated = false
				};
				binding.ValidationRules.Add(item);
				binding.ValidationRules.Add(item);
				if (prop.ValueType == "Boolean")
				{
					DataGridCheckBoxColumn item2 = new DataGridCheckBoxColumn
					{
						Binding = binding,
						Header = new TextBlock
						{
							Text = prop.DisplayNameA,
							HorizontalAlignment = HorizontalAlignment.Center,
							VerticalAlignment = VerticalAlignment.Center,
							Margin = new Thickness(5.0, 0.0, 5.0, 0.0)
						},
						IsReadOnly = isReadOnly,
						Width = DataGridLength.Auto,
						MinWidth = 80.0,
						CellStyle = (Style)FindResource("checkboxHorCenterCellStyle")
					};
					_dataGrid.Columns.Add(item2);
				}
				else
				{
					DataGridTextColumn item3 = new DataGridTextColumn
					{
						Binding = binding,
						Header = new TextBlock
						{
							Text = prop.DisplayNameA,
							HorizontalAlignment = HorizontalAlignment.Center,
							VerticalAlignment = VerticalAlignment.Center,
							Margin = new Thickness(5.0, 0.0, 5.0, 0.0)
						},
						IsReadOnly = isReadOnly,
						Width = DataGridLength.Auto,
						MinWidth = 80.0,
						CellStyle = (Style)FindResource("horCenterCellStyle")
					};
					_dataGrid.Columns.Add(item3);
				}
			}
		}
		foreach (ClassReflection item4 in cr.ClassMemberA)
		{
			updateBinding(item4, columInfos, sourceType);
		}
	}

	private void dataCell_LostFocus(object sender, RoutedEventArgs e)
	{
		_dataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
		_dataGrid.CommitEdit();
	}
}
