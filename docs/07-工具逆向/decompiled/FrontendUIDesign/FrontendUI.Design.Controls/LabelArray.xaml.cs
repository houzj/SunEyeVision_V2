using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml.Linq;
using Apps.Localization;
using DesignerModifyDataSource;
using FrontendUI.Design.Editors;
using FrontendUI.Design.Utility;
using HnadyControl.CustomAttribute;
using VM.Utility;

namespace FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("文本框组合", "Chart", IndexGroup = 7)]
[ShowInGroupGrid("BindingPath", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "BindingPath", PropertyNameA = "BindingPath", DisplayNameA = "BindingPath", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "BindingPath", PropertyNameA = "DisplayTypeSelect", DisplayNameA = "Lang_Orientation", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "BindingPath", PropertyNameA = "Spacing", DisplayNameA = "Lang_Spacing", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Title", DisplayNameA = "Title", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleTextColor", DisplayNameA = "Lang_TitleBarContent", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleColor", DisplayNameA = "Lang_TitleBar", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ShowTitleBar", DisplayNameA = "Lang_DisplayTileBar", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Font", DisplayNameA = "Font", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Foreground", DisplayNameA = "Foreground", SortNumberA = 5)]
public partial class LabelArray : BaseControl, IComponentConnector
{
	public enum DisplayType
	{
		[EnumDisplay("Lang_Vertical", true)]
		Vertical,
		[EnumDisplay("Lang_Horizontal", true)]
		Horizontal
	}

	private ExpandableCollection<LabelItem> _labelList;

	private uint _spacing = 0u;

	private bool _isInit;

	private Brush _titleColor = new SolidColorBrush(Color.FromRgb(89, 89, 89));

	private Brush _titleTextColor = new SolidColorBrush(Color.FromRgb(217, 217, 217));

	public static readonly DependencyProperty ShowTitleBarProperty = DependencyProperty.Register("ShowTitleBar", typeof(bool), typeof(LabelArray), new PropertyMetadata(true));

	private Orientation orientation = Orientation.Vertical;

	public static readonly DependencyProperty DisplayTypeProperty = DependencyProperty.Register("DisplayTypeSelect", typeof(DisplayType), typeof(LabelArray), new PropertyMetadata(DisplayType.Vertical, TypePropertyChanged));

	private string _title = AppLocalizationService.GetLang("文本框组合");

	public static readonly DependencyProperty BindingPathSourceProperty = DependencyProperty.Register("BindingPathSource", typeof(object), typeof(LabelArray), new PropertyMetadata(null, OnColumnsDataSourceChanged));

	public static readonly DependencyProperty DisplayTypeSelectSourceProperty = DependencyProperty.Register("DisplayTypeSelectSource", typeof(object), typeof(LabelArray), new PropertyMetadata(null, OnDisplayTypeSelectSourceChanged));

	[CustomEditor(typeof(LabelArrayEditor))]
	public override string BindingPath
	{
		get
		{
			return base.BindingPath;
		}
		set
		{
			if (base.BindingPath != value)
			{
				base.BindingPath = value;
			}
			SetValueToXaml("BindingPath", value);
			OnPropertyChanged("BindingPath");
			_isInit = false;
			Init();
		}
	}

	public ExpandableCollection<LabelItem> LabelList
	{
		get
		{
			return _labelList;
		}
		set
		{
			if (_labelList != value)
			{
				_labelList = value;
				OnPropertyChanged("LabelList");
			}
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

	[MaxLengthStringValidationRuleAttributes(0.0, 256.0, false, false, "")]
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

	public Orientation OrientationType
	{
		get
		{
			return orientation;
		}
		set
		{
			if (orientation != value)
			{
				orientation = value;
				OnPropertyChanged("OrientationType");
			}
		}
	}

	public DisplayType DisplayTypeSelect
	{
		get
		{
			return (DisplayType)GetValue(DisplayTypeProperty);
		}
		set
		{
			SetValue(DisplayTypeProperty, value);
		}
	}

	public uint Spacing
	{
		get
		{
			return _spacing;
		}
		set
		{
			_spacing = value;
			OnPropertyChanged("Spacing");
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

	public object DisplayTypeSelectSource
	{
		get
		{
			return GetValue(DisplayTypeSelectSourceProperty);
		}
		set
		{
			SetValue(DisplayTypeSelectSourceProperty, value);
		}
	}

	public LabelArray()
	{
		InitializeComponent();
		_labelList = new ExpandableCollection<LabelItem>();
		FontSize = 12.0;
		FontWeight = FontWeights.Regular;
		Foreground = new SolidColorBrush(Color.FromRgb(230, 230, 230));
		SetAutoStrechADefaultValue();
	}

	private static void TypePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LabelArray labelArray = (LabelArray)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue == null)
		{
			return;
		}
		object obj = newValue;
		object obj2 = obj;
		if (obj2 != null && obj2 is DisplayType displayType)
		{
			int num = (int)displayType;
			if (num != 0)
			{
				if (num != 1)
				{
					goto IL_007a;
				}
				labelArray.OrientationType = Orientation.Horizontal;
			}
			else
			{
				labelArray.OrientationType = Orientation.Vertical;
			}
			goto IL_0084;
		}
		goto IL_007a;
		IL_007a:
		labelArray.OrientationType = Orientation.Vertical;
		goto IL_0084;
		IL_0084:
		labelArray.OnPropertyChanged("Spacing");
	}

	private static void OnColumnsDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LabelArray labelArray = (LabelArray)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			labelArray._isInit = false;
			labelArray.BindingPath = newValue.ToString();
			labelArray.OnLoaded();
		}
		else
		{
			labelArray.BindingPath = null;
		}
	}

	private static void OnDisplayTypeSelectSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LabelArray labelArray = (LabelArray)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			if (newValue.ToString().Equals("Vertical"))
			{
				labelArray.DisplayTypeSelect = DisplayType.Vertical;
			}
			else if (newValue.ToString().Equals("Horizontal"))
			{
				labelArray.DisplayTypeSelect = DisplayType.Horizontal;
			}
			else
			{
				labelArray.DisplayTypeSelect = DisplayType.Vertical;
			}
		}
		else
		{
			labelArray.DisplayTypeSelect = DisplayType.Vertical;
		}
	}

	private void Init()
	{
		if (!_isInit)
		{
			_isInit = true;
			try
			{
				LabelList = ((!string.IsNullOrEmpty(BindingPath)) ? XElement.Parse(BindingPath.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<LabelItem>>() : new ExpandableCollection<LabelItem>());
			}
			catch (Exception)
			{
				LabelList = new ExpandableCollection<LabelItem>();
			}
			if (LabelList == null)
			{
				LabelList = new ExpandableCollection<LabelItem>();
			}
		}
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}

	public override void CleanBindingInfo()
	{
		if (!IsDesignMode || LabelList == null)
		{
			return;
		}
		foreach (LabelItem label in LabelList)
		{
			if (!string.IsNullOrWhiteSpace(label.BindPath))
			{
				label.BindPath = null;
				label.FormatContent = null;
			}
		}
		BindingPath = LabelList.ToXml(omitXmlDeclaration: true).String2Base64();
		SetValueToXaml("BindingPath", BindingPath);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
