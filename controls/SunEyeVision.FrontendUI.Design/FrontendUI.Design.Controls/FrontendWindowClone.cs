using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.Tools.ValidateRule;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.AppData;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class FrontendWindowClone : WindowClone, IFirstSelectedContent, IShowPropertyFilter, IXamlObjectOwner
{
	public static readonly DependencyProperty TitleBarProperty;

	public static readonly DependencyProperty BottomBarProperty;

	public static readonly DependencyProperty TopBorderBrushProperty;

	public static readonly DependencyProperty VersionInfoProperty;

	private bool _isInitDesignerSurfaceEnd = false;

	public DependencyObject TitleBar
	{
		get
		{
			return (DependencyObject)((DependencyObject)this).GetValue(TitleBarProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TitleBarProperty, (object)value);
		}
	}

	public DependencyObject BottomBar
	{
		get
		{
			return (DependencyObject)((DependencyObject)this).GetValue(BottomBarProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BottomBarProperty, (object)value);
		}
	}

	public Brush TopBorderBrush
	{
		get
		{
			return (Brush)((DependencyObject)this).GetValue(TopBorderBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TopBorderBrushProperty, (object)value);
		}
	}

	public string VersionInfo
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(VersionInfoProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VersionInfoProperty, (object)value);
		}
	}

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

	public XamlObject XamlObject { get; set; }

	public FrontendWindowClone()
	{
		((DependencyObject)this).SetValue(ICSharpCode.WpfDesign.Extensions.Extension.DisabledExtensionsProperty, (object)string.Format("{0};{1}", "GridAdornerProvider", "TopLeftContainerDragHandle"));
		ShowPropertyLstA.Add(new FilterProperty("Width", "MergeBoxWidth", "Lang_Appearance", new MinMaxValidationRule(1.0, 16384.0)));
		ShowPropertyLstA.Add(new FilterProperty("Height", "MergeBoxHeight", "Lang_Appearance", new MinMaxValidationRule(1.0, 16384.0)));
		WeakEventManager<FrontendWindowData, EventArgs>.RemoveHandler(FrontendWindowData.Instance, "InitDesignerSurfaceEndEvnetChangedCallBack", Instance_InitDesignerSurfaceEndEvnetChangedCallBack);
		WeakEventManager<FrontendWindowData, EventArgs>.AddHandler(FrontendWindowData.Instance, "InitDesignerSurfaceEndEvnetChangedCallBack", Instance_InitDesignerSurfaceEndEvnetChangedCallBack);
	}

	~FrontendWindowClone()
	{
		try
		{
			WeakEventManager<FrontendWindowData, EventArgs>.RemoveHandler(FrontendWindowData.Instance, "InitDesignerSurfaceEndEvnetChangedCallBack", Instance_InitDesignerSurfaceEndEvnetChangedCallBack);
		}
		finally
		{
		}
	}

	static FrontendWindowClone()
	{
		TitleBarProperty = DependencyProperty.Register("TitleBar", typeof(DependencyObject), typeof(FrontendWindowClone), new PropertyMetadata(null));
		BottomBarProperty = DependencyProperty.Register("BottomBar", typeof(DependencyObject), typeof(FrontendWindowClone), new PropertyMetadata(null));
		TopBorderBrushProperty = DependencyProperty.Register("TopBorderBrush", typeof(Brush), typeof(FrontendWindowClone), new PropertyMetadata(null));
		VersionInfoProperty = DependencyProperty.Register("VersionInfo", typeof(string), typeof(FrontendWindowClone), new PropertyMetadata(""));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(FrontendWindowClone));
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		string name = e.Property.Name;
		if (!(name == "TitleBar"))
		{
			if (name == "TopBorderBrush")
			{
				TopBorderBrush = e.NewValue as Brush;
			}
		}
		else
		{
			TitleBar = e.NewValue as DependencyObject;
		}
	}

	private void Instance_InitDesignerSurfaceEndEvnetChangedCallBack(object sender, EventArgs e)
	{
		if (!_isInitDesignerSurfaceEnd)
		{
			_isInitDesignerSurfaceEnd = true;
			SetValueToXaml("VersionInfo", GetVersionInfo());
		}
	}

	private string GetVersionInfo()
	{
		string result = string.Empty;
		string versionInfo = AppDataFactory.Instance().VersionInfo;
		if (string.IsNullOrWhiteSpace(versionInfo))
		{
			return result;
		}
		string[] array = versionInfo.Split(' ');
		if (array != null && array.Length != 0)
		{
			result = array[0];
		}
		return result;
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

	internal static List<DesignItem> GetChildren<T>(DesignItem designItem, List<DesignItem> ls = null)
	{
		if (designItem != null)
		{
			if (ls == null)
			{
				ls = new List<DesignItem>();
			}
			if (designItem.Component is T)
			{
				ls.Add(designItem);
			}
			DesignItemProperty val;
			DesignItemProperty val2;
			if ((val = ((IEnumerable<DesignItemProperty>)designItem.Properties).FirstOrDefault((DesignItemProperty p) => p.Name == "Content" || p.Name == "Child")) != null)
			{
				DesignItem value = val.Value;
				if (((value != null) ? value.Component : null) is T)
				{
					ls.Add(val.Value);
				}
				else
				{
					GetChildren<T>(val.Value, ls);
				}
			}
			else if ((val2 = ((IEnumerable<DesignItemProperty>)designItem.Properties).FirstOrDefault((DesignItemProperty p) => p.Name == "Children" || p.Name == "Items")) != null)
			{
				foreach (DesignItem item in (IEnumerable<DesignItem>)val2.CollectionElements)
				{
					GetChildren<T>(item, ls);
				}
			}
			if (designItem.View is FrontendWindowClone)
			{
				DesignItem value2 = designItem.Properties.GetProperty(TitleBarProperty).Value;
				DesignItemProperty val3;
				if (value2.View is CustomTitleBar && (val3 = value2.Properties["Children"]) != null)
				{
					foreach (DesignItem item2 in (IEnumerable<DesignItem>)val3.CollectionElements)
					{
						GetChildren<T>(item2, ls);
					}
				}
			}
			if (designItem.View is DockControl { LeftBar: var leftBar } dockControl)
			{
				if (leftBar is T)
				{
					ls.Add(designItem.Properties.GetProperty(DockControl.LeftBarProperty).Value);
				}
				if (dockControl.RightBar is T)
				{
					ls.Add(designItem.Properties.GetProperty(DockControl.RightBarProperty).Value);
				}
			}
		}
		return ls;
	}

	protected void SetValueToXaml(string property, object value)
	{
		if (((FrameworkElement)(object)this).IsInDesignMode() && XamlObject != null)
		{
			if (value == null)
			{
				XamlObject.XmlElement.RemoveAttribute(property);
			}
			else
			{
				XamlObject.XmlElement.SetAttribute(property, string.Empty, value.ToString());
			}
		}
	}
}
