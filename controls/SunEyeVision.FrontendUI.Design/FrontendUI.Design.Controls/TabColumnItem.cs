using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Serialization;
using SunEyeVision.Frontend.Controls;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.Design.Controls;

[TypeConverter(typeof(ExpandableObjectConverter))]
public class TabColumnItem : TabItem, INotifyPropertyChanged, IFitSize, IDisposable, INotifyPropertyChanging, IXamlObjectOwner, IShowPropertyFilter
{
	public class ColumnArg : EventArgs
	{
		public object Value { get; private set; }

		public ColumnArg(object value)
		{
			Value = value;
		}
	}

	[XmlIgnore]
	private bool _mdispose;

	private string _tabItemname = Guid.NewGuid().ToString("N");

	public static readonly DependencyProperty FitSizeProperty;

	public static readonly DependencyProperty SizeProperty;

	private const int MaxLen = 28;

	private string _cname = Guid.NewGuid().ToString("N");

	private static readonly char[] InvalidChar;

	private const string NamePattern = "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$";

	public XamlObject XamlObject { get; set; }

	public DesignItem DesignItemA
	{
		get
		{
			if (XamlObject != null)
			{
				XamlDocument ownerDocument = XamlObject.OwnerDocument;
				object service = ownerDocument.ServiceProvider.GetService(typeof(IComponentService));
				IComponentService val = (IComponentService)((service is IComponentService) ? service : null);
				return val.GetDesignItem((object)this);
			}
			return null;
		}
	}

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

	[ShowInPropertyGrid("TabItemName", "Lang_Appearance", false, true, null, 99, 99, true)]
	[MaxLengthStringValidationRuleAttributes(1.0, 28.0, false, false, "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$")]
	public string TabItemName
	{
		get
		{
			return _tabItemname;
		}
		set
		{
			if (!(_tabItemname != value) || string.IsNullOrEmpty(value) || value.Length > 28)
			{
				return;
			}
			_tabItemname = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs(""));
			}
			if (XamlObject == null)
			{
				return;
			}
			XamlObject.XmlElement.SetAttribute("TabItemName", string.Empty, _tabItemname);
			if (DesignItemA != null)
			{
				DesignItemProperty val = DesignItemA.Properties[HeaderedContentControl.HeaderProperty];
				if (val != null)
				{
					val.SetValue((object)value);
				}
			}
		}
	}

	public bool FitSize
	{
		get
		{
			return (bool)GetValue(FitSizeProperty);
		}
		set
		{
			SetValue(FitSizeProperty, value);
		}
	}

	[ShowInPropertyGrid(CategoryNameA = "Lang_Identity", PropertyNameA = "Type", DisplayNameA = "Lang_Type", SortNumberA = 0, IsReadOnlyA = true)]
	public string Type => this.GetContorlType();

	[ShowInPropertyGrid("Size", "Layout", false, true, null, 99, 99, true)]
	[ReadOnlyCondition(typeof(SizeReadOnlyCondition))]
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

	public bool IsInDesignModeA => this.IsInDesignMode();

	[field: NonSerialized]
	public event PropertyChangedEventHandler PropertyChanged;

	[field: NonSerialized]
	public event PropertyChangingEventHandler PropertyChanging;

	[field: NonSerialized]
	public event EventHandler<ColumnArg> ValueChanged;

	static TabColumnItem()
	{
		FitSizeProperty = DependencyProperty.Register("FitSize", typeof(bool), typeof(TabColumnItem), new PropertyMetadata(true, FitSizePropertyChanged));
		SizeProperty = DependencyProperty.Register("Size", typeof(Size), typeof(TabColumnItem), new PropertyMetadata(new Size(0.0, 0.0), SizePropertyChanged));
		InvalidChar = new char[9] { '^', '(', ')', '.', '/', '[', ']', '{', '}' };
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(TabColumnItem));
	}

	public TabColumnItem()
	{
		ShowPropertyLstA.Add(new FilterProperty("Padding", "Margin", "Layout"));
	}

	public void Dispose()
	{
		Dispose(dispose: true);
		GC.SuppressFinalize(this);
	}

	~TabColumnItem()
	{
		Dispose(dispose: false);
	}

	private void Dispose(bool dispose)
	{
		if (!_mdispose)
		{
			_mdispose = true;
			this.RemoveEvents();
		}
	}

	public override string ToString()
	{
		return "";
	}

	private static void FitSizePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is TabColumnItem tabColumnItem && tabColumnItem.IsInDesignMode() && tabColumnItem.IsInDesignMode())
		{
			if ((bool)e.NewValue)
			{
				tabColumnItem.DisablePropertyGridProperty("Size");
			}
			else
			{
				tabColumnItem.EnalbePropertyGridProperty("Size");
			}
		}
	}

	private static void SizePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SizeChangeHelper.SizeChanged(d, (Size)e.NewValue);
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
}
