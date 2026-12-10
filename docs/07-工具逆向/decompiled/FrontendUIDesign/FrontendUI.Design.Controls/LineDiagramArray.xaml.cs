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

[ShowInDesignerAsDataSource("线图阵列", "Chart", IndexGroup = 2)]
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
public partial class LineDiagramArray : BaseControl, IComponentConnector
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

	private ExpandableCollection<LineGraphItem> _lineGraphList;

	private int n = 1;

	private int p = 1;

	private int maxN = 0;

	private int maxP = 0;

	private Dictionary<IVmFullPath, int> globalIODic = new Dictionary<IVmFullPath, int>();

	private Dictionary<IVmFullPath, int> normalIODic = new Dictionary<IVmFullPath, int>();

	private int _globalIOCounts = 0;

	private int _normalIOCounts = 0;

	private int _displayNum;

	private bool _isInited = false;

	private Brush _titleColor = new SolidColorBrush(Color.FromRgb(89, 89, 89));

	private Brush _titleTextColor = new SolidColorBrush(Color.FromRgb(217, 217, 217));

	private Brush _coordinateAxisColor = new SolidColorBrush(Color.FromRgb(191, 191, 191));

	private Brush _graphBackground = new SolidColorBrush(Color.FromRgb(69, 69, 69));

	public static readonly DependencyProperty ShowTitleBarProperty = DependencyProperty.Register("ShowTitleBar", typeof(bool), typeof(LineDiagramArray), new PropertyMetadata(true));

	private DisplayNum _DisplayNumSelect = DisplayNum.num200;

	private string _title = AppLocalizationService.GetLang("线图阵列");

	private bool _isDataBinding;

	private string _BindingPathUndo;

	public static readonly DependencyProperty BindingPathSourceProperty = DependencyProperty.Register("BindingPathSource", typeof(object), typeof(LineDiagramArray), new PropertyMetadata(null, OnColumnsDataSourceChanged));

	public static readonly DependencyProperty DisplayNumSelectSourceProperty = DependencyProperty.Register("DisplayNumSelectSource", typeof(object), typeof(LineDiagramArray), new PropertyMetadata(null, OnDisplayTypeSelectSourceChanged));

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

	public bool IsDataBinding
	{
		get
		{
			return _isDataBinding;
		}
		set
		{
			_isDataBinding = value;
			OnPropertyChanged("IsDataBinding");
		}
	}

	[CustomEditor(typeof(LineDiagramEditor))]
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

	public ExpandableCollection<LineGraphItem> LineGraphList
	{
		get
		{
			return _lineGraphList;
		}
		set
		{
			if (_lineGraphList != value)
			{
				_lineGraphList = value;
				OnPropertyChanged("LineGraphList");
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

	public LineDiagramArray()
	{
		InitializeComponent();
		HidePropertyLstA.Add(new FilterProperty("Font", "Font", "Lang_Appearance"));
		_lineGraphList = new ExpandableCollection<LineGraphItem>();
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
		LineDiagramArray lineDiagramArray = (LineDiagramArray)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			lineDiagramArray._isInit = false;
			lineDiagramArray.BindingPath = newValue.ToString();
			lineDiagramArray.OnLoaded();
		}
		else
		{
			lineDiagramArray.BindingPath = null;
		}
	}

	private static void OnDisplayTypeSelectSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LineDiagramArray lineDiagramArray = (LineDiagramArray)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			if (newValue.ToString().Equals("num200"))
			{
				lineDiagramArray.DisplayNumSelect = DisplayNum.num200;
			}
			else if (newValue.ToString().Equals("num500"))
			{
				lineDiagramArray.DisplayNumSelect = DisplayNum.num500;
			}
			else if (newValue.ToString().Equals("num1000"))
			{
				lineDiagramArray.DisplayNumSelect = DisplayNum.num1000;
			}
			else
			{
				lineDiagramArray.DisplayNumSelect = DisplayNum.num200;
			}
		}
		else
		{
			lineDiagramArray.DisplayNumSelect = DisplayNum.num200;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (LineGraphList == null || LineGraphList.Count == 0)
		{
			InitLineGraphList();
		}
	}

	private void Init()
	{
		if (_isInit)
		{
			return;
		}
		IsDataBinding = false;
		_isInit = true;
		InitLineGraphList();
		normalIODic.Clear();
		globalIODic.Clear();
		TransToNum();
		if (IsDesignMode)
		{
			return;
		}
		foreach (LineGraphItem lineGraph in LineGraphList)
		{
			lineGraph.WPlotPoints.Clear();
			if (string.IsNullOrWhiteSpace(lineGraph.BindPath))
			{
				continue;
			}
			if (lineGraph.BindPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				if (VmSolution.Instance?[lineGraph.BindPath] is IVmIO vmIO)
				{
					IVmFullPath key = vmIO as IVmFullPath;
					globalIODic[key] = 0;
					maxP = Math.Max(0, maxP);
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					WeakEventManager<IVmIO, EventArgs>.AddHandler(vmIO, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					GlobalIOCounts++;
					FrontendWindowData.Instance.OpenGlobaleVarReport();
				}
				GetGlobalVarParamUnit(lineGraph);
				continue;
			}
			string bindPath = lineGraph.BindPath;
			string[] array = bindPath.Split('.');
			if (array == null || array.Length < 2)
			{
				return;
			}
			string text = array[array.Length - 1];
			string localVariableModuleFullName = bindPath.Replace($".{text}", "");
			IVmModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
			if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
			{
				if (VmSolution.Instance?[lineGraph.BindPath] is IVmIO vmIO2)
				{
					IVmFullPath key2 = vmIO2 as IVmFullPath;
					globalIODic[key2] = 0;
					maxP = Math.Max(0, maxP);
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(vmIO2, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					WeakEventManager<IVmIO, EventArgs>.AddHandler(vmIO2, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					GlobalIOCounts++;
					FrontendWindowData.Instance.OpenLocalVarReport(loaclVariableFromFullNamePath);
					GetLoackVarParamUnit(lineGraph, loaclVariableFromFullNamePath, text);
				}
				continue;
			}
			IVmIO obj = VmSolution.Instance?[lineGraph.BindPath] as IVmIO;
			if (obj == null || obj.Owner == null)
			{
				continue;
			}
			IVmFullPath key3 = obj as IVmFullPath;
			normalIODic[key3] = 0;
			maxP = Math.Max(0, maxP);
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
				if (lineGraph.ValueType == "int" || lineGraph.ValueType == "float")
				{
					float[] array3;
					if (num <= _displayNum)
					{
						string key4 = "QueryDataAll#" + obj.Name;
						byte[] src = ((IUserBytesData)vmModule.Params)[key4];
						float[] array2 = bytesToFloat(src, lineGraph.ValueType);
						lock (array2)
						{
							array3 = array2.Skip(1).ToArray();
						}
						lineGraph.valueTemp = array3.ToList();
					}
					else
					{
						string key5 = "QueryData#" + obj.Name + "#" + (num - _displayNum + 1) + "#" + num;
						byte[] src2 = ((IUserBytesData)vmModule.Params)[key5];
						float[] array4 = bytesToFloat(src2, lineGraph.ValueType);
						lock (array4)
						{
							array3 = array4.Skip(1).ToArray();
						}
						lineGraph.valueTemp = array3.ToList();
					}
					for (int i = 0; i < array3.Length; i++)
					{
						WPlotPoint wPlotPoint = new WPlotPoint();
						wPlotPoint.x = i + 1;
						wPlotPoint.y = System.Convert.ToDouble(array3[i]);
						lineGraph.WPlotPoints.Add(wPlotPoint);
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
		DrawUpperAndLowerPoint();
	}

	private void DrawUpperAndLowerPoint()
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			if (LineGraphList == null)
			{
				return;
			}
			foreach (LineGraphItem lineGraph in LineGraphList)
			{
				WPlotPoint wPlotPoint = new WPlotPoint();
				if (lineGraph.WPlotPoints.Count > 0)
				{
					wPlotPoint.x = lineGraph.WPlotPoints[0].x;
					wPlotPoint.y = lineGraph.WPlotPoints[0].y;
					lineGraph.WPlotPoints.Add(wPlotPoint);
					lineGraph.WPlotPoints.Remove(wPlotPoint);
				}
				if (lineGraph.UpperAndLowerLimitsItem.UpperAndLowerEnable)
				{
					lineGraph.UpperWPlotPoints.Clear();
					lineGraph.LowerWPlotPoints.Clear();
					for (int i = 0; i < _displayNum; i++)
					{
						WPlotPoint item = new WPlotPoint
						{
							x = i + 1,
							y = lineGraph.UpperAndLowerLimitsItem.UpperValue
						};
						lineGraph.UpperWPlotPoints.Add(item);
						WPlotPoint item2 = new WPlotPoint
						{
							x = i + 1,
							y = lineGraph.UpperAndLowerLimitsItem.LowerValue
						};
						lineGraph.LowerWPlotPoints.Add(item2);
					}
				}
			}
		}));
	}

	public void InitLineGraphList()
	{
		try
		{
			LineGraphList = ((!string.IsNullOrEmpty(BindingPath)) ? XElement.Parse(BindingPath.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<LineGraphItem>>() : new ExpandableCollection<LineGraphItem>());
		}
		catch (Exception)
		{
			LineGraphList = new ExpandableCollection<LineGraphItem>();
		}
		if (LineGraphList == null)
		{
			LineGraphList = new ExpandableCollection<LineGraphItem>();
		}
		if (LineGraphList.Count != 0)
		{
			IsDataBinding = true;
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
				WPlotPoint item2 = new WPlotPoint
				{
					x = 1.0,
					y = System.Convert.ToDouble(value)
				};
				item.WPlotPoints.Add(item2);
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
				WPlotPoint item2 = new WPlotPoint
				{
					x = 1.0,
					y = System.Convert.ToDouble(value)
				};
				item.WPlotPoints.Add(item2);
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
		if (LineGraphList != null)
		{
			RemoveLinesListSources();
			LineGraphList.Dispose();
			LineGraphList = null;
		}
	}

	private void RemoveLinesListSources()
	{
		if (IsDesignMode || LineGraphList == null)
		{
			return;
		}
		foreach (LineGraphItem lineGraph in LineGraphList)
		{
			if (lineGraph == null)
			{
				continue;
			}
			LineGraphItem lineItem = lineGraph;
			if (lineItem == null)
			{
				continue;
			}
			string bindPath = lineItem.BindPath;
			if (string.IsNullOrWhiteSpace(bindPath))
			{
				continue;
			}
			if (bindPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				if (VmSolution.Instance?[bindPath] is IVmIO source)
				{
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(source, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					GlobalIOCounts--;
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
				if (VmSolution.Instance?[lineItem.BindPath] is IVmIO source2)
				{
					WeakEventManager<IVmIO, EventArgs>.RemoveHandler(source2, "ValueChanged", GlobaleVarDynamicVmIO_ValueChanged);
					GlobalIOCounts--;
					FrontendWindowData.Instance.CloseLocalVarReport(loaclVariableFromFullNamePath);
				}
				continue;
			}
			Task.Run(() =>
			{
				if (VmSolution.Instance?[lineItem.BindPath] is IVmIO { Owner: not null } vmIO)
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
		if (!IsDesignMode || LineGraphList == null)
		{
			return;
		}
		foreach (LineGraphItem lineGraph in LineGraphList)
		{
			if (!string.IsNullOrWhiteSpace(lineGraph.BindPath))
			{
				lineGraph.BindPath = null;
			}
		}
		BindingPath = LineGraphList.ToXml(omitXmlDeclaration: true).String2Base64();
		SetValueToXaml("BindingPath", BindingPath);
	}

	private void GlobaleVarDynamicVmIO_ValueChanged(object sender, EventArgs args)
	{
		if (sender == null)
		{
			return;
		}
		IVmFullPath vmIO = sender as IVmFullPath;
		if (vmIO == null || string.IsNullOrWhiteSpace(vmIO.FullPath) || LineGraphList == null)
		{
			return;
		}
		IEnumerable<LineGraphItem> needShowItems = LineGraphList.Where((LineGraphItem w) => w.BindPath == vmIO.FullPath || w.BindPath == vmIO.FullPath.Replace("(", "").Replace(")", ""));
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
			if (maxP < value2 + 1)
			{
				maxP = value2 + 1;
			}
		}
		p = maxP;
		Task.Run(() =>
		{
			try
			{
				value = GetAllGlobaleVarDynamicVmIOValue(varItem.ValueArray, varItem.Type);
				string[] arrayValue = value.Split(';');
				Dispatcher.BeginInvoke((Action)(() =>
				{
					foreach (LineGraphItem item3 in needShowItems)
					{
						double x = p;
						WPlotPoint wPlotPoint = new WPlotPoint();
						if (arrayValue.Count() <= item3.Index)
						{
							wPlotPoint.y = -1.0;
						}
						else
						{
							wPlotPoint.y = System.Convert.ToDouble(arrayValue[item3.Index]);
						}
						wPlotPoint.x = x;
						if (p > _displayNum)
						{
							item3.WPlotPoints.RemoveAt(0);
							if (item3.UpperAndLowerLimitsItem.UpperAndLowerEnable)
							{
								WPlotPoint item = new WPlotPoint
								{
									x = x,
									y = item3.UpperAndLowerLimitsItem.UpperValue
								};
								WPlotPoint item2 = new WPlotPoint
								{
									x = x,
									y = item3.UpperAndLowerLimitsItem.LowerValue
								};
								item3.UpperWPlotPoints.Add(item);
								item3.LowerWPlotPoints.Add(item2);
								item3.UpperWPlotPoints.RemoveAt(0);
								item3.LowerWPlotPoints.RemoveAt(0);
							}
						}
						item3.WPlotPoints.Add(wPlotPoint);
					}
					if (LineGraphList != null)
					{
						int num = Enumerable.Count(LineGraphList);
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
		if (vmIO == null || string.IsNullOrWhiteSpace(vmIO.FullPath) || LineGraphList == null)
		{
			return;
		}
		IEnumerable<LineGraphItem> enumerable = LineGraphList.Where((LineGraphItem w) => w.BindPath == vmIO.FullPath || w.BindPath == vmIO.FullPath.Replace("(", "").Replace(")", ""));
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
		string value2 = string.Empty;
		double num = n;
		foreach (LineGraphItem item in enumerable)
		{
			if (!(e is ValueEventArgs e2))
			{
				continue;
			}
			if (e2.Value == null)
			{
				break;
			}
			if (!(e2.ValueType == "int") && !(e2.ValueType == "float"))
			{
				continue;
			}
			if (e2.Value is Array array)
			{
				if (array == null || array.Length == 0)
				{
					break;
				}
				int index = item.Index;
				value2 = ((array.Length > index && array.GetValue(index) != null) ? array.GetValue(index).ToString() : "-1");
			}
			VmModule root = (sender as VmIO).Root;
			if (root.StrModuleName.Contains("DataRecordModule"))
			{
				int num2 = Enumerable.Count(item.valueTemp);
				double x = num2 + n;
				WPlotPoint wPlotPoint = new WPlotPoint();
				wPlotPoint.x = x;
				wPlotPoint.y = System.Convert.ToDouble(value2);
				if (num2 + n <= _displayNum)
				{
					item.WPlotPoints.Add(wPlotPoint);
					continue;
				}
				item.WPlotPoints.RemoveAt(0);
				item.WPlotPoints.Add(wPlotPoint);
				if (item.UpperAndLowerLimitsItem.UpperAndLowerEnable)
				{
					WPlotPoint wPlotPoint2 = new WPlotPoint();
					wPlotPoint2.x = x;
					wPlotPoint2.y = item.UpperAndLowerLimitsItem.UpperValue;
					WPlotPoint wPlotPoint3 = new WPlotPoint();
					wPlotPoint3.x = x;
					wPlotPoint3.y = item.UpperAndLowerLimitsItem.LowerValue;
					item.UpperWPlotPoints.Add(wPlotPoint2);
					item.LowerWPlotPoints.Add(wPlotPoint3);
					item.UpperWPlotPoints.RemoveAt(0);
					item.LowerWPlotPoints.RemoveAt(0);
				}
				continue;
			}
			WPlotPoint wPlotPoint4 = new WPlotPoint();
			wPlotPoint4.x = n;
			wPlotPoint4.y = System.Convert.ToDouble(value2);
			item.WPlotPoints.Add(wPlotPoint4);
			if (n > _displayNum)
			{
				item.WPlotPoints.RemoveAt(0);
				if (item.UpperAndLowerLimitsItem.UpperAndLowerEnable)
				{
					WPlotPoint wPlotPoint5 = new WPlotPoint();
					wPlotPoint5.x = n;
					wPlotPoint5.y = item.UpperAndLowerLimitsItem.UpperValue;
					WPlotPoint wPlotPoint6 = new WPlotPoint();
					wPlotPoint6.x = n;
					wPlotPoint6.y = item.UpperAndLowerLimitsItem.LowerValue;
					item.UpperWPlotPoints.Add(wPlotPoint5);
					item.LowerWPlotPoints.Add(wPlotPoint6);
					item.UpperWPlotPoints.RemoveAt(0);
					item.LowerWPlotPoints.RemoveAt(0);
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
