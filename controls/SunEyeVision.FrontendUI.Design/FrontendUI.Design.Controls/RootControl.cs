using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;
using PropertyGridHelpers.UIEditors;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class RootControl : Grid, IXamlObjectOwner, IControlContainer, IAutoStretchBehavior, IAutoName, IControlMethodEnable, IShowPropertyFilter, IPanelRoot, IDisposable, IFirstSelectedContent, ICleanBindingInfo
{
	private bool _bInit = true;

	private bool? _isDesignMode;

	private bool _bShowOutLineBorder = true;

	private DesignItem _designItem;

	private string _strHideRowsInfo = "";

	private string _strHideColsInfo = "";

	private int _nRowSpan = 1;

	private int _nColSpan = 1;

	public static readonly DependencyProperty SizeProperty;

	public static readonly DependencyProperty HeaderBrushProperty;

	private const double epsilon = 1E-08;

	private SetPropertyBehavior _bhObjA;

	private bool _bIsHaveInnerBorder = true;

	private bool _bAutoStrech = true;

	private Dictionary<int, double> _rowHeightDic = new Dictionary<int, double>();

	private Dictionary<int, double> _colWidthDic = new Dictionary<int, double>();

	private bool disposedValue = false;

	private int index = 1;

	public bool ShowOutLineBorder
	{
		get
		{
			return _bShowOutLineBorder;
		}
		set
		{
			_bShowOutLineBorder = value;
		}
	}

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
				return _designItem;
			}
			return _designItem;
		}
	}

	[XMALIgnore]
	public FrameType FrameTypeA
	{
		get
		{
			int nCols = Math.Max(ColumnDefinitions.Count, 1);
			int nRows = Math.Max(RowDefinitions.Count, 1);
			return FrameTypeHelper.ConvertGridLayoutInfoToType(nCols, nRows);
		}
		set
		{
		}
	}

	[CustomEditor(typeof(GridSelectedRowUIEditor))]
	[ShowInPropertyGrid("隐藏行", "Lang_Appearance", false, true, null, 99, 99, true)]
	public string HideRowsInfoA
	{
		get
		{
			return _strHideRowsInfo;
		}
		set
		{
			if (value == null || !(_strHideRowsInfo != value))
			{
				return;
			}
			_strHideRowsInfo = value;
			if (_isDesignMode == true)
			{
				XamlObject xamlObject = XamlObject;
				if (xamlObject != null)
				{
					xamlObject.XmlElement?.SetAttribute("HideRowsInfoA", string.Empty, _strHideRowsInfo);
				}
			}
		}
	}

	[CustomEditor(typeof(GridSelectedColUIEditor))]
	[ShowInPropertyGrid("隐藏列", "Lang_Appearance", false, true, null, 99, 99, true)]
	public string HideColsInfoA
	{
		get
		{
			return _strHideColsInfo;
		}
		set
		{
			if (value == null || !(_strHideColsInfo != value))
			{
				return;
			}
			_strHideColsInfo = value;
			if (_isDesignMode == true)
			{
				XamlObject xamlObject = XamlObject;
				if (xamlObject != null)
				{
					xamlObject.XmlElement?.SetAttribute("HideColsInfoA", string.Empty, _strHideColsInfo);
				}
			}
		}
	}

	[ShowInPropertyGrid("占用行数", "Layout", false, true, null, 99, 99, true)]
	public int RowSpan
	{
		get
		{
			return _nRowSpan;
		}
		set
		{
			if (_nRowSpan != value)
			{
				bool? isDesignMode = _isDesignMode;
				bool flag = true;
				if ((isDesignMode == true == flag && isDesignMode.HasValue && BhObjA.SetRowSpan(value)) || _isDesignMode == false)
				{
					_nRowSpan = value;
				}
			}
		}
	}

	[ShowInPropertyGrid("占用列数", "Layout", false, true, null, 99, 99, true)]
	public int ColumnSpan
	{
		get
		{
			return _nColSpan;
		}
		set
		{
			if (_nColSpan != value)
			{
				bool? isDesignMode = _isDesignMode;
				bool flag = true;
				if ((isDesignMode == true == flag && isDesignMode.HasValue && BhObjA.SetColSpan(value)) || _isDesignMode == false)
				{
					_nColSpan = value;
				}
			}
		}
	}

	public XamlObject XamlObject { get; set; }

	public bool IsDesignMode => _isDesignMode.HasValue && _isDesignMode.Value;

	[ShowInPropertyGrid("Lang_Type", "Lang_Identity", true, true, null, 99, 99, true)]
	public string Type => this.GetContorlType();

	[ShowInPropertyGrid("Size", "Layout", false, true, null, 99, 99, true)]
	[ReadOnlyCondition(typeof(GridSizeReadOnlyCondition))]
	public Size Size
	{
		get
		{
			return (Size)GetValue(SizeProperty);
		}
		set
		{
			SetValue(SizeProperty, value);
		}
	}

	public Brush HeaderBrush
	{
		get
		{
			return (Brush)GetValue(HeaderBrushProperty);
		}
		set
		{
			SetValue(HeaderBrushProperty, value);
		}
	}

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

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

	[ShowInPropertyGrid("显示内边框", "Lang_Appearance", false, true, null, 99, 99, true)]
	public bool IsHaveInnerBorder
	{
		get
		{
			return _bIsHaveInnerBorder;
		}
		set
		{
			_bIsHaveInnerBorder = value;
		}
	}

	[ShowInPropertyGrid("RunParam_AutoFill", "Layout", false, true, null, 99, 99, true)]
	public bool AutoStrechA
	{
		get
		{
			return _bAutoStrech;
		}
		set
		{
			if (_bAutoStrech != value)
			{
				_bAutoStrech = value;
				initPropertyFilters();
				if (_bAutoStrech)
				{
					AutoStrech(-1, -1);
				}
				else
				{
					CancelAutoStrech();
				}
			}
		}
	}

	private static string ChildInterface => ResourceBinding.FindResoure("Lang_ChildInterface");

	static RootControl()
	{
		SizeProperty = DependencyProperty.Register("Size", typeof(Size), typeof(RootControl), new PropertyMetadata(new Size(0.0, 0.0), SizePropertyChanged));
		HeaderBrushProperty = DependencyProperty.Register("HeaderBrush", typeof(Brush), typeof(RootControl), new PropertyMetadata(null));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(RootControl));
	}

	public RootControl()
	{
		_bhObjA = new SetPropertyBehavior((IXamlObjectOwner)(object)this);
		Loaded += (object s, RoutedEventArgs e) =>
		{
			_isDesignMode = this.IsInDesignMode();
			if (_isDesignMode == false)
			{
				hideRowsAndCols();
			}
			if (_bInit && _isDesignMode == true)
			{
				ShowPropertyLstA.Add(new FilterProperty("Background", "Background", "Lang_Appearance"));
				ShowPropertyLstA.Add(new FilterProperty("Margin", "Margin", "Layout"));
				initPropertyFilters();
				_bInit = false;
			}
		};
	}

	private static void SizePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SizeChangeHelper.SizeChanged(d, (Size)e.NewValue);
	}

	public static void SelectGridBorder(Root root, Border gridborder)
	{
		if (gridborder != null)
		{
			gridborder.Background = new SolidColorBrush(Color.FromArgb(16, 247, 105, 0));
			Panel.SetZIndex(gridborder, 1);
		}
	}

	public static void SelectGridBorder(Border gridborder)
	{
		if (gridborder != null)
		{
			gridborder.Background = new SolidColorBrush(Color.FromArgb(16, 247, 105, 0));
			Panel.SetZIndex(gridborder, 1);
		}
	}

	public static void CancelSelectGridBorder(Root root, Border gridborder)
	{
		if (gridborder != null)
		{
			gridborder.Background = Brushes.Transparent;
			Panel.SetZIndex(gridborder, -1);
		}
	}

	public static void CancelSelectGridBorder(Border gridborder)
	{
		if (gridborder != null)
		{
			gridborder.Background = Brushes.Transparent;
			Panel.SetZIndex(gridborder, -1);
		}
	}

	protected virtual void initPropertyFilters()
	{
		string[] array = null;
		if (DesignItemA == null)
		{
			return;
		}
		if (DesignItemA.Parent == null)
		{
			array = new string[3] { "AutoStrechA", "RowSpan", "ColumnSpan" };
		}
		if (array != null)
		{
			HidePropertyLstA.Clear();
			string[] array2 = array;
			foreach (string strProperty in array2)
			{
				HidePropertyLstA.Add(new FilterProperty(strProperty, "", ""));
			}
		}
		CustomInitPropertyFilters();
		DesignItem designItemA = DesignItemA;
		object obj;
		if (designItemA == null)
		{
			obj = null;
		}
		else
		{
			ServiceContainer services = designItemA.Services;
			obj = ((services != null) ? services.GetService(typeof(SunEyeVision.PropertyGrid.Controls.PropertyGrid)) : null);
		}
		if (obj is SunEyeVision.PropertyGrid.Controls.PropertyGrid propertyGrid && propertyGrid.SelectedObject == this)
		{
			propertyGrid.Refresh();
		}
	}

	protected virtual void CustomInitPropertyFilters()
	{
	}

	protected void NormalInitPropertyFilters()
	{
		HidePropertyLstA.Add(new FilterProperty("AutoStrechA", "", ""));
		HidePropertyLstA.Add(new FilterProperty("Size", "", ""));
		HidePropertyLstA.Add(new FilterProperty("Type", "", ""));
		HidePropertyLstA.Add(new FilterProperty("Margin", "", ""));
		HidePropertyLstA.Add(new FilterProperty("ColumnSpan", "", ""));
		HidePropertyLstA.Add(new FilterProperty("RowSpan", "", ""));
		HidePropertyLstA.Add(new FilterProperty("HideRowsInfoA", "", ""));
		HidePropertyLstA.Add(new FilterProperty("HideColsInfoA", "", ""));
		HidePropertyLstA.Add(new FilterProperty("IsHaveInnerBorder", "", ""));
	}

	internal List<object> GetAllChildrenUIElementList(object uIElement)
	{
		List<object> list = new List<object>();
		if (uIElement is IFitSize && uIElement is System.Windows.Controls.GroupBox)
		{
			list.Add(uIElement);
			if ((uIElement as System.Windows.Controls.GroupBox).Content is Grid)
			{
				foreach (object child in ((uIElement as System.Windows.Controls.GroupBox).Content as Grid).Children)
				{
					list.AddRange(GetAllChildrenUIElementList(child));
				}
			}
		}
		else if (uIElement is IFitSize && uIElement is TabControl)
		{
			list.Add(uIElement);
			TabControl tabControl = uIElement as TabControl;
			foreach (object item in (IEnumerable)tabControl.Items)
			{
				if (!(item is TabItem tabItem) || tabItem == null || tabItem.Content == null || !(tabItem.Content is Grid grid))
				{
					continue;
				}
				foreach (object child2 in grid.Children)
				{
					list.AddRange(GetAllChildrenUIElementList(child2));
				}
			}
		}
		else
		{
			list.Add(uIElement);
		}
		return list;
	}

	internal List<object> GetAllUIElementList()
	{
		List<object> list = new List<object>();
		foreach (object child in Children)
		{
			list.AddRange(GetAllChildrenUIElementList(child));
		}
		return list;
	}

	internal void DisposeControl()
	{
		List<object> allUIElementList = GetAllUIElementList();
		int count = allUIElementList.Count;
		if (count <= 0)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			object obj = allUIElementList[i];
			if (obj is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		allUIElementList.Clear();
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		base.OnMouseDown(e);
		Keyboard.ClearFocus();
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		Size = sizeInfo.NewSize;
		if (this.IsInDesignMode() && XamlObject != null)
		{
			XamlObject.XmlElement.SetAttribute("Size", string.Empty, Size.ToString());
		}
	}

	public int GetColumnIndex(double x)
	{
		if (ColumnDefinitions.Count == 0)
		{
			return 0;
		}
		for (int i = 1; i < ColumnDefinitions.Count; i++)
		{
			if (x < ColumnDefinitions[i].Offset - 1E-08)
			{
				return i - 1;
			}
		}
		return ColumnDefinitions.Count - 1;
	}

	public int GetRowIndex(double y)
	{
		if (RowDefinitions.Count == 0)
		{
			return 0;
		}
		for (int i = 1; i < RowDefinitions.Count; i++)
		{
			if (y < RowDefinitions[i].Offset - 1E-08)
			{
				return i - 1;
			}
		}
		return RowDefinitions.Count - 1;
	}

	public List<string> GetRowsList()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < RowDefinitions.Count; i++)
		{
			list.Add("R" + i);
		}
		return list;
	}

	public List<string> GetColsList()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < ColumnDefinitions.Count; i++)
		{
			list.Add("C" + i);
		}
		return list;
	}

	public void AutoStrech(int nColSpan, int nRowSpan)
	{
		BhObjA?.AutoStrech(nColSpan, nRowSpan);
		RowSpan = nRowSpan;
		ColumnSpan = nColSpan;
	}

	public void CancelAutoStrech()
	{
		BhObjA?.CancelAutoStrech();
	}

	bool IControlMethodEnable.IsMethodEnable()
	{
		return RowDefinitions.Count > 0 || ColumnDefinitions.Count > 0;
	}

	[ShowInDesignerAsDataSource("行显隐")]
	public void ShowOrHideRow(int nRowIndex)
	{
		if (RowDefinitions.Count > nRowIndex && nRowIndex >= 0)
		{
			if (RowDefinitions[nRowIndex].Height.Value == 0.0)
			{
				ShowRow(nRowIndex);
			}
			else
			{
				HideRow(nRowIndex);
			}
		}
	}

	[ShowInDesignerAsDataSource("列显隐")]
	public void ShowOrHideCol(int nColIndex)
	{
		if (ColumnDefinitions.Count > nColIndex && nColIndex >= 0)
		{
			if (ColumnDefinitions[nColIndex].Width.Value == 0.0)
			{
				ShowCol(nColIndex);
			}
			else
			{
				HideCol(nColIndex);
			}
		}
	}

	[ShowInDesignerAsDataSource("显示行")]
	public void ShowRow(int nRowIndex)
	{
		if (RowDefinitions.Count > nRowIndex && nRowIndex >= 0 && RowDefinitions[nRowIndex].Height.Value == 0.0 && _rowHeightDic.ContainsKey(nRowIndex))
		{
			RowDefinitions[nRowIndex].Height = new GridLength(_rowHeightDic[nRowIndex], GridUnitType.Star);
		}
	}

	[ShowInDesignerAsDataSource("隐藏行")]
	public void HideRow(int nRowIndex)
	{
		if (RowDefinitions.Count > nRowIndex && nRowIndex >= 0)
		{
			if (RowDefinitions[nRowIndex].Height.Value != 0.0)
			{
				_rowHeightDic[nRowIndex] = RowDefinitions[nRowIndex].Height.Value;
			}
			RowDefinitions[nRowIndex].Height = new GridLength(0.0);
		}
	}

	[ShowInDesignerAsDataSource("显示列")]
	public void ShowCol(int nColIndex)
	{
		if (ColumnDefinitions.Count > nColIndex && nColIndex >= 0 && ColumnDefinitions[nColIndex].Width.Value == 0.0 && _colWidthDic.ContainsKey(nColIndex))
		{
			ColumnDefinitions[nColIndex].Width = new GridLength(_colWidthDic[nColIndex], GridUnitType.Star);
		}
	}

	[ShowInDesignerAsDataSource("隐藏列")]
	public void HideCol(int nColIndex)
	{
		if (ColumnDefinitions.Count > nColIndex && nColIndex >= 0)
		{
			if (ColumnDefinitions[nColIndex].Width.Value != 0.0)
			{
				_colWidthDic[nColIndex] = ColumnDefinitions[nColIndex].Width.Value;
			}
			ColumnDefinitions[nColIndex].Width = new GridLength(0.0);
		}
	}

	private void hideRowsAndCols()
	{
		hideRows();
		hideCols();
	}

	private bool isNum(string strValue)
	{
		string pattern = "^-?\\d+$";
		return Regex.IsMatch(strValue, pattern);
	}

	private void hideRows()
	{
		if (string.IsNullOrEmpty(HideRowsInfoA))
		{
			return;
		}
		string[] array = HideRowsInfoA.Split(',');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = text.Substring(1);
			if (isNum(text2))
			{
				int nRowIndex = System.Convert.ToInt32(text2);
				HideRow(nRowIndex);
			}
		}
	}

	private void hideCols()
	{
		if (string.IsNullOrEmpty(HideColsInfoA))
		{
			return;
		}
		string[] array = HideColsInfoA.Split(',');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = text.Substring(1);
			if (isNum(text2))
			{
				int nColIndex = System.Convert.ToInt32(text2);
				HideCol(nColIndex);
			}
		}
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposedValue)
		{
			if (disposing)
			{
				DisposeControl();
			}
			disposedValue = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	internal string GenrateSubWindowName()
	{
		string text = $"{ChildInterface}{index}";
		if (ExistSubWindow(text))
		{
			index++;
			return GenrateSubWindowName();
		}
		index++;
		return text;
	}

	internal bool ExistSubWindow(string name)
	{
		return Children.OfType<SubWindow>().Any((SubWindow p) => p.Text == name);
	}

	object IFirstSelectedContent.GetFirstSelectedContent(DesignItem item)
	{
		return GetFirstChild<SubRoot>(item);
	}

	internal static T GetFirstChild<T>(DesignItem designItem)
	{
		if (designItem != null)
		{
			if (designItem.Component is T result)
			{
				return result;
			}
			DesignItemProperty val;
			if ((val = ((IEnumerable<DesignItemProperty>)designItem.Properties).FirstOrDefault((DesignItemProperty p) => p.Name == "Content" || p.Name == "Child")) != null)
			{
				DesignItem value = val.Value;
				if (((value != null) ? value.Component : null) is T result2)
				{
					return result2;
				}
				return GetFirstChild<T>(val.Value);
			}
			DesignItemProperty val2;
			if ((val2 = ((IEnumerable<DesignItemProperty>)designItem.Properties).FirstOrDefault((DesignItemProperty p) => p.Name == "Children" || p.Name == "Items")) != null)
			{
				using IEnumerator<DesignItem> enumerator = ((IEnumerable<DesignItem>)val2.CollectionElements).GetEnumerator();
				if (enumerator.MoveNext())
				{
					DesignItem current = enumerator.Current;
					return GetFirstChild<T>(current);
				}
			}
		}
		return default;
	}

	public virtual void CleanBindingInfo()
	{
		List<object> allUIElementList = GetAllUIElementList();
		foreach (object item in allUIElementList)
		{
			if (item is ICleanBindingInfo cleanBindingInfo)
			{
				cleanBindingInfo.CleanBindingInfo();
			}
		}
	}
}
