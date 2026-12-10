using System;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Controls;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.Xml;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Interfaces;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class ExpendChartControl : CustomControl, IDisposable, IDesignerCustomControl, IViewLayoutDataControl, ICopyable
{
	private TextLayoutDirType _layoutType;

	private string _viewLayoutDataInfo;

	private bool _bIsShowTitleBar = true;

	private string _viewLayoutDataGuid;

	private string _viewBoxConfig;

	private object _viewLayoutData;

	private IViewBox _viewBox = null;

	public bool IsCopyable { get; set; } = false;

	[XMALIgnore]
	[ShowInPropertyGrid("文本布局", "Layout", false, true, null, 99, 99, true)]
	public TextLayoutDirType LayoutType
	{
		get
		{
			return _layoutType;
		}
		set
		{
			_layoutType = value;
			if (this.IsInDesignMode())
			{
				PropertyInfo[] source = ViewLayoutData?.GetType().GetProperties();
				PropertyInfo propertyInfo = source.FirstOrDefault((PropertyInfo t) => t.Name == "LayoutType");
				if (propertyInfo != null)
				{
					propertyInfo.SetValue(ViewLayoutData, (int)LayoutType);
					ViewLayoutData = ViewLayoutData;
				}
			}
		}
	}

	public string ViewLayoutDataInfo
	{
		get
		{
			return _viewLayoutDataInfo;
		}
		set
		{
			_viewLayoutDataInfo = value;
		}
	}

	[ShowInPropertyGrid("显示标题栏", "Lang_Appearance", false, true, null, 99, 99, true)]
	public bool IsShowTitleBarA
	{
		get
		{
			return _bIsShowTitleBar;
		}
		set
		{
			if (_bIsShowTitleBar != value)
			{
				_bIsShowTitleBar = value;
				if (_viewLayoutData is IViewLayoutData viewLayoutData)
				{
					viewLayoutData.IsShowTitleBar = value;
				}
			}
		}
	}

	public string ViewLayoutDataGuid
	{
		get
		{
			return _viewLayoutDataGuid;
		}
		set
		{
			_viewLayoutDataGuid = value;
		}
	}

	[CustomEditor(typeof(ExpendChartViewConfigEditor))]
	[ShowInPropertyGrid("图表配置", "Lang_Appearance", false, true, null, 99, 99, true)]
	[XMALIgnore]
	public string ViewBoxConfig
	{
		get
		{
			return _viewBoxConfig;
		}
		set
		{
			_viewBoxConfig = value;
		}
	}

	[CustomEditor(typeof(ExpendChartViewDataSource))]
	[XMALIgnore]
	[ShowInPropertyGrid("数据源", "数据源", false, false, null, 99, 99, true)]
	public object ViewLayoutData
	{
		get
		{
			return _viewLayoutData;
		}
		set
		{
			(_viewLayoutData as IViewLayoutData)?.Dispose();
			_viewLayoutData = value;
			if (_viewBox != null)
			{
				_viewBox.DisposeA();
				if (_viewLayoutData is IViewLayoutData viewLayoutData)
				{
					viewLayoutData.IsShowTitleBar = IsShowTitleBarA;
				}
				bool bIsBindInsEvent = !this.IsInDesignMode();
				_viewBox.SetDataBindingA(_viewLayoutData as IViewLayoutData, bIsBindInsEvent);
			}
			if (!this.IsInDesignMode())
			{
				return;
			}
			if (!_bInit)
			{
				EVBLDuringUIDesignManager.Instance.AddDataToDic(_viewLayoutData as IViewLayoutData);
				DelEVBLDuringUIDesignManager.Instance.RemoveDataFromDic(_viewLayoutData as IViewLayoutData);
				IViewLayoutData vd = _viewLayoutData as IViewLayoutData;
				updateProductUI(vd);
			}
			if (XamlObject != null)
			{
				XamlObject.XmlElement.SetAttribute("ViewLayoutDataInfo", string.Empty, "");
				if (_viewLayoutData != null)
				{
					ViewLayoutDataGuid = (_viewLayoutData as IViewLayoutData).Guid;
					XamlObject.XmlElement.SetAttribute("ViewLayoutDataGuid", string.Empty, (_viewLayoutData as IViewLayoutData).Guid);
				}
			}
		}
	}

	[ShowInPropertyGrid("类型", "标识", true, true, null, 99, 99, true)]
	public new string Type => ViewBoxCR?.DisplayNameA;

	[XMALIgnore]
	public ClassReflection ViewBoxCR
	{
		get
		{
			if (_cr == null)
			{
				return SingletonBase<DesignerDataSourceHelper>.Instance.GetExpendViewBoxCRByDataPath(DataPathA);
			}
			return _cr;
		}
		set
		{
			if (_cr == value)
			{
				return;
			}
			_cr = value;
			Child = null;
			if (value == null)
			{
				return;
			}
			UserControl userControl = Activator.CreateInstance(value.TypeA) as UserControl;
			userControl.Margin = (this.IsInDesignMode() ? new Thickness(2.0) : new Thickness(1.0));
			Child = userControl;
			_viewBox?.DisposeA();
			_viewBox = userControl as IViewBox;
			IViewLayoutData viewLayoutData = null;
			if (!string.IsNullOrEmpty(ViewLayoutDataGuid))
			{
				IViewLayoutData dataByKey = EVBLDataManager.Instance.GetDataByKey(ViewLayoutDataGuid);
				if (dataByKey != null)
				{
					viewLayoutData = (this.IsInDesignMode() ? (dataByKey.Clone() as IViewLayoutData) : dataByKey);
				}
			}
			if (viewLayoutData == null)
			{
				viewLayoutData = SingletonBase<ExpendChartViewBoxTypeHelper>.Instance.CreateViewLayoutDataByViewBoxType(value.TypeA);
				if (this.IsInDesignMode() && viewLayoutData != null)
				{
					EVBLDataManager.Instance.AddDataToDic(viewLayoutData.Clone() as IViewLayoutData);
				}
			}
			ViewLayoutData = viewLayoutData;
		}
	}

	IViewLayoutData IViewLayoutDataControl.ViewLayoutData
	{
		get
		{
			return ViewLayoutData as IViewLayoutData;
		}
		set
		{
			ViewLayoutData = value;
		}
	}

	static ExpendChartControl()
	{
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(CustomControl));
	}

	public ExpendChartControl()
	{
		ShowPropertyLstA.Clear();
		ShowPropertyLstA.Add(new FilterProperty("Margin", "位置", "Lang_Appearance"));
		ShowPropertyLstA.Add(new FilterProperty("Size", "尺寸", "Lang_Appearance"));
		ShowPropertyLstA.Add(new FilterProperty("BorderThickness", "边框宽度", "Lang_Appearance"));
		ShowPropertyLstA.Add(new FilterProperty("BorderBrush", "边框颜色", "Lang_Appearance"));
		HidePropertyLstA.Add(new FilterProperty("ParameterA", "参数", "数据源"));
	}

	public ExpendChartControl(string strDataPath)
		: this()
	{
		DataPathA = strDataPath;
	}

	void IDesignerCustomControl.Dispose()
	{
		_viewBox?.DisposeA();
		(ViewLayoutData as IViewLayoutData)?.Dispose();
		ViewBoxCR = null;
	}

	void IDesignerCustomControl.IsVisibleChanged(bool bIsVisible)
	{
		if (this.IsInDesignMode())
		{
			if (bIsVisible)
			{
				((IDesignerCustomControl)this).Dispose();
				_bLoaded = false;
				ControlLoaded();
			}
			else
			{
				((IDesignerCustomControl)this).Dispose();
			}
		}
	}

	void IDesignerCustomControl.ShowInDesingerMode()
	{
	}

	private void updateProductUI(IViewLayoutData vd)
	{
		if (vd == null)
		{
			return;
		}
		string text = (vd as BaseNode)?.ToXmlStringWithHead(IsShort: true);
		bool flag = false;
		bool flag2 = true;
		IViewLayoutData viewLayoutData = null;
		foreach (IViewLayoutData value in EVBLDataManager.Instance.DataDicA.Values)
		{
			if (value.VB == null || value.VB == _viewBox || !(value.Guid == vd.Guid))
			{
				continue;
			}
			string text2 = (value as BaseNode)?.ToXmlStringWithHead(IsShort: true);
			flag2 = false;
			if (text != text2)
			{
				viewLayoutData = vd.Clone() as IViewLayoutData;
				IViewLayoutDataControl viewLayoutDataControl = CommonMethod.FindVisualParent<IViewLayoutDataControl>(value.VB as DependencyObject);
				if (viewLayoutDataControl != null)
				{
					viewLayoutDataControl.ViewLayoutData = viewLayoutData;
				}
				value.Dispose();
				flag = true;
				break;
			}
		}
		if (flag)
		{
			EVBLDataManager.Instance.UpdateDataToDic(viewLayoutData);
		}
		else if (flag2 && vd != null)
		{
			EVBLDataManager.Instance.UpdateDataToDic(vd.Clone() as IViewLayoutData);
		}
	}

	protected void initPropertyFilters()
	{
		HidePropertyLstA.Clear();
		HidePropertyLstA.Add(new FilterProperty("ParameterA", "参数", "数据源"));
		FilterProperty item = new FilterProperty("LayoutType", "文本布局", "Layout");
		HidePropertyLstA.Add(item);
		if (Child != null)
		{
			if (ViewLayoutData is IViewLayoutData { IsImageChart: not false })
			{
				HidePropertyLstA.Remove(item);
			}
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
	}

	public override void ControlLoaded()
	{
		if (!_bLoaded)
		{
			ViewBoxCR = SingletonBase<DesignerDataSourceHelper>.Instance.GetExpendViewBoxCRByDataPath(DataPathA);
			_bLoaded = true;
		}
		if (!this.IsInDesignMode())
		{
			return;
		}
		initPropertyFilters();
		if (XamlObject == null)
		{
			return;
		}
		XamlObject.CanBeContained = false;
		XamlObject.XmlElement.SetAttribute("DataPathA", string.Empty, DataPathA);
		if (ViewLayoutData == null)
		{
			return;
		}
		PropertyInfo[] properties = ViewLayoutData.GetType().GetProperties();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (propertyInfo.Name == "LayoutType")
			{
				object value = propertyInfo.GetValue(ViewLayoutData);
				if (value.ToString() == "1")
				{
					LayoutType = TextLayoutDirType.下;
				}
				else if (value.ToString() == "2")
				{
					LayoutType = TextLayoutDirType.右;
				}
				else if (value.ToString() == "3")
				{
					LayoutType = TextLayoutDirType.上;
				}
				else if (value.ToString() == "4")
				{
					LayoutType = TextLayoutDirType.左;
				}
			}
		}
	}

	public void OpenViewBoxConfig()
	{
		if (!((_viewBox as FrameworkElement)?.DataContext is IViewLayoutData viewLayoutData) || viewLayoutData.ToString() == "")
		{
			FwMessageBox.Show("提示", "请先配置图表数据源.");
			return;
		}
		_viewBox?.ShowConfigPannel();
		if (this.IsInDesignMode() && XamlObject != null && _viewLayoutData is IViewLayoutData)
		{
			IViewLayoutData vd = _viewLayoutData as IViewLayoutData;
			updateProductUI(vd);
		}
	}
}
