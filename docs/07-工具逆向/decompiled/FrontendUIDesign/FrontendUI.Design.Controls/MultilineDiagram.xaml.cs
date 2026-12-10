using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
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
using VM.Controls;
using VM.Core;
using VM.Utility;
using VMControls.BaseInterface;
using VMControls.Interface;
using WpfCustomPlot;

namespace FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("多数据线图", "Chart", IndexGroup = 3)]
[ShowInGroupGrid("BindingPath", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "BindingPath", PropertyNameA = "BindingPathUndo", DisplayNameA = "BindingPath", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Title", DisplayNameA = "Title", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleTextColor", DisplayNameA = "Lang_TitleBarContent", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleColor", DisplayNameA = "Lang_TitleBar", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ShowTitleBar", DisplayNameA = "Lang_DisplayTileBar", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "GraphBackground", DisplayNameA = "Lang_GraphBackground", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "CoordinateAxisColor", DisplayNameA = "Lang_CoordinateAxisColor", SortNumberA = 5)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "DisplayNumSelect", DisplayNameA = "Lang_DataofLastestRunTimes", SortNumberA = 6)]
public partial class MultilineDiagram : BaseControl, IComponentConnector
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

	private ExpandableCollection<LineGraphItem> _linesList;

	private int n = 1;

	private int p = 1;

	private int maxN = 0;

	private int maxP = 0;

	private Dictionary<IVmFullPath, int> globalIODic = new Dictionary<IVmFullPath, int>();

	private Dictionary<IVmFullPath, int> normalIODic = new Dictionary<IVmFullPath, int>();

	private int _globalIOCounts = 0;

	private int _normalIOCounts = 0;

	private const int ShowNum = 50;

	private Dictionary<int, WCPGraph> graphList = new Dictionary<int, WCPGraph>();

	private Dictionary<int, WCPGraph> ugraphList = new Dictionary<int, WCPGraph>();

	private Dictionary<int, WCPGraph> lgraphList = new Dictionary<int, WCPGraph>();

	private int _displayNum;

	private bool _isInit;

	private double maxY = 0.0;

	private double minY = 0.0;

	private bool _isInited = false;

	private Brush _titleColor = new SolidColorBrush(Color.FromRgb(89, 89, 89));

	private Brush _titleTextColor = new SolidColorBrush(Color.FromRgb(217, 217, 217));

	private Brush _coordinateAxisColor = new SolidColorBrush(Color.FromRgb(191, 191, 191));

	private Brush _graphBackground = new SolidColorBrush(Color.FromRgb(69, 69, 69));

	public static readonly DependencyProperty ShowTitleBarProperty = DependencyProperty.Register("ShowTitleBar", typeof(bool), typeof(MultilineDiagram), new PropertyMetadata(true));

	private DisplayNum _DisplayNumSelect = DisplayNum.num200;

	private string _title = AppLocalizationService.GetLang("多数据线图");

	private string _BindingPathUndo;

	public static readonly DependencyProperty BindingPathSourceProperty = DependencyProperty.Register("BindingPathSource", typeof(object), typeof(MultilineDiagram), new PropertyMetadata(null, OnColumnsDataSourceChanged));

	public static readonly DependencyProperty DisplayNumSelectSourceProperty = DependencyProperty.Register("DisplayNumSelectSource", typeof(object), typeof(MultilineDiagram), new PropertyMetadata(null, OnDisplayTypeSelectSourceChanged));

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

	public Brush CoordinateAxisColor
	{
		get
		{
			return _coordinateAxisColor;
		}
		set
		{
			_coordinateAxisColor = value;
			OnPropertyChanged("CoordinateAxisColor");
		}
	}

	public Brush GraphBackground
	{
		get
		{
			return _graphBackground;
		}
		set
		{
			_graphBackground = value;
			OnPropertyChanged("GraphBackground");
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
			_DisplayNumSelect = value;
			OnPropertyChanged("DisplayNumSelect");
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

	[CustomEditor(typeof(MultilineEditor))]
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

	public ExpandableCollection<LineGraphItem> LinesList
	{
		get
		{
			return _linesList;
		}
		set
		{
			if (_linesList != value)
			{
				_linesList = value;
				OnPropertyChanged("LinesList");
			}
		}
	}

	private int GlobalIOCounts
	{
		get
		{
			return _globalIOCounts;
		}
		set
		{
			if (_globalIOCounts != value)
			{
				_globalIOCounts = value;
			}
		}
	}

	private int NormalIOCounts
	{
		get
		{
			return _normalIOCounts;
		}
		set
		{
			if (_normalIOCounts != value)
			{
				_normalIOCounts = value;
			}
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

	public MultilineDiagram()
	{
		InitializeComponent();
		HidePropertyLstA.Add(new FilterProperty("Font", "Font", "Lang_Appearance"));
		_linesList = new ExpandableCollection<LineGraphItem>();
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

	private static void OnColumnsDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MultilineDiagram multilineDiagram = (MultilineDiagram)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			multilineDiagram._isInit = false;
			multilineDiagram.BindingPath = newValue.ToString();
			multilineDiagram.OnLoaded();
		}
		else
		{
			multilineDiagram.BindingPath = null;
		}
	}

	private static void OnDisplayTypeSelectSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MultilineDiagram multilineDiagram = (MultilineDiagram)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			if (newValue.ToString().Equals("num200"))
			{
				multilineDiagram.DisplayNumSelect = DisplayNum.num200;
			}
			else if (newValue.ToString().Equals("num500"))
			{
				multilineDiagram.DisplayNumSelect = DisplayNum.num500;
			}
			else if (newValue.ToString().Equals("num1000"))
			{
				multilineDiagram.DisplayNumSelect = DisplayNum.num1000;
			}
			else
			{
				multilineDiagram.DisplayNumSelect = DisplayNum.num200;
			}
		}
		else
		{
			multilineDiagram.DisplayNumSelect = DisplayNum.num200;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (LinesList == null || LinesList.Count == 0)
		{
			InitLineList();
		}
	}

	private void Init()
	{
		if (_isInit)
		{
			return;
		}
		_isInit = true;
		InitLineList();
		normalIODic.Clear();
		globalIODic.Clear();
		TransToNum();
		graphList.Clear();
		int num = 0;
		if (IsDesignMode)
		{
			return;
		}
		foreach (LineGraphItem lines in LinesList)
		{
			if (lines == null)
			{
				continue;
			}
			WCPGraph wCPGraph = WPlot.wCustomPolt.AddGraph();
			graphList.Add(num, wCPGraph);
			WCPGraph wCPGraph2 = WPlot.wCustomPolt.AddGraph();
			ugraphList.Add(num, wCPGraph2);
			WCPGraph wCPGraph3 = WPlot.wCustomPolt.AddGraph();
			lgraphList.Add(num, wCPGraph3);
			lines.IndexFlag = num;
			num++;
			if (string.IsNullOrWhiteSpace(lines.BindPath))
			{
				continue;
			}
			BrushConverter brushConverter = new BrushConverter();
			if (lines.UpperAndLowerLimitsItem.UpperAndLowerEnable)
			{
				Brush lineColor = (Brush)brushConverter.ConvertFromString(lines.UpperAndLowerLimitsItem.UpperColor);
				Brush lineColor2 = (Brush)brushConverter.ConvertFromString(lines.UpperAndLowerLimitsItem.LowerColor);
				wCPGraph2.SetLineColor(lineColor);
				wCPGraph3.SetLineColor(lineColor2);
				for (int i = 0; i < _displayNum; i++)
				{
					wCPGraph2.AddData(i + 1, lines.UpperAndLowerLimitsItem.UpperValue);
					wCPGraph3.AddData(i + 1, lines.UpperAndLowerLimitsItem.LowerValue);
				}
				if (lines.UpperAndLowerLimitsItem.UpperValue > maxY)
				{
					maxY = lines.UpperAndLowerLimitsItem.UpperValue;
				}
				WPlot.SetAxisRange_X(0.0, 50.0);
				WPlot.SetAxisRange_Y(minY * 2.0, maxY * 2.0);
				WPlot.Draw();
			}
			if (lines.BindPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				if (VmSolution.Instance?[lines.BindPath] is IVmIO vmIO)
				{
					IVmFullPath key = vmIO as IVmFullPath;
					globalIODic[key] = 0;
					maxP = Math.Max(0, maxP);
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					WeakEventManager<IVmIO, EventArgs>.AddHandler(vmIO, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					GlobalIOCounts++;
					FrontendWindowData.Instance.OpenGlobaleVarReport();
				}
				GetGlobalVarParamUnit(lines);
				continue;
			}
			string bindPath = lines.BindPath;
			string[] array = bindPath.Split('.');
			if (array == null || array.Length < 2)
			{
				break;
			}
			string text = array[array.Length - 1];
			string localVariableModuleFullName = bindPath.Replace($".{text}", "");
			IVmModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
			if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
			{
				if (VmSolution.Instance?[lines.BindPath] is IVmIO vmIO2)
				{
					IVmFullPath key2 = vmIO2 as IVmFullPath;
					globalIODic[key2] = 0;
					maxP = Math.Max(0, maxP);
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(vmIO2, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					WeakEventManager<IVmIO, EventArgs>.AddHandler(vmIO2, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					GlobalIOCounts++;
					FrontendWindowData.Instance.OpenLocalVarReport(loaclVariableFromFullNamePath);
					GetLoackVarParamUnit(lines, loaclVariableFromFullNamePath, text);
				}
				continue;
			}
			IVmIO obj = VmSolution.Instance?[lines.BindPath] as IVmIO;
			if (obj == null || obj.Owner == null)
			{
				continue;
			}
			IVmFullPath key3 = obj as IVmFullPath;
			normalIODic[key3] = 0;
			maxN = Math.Max(0, maxN);
			VmModule vmModule = obj.Owner as VmModule;
			if (vmModule.StrModuleName.Contains("DataRecordModule") && !obj.Name.Contains("ModuStatus") && !obj.Name.Contains("ModuRunTime"))
			{
				byte[] value = ((IUserBytesData)vmModule.Params)["QueryDataCount#" + obj.Name];
				int num2 = BitConverter.ToInt32(value, 0);
				if (num2 > 100000)
				{
					HikMessageBox.Show("Lang_ParamErr", "Lang_CacheDataLimits", MessageIcons.Error, isTranslate: true);
					continue;
				}
				if (num2 == 0)
				{
					HikMessageBox.Show("Lang_ParamErr", "Lang_CacheDataNull", MessageIcons.Error, isTranslate: true);
					continue;
				}
				if (lines.ValueType == "int" || lines.ValueType == "float")
				{
					float[] array3;
					if (num2 <= _displayNum)
					{
						string key4 = "QueryDataAll#" + obj.Name;
						byte[] src = ((IUserBytesData)vmModule.Params)[key4];
						float[] array2 = bytesToFloat(src, lines.ValueType);
						lock (array2)
						{
							array3 = array2.Skip(1).ToArray();
						}
						lines.valueTemp = array3.ToList();
					}
					else
					{
						string key5 = "QueryData#" + obj.Name + "#" + (num2 - _displayNum + 1) + "#" + num2;
						byte[] src2 = ((IUserBytesData)vmModule.Params)[key5];
						float[] array4 = bytesToFloat(src2, lines.ValueType);
						lock (array4)
						{
							array3 = array4.Skip(1).ToArray();
						}
						lines.valueTemp = array3.ToList();
					}
					for (int j = 0; j < array3.Length; j++)
					{
						Brush lineColor3 = (Brush)brushConverter.ConvertFromString(lines.ColorValue);
						wCPGraph.SetLineColor(lineColor3);
						double num3 = System.Convert.ToDouble(array3[j]);
						wCPGraph.AddData(j + 1, num3);
						if (j <= 50)
						{
							WPlot.SetAxisRange_X(0.0, 50.0);
						}
						if (j > 50)
						{
							WPlot.SetAxisRange_X(j - 50, j);
						}
						SetAxisRangeY(num3);
						WPlot.Draw();
					}
				}
			}
			Task.Run(() =>
			{
				obj.Owner.SubscribeCount++;
				WeakEventManager<IVmIO, EventArgs>.RemoveHandler(obj, "ValueChanged", VmIO_OnGetAllData);
				WeakEventManager<IVmIO, EventArgs>.AddHandler(obj, "ValueChanged", VmIO_OnGetAllData);
				int normalIOCounts = NormalIOCounts;
				NormalIOCounts = normalIOCounts + 1;
			});
		}
	}

	public void InitLineList()
	{
		try
		{
			LinesList = ((!string.IsNullOrEmpty(BindingPath)) ? XElement.Parse(BindingPath.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<LineGraphItem>>() : new ExpandableCollection<LineGraphItem>());
		}
		catch (Exception)
		{
			LinesList = new ExpandableCollection<LineGraphItem>();
		}
		if (LinesList == null)
		{
			LinesList = new ExpandableCollection<LineGraphItem>();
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

	public void SetAxisRangeY(double value)
	{
		if (value > maxY)
		{
			maxY = value;
			WPlot.SetAxisRange_Y(minY * 2.0, maxY * 2.0);
		}
		else if (value <= minY)
		{
			minY = value;
			if (minY == maxY)
			{
				WPlot.SetAxisRange_Y(minY * 2.0, 50.0);
			}
			else
			{
				WPlot.SetAxisRange_Y(minY * 2.0, maxY * 2.0);
			}
		}
	}

	private void GetGlobalVarParamUnit(LineGraphItem item)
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
			Dispatcher.Invoke(() =>
			{
				BrushConverter brushConverter = new BrushConverter();
				Brush pointColor = (Brush)brushConverter.ConvertFromString(item.ColorValue);
				graphList[item.IndexFlag].SetPointColor(pointColor);
				double num = System.Convert.ToDouble(value);
				graphList[item.IndexFlag].AddData(1.0, num);
				WPlot.SetAxisRange_X(0.0, 50.0);
				SetAxisRangeY(num);
				WPlot.Draw();
			});
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private void GetLoackVarParamUnit(LineGraphItem item, IVmModule localVarModule, string varName)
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
			Dispatcher.Invoke(() =>
			{
				BrushConverter brushConverter = new BrushConverter();
				Brush pointColor = (Brush)brushConverter.ConvertFromString(item.ColorValue);
				graphList[item.IndexFlag].SetPointColor(pointColor);
				double num = System.Convert.ToDouble(value);
				graphList[item.IndexFlag].AddData(1.0, num);
				WPlot.SetAxisRange_X(0.0, 50.0);
				SetAxisRangeY(num);
				WPlot.Draw();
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
		if (LinesList != null)
		{
			RemoveLinesListSources();
			LinesList.Dispose();
			LinesList = null;
		}
	}

	private void RemoveLinesListSources()
	{
		if (IsDesignMode || LinesList == null)
		{
			return;
		}
		foreach (LineGraphItem lines in LinesList)
		{
			if (lines == null)
			{
				continue;
			}
			LineGraphItem lineGraphItem = lines;
			if (lineGraphItem == null)
			{
				continue;
			}
			string tempBindingPath = lineGraphItem.BindPath;
			if (string.IsNullOrWhiteSpace(tempBindingPath))
			{
				continue;
			}
			if (tempBindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				if (VmSolution.Instance?[tempBindingPath] is IVmIO source)
				{
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(source, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					GlobalIOCounts--;
					FrontendWindowData.Instance.CloseGlobaleVarReport();
				}
				continue;
			}
			string[] array = tempBindingPath.Split('.');
			if (array == null || array.Length < 2)
			{
				break;
			}
			string arg = array[array.Length - 1];
			string localVariableModuleFullName = tempBindingPath.Replace($".{arg}", "");
			IVmModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
			if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
			{
				if (VmSolution.Instance?[tempBindingPath] is IVmIO source2)
				{
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(source2, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					GlobalIOCounts--;
					FrontendWindowData.Instance.CloseLocalVarReport(loaclVariableFromFullNamePath);
				}
				continue;
			}
			Task.Run(() =>
			{
				if (VmSolution.Instance?[tempBindingPath] is IVmIO { Owner: not null } vmIO)
				{
					if (vmIO.Owner.SubscribeCount > 0)
					{
						vmIO.Owner.SubscribeCount--;
					}
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", VmIO_OnGetAllData);
					int normalIOCounts = NormalIOCounts;
					NormalIOCounts = normalIOCounts - 1;
				}
			});
		}
	}

	public override void CleanBindingInfo()
	{
		if (!IsDesignMode || LinesList == null)
		{
			return;
		}
		foreach (LineGraphItem lines in LinesList)
		{
			if (!string.IsNullOrWhiteSpace(lines.BindPath))
			{
				lines.BindPath = null;
			}
		}
		BindingPath = LinesList.ToXml(omitXmlDeclaration: true).String2Base64();
		SetValueToXaml("BindingPath", BindingPath);
	}

	private void GlobaleVarDynamicVmIO_ValueChanged(object sender, EventArgs args)
	{
		if (sender == null)
		{
			return;
		}
		IVmFullPath vmIO = sender as IVmFullPath;
		if (vmIO == null || string.IsNullOrWhiteSpace(vmIO.FullPath) || LinesList == null)
		{
			return;
		}
		IEnumerable<LineGraphItem> needShowItems = LinesList.Where((LineGraphItem w) => w.BindPath == vmIO.FullPath || w.BindPath == vmIO.FullPath.Replace("(", "").Replace(")", ""));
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
		if (globalIODic.TryGetValue(vmIO, out var value2))
		{
			globalIODic[vmIO] = value2 + 1;
			maxP = Math.Max(value2 + 1, maxP);
		}
		p = maxP;
		Task.Run(() =>
		{
			try
			{
				value = GetAllGlobaleVarDynamicVmIOValue(varItem.ValueArray, varItem.Type);
				string[] arrayValue = value.Split(';');
				double counts = p;
				Dispatcher.BeginInvoke((Action)(() =>
				{
					foreach (LineGraphItem item in needShowItems)
					{
						BrushConverter brushConverter = new BrushConverter();
						Brush lineColor = (Brush)brushConverter.ConvertFromString(item.ColorValue);
						graphList[item.IndexFlag].SetLineColor(lineColor);
						double result = -1.0;
						if (arrayValue.Count() <= item.Index)
						{
							graphList[item.IndexFlag].AddData(counts, -1.0);
						}
						else
						{
							if (!double.TryParse(arrayValue[item.Index], out result))
							{
								result = -1.0;
							}
							graphList[item.IndexFlag].AddData(counts, result);
						}
						if (p <= 50)
						{
							WPlot.SetAxisRange_X(0.0, 50.0);
						}
						if (p > 50)
						{
							WPlot.SetAxisRange_X(p - 50, p);
						}
						SetAxisRangeY(result);
						if (p > _displayNum)
						{
							graphList[item.IndexFlag].RemoveData();
							if (item.UpperAndLowerLimitsItem.UpperAndLowerEnable)
							{
								ugraphList[item.IndexFlag].AddData(counts, item.UpperAndLowerLimitsItem.UpperValue);
								lgraphList[item.IndexFlag].AddData(counts, item.UpperAndLowerLimitsItem.LowerValue);
								ugraphList[item.IndexFlag].RemoveData();
								lgraphList[item.IndexFlag].RemoveData();
							}
						}
						WPlot.Draw();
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
		if (sender == null)
		{
			return;
		}
		IVmFullPath vmIO = sender as IVmFullPath;
		if (vmIO == null || string.IsNullOrWhiteSpace(vmIO.FullPath) || LinesList == null)
		{
			return;
		}
		IEnumerable<LineGraphItem> enumerable = LinesList.Where((LineGraphItem w) => w.BindPath == vmIO.FullPath || w.BindPath == vmIO.FullPath.Replace("(", "").Replace(")", ""));
		if (enumerable == null || enumerable.Count() == 0)
		{
			return;
		}
		if (normalIODic.TryGetValue(vmIO, out var value))
		{
			normalIODic[vmIO] = value + 1;
			if (maxN < value + 1)
			{
				maxN = value + 1;
			}
		}
		n = maxN;
		string result = string.Empty;
		double counts = n;
		foreach (LineGraphItem item in enumerable)
		{
			ValueEventArgs valueEventArgs;
			if ((valueEventArgs = e as ValueEventArgs) == null)
			{
				continue;
			}
			if (valueEventArgs.Value == null)
			{
				break;
			}
			if (!(valueEventArgs.ValueType == "int") && !(valueEventArgs.ValueType == "float"))
			{
				continue;
			}
			Dispatcher.BeginInvoke((Action)(() =>
			{
				if (valueEventArgs.Value is Array array)
				{
					if (array == null || array.Length == 0)
					{
						return;
					}
					int num = System.Convert.ToInt32(item.Index);
					if (array.Length <= num || array.GetValue(num) == null)
					{
						result = "-1";
					}
					else
					{
						result = array.GetValue(num).ToString();
					}
				}
				VmModule root = (sender as VmIO).Root;
				if (root.StrModuleName.Contains("DataRecordModule"))
				{
					int num2 = Enumerable.Count(item.valueTemp);
					double num3 = System.Convert.ToDouble(result);
					if ((double)num2 + counts <= (double)_displayNum)
					{
						graphList[item.IndexFlag].AddData((double)num2 + counts, num3);
					}
					else
					{
						graphList[item.IndexFlag].RemoveData();
						graphList[item.IndexFlag].AddData((double)num2 + counts, num3);
						if (item.UpperAndLowerLimitsItem.UpperAndLowerEnable)
						{
							ugraphList[item.IndexFlag].RemoveData();
							lgraphList[item.IndexFlag].RemoveData();
							ugraphList[item.IndexFlag].AddData((double)num2 + counts, item.UpperAndLowerLimitsItem.UpperValue);
							lgraphList[item.IndexFlag].AddData((double)num2 + counts, item.UpperAndLowerLimitsItem.LowerValue);
						}
					}
					if ((double)num2 + counts <= 50.0)
					{
						WPlot.SetAxisRange_X(0.0, 50.0);
					}
					if ((double)num2 + counts > 50.0)
					{
						WPlot.SetAxisRange_X((double)num2 + counts - 50.0, (double)num2 + counts);
					}
					SetAxisRangeY(num3);
					WPlot.Draw();
				}
				else
				{
					BrushConverter brushConverter = new BrushConverter();
					Brush lineColor = (Brush)brushConverter.ConvertFromString(item.ColorValue);
					graphList[item.IndexFlag].SetLineColor(lineColor);
					double num4 = System.Convert.ToDouble(result);
					graphList[item.IndexFlag].AddData(counts, num4);
					if (n <= 50)
					{
						WPlot.SetAxisRange_X(0.0, 50.0);
					}
					if (n > 50)
					{
						WPlot.SetAxisRange_X(n - 50, n);
					}
					SetAxisRangeY(num4);
					if (n > _displayNum)
					{
						graphList[item.IndexFlag].RemoveData();
						if (item.UpperAndLowerLimitsItem.UpperAndLowerEnable)
						{
							ugraphList[item.IndexFlag].AddData(counts, item.UpperAndLowerLimitsItem.UpperValue);
							lgraphList[item.IndexFlag].AddData(counts, item.UpperAndLowerLimitsItem.LowerValue);
							ugraphList[item.IndexFlag].RemoveData();
							lgraphList[item.IndexFlag].RemoveData();
						}
					}
					WPlot.Draw();
				}
			}));
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
