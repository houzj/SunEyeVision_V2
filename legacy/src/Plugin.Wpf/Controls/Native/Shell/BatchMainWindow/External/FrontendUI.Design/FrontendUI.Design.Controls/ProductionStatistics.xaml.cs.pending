using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml.Linq;
using Apps.Localization;
using Apps.Log;
using Apps.XmlParser.Variable;
using DesignerModifyDataSource;
using Frontend.Base.Utility;
using FrontendUI.Design.Data;
using FrontendUI.Design.Editors;
using FrontendUI.Design.Utility;
using HandyControl.Interface;
using HnadyControl.CustomAttribute;
using ICSharpCode.WpfDesign.XamlDom;
using PropertyGridHelpers.UIEditors;
using VM.Controls;
using VM.Core;
using VM.Utility;
using VMControls.BaseInterface;
using VMControls.Interface;

namespace FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("生产统计", "Chart", IndexGroup = 4)]
[ShowInGroupGrid("BindingPath", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "BindingPath", PropertyNameA = "BindingPathUndo", DisplayNameA = "BindingPath", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Title", DisplayNameA = "Title", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleTextColor", DisplayNameA = "Lang_TitleBarContent", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleColor", DisplayNameA = "Lang_TitleBar", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ShowTitleBar", DisplayNameA = "Lang_DisplayTileBar", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ShowColsInfoA", DisplayNameA = "Lang_ShowColumns", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "GridHeadTextColor", DisplayNameA = "Lang_ColumnHeaderColor", SortNumberA = 5)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "GridHeadColor", DisplayNameA = "Lang_ColumnHeaderBackground", SortNumberA = 6)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "GridBackgroud", DisplayNameA = "Lang_RowBackground", SortNumberA = 7)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ZebraStripeColor", DisplayNameA = "Lang_AlternatingRowBackground", SortNumberA = 8)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ForeColor", DisplayNameA = "Foreground", SortNumberA = 9)]
public partial class ProductionStatistics : BaseControl, IComponentConnector
{
	public enum DisplayNum
	{
		[EnumDisplay("200", false)]
		num200,
		[EnumDisplay("500", false)]
		num500,
		[EnumDisplay("1000", false)]
		num1000
	}

	private bool _isInit;

	private string _strShowColsInfo;

	public List<string> ColumnHeader;

	private int _displayNum;

	private ExpandableCollection<StatisticalItem> _ShowItems;

	private readonly object lockObj = new object();

	private bool _isInited = false;

	private Brush _titleColor = new SolidColorBrush(Color.FromRgb(89, 89, 89));

	private Brush _titleTextColor = new SolidColorBrush(Color.FromRgb(217, 217, 217));

	private Brush _gridHeadColor = new SolidColorBrush(Color.FromRgb(112, 112, 112));

	private Brush _gridHeadTextColor = new SolidColorBrush(Color.FromRgb(217, 217, 217));

	private Brush _gridBackgroud = new SolidColorBrush(Color.FromRgb(69, 69, 69));

	private Brush _zebraStripeColor = new SolidColorBrush(Color.FromRgb(82, 82, 82));

	private Brush _foreColor = new SolidColorBrush(Color.FromRgb(217, 217, 217));

	public static readonly DependencyProperty ShowTitleBarProperty = DependencyProperty.Register("ShowTitleBar", typeof(bool), typeof(ProductionStatistics), new PropertyMetadata(true));

	private DisplayNum _DisplayNumSelect = DisplayNum.num200;

	private string _title = AppLocalizationService.GetLang("生产统计");

	private string _BindingPathUndo;

	public static readonly DependencyProperty ShowColsInfoASourceProperty = DependencyProperty.Register("ShowColsInfoASource", typeof(object), typeof(ProductionStatistics), new PropertyMetadata(null, OnShowColsInfoASourceChanged));

	public static readonly DependencyProperty BindingPathSourceProperty = DependencyProperty.Register("BindingPathSource", typeof(object), typeof(ProductionStatistics), new PropertyMetadata(null, OnColumnsDataSourceChanged));

	public static readonly DependencyProperty DisplayNumSelectSourceProperty = DependencyProperty.Register("DisplayNumSelectSource", typeof(object), typeof(ProductionStatistics), new PropertyMetadata(null, OnDisplayTypeSelectSourceChanged));

	[CustomEditor(typeof(ProduStatisColumnEditor))]
	public string ShowColsInfoA
	{
		get
		{
			return _strShowColsInfo;
		}
		set
		{
			if (value == null || !(_strShowColsInfo != value))
			{
				return;
			}
			InitShowColumn();
			string empty = string.Empty;
			if (value.Contains("Lang"))
			{
				empty = value;
				value = ReconvertToValue(empty);
				if (!string.IsNullOrEmpty(empty))
				{
					value = value.TrimEnd(',');
				}
			}
			else
			{
				empty = ConvertToKey(value);
				if (!string.IsNullOrEmpty(empty))
				{
					empty = empty.TrimEnd(',');
				}
			}
			_strShowColsInfo = value;
			if (IsDesignMode)
			{
				XamlObject xamlObject = XamlObject;
				if (xamlObject != null)
				{
					xamlObject.XmlElement?.SetAttribute("ShowColsInfoA", string.Empty, empty);
				}
			}
			ShowClomunHeader(_strShowColsInfo);
			OnPropertyChanged("ShowColsInfoA");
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

	public Brush GridHeadColor
	{
		get
		{
			return _gridHeadColor;
		}
		set
		{
			_gridHeadColor = value;
			OnPropertyChanged("GridHeadColor");
		}
	}

	public Brush GridHeadTextColor
	{
		get
		{
			return _gridHeadTextColor;
		}
		set
		{
			_gridHeadTextColor = value;
			OnPropertyChanged("GridHeadTextColor");
		}
	}

	public Brush GridBackgroud
	{
		get
		{
			return _gridBackgroud;
		}
		set
		{
			_gridBackgroud = value;
			OnPropertyChanged("GridBackgroud");
		}
	}

	public Brush ZebraStripeColor
	{
		get
		{
			return _zebraStripeColor;
		}
		set
		{
			_zebraStripeColor = value;
			OnPropertyChanged("ZebraStripeColor");
		}
	}

	public Brush ForeColor
	{
		get
		{
			return _foreColor;
		}
		set
		{
			_foreColor = value;
			OnPropertyChanged("ForeColor");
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

	public DisplayNum DisplayNumSelect
	{
		get
		{
			return _DisplayNumSelect;
		}
		set
		{
			if (_DisplayNumSelect != value)
			{
				_DisplayNumSelect = value;
				OnPropertyChanged("DisplayNumSelect");
			}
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

	[ShowInPropertyGrid("BindingPath", "BindingPath", false, true, null, 99, 99, true, CategorySortNumberA = 1)]
	[CustomEditor(typeof(ProduStatisEditor))]
	public string BindingPathUndo
	{
		get
		{
			return _BindingPathUndo;
		}
		set
		{
			if (!(_BindingPathUndo == value))
			{
				_BindingPathUndo = value;
				if (!FrontendWindowData.Instance.IsInitDesigner && IsDesignMode)
				{
					_isInit = false;
					BindingPath = _BindingPathUndo;
					Init();
				}
			}
		}
	}

	public override string BindingPath
	{
		get
		{
			return base.BindingPath;
		}
		set
		{
			if (!(base.BindingPath == value))
			{
				base.BindingPath = value;
				SetValueToXaml("BindingPath", value);
				OnPropertyChanged("BindingPath");
			}
		}
	}

	public ExpandableCollection<StatisticalItem> ShowItems
	{
		get
		{
			return _ShowItems;
		}
		set
		{
			if (_ShowItems != value)
			{
				_ShowItems = value;
				OnPropertyChanged("ShowItems");
			}
		}
	}

	public object ShowColsInfoASource
	{
		get
		{
			return GetValue(ShowColsInfoASourceProperty);
		}
		set
		{
			SetValue(ShowColsInfoASourceProperty, value);
		}
	}

	public object BindingPathSource
	{
		get
		{
			return GetValue(BindingPathSourceProperty);
		}
		set
		{
			SetValue(BindingPathSourceProperty, value);
		}
	}

	public object DisplayNumSelectSource
	{
		get
		{
			return GetValue(DisplayNumSelectSourceProperty);
		}
		set
		{
			SetValue(DisplayNumSelectSourceProperty, value);
		}
	}

	public new event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public ProductionStatistics()
	{
		InitializeComponent();
		HidePropertyLstA.Add(new FilterProperty("Font", "Font", "Lang_Appearance"));
		_ShowItems = new ExpandableCollection<StatisticalItem>();
		string lang = AppLocalizationService.GetLang("Lang_Variable");
		string lang2 = AppLocalizationService.GetLang("Lang_CurValue");
		string lang3 = AppLocalizationService.GetLang("Lang_Maximum");
		string lang4 = AppLocalizationService.GetLang("Lang_Minimum");
		string lang5 = AppLocalizationService.GetLang("Lang_Average");
		string lang6 = AppLocalizationService.GetLang("Lang_Range");
		string lang7 = AppLocalizationService.GetLang("Lang_StandardDeviation");
		varName.Header = lang;
		curValue.Header = lang2;
		maxValue.Header = lang3;
		minValue.Header = lang4;
		averageValue.Header = lang5;
		range.Header = lang6;
		standardDeviation.Header = lang7;
		_strShowColsInfo = lang2 + "," + lang3 + "," + lang4 + "," + lang5 + "," + lang6 + "," + lang7;
		ColumnHeader = new List<string>
		{
			AppLocalizationService.GetLang("Lang_CurValue"),
			AppLocalizationService.GetLang("Lang_Maximum"),
			AppLocalizationService.GetLang("Lang_Minimum"),
			AppLocalizationService.GetLang("Lang_Average"),
			AppLocalizationService.GetLang("Lang_Range"),
			AppLocalizationService.GetLang("Lang_StandardDeviation")
		};
		ShowClomunHeader(_strShowColsInfo);
		SetAutoStrechADefaultValue();
	}

	internal override void Instance_InitDesignerSurfaceEndEvnetChangedCallBack(object sender, EventArgs e)
	{
		base.Instance_InitDesignerSurfaceEndEvnetChangedCallBack(sender, e);
		if (!_isInited)
		{
			_isInited = true;
			TransToNum();
			Init();
		}
	}

	private static void OnShowColsInfoASourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ProductionStatistics productionStatistics = (ProductionStatistics)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			productionStatistics._strShowColsInfo = newValue.ToString();
		}
	}

	private static void OnColumnsDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ProductionStatistics productionStatistics = (ProductionStatistics)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			productionStatistics._isInit = false;
			productionStatistics.BindingPath = newValue.ToString();
			productionStatistics.OnLoaded();
		}
		else
		{
			productionStatistics.BindingPath = null;
		}
	}

	private static void OnDisplayTypeSelectSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ProductionStatistics productionStatistics = (ProductionStatistics)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			if (newValue.ToString().Equals("num200"))
			{
				productionStatistics.DisplayNumSelect = DisplayNum.num200;
			}
			else if (newValue.ToString().Equals("num500"))
			{
				productionStatistics.DisplayNumSelect = DisplayNum.num500;
			}
			else if (newValue.ToString().Equals("num1000"))
			{
				productionStatistics.DisplayNumSelect = DisplayNum.num1000;
			}
			else
			{
				productionStatistics.DisplayNumSelect = DisplayNum.num200;
			}
		}
		else
		{
			productionStatistics.DisplayNumSelect = DisplayNum.num200;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (ShowItems == null || ShowItems.Count == 0)
		{
			InitShowItems();
		}
	}

	private void Init(bool isReset = false)
	{
		if (_isInit)
		{
			return;
		}
		_isInit = true;
		InitShowItems();
		foreach (StatisticalItem showItem in ShowItems)
		{
			if (showItem == null || string.IsNullOrWhiteSpace(showItem.BindPath))
			{
				continue;
			}
			showItem.RowDatas.Clear();
			showItem.CurValue = null;
			showItem.MaxValue = null;
			showItem.MinValue = null;
			showItem.AverageValue = null;
			showItem.Range = null;
			showItem.StandardDeviation = null;
			if (IsDesignMode)
			{
				continue;
			}
			if (showItem.BindPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				if (VmSolution.Instance?[showItem.BindPath] is IVmIO source)
				{
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(source, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					WeakEventManager<IVmIO, EventArgs>.AddHandler(source, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					FrontendWindowData.Instance.OpenGlobaleVarReport();
				}
				GetGlobalVarParamUnit(showItem);
				continue;
			}
			string bindPath = showItem.BindPath;
			string[] array = bindPath.Split('.');
			if (array == null || array.Length < 2)
			{
				break;
			}
			string arg = array[array.Length - 1];
			string localVariableModuleFullName = bindPath.Replace($".{arg}", "");
			IVmModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
			if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
			{
				if (VmSolution.Instance?[showItem.BindPath] is IVmIO source2)
				{
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(source2, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					WeakEventManager<IVmIO, EventArgs>.AddHandler(source2, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					FrontendWindowData.Instance.OpenLocalVarReport(loaclVariableFromFullNamePath);
					GetLoackVarParamUnit(showItem, loaclVariableFromFullNamePath, arg);
				}
				continue;
			}
			IVmIO obj = VmSolution.Instance?[showItem.BindPath] as IVmIO;
			if (obj == null || obj.Owner == null)
			{
				break;
			}
			VmModule vmModule = obj.Owner as VmModule;
			if (vmModule.StrModuleName.Contains("DataRecordModule") && !obj.Name.Contains("ModuStatus") && !obj.Name.Contains("ModuRunTime"))
			{
				byte[] value = ((IUserBytesData)vmModule.Params)["QueryDataCount#" + obj.Name];
				int num = BitConverter.ToInt32(value, 0);
				if (num > 100000)
				{
					HikMessageBox.Show("Lang_ParamErr", "Lang_CacheDataLimits", MessageIcons.Error, isTranslate: true);
					continue;
				}
				if (num == 0)
				{
					HikMessageBox.Show("Lang_ParamErr", "Lang_CacheDataNull", MessageIcons.Error, isTranslate: true);
					continue;
				}
				if (showItem.ValueType == "int" || showItem.ValueType == "float")
				{
					lock (lockObj)
					{
						float[] array2 = showItem.RowDatas.ToArray();
						if (num <= _displayNum)
						{
							string key = "QueryDataAll#" + obj.Name;
							byte[] src = ((IUserBytesData)vmModule.Params)[key];
							float[] source3 = bytesToFloat(src, showItem.ValueType);
							array2 = source3.Skip(1).ToArray();
							showItem.RowDatas = array2.ToList();
						}
						else
						{
							string key2 = "QueryData#" + obj.Name + "#" + (num - _displayNum + 1) + "#" + num;
							byte[] src2 = ((IUserBytesData)vmModule.Params)[key2];
							float[] source4 = bytesToFloat(src2, showItem.ValueType);
							array2 = source4.Skip(1).ToArray();
							showItem.RowDatas = array2.ToList();
						}
						float num2 = array2[array2.Length - 1];
						showItem.CurValue = num2.ToString("0.00");
						showItem.MaxValue = array2.Max().ToString("0.00");
						showItem.MinValue = array2.Min().ToString("0.00");
						showItem.AverageValue = ((array2.Count() == 0) ? "0.0" : array2.Average().ToString("0.00"));
						showItem.Range = (array2.Max() - array2.Min()).ToString("0.00");
						double average = double.Parse(showItem.AverageValue);
						double num3 = array2.Select((float val) => ((double)val - average) * ((double)val - average)).Sum();
						showItem.StandardDeviation = Math.Sqrt(num3 / (double)array2.Count()).ToString("0.00");
					}
				}
			}
			Task.Run(() =>
			{
				obj.Owner.SubscribeCount++;
				WeakEventManager<IVmIO, EventArgs>.RemoveHandler(obj, "ValueChanged", VmIO_OnGetAllData);
				WeakEventManager<IVmIO, EventArgs>.AddHandler(obj, "ValueChanged", VmIO_OnGetAllData);
			});
		}
	}

	public void InitShowItems()
	{
		try
		{
			ShowItems = ((!string.IsNullOrEmpty(BindingPath)) ? XElement.Parse(BindingPath.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<StatisticalItem>>() : new ExpandableCollection<StatisticalItem>());
		}
		catch (Exception)
		{
			ShowItems = new ExpandableCollection<StatisticalItem>();
		}
		if (ShowItems == null)
		{
			ShowItems = new ExpandableCollection<StatisticalItem>();
		}
	}

	public float[] bytesToFloat(byte[] src, string type)
	{
		float[] array = new float[src.Length / 4];
		for (int i = 0; i < array.Length; i++)
		{
			if (type.Equals("int"))
			{
				array[i] = BitConverter.ToInt32(src, i * 4);
			}
			else if (i == 0)
			{
				array[i] = BitConverter.ToInt32(src, i * 4);
			}
			else
			{
				array[i] = BitConverter.ToSingle(src, i * 4);
			}
		}
		return array;
	}

	public string ConvertToKey(string value)
	{
		string[] array = value.Split(',');
		List<string> list = new List<string>();
		string text = string.Empty;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text2.Contains("当前值") || text2.Contains("Current Value"))
			{
				list.Add("Lang_CurValue");
			}
			else if (text2.Contains("最大值") || text2.Contains("Maximum"))
			{
				list.Add("Lang_Maximum");
			}
			else if (text2.Contains("最小值") || text2.Contains("Minimum"))
			{
				list.Add("Lang_Minimum");
			}
			else if (text2.Contains("平均值") || text2.Contains("Average"))
			{
				list.Add("Lang_Average");
			}
			else if (text2.Contains("极差") || text2.Contains("Range"))
			{
				list.Add("Lang_Range");
			}
			else if (text2.Contains("标准差") || text2.Contains("StandardDeviation"))
			{
				list.Add("Lang_StandardDeviation");
			}
		}
		foreach (string item in list)
		{
			text = text + item + ",";
		}
		return text;
	}

	public string ReconvertToValue(string key)
	{
		string[] array = key.Split(',');
		List<string> list = new List<string>();
		string text = string.Empty;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text2.Contains("Lang_CurValue"))
			{
				list.Add(AppLocalizationService.GetLang("Lang_CurValue"));
			}
			else if (text2.Contains("Lang_Maximum"))
			{
				list.Add(AppLocalizationService.GetLang("Lang_Maximum"));
			}
			else if (text2.Contains("Lang_Minimum"))
			{
				list.Add(AppLocalizationService.GetLang("Lang_Minimum"));
			}
			else if (text2.Contains("Lang_Average"))
			{
				list.Add(AppLocalizationService.GetLang("Lang_Average"));
			}
			else if (text2.Contains("Lang_Range"))
			{
				list.Add(AppLocalizationService.GetLang("Lang_Range"));
			}
			else if (text2.Contains("Lang_StandardDeviation"))
			{
				list.Add(AppLocalizationService.GetLang("Lang_StandardDeviation"));
			}
		}
		foreach (string item in list)
		{
			text = text + item + ",";
		}
		return text;
	}

	public void UpdateInfo(StatisticalItem item, string value)
	{
		lock (lockObj)
		{
			item.CurValue = double.Parse(value).ToString("0.00");
			item.MaxValue = item.RowDatas.Max().ToString("0.00");
			item.MinValue = item.RowDatas.Min().ToString("0.00");
			item.AverageValue = ((Enumerable.Count(item.RowDatas) == 0) ? "0.0" : item.RowDatas.Average().ToString("0.00"));
			item.Range = (item.RowDatas.Max() - item.RowDatas.Min()).ToString("0.00");
			double average = item.RowDatas.Average();
			double num = item.RowDatas.Select((float val) => ((double)val - average) * ((double)val - average)).Sum();
			item.StandardDeviation = Math.Sqrt(num / (double)Enumerable.Count(item.RowDatas)).ToString("0.00");
		}
	}

	public void TransToNum()
	{
		switch (DisplayNumSelect)
		{
		case DisplayNum.num200:
			_displayNum = 200;
			break;
		case DisplayNum.num500:
			_displayNum = 500;
			break;
		case DisplayNum.num1000:
			_displayNum = 1000;
			break;
		}
	}

	public void ShowClomunHeader(string str)
	{
		if (str.Contains("当前值") || str.Contains("Current Value"))
		{
			curValue.Visibility = Visibility.Visible;
		}
		if (str.Contains("最大值") || str.Contains("Maximum"))
		{
			maxValue.Visibility = Visibility.Visible;
		}
		if (str.Contains("最小值") || str.Contains("Minimum"))
		{
			minValue.Visibility = Visibility.Visible;
		}
		if (str.Contains("平均值") || str.Contains("Average"))
		{
			averageValue.Visibility = Visibility.Visible;
		}
		if (str.Contains("极差") || str.Contains("Range"))
		{
			range.Visibility = Visibility.Visible;
		}
		if (str.Contains("标准差") || str.Contains("StandardDeviation"))
		{
			standardDeviation.Visibility = Visibility.Visible;
		}
	}

	public void InitShowColumn()
	{
		curValue.Visibility = Visibility.Collapsed;
		maxValue.Visibility = Visibility.Collapsed;
		minValue.Visibility = Visibility.Collapsed;
		averageValue.Visibility = Visibility.Collapsed;
		range.Visibility = Visibility.Collapsed;
		standardDeviation.Visibility = Visibility.Collapsed;
	}

	private void GetGlobalVarParamUnit(StatisticalItem item)
	{
		try
		{
			if (item == null || string.IsNullOrWhiteSpace(item.BindPath) || !item.BindPath.Contains(GlobalVariableModuleKey) || string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				return;
			}
			string[] array = item.BindPath.Split('.');
			if (array == null || array.Length != 2)
			{
				return;
			}
			string value = string.Empty;
			value = GrobalVariableHelper.GetArray2StringGloabalVar(DataSourceHelper.RemoveExternParentheses(array[1]));
			string[] array2 = value.Split(';');
			if (array2.Count() <= item.Index)
			{
				LogHelper.frontedLog.Error(item.VarName + AppLocalizationService.GetLang("Lang_IndexOverrun"));
				return;
			}
			value = array2[item.Index];
			item.RowDatas.Add(float.Parse(value));
			Dispatcher.Invoke(() =>
			{
				UpdateInfo(item, value);
			});
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private void GetLoackVarParamUnit(StatisticalItem item, IVmModule localVarModule, string varName)
	{
		if (item == null || localVarModule == null || string.IsNullOrWhiteSpace(varName))
		{
			return;
		}
		string value = string.Empty;
		try
		{
			value = GrobalVariableHelper.GetArray2StringLocalVar(localVarModule, varName);
			string[] array = value.Split(';');
			if (array.Count() <= item.Index)
			{
				LogHelper.frontedLog.Error(item.VarName + AppLocalizationService.GetLang("Lang_IndexOverrun"));
				return;
			}
			value = array[item.Index];
			item.RowDatas.Add(float.Parse(value));
			Dispatcher.Invoke(() =>
			{
				UpdateInfo(item, value);
			});
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		DeInit();
	}

	private void DeInit()
	{
		WeakEventManager<FrontendWindowData, EventArgs>.RemoveHandler(FrontendWindowData.Instance, "InitDesignerSurfaceEndEvnetChangedCallBack", Instance_InitDesignerSurfaceEndEvnetChangedCallBack);
		if (ShowItems != null)
		{
			RemoveShowItemsSources();
			ShowItems.Dispose();
			ShowItems = null;
		}
	}

	private void RemoveShowItemsSources()
	{
		if (IsDesignMode || ShowItems == null)
		{
			return;
		}
		foreach (StatisticalItem showItem in ShowItems)
		{
			if (showItem == null)
			{
				continue;
			}
			StatisticalItem statisItem = showItem;
			if (statisItem == null || string.IsNullOrWhiteSpace(statisItem.BindPath))
			{
				continue;
			}
			string bindPath = statisItem.BindPath;
			if (bindPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				if (VmSolution.Instance?[bindPath] is IVmIO source)
				{
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(source, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					FrontendWindowData.Instance.CloseGlobaleVarReport();
				}
				continue;
			}
			string[] array = bindPath.Split('.');
			if (array == null || array.Length < 2)
			{
				break;
			}
			string arg = array[array.Length - 1];
			string localVariableModuleFullName = bindPath.Replace($".{arg}", "");
			IVmModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
			if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
			{
				if (VmSolution.Instance?[statisItem.BindPath] is IVmIO source2)
				{
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(source2, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					FrontendWindowData.Instance.CloseLocalVarReport(loaclVariableFromFullNamePath);
				}
				continue;
			}
			Task.Run(() =>
			{
				if (VmSolution.Instance?[statisItem.BindPath] is IVmIO { Owner: not null } vmIO)
				{
					if (vmIO.Owner.SubscribeCount > 0)
					{
						vmIO.Owner.SubscribeCount--;
					}
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", VmIO_OnGetAllData);
				}
			});
		}
	}

	public override void CleanBindingInfo()
	{
		if (!IsDesignMode || ShowItems == null)
		{
			return;
		}
		foreach (StatisticalItem showItem in ShowItems)
		{
			if (!string.IsNullOrWhiteSpace(showItem.BindPath))
			{
				showItem.BindPath = null;
			}
		}
		BindingPath = ShowItems.ToXml(omitXmlDeclaration: true).String2Base64();
		SetValueToXaml("BindingPath", BindingPath);
	}

	private void GlobaleVarDynamicVmIO_ValueChanged(object sender, EventArgs args)
	{
		if (sender == null)
		{
			return;
		}
		IVmFullPath vmIO = sender as IVmFullPath;
		if (vmIO == null || string.IsNullOrWhiteSpace(vmIO.FullPath) || ShowItems == null)
		{
			return;
		}
		IEnumerable<StatisticalItem> needShowItems = ShowItems.Where((StatisticalItem w) => w.BindPath == vmIO.FullPath || w.BindPath == vmIO.FullPath.Replace("(", "").Replace(")", ""));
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
		string value = string.Empty;
		Task.Run(() =>
		{
			try
			{
				value = GetAllGlobaleVarDynamicVmIOValue(varItem.ValueArray, varItem.Type);
				string[] arrayValue = value.Split(';');
				Dispatcher.BeginInvoke((Action)(() =>
				{
					foreach (StatisticalItem item in needShowItems)
					{
						if (arrayValue.Count() <= item.Index)
						{
							LogHelper.frontedLog.Error(item.VarName + AppLocalizationService.GetLang("Lang_IndexOverrun"));
							break;
						}
						value = arrayValue[item.Index];
						item.RowDatas.Add(float.Parse(value));
						while (Enumerable.Count(item.RowDatas) > _displayNum)
						{
							List<float> rowDatas = item.RowDatas;
							rowDatas.RemoveAt(0);
							item.RowDatas = rowDatas;
						}
						UpdateInfo(item, value);
					}
				}));
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
		});
	}

	private void VmIO_OnGetAllData(object sender, EventArgs e)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			if (sender != null)
			{
				IVmFullPath vmIO = sender as IVmFullPath;
				if (vmIO != null && !string.IsNullOrWhiteSpace(vmIO.FullPath) && ShowItems != null)
				{
					IEnumerable<StatisticalItem> enumerable = ShowItems.Where((StatisticalItem w) => w.BindPath == vmIO.FullPath || w.BindPath == vmIO.FullPath.Replace("(", "").Replace(")", ""));
					if (enumerable != null && enumerable.Count() != 0)
					{
						string text = string.Empty;
						foreach (StatisticalItem item in enumerable)
						{
							if (e is ValueEventArgs e2)
							{
								if (e2.Value == null || string.IsNullOrWhiteSpace(e2.ValueType) || e2.ValueType != item.ValueType)
								{
									break;
								}
								if ((item.ValueType == "int" || item.ValueType == "float") && e2.Value is Array array)
								{
									if (array == null || array.Length == 0)
									{
										break;
									}
									int index = item.Index;
									if (array.Length <= index || array.GetValue(index) == null)
									{
										LogHelper.frontedLog.Error(item.VarName + AppLocalizationService.GetLang("Lang_IndexOverrun"));
										break;
									}
									text = array.GetValue(index).ToString();
								}
							}
							VmModule root = (sender as VmIO).Root;
							item.RowDatas.Add(float.Parse(text));
							while (Enumerable.Count(item.RowDatas) > _displayNum)
							{
								List<float> rowDatas = item.RowDatas;
								rowDatas.RemoveAt(0);
								item.RowDatas = rowDatas;
							}
							if (Enumerable.Count(item.RowDatas) != 0)
							{
								UpdateInfo(item, text);
							}
						}
					}
				}
			}
		}));
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
