using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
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

[ShowInDesignerAsDataSource("参数组合", "Chart", IndexGroup = 6)]
[ShowInGroupGrid("BindingPath", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "BindingPath", PropertyNameA = "BindingPath", DisplayNameA = "BindingPath", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "BindingPath", PropertyNameA = "DisplayTypeSelect", DisplayNameA = "Lang_Orientation", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "BindingPath", PropertyNameA = "Spacing", DisplayNameA = "Lang_Spacing", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "OverRideWidth", DisplayNameA = "OverRideWidth", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Title", DisplayNameA = "Title", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleTextColor", DisplayNameA = "Lang_TitleBarContent", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleColor", DisplayNameA = "Lang_TitleBar", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ShowTitleBar", DisplayNameA = "Lang_DisplayTileBar", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Fontsize", DisplayNameA = "Font", SortNumberA = 5)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Foreground", DisplayNameA = "Foreground", SortNumberA = 6)]
public partial class ParamSettingsArray : BaseControl, IComponentConnector
{
	public enum DisplayType
	{
		[EnumDisplay("Lang_Vertical", true)]
		Vertical,
		[EnumDisplay("Lang_Horizontal", true)]
		Horizontal
	}

	private ExpandableCollection<ParamItem> _paramList;

	private uint _spacing = 0u;

	private bool _isInit;

	private double overRideWidth = 180.0;

	private System.Windows.Media.Brush _titleColor = new SolidColorBrush(System.Windows.Media.Color.FromRgb(89, 89, 89));

	private System.Windows.Media.Brush _titleTextColor = new SolidColorBrush(System.Windows.Media.Color.FromRgb(217, 217, 217));

	public static readonly DependencyProperty ShowTitleBarProperty = DependencyProperty.Register("ShowTitleBar", typeof(bool), typeof(ParamSettingsArray), new PropertyMetadata(true));

	private Orientation orientation = Orientation.Vertical;

	public static readonly DependencyProperty DisplayTypeProperty = DependencyProperty.Register("DisplayTypeSelect", typeof(DisplayType), typeof(ParamSettingsArray), new PropertyMetadata(DisplayType.Vertical, TypePropertyChanged));

	private string _title = AppLocalizationService.GetLang("参数组合");

	private Font _font;

	private Thickness _marginThickness = new Thickness(0.0, 0.0, 10.0, 0.0);

	public static readonly DependencyProperty BindingPathSourceProperty = DependencyProperty.Register("BindingPathSource", typeof(object), typeof(ParamSettingsArray), new PropertyMetadata(null, OnColumnsDataSourceChanged));

	public static readonly DependencyProperty DisplayTypeSelectSourceProperty = DependencyProperty.Register("DisplayTypeSelectSource", typeof(object), typeof(ParamSettingsArray), new PropertyMetadata(null, OnDisplayTypeSelectSourceChanged));

	[MinMaxValidationRule(1.0, 10000.0)]
	public double OverRideWidth
	{
		get
		{
			return overRideWidth;
		}
		set
		{
			overRideWidth = value;
			OnPropertyChanged("OverRideWidth");
		}
	}

	[CustomEditor(typeof(ParamArrayEditor))]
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

	public ExpandableCollection<ParamItem> ParamList
	{
		get
		{
			return _paramList;
		}
		set
		{
			if (_paramList != value)
			{
				_paramList = value;
				OnPropertyChanged("ParamList");
			}
		}
	}

	public System.Windows.Media.Brush TitleColor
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

	public System.Windows.Media.Brush TitleTextColor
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

	public Font Fontsize
	{
		get
		{
			return _font ?? (_font = new Font(FontFamily.ToString(), (float)FontSize, GetFontStyle(), GraphicsUnit.Pixel));
		}
		set
		{
			_font = value;
			FontSize = _font.Size;
			FontWeight = (_font.Bold ? FontWeights.Bold : FontWeights.Normal);
			FontStyle = (_font.Italic ? FontStyles.Italic : FontStyles.Normal);
			FontFamily = new System.Windows.Media.FontFamily(_font.FontFamily.Name);
			if (ParamList.Count == 0)
			{
				return;
			}
			double fontSize = FontSize;
			double num = 0.0;
			double textWidth = 0.0;
			for (int i = 0; i < ParamList.Count; i++)
			{
				double num2 = CalculateTextBlockWidth(ParamList[i].ParamNames, fontSize, 8, out textWidth);
				if (IsChinese(ParamList[i].ParamNames))
				{
					if (ParamList[i].ParamNames.Length <= 8)
					{
						MarginThicknessA = new Thickness(0.0, 0.0, 10.0 + textWidth, 0.0);
					}
					else
					{
						MarginThicknessA = new Thickness(0.0, 0.0, 10.0, 0.0);
					}
				}
				else
				{
					MarginThicknessA = new Thickness(0.0, 0.0, 10.0, 0.0);
				}
				if (num2 > num)
				{
					num = num2;
				}
			}
			foreach (ParamItem param in ParamList)
			{
				param.IsComSetWidth = true;
				param.ParNameWidth = num;
			}
			float size = _font.Size;
			float obj = size;
			if (!14f.Equals(obj))
			{
				if (!16f.Equals(obj))
				{
					if (!18f.Equals(obj))
					{
						if (!20f.Equals(obj))
						{
							if (!22f.Equals(obj))
							{
								if (!24f.Equals(obj))
								{
									if (!36f.Equals(obj))
									{
										if (!48f.Equals(obj))
										{
											if (72f.Equals(obj))
											{
												OverRideWidth = 800.0;
											}
											else
											{
												OverRideWidth = 180.0;
											}
										}
										else
										{
											OverRideWidth = 600.0;
										}
									}
									else
									{
										OverRideWidth = 450.0;
									}
								}
								else
								{
									OverRideWidth = 300.0;
								}
							}
							else
							{
								OverRideWidth = 280.0;
							}
						}
						else
						{
							OverRideWidth = 260.0;
						}
					}
					else
					{
						OverRideWidth = 240.0;
					}
				}
				else
				{
					OverRideWidth = 220.0;
				}
			}
			else
			{
				OverRideWidth = 200.0;
			}
		}
	}

	public Thickness MarginThicknessA
	{
		get
		{
			return _marginThickness;
		}
		set
		{
			if (_marginThickness != value)
			{
				_marginThickness = value;
				OnPropertyChanged("MarginThicknessA");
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

	public ParamSettingsArray()
	{
		InitializeComponent();
		FontSize = 12.0;
		FontWeight = FontWeights.Regular;
		Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(216, 216, 216));
		_paramList = new ExpandableCollection<ParamItem>();
		SetAutoStrechADefaultValue();
	}

	private static void TypePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ParamSettingsArray paramSettingsArray = (ParamSettingsArray)d;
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
				paramSettingsArray.OrientationType = Orientation.Horizontal;
			}
			else
			{
				paramSettingsArray.OrientationType = Orientation.Vertical;
			}
			goto IL_0084;
		}
		goto IL_007a;
		IL_007a:
		paramSettingsArray.OrientationType = Orientation.Vertical;
		goto IL_0084;
		IL_0084:
		paramSettingsArray.OnPropertyChanged("Spacing");
	}

	private static void OnColumnsDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ParamSettingsArray paramSettingsArray = (ParamSettingsArray)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			paramSettingsArray._isInit = false;
			paramSettingsArray.BindingPath = newValue.ToString();
			paramSettingsArray.OnLoaded();
		}
		else
		{
			paramSettingsArray.BindingPath = null;
		}
	}

	private static void OnDisplayTypeSelectSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ParamSettingsArray paramSettingsArray = (ParamSettingsArray)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			if (newValue.ToString().Equals("Vertical"))
			{
				paramSettingsArray.DisplayTypeSelect = DisplayType.Vertical;
			}
			else if (newValue.ToString().Equals("Horizontal"))
			{
				paramSettingsArray.DisplayTypeSelect = DisplayType.Horizontal;
			}
			else
			{
				paramSettingsArray.DisplayTypeSelect = DisplayType.Vertical;
			}
		}
		else
		{
			paramSettingsArray.DisplayTypeSelect = DisplayType.Vertical;
		}
	}

	private void Init()
	{
		if (_isInit)
		{
			return;
		}
		_isInit = true;
		try
		{
			ParamList = ((!string.IsNullOrEmpty(BindingPath)) ? XElement.Parse(BindingPath.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<ParamItem>>() : new ExpandableCollection<ParamItem>());
		}
		catch (Exception)
		{
			ParamList = new ExpandableCollection<ParamItem>();
		}
		if (ParamList == null)
		{
			ParamList = new ExpandableCollection<ParamItem>();
		}
		if (ParamList.Count == 0)
		{
			return;
		}
		double fontSize = FontSize;
		double num = 0.0;
		double textWidth = 0.0;
		for (int i = 0; i < ParamList.Count; i++)
		{
			double num2 = CalculateTextBlockWidth(ParamList[i].ParamNames, fontSize, 8, out textWidth);
			if (IsChinese(ParamList[i].ParamNames))
			{
				if (ParamList[i].ParamNames.Length <= 8)
				{
					MarginThicknessA = new Thickness(0.0, 0.0, 10.0 + textWidth, 0.0);
				}
				else
				{
					MarginThicknessA = new Thickness(0.0, 0.0, 10.0, 0.0);
				}
			}
			else
			{
				MarginThicknessA = new Thickness(0.0, 0.0, 10.0, 0.0);
			}
			if (num2 > num)
			{
				num = num2;
			}
		}
		foreach (ParamItem param in ParamList)
		{
			param.IsComSetWidth = true;
			param.ParNameWidth = num;
		}
	}

	public static double CalculateTextBlockWidth(string text, double fontSize, int maxCharacters, out double textWidth)
	{
		if (!string.IsNullOrEmpty(text))
		{
			FormattedText formattedText = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Microsoft YaHei"), fontSize, System.Windows.Media.Brushes.Black);
			double num = 0.0;
			textWidth = formattedText.Width;
			if (IsChinese(text))
			{
				double num2 = formattedText.Width / (double)text.Length;
				num = num2 * (double)maxCharacters;
				if (text.Length > maxCharacters)
				{
					num = num2 * (double)maxCharacters + 0.8333 * fontSize;
				}
			}
			else
			{
				num = fontSize * (double)maxCharacters + 0.8333 * fontSize;
			}
			textWidth = 0.8333 * fontSize;
			return num;
		}
		textWidth = 0.0;
		return 0.0;
	}

	public static bool IsChinese(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			return Regex.IsMatch(text, "^[\\u4e00-\\u9fa5]+$");
		}
		return false;
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}

	public override void CleanBindingInfo()
	{
		if (!IsDesignMode || ParamList == null)
		{
			return;
		}
		foreach (ParamItem param in ParamList)
		{
			if (!string.IsNullOrWhiteSpace(param.BindPath))
			{
				param.BindPath = null;
			}
		}
		BindingPath = ParamList.ToXml(omitXmlDeclaration: true).String2Base64();
		SetValueToXaml("BindingPath", BindingPath);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
