using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml.Linq;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.Variable;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.FrontendUI.Design.Utility;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Wpf;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Utility;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("饼图", "Chart", IndexGroup = 5)]
[ShowInGroupGrid("BindingPath", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "BindingPath", PropertyNameA = "BindingPathUndo", DisplayNameA = "BindingPath", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Title", DisplayNameA = "Title", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleTextColor", DisplayNameA = "Lang_TitleBarContent", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleColor", DisplayNameA = "Lang_TitleBar", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ShowTitleBar", DisplayNameA = "Lang_DisplayTileBar", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ControlBackground", DisplayNameA = "Lang_Background", SortNumberA = 4)]
public partial class PieControl : BaseControl, IComponentConnector
{
	public class LegendItem : INotifyPropertyChanged, INotifyPropertyChanging
	{
		private const int MaxLen = 255;

		public string _valueType = "int";

		public string strOldName = "";

		private string _varName = "var0";

		private string _colorValue = "#FFF0F8FF";

		private int _index = 0;

		private string _bindPath;

		public string[] ValueTypeSources => new string[2] { "int", "float" };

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
					BindPath = null;
					Index = 0;
					_valueType = value;
					OnPropertyChanged("ValueType");
				}
			}
		}

		public string VarName
		{
			get
			{
				return _varName;
			}
			set
			{
				if (_varName == null || !(_varName == value))
				{
					if (string.IsNullOrEmpty(value))
					{
						SevMessageBox.Show("Lang_ParamNameErr", "Lang_PmValueEptErr", MessageIcons.Error, isTranslate: true);
						OnPropertyChanged("VarName");
					}
					else if (value.Length > 255)
					{
						SevMessageBox.Show("Lang_ParamNameErr", "Lang_PmNameLong", MessageIcons.Error, isTranslate: true);
						OnPropertyChanged("VarName");
					}
					else if (value.Contains('?') || value.Contains(';') || value.Contains('.') || value.Contains('/') || value.Contains('\\') || value.Contains('`') || value.Contains('{') || value.Contains('}') || value.Contains('[') || value.Contains(']') || value.Contains('<') || value.Contains('>') || value.Contains('(') || value.Contains(')'))
					{
						SevMessageBox.Show("Lang_SetCnfg", "Lang_Containsillegal", MessageIcons.Error, isTranslate: true);
						OnPropertyChanged("VarName");
					}
					else
					{
						strOldName = _varName;
						_varName = value;
						OnPropertyChanged("VarName");
					}
				}
			}
		}

		public string ColorValue
		{
			get
			{
				return _colorValue;
			}
			set
			{
				if (_colorValue != value)
				{
					_colorValue = value;
					OnPropertyChanged("ColorValue");
				}
			}
		}

		public int Index
		{
			get
			{
				return _index;
			}
			set
			{
				if (_index != value)
				{
					_index = value;
				}
				OnPropertyChanged("Index");
			}
		}

		public string BindPath
		{
			get
			{
				return _bindPath;
			}
			set
			{
				if (_bindPath != value)
				{
					_bindPath = value;
				}
				OnPropertyChanged("BindPath");
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public event PropertyChangingEventHandler PropertyChanging;

		public virtual void OnPropertyChanged(string name)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
		}
	}

	private ExpandableCollection<LegendItem> _pieSource;

	private PlotView _plotView;

	private PlotModel _pieModel;

	private PieSeries _series;

	private Dictionary<ISevFullPath, double> _dicSliceVlaue = new Dictionary<ISevFullPath, double>();

	private bool _isInited = false;

	private Brush _titleColor = new SolidColorBrush(Color.FromRgb(89, 89, 89));

	private Brush _titleTextColor = new SolidColorBrush(Color.FromRgb(217, 217, 217));

	private Brush _controlBackground = new SolidColorBrush(Color.FromRgb(69, 69, 69));

	private bool _isInit;

	public static readonly DependencyProperty ShowTitleBarProperty = DependencyProperty.Register("ShowTitleBar", typeof(bool), typeof(PieControl), new PropertyMetadata(true));

	private string _title = AppLocalizationService.GetLang("饼图");

	private double _radius;

	private bool _isDataBinding;

	private string _BindingPathUndo;

	private CommonResource.Pattern _paramType;

	public static readonly DependencyProperty ParamTypeSourceProperty = DependencyProperty.Register("ParamTypeSource", typeof(object), typeof(PieControl), new PropertyMetadata(null, OnParamTypeSourceChanged));

	public static readonly DependencyProperty BindingPathSourceProperty = DependencyProperty.Register("BindingPathSource", typeof(object), typeof(PieControl), new PropertyMetadata(null, OnColumnsDataSourceChanged));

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

	public Brush ControlBackground
	{
		get
		{
			return _controlBackground;
		}
		set
		{
			_controlBackground = value;
			OnPropertyChanged("ControlBackground");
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

	public double Radius
	{
		get
		{
			return _radius;
		}
		set
		{
			_radius = value;
			OnPropertyChanged("Radius");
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

	[ShowInPropertyGrid("BindingPath", "BindingPath", false, true, null, 99, 99, true)]
	[CustomEditor(typeof(PieControlEditor))]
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

	public PlotModel PieModel
	{
		get
		{
			return _pieModel;
		}
		set
		{
			if (_pieModel != value)
			{
				_pieModel = value;
				OnPropertyChanged("PieModel");
			}
		}
	}

	public ExpandableCollection<LegendItem> PieSource
	{
		get
		{
			return _pieSource;
		}
		set
		{
			if (_pieSource != value)
			{
				_pieSource = value;
				OnPropertyChanged("PieSource");
			}
		}
	}

	public CommonResource.Pattern ParamType
	{
		get
		{
			return _paramType;
		}
		set
		{
			if (_paramType != value)
			{
				_paramType = value;
				OnPropertyChanged("ParamType");
			}
		}
	}

	public object ParamTypeSource
	{
		get
		{
			return GetValue(ParamTypeSourceProperty);
		}
		set
		{
			SetValue(ParamTypeSourceProperty, value);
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

	public PieControl()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		HidePropertyLstA.Add(new FilterProperty("Font", "Font", "Lang_Appearance"));
		_pieSource = new ExpandableCollection<LegendItem>();
		_plotView = new PlotView();
		PlotViewGrid.Children.Add((UIElement)(object)_plotView);
		((Control)(object)_plotView).Background = System.Windows.Media.Brushes.Transparent;
		_pieModel = new PlotModel();
		_series = new PieSeries();
		_pieModel.TextColor = getColorByUInt(4293322470u);
		_pieModel.DefaultFont = "微软雅黑";
		_pieModel.PlotMargins = new OxyThickness(5.0);
		_series.Stroke = getColorByUInt(2281701376u);
		_series.OutsideLabelFormat = "{1}: {2:0.0}%";
		_pieModel.Series.Add((Series)(object)_series);
		((PlotViewBase)_plotView).Model = PieModel;
		IsDataBinding = false;
		SetAutoStrechADefaultValue();
	}

	internal override void Instance_InitDesignerSurfaceEndEvnetChangedCallBack(object sender, EventArgs e)
	{
		base.Instance_InitDesignerSurfaceEndEvnetChangedCallBack(sender, e);
		if (!_isInited)
		{
			_isInited = true;
			Init();
		}
	}

	private static void OnParamTypeSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PieControl pieControl = (PieControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			pieControl._paramType = CommonResource.StringToPatternTypeConverts(newValue.ToString());
			pieControl.ValueType = ((pieControl._paramType == CommonResource.Pattern.intType) ? "int" : "float");
		}
		else
		{
			pieControl._paramType = CommonResource.Pattern.intType;
			pieControl.ValueType = "int";
		}
	}

	private static void OnColumnsDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PieControl pieControl = (PieControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			pieControl._isInit = false;
			pieControl.BindingPath = newValue.ToString();
			pieControl.OnLoaded();
		}
		else
		{
			pieControl.BindingPath = null;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (PieSource == null || PieSource.Count == 0)
		{
			InitPieSource();
		}
	}

	private void InitPieSource()
	{
		try
		{
			PieSource = ((!string.IsNullOrEmpty(BindingPath)) ? XElement.Parse(BindingPath.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<LegendItem>>() : new ExpandableCollection<LegendItem>());
		}
		catch (Exception)
		{
			PieSource = new ExpandableCollection<LegendItem>();
		}
		if (PieSource == null)
		{
			PieSource = new ExpandableCollection<LegendItem>();
		}
	}

	private void Init(bool isReset = false)
	{
		if (_isInit)
		{
			return;
		}
		IsDataBinding = false;
		_isInit = true;
		InitPieSource();
		if (ParamType == CommonResource.Pattern.floatType)
		{
			for (int i = 0; i < PieSource.Count; i++)
			{
				PieSource[i]._valueType = "float";
			}
			ParamType = CommonResource.Pattern.intType;
			SetValueToXaml("ParamType", ParamType);
		}
		_dicSliceVlaue.Clear();
		if (IsDesignMode)
		{
			return;
		}
		foreach (LegendItem item in PieSource)
		{
			if (string.IsNullOrWhiteSpace(item.BindPath))
			{
				continue;
			}
			if (item.BindPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				if (SevSolution.Instance?[item.BindPath] is ISevIO vmIO)
				{
					ISevFullPath key = vmIO as ISevFullPath;
					_dicSliceVlaue[key] = 0.0;
					WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
					WeakEventManager<ISevIO, EventArgs>.AddHandler(vmIO, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
					FrontendWindowData.Instance.OpenGlobaleVarReport();
				}
				GetGlobalVarParamUnit(item);
				continue;
			}
			string bindPath = item.BindPath;
			string[] array = bindPath.Split('.');
			if (array == null || array.Length < 2)
			{
				break;
			}
			string text = array[array.Length - 1];
			string localVariableModuleFullName = bindPath.Replace($".{text}", "");
			ISevModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
			if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
			{
				if (SevSolution.Instance?[item.BindPath] is ISevIO vmIO2)
				{
					ISevFullPath key2 = vmIO2 as ISevFullPath;
					_dicSliceVlaue[key2] = 0.0;
					WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO2, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
					WeakEventManager<ISevIO, EventArgs>.AddHandler(vmIO2, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
					FrontendWindowData.Instance.OpenLocalVarReport(loaclVariableFromFullNamePath);
					GetLoackVarParamUnit(item, loaclVariableFromFullNamePath, text);
				}
				continue;
			}
			ISevIO obj = SevSolution.Instance?[item.BindPath] as ISevIO;
			if (obj == null || obj.Owner == null)
			{
				continue;
			}
			SevModule vmModule = obj.Owner as SevModule;
			ISevFullPath key3 = obj as ISevFullPath;
			_dicSliceVlaue[key3] = 0.0;
			if (vmModule.StrModuleName.Contains("DataRecordModule") && !obj.Name.Contains("ModuStatus") && !obj.Name.Contains("ModuRunTime"))
			{
				try
				{
					byte[] value = ((IUserBytesData)vmModule.Params)["QueryDataCount#" + obj.Name];
					int num = BitConverter.ToInt32(value, 0);
					if (num > 100000)
					{
						SevMessageBox.Show("Lang_ParamErr", "Lang_CacheDataLimits", MessageIcons.Error, isTranslate: true);
						continue;
					}
					if (num == 0)
					{
						SevMessageBox.Show("Lang_ParamErr", "Lang_CacheDataNull", MessageIcons.Error, isTranslate: true);
						continue;
					}
					string key4 = "QueryData#" + obj.Name + "#" + (num - 1) + "#" + num;
					byte[] src = ((IUserBytesData)vmModule.Params)[key4];
					if (item.ValueType == "int" || item.ValueType == "float")
					{
						float[] array2 = bytesToFloat(src, item.ValueType);
						float value2 = array2[array2.Length - 1];
						_dicSliceVlaue[key3] = System.Convert.ToDouble(value2);
						if (_dicSliceVlaue[key3] != 0.0)
						{
							IsDataBinding = true;
						}
					}
					UpdateValue();
				}
				catch (Exception message)
				{
					SevMessageBox.Show("Lang_ParamErr", "Lang_CacheDataErr", MessageIcons.Error, isTranslate: true);
					LogHelper.frontedLog.Error(message);
				}
			}
			Task.Run(() =>
			{
				obj.Owner.SubscribeCount++;
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(obj, "ValueChanged", SevIO_OnGetAllData);
				WeakEventManager<ISevIO, EventArgs>.AddHandler(obj, "ValueChanged", SevIO_OnGetAllData);
			});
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

	private void UpdateValue()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		_series.Slices.Clear();
		if (PieSource == null)
		{
			return;
		}
		foreach (LegendItem item in PieSource)
		{
			if (!string.IsNullOrWhiteSpace(item.BindPath))
			{
				ISevIO vmIO = SevSolution.Instance?[item.BindPath] as ISevIO;
				ISevFullPath key = vmIO as ISevFullPath;
				if (_dicSliceVlaue.TryGetValue(key, out var value))
				{
					string value2 = item.ColorValue.Substring(1);
					_series.Slices.Add(new PieSlice(item.VarName, value)
					{
						IsExploded = true,
						Fill = getColorByString(value2)
					});
				}
			}
		}
		PieModel.InvalidatePlot(true);
	}

	private OxyColor getColorByUInt(uint value)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		uint num = (value >> 24) & 0xFF;
		uint num2 = (value >> 16) & 0xFF;
		uint num3 = (value >> 8) & 0xFF;
		uint num4 = value & 0xFF;
		return OxyColor.FromArgb((byte)num, (byte)num2, (byte)num3, (byte)num4);
	}

	private OxyColor getColorByString(string value)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (value.Length < 6 || value.Length > 8 || value.Length == 7)
		{
			return OxyColor.FromArgb((byte)0, (byte)0, (byte)0, (byte)0);
		}
		byte b = byte.Parse(value.Substring(0, 2), NumberStyles.HexNumber);
		byte b2 = byte.Parse(value.Substring(2, 2), NumberStyles.HexNumber);
		byte b3 = byte.Parse(value.Substring(4, 2), NumberStyles.HexNumber);
		byte b4 = byte.Parse(value.Substring(6, 2), NumberStyles.HexNumber);
		return OxyColor.FromArgb(b, b2, b3, b4);
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		DeInit();
	}

	private void DeInit()
	{
		if (PieSource != null)
		{
			RemoveLinesListSources();
			PieSource.Dispose();
			PieSource = null;
		}
	}

	private void RemoveLinesListSources()
	{
		if (IsDesignMode || PieSource == null)
		{
			return;
		}
		foreach (LegendItem item in PieSource)
		{
			if (item == null)
			{
				continue;
			}
			LegendItem legendItem = item;
			if (legendItem == null)
			{
				continue;
			}
			string tempBindingPath = legendItem.BindPath;
			if (string.IsNullOrWhiteSpace(tempBindingPath))
			{
				continue;
			}
			if (legendItem.BindPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				if (SevSolution.Instance?[tempBindingPath] is ISevIO source)
				{
					WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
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
			ISevModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
			if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
			{
				if (SevSolution.Instance?[tempBindingPath] is ISevIO source2)
				{
					WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source2, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
					FrontendWindowData.Instance.CloseLocalVarReport(loaclVariableFromFullNamePath);
				}
				continue;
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
	}

	private void GetGlobalVarParamUnit(LegendItem item)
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
			string empty = string.Empty;
			empty = GrobalVariableHelper.GetArray2StringGloabalVar(DataSourceHelper.RemoveExternParentheses(array[1]));
			string[] array2 = empty.Split(';');
			ISevIO vmIO = SevSolution.Instance?[item.BindPath] as ISevIO;
			ISevFullPath key = vmIO as ISevFullPath;
			if (array2.Count() <= item.Index)
			{
				LogHelper.frontedLog.Error(item.VarName + AppLocalizationService.GetLang("Lang_IndexOverrun"));
				return;
			}
			_dicSliceVlaue[key] = System.Convert.ToDouble(array2[item.Index]);
			if (_dicSliceVlaue[key] != 0.0)
			{
				IsDataBinding = true;
			}
			UpdateValue();
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private void GetLoackVarParamUnit(LegendItem item, ISevModule localVarModule, string varName)
	{
		if (item == null || localVarModule == null || string.IsNullOrWhiteSpace(varName))
		{
			return;
		}
		string empty = string.Empty;
		try
		{
			empty = GrobalVariableHelper.GetArray2StringLocalVar(localVarModule, varName);
			string[] array = empty.Split(';');
			ISevIO vmIO = SevSolution.Instance?[item.BindPath] as ISevIO;
			ISevFullPath key = vmIO as ISevFullPath;
			if (array.Count() <= item.Index)
			{
				LogHelper.frontedLog.Error(item.VarName + AppLocalizationService.GetLang("Lang_IndexOverrun"));
				return;
			}
			_dicSliceVlaue[key] = System.Convert.ToDouble(array[item.Index]);
			if (_dicSliceVlaue[key] != 0.0)
			{
				IsDataBinding = true;
			}
			UpdateValue();
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	public override void CleanBindingInfo()
	{
		if (!IsDesignMode || PieSource == null)
		{
			return;
		}
		foreach (LegendItem item in PieSource)
		{
			if (!string.IsNullOrWhiteSpace(item.BindPath))
			{
				item.BindPath = null;
			}
		}
		BindingPath = PieSource.ToXml(omitXmlDeclaration: true).String2Base64();
		SetValueToXaml("BindingPath", BindingPath);
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		OnPropertyChanged("Size");
		if (IsDesignMode)
		{
			SizeChangeHelper.SizeChanged(this, Size);
		}
		Radius = initStyle.RenderSize.Height;
	}

	private void GlobaleVarDynamicSevIO_ValueChanged(object sender, EventArgs args)
	{
		if (sender == null)
		{
			return;
		}
		ISevFullPath vmIO = sender as ISevFullPath;
		if (vmIO == null || string.IsNullOrWhiteSpace(vmIO.FullPath) || PieSource == null)
		{
			return;
		}
		IEnumerable<LegendItem> needShowItems = PieSource.Where((LegendItem w) => w.BindPath == vmIO.FullPath || w.BindPath == vmIO.FullPath.Replace("(", "").Replace(")", ""));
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
				SevModule root = (sender as SevIO).Root;
				value = GetAllGlobaleVarDynamicSevIOValue(varItem.ValueArray, varItem.Type);
				string[] arrayValue = value.Split(';');
				Dispatcher.BeginInvoke((Action)(() =>
				{
					foreach (LegendItem item in needShowItems)
					{
						if (arrayValue.Count() <= item.Index)
						{
							LogHelper.frontedLog.Error(item.VarName + AppLocalizationService.GetLang("Lang_IndexOverrun"));
							return;
						}
						if (_dicSliceVlaue.TryGetValue(vmIO, out var _))
						{
							_dicSliceVlaue[vmIO] = System.Convert.ToDouble(arrayValue[item.Index]);
							IsDataBinding = true;
						}
					}
					UpdateValue();
				}));
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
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
		if (vmIO == null || string.IsNullOrWhiteSpace(vmIO.FullPath) || PieSource == null)
		{
			return;
		}
		IEnumerable<LegendItem> enumerable = PieSource.Where((LegendItem w) => w.BindPath == vmIO.FullPath || w.BindPath == vmIO.FullPath.Replace("(", "").Replace(")", ""));
		if (enumerable == null || enumerable.Count() == 0)
		{
			return;
		}
		string value = string.Empty;
		foreach (LegendItem item in enumerable)
		{
			if (e is ValueEventArgs e2)
			{
				if (e2.Value == null || string.IsNullOrWhiteSpace(e2.ValueType) || e2.ValueType != item.ValueType)
				{
					return;
				}
				if ((item.ValueType == "int" || item.ValueType == "float") && e2.Value is Array array)
				{
					if (array == null || array.Length == 0)
					{
						return;
					}
					int index = item.Index;
					if (array.Length <= index || array.GetValue(index) == null)
					{
						LogHelper.frontedLog.Error(item.VarName + AppLocalizationService.GetLang("Lang_IndexOverrun"));
						return;
					}
					value = array.GetValue(index).ToString();
				}
			}
			SevModule root = (sender as SevIO).Root;
			if (_dicSliceVlaue.TryGetValue(vmIO, out var _))
			{
				_dicSliceVlaue[vmIO] = System.Convert.ToDouble(value);
				IsDataBinding = true;
			}
		}
		UpdateValue();
	}

	private void barGrid_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		Radius = initStyle.RenderSize.Height;
	}

}
