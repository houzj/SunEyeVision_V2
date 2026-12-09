using System;
using System.Windows;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Xml;
using System.Xml.Linq;
using SunEyeVision.Log;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Utility;
using SunEyeVision.PropertyGrid.CustomAttribute;
using SunEyeVision.PasswordWindowUI;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("子界面", "Layout")]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Text", DisplayNameA = "Text", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Font", DisplayNameA = "Font", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Foreground", DisplayNameA = "Foreground", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Background", DisplayNameA = "Background", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "BorderBrush", DisplayNameA = "BorderBrush", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "CornerRadius", DisplayNameA = "CornerRadius", SortNumberA = 5)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ShowIcon", DisplayNameA = "ShowIcon", SortNumberA = 6)]
public class SubWindow : BaseControl
{
	public SubRoot subRoot = new SubRoot
	{
		Background = System.Windows.Media.Brushes.Red
	};

	public SubWindowDialog _dialog;

	private int _depth;

	private string _text;

	public static readonly DependencyProperty ShowIconProperty;

	private string _subWindowPassword;

	public static readonly DependencyProperty DocumentProperty;

	public static readonly DependencyProperty DocumentSourceProperty;

	public static readonly DependencyProperty TextSourceProperty;

	public static readonly DependencyProperty SubWindowPasswordSourceProperty;

	public static readonly DependencyProperty ButtonCommandProperty;

	public SubRoot Child => subRoot;

	public bool ShowIcon
	{
		get
		{
			return (bool)GetValue(ShowIconProperty);
		}
		set
		{
			SetValue(ShowIconProperty, value);
		}
	}

	public int Depth
	{
		get
		{
			return _depth;
		}
		set
		{
			_depth = value;
			OnPropertyChanged("Depth");
		}
	}

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "SubWindowPassword", DisplayNameA = "SubWindowPassword", SortNumberA = 1)]
	[CustomEditor(typeof(SubWindowPasswordEditor))]
	public string SubWindowPassword
	{
		get
		{
			return _subWindowPassword;
		}
		set
		{
			if (_subWindowPassword != value)
			{
				_subWindowPassword = value;
				if (IsDesignMode && XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("SubWindowPassword", string.Empty, value);
				}
			}
		}
	}

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "Document", DisplayNameA = "Document", SortNumberA = 0)]
	[CustomEditor(typeof(SubWindowBindingPathEditor))]
	public string Document
	{
		get
		{
			return (string)GetValue(DocumentProperty);
		}
		set
		{
			SetValue(DocumentProperty, value);
		}
	}

	private RootControl GetParent
	{
		get
		{
			if (Parent is RootControl result)
			{
				return result;
			}
			return CommonMethod.FindVisualParent<RootControl>(Parent);
		}
	}

	[MaxLengthStringValidationRuleAttributes(0.0, 256.0, false, false, "", IsAllowedEmpty = true)]
	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			if (_text == value)
			{
				return;
			}
			if (IsDesignMode)
			{
				RootControl getParent = GetParent;
				if (getParent != null && getParent.ExistSubWindow(value))
				{
					return;
				}
			}
			_text = value;
			OnPropertyChanged("Text");
			SetValueToXaml("Text", _text);
		}
	}

	public object DocumentDataSource
	{
		get
		{
			return GetValue(DocumentSourceProperty);
		}
		set
		{
			SetValue(DocumentSourceProperty, value);
		}
	}

	public object TextDataSource
	{
		get
		{
			return GetValue(TextSourceProperty);
		}
		set
		{
			SetValue(TextSourceProperty, value);
		}
	}

	public object SubWindowPasswordSource
	{
		get
		{
			return GetValue(SubWindowPasswordSourceProperty);
		}
		set
		{
			SetValue(SubWindowPasswordSourceProperty, value);
		}
	}

	public ICommand ButtonCommand
	{
		get
		{
			return (ICommand)GetValue(ButtonCommandProperty);
		}
		set
		{
			SetValue(ButtonCommandProperty, value);
		}
	}

	static SubWindow()
	{
		ShowIconProperty = DependencyProperty.Register("ShowIcon", typeof(bool), typeof(SubWindow), new PropertyMetadata(false));
		DocumentProperty = DependencyProperty.Register("Document", typeof(string), typeof(SubWindow), new PropertyMetadata(null, OnDocumentPropertyChangedCallBack));
		DocumentSourceProperty = DependencyProperty.Register("DocumentDataSource", typeof(object), typeof(SubWindow), new PropertyMetadata(null, OnDocumentDataSourceChanged));
		TextSourceProperty = DependencyProperty.Register("TextDataSource", typeof(object), typeof(SubWindow), new PropertyMetadata(null, OnTextDataSourceChanged));
		SubWindowPasswordSourceProperty = DependencyProperty.Register("SubWindowPasswordSource", typeof(object), typeof(SubWindow), new PropertyMetadata(null, OnSubWindowPasswordSourceChanged));
		ButtonCommandProperty = DependencyProperty.Register("ButtonCommand", typeof(ICommand), typeof(SubWindow), new PropertyMetadata(null));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(SubWindow));
	}

	public SubWindow()
	{
		ValueType = "readonly";
		ButtonCommand = new DelegateCommand(ExecuteButtonCommand);
	}

	private static void OnDocumentPropertyChangedCallBack(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SubWindow subWindow = (SubWindow)d;
		object newValue = e.NewValue;
		if (newValue != null && subWindow.IsDesignMode)
		{
			subWindow.SetValueToXaml("Document", newValue.ToString());
			subWindow.OnPropertyChanged("Document");
		}
	}

	private static void OnDocumentDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SubWindow subWindow = (SubWindow)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			subWindow.Document = newValue.ToString();
		}
		else
		{
			subWindow.Document = null;
		}
	}

	private static void OnTextDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SubWindow subWindow = (SubWindow)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			subWindow.Text = newValue.ToString();
		}
		else
		{
			subWindow.Text = null;
		}
	}

	private static void OnSubWindowPasswordSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SubWindow subWindow = (SubWindow)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			subWindow.SubWindowPassword = newValue.ToString();
		}
		else
		{
			subWindow.SubWindowPassword = null;
		}
	}

	public override string ToString()
	{
		return Text;
	}

	protected virtual void OnClick()
	{
		if (!string.IsNullOrWhiteSpace(SubWindowPassword))
		{
			PasswordCheckWindow passwordCheckWindow = new PasswordCheckWindow();
			passwordCheckWindow.OriginalPassword = SubWindowPassword;
			passwordCheckWindow.ShowDialog();
			if (!passwordCheckWindow.IsPasswordOK)
			{
				return;
			}
			if (_dialog != null)
			{
				if (_dialog.WindowState == WindowState.Minimized)
				{
					_dialog.WindowState = WindowState.Normal;
				}
				_dialog.Activate();
			}
			else
			{
				_dialog = new SubWindowDialog
				{
					DataContext = this
				};
				ElementHost.EnableModelessKeyboardInterop(_dialog);
				Window parentWindow = FrontendWindowData.GetParentWindow(this);
				SetWindowOwnerProperty(_dialog, parentWindow, this);
				_dialog.ShowInTaskbar = true;
				_dialog.Show();
			}
		}
		else if (_dialog != null)
		{
			if (_dialog.WindowState == WindowState.Minimized)
			{
				_dialog.WindowState = WindowState.Normal;
			}
			_dialog.Activate();
		}
		else
		{
			_dialog = new SubWindowDialog
			{
				DataContext = this
			};
			ElementHost.EnableModelessKeyboardInterop(_dialog);
			Window parentWindow2 = FrontendWindowData.GetParentWindow(this);
			SetWindowOwnerProperty(_dialog, parentWindow2, this);
			_dialog.ShowInTaskbar = true;
			_dialog.Show();
		}
	}

	private static void SetWindowOwnerProperty(Window _dialog, Window parentWindow, FrameworkElement element)
	{
		if (parentWindow != null)
		{
			_dialog.Owner = parentWindow;
			return;
		}
		try
		{
			if (Application.Current != null && Application.Current.MainWindow != null && Application.Current.MainWindow != _dialog)
			{
				_dialog.Owner = Application.Current.MainWindow;
			}
			else if (element != null && PresentationSource.FromDependencyObject(element) is HwndSource hwndSource)
			{
				WindowInteropHelper windowInteropHelper = new WindowInteropHelper(_dialog)
				{
					Owner = hwndSource.Handle
				};
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	public override void CleanBindingInfo()
	{
		if (IsDesignMode)
		{
			SubWindowPassword = null;
			if (!string.IsNullOrWhiteSpace(Document))
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(Document.Base64StringToString());
				string document = CleanSubRootXmlElement(xmlDocument);
				Document = document;
			}
		}
	}

	private string CleanSubRootXmlElement(XmlDocument doc)
	{
		string empty = string.Empty;
		if (doc == null || doc.FirstChild == null)
		{
			return empty;
		}
		foreach (XmlElement childNode in doc.FirstChild.ChildNodes)
		{
			CleanOneXmlElementInfo(childNode);
		}
		return doc.OuterXml.String2Base64();
	}

	private void CleanOneXmlElementInfo(XmlElement xmlElement)
	{
		if (xmlElement == null)
		{
			return;
		}
		switch (xmlElement.LocalName)
		{
		case "SubWindow":
		{
			XmlNode namedItem = xmlElement.Attributes.GetNamedItem("Document");
			if (namedItem != null && !string.IsNullOrWhiteSpace(namedItem.Value))
			{
				string xml = namedItem.Value.Base64StringToString();
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(xml);
				namedItem.Value = CleanSubRootXmlElement(xmlDocument);
			}
			break;
		}
		case "Controller":
			if (xmlElement.Attributes.GetNamedItem("DataSourceInfo") is XmlAttribute xmlAttribute10 && !string.IsNullOrWhiteSpace(xmlAttribute10.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute10);
			}
			break;
		case "TableControl":
		{
			if (!(xmlElement.Attributes.GetNamedItem("ColumnsData") is XmlAttribute xmlAttribute9) || string.IsNullOrWhiteSpace(xmlAttribute9.Value))
			{
				break;
			}
			ExpandableCollection<DataColumnItem> expandableCollection5 = XElement.Parse(xmlAttribute9.Value.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<DataColumnItem>>();
			if (expandableCollection5 == null)
			{
				break;
			}
			foreach (DataColumnItem item in expandableCollection5)
			{
				if (!string.IsNullOrWhiteSpace(item.BindingPath))
				{
					item.BindingPath = null;
				}
			}
			xmlAttribute9.Value = expandableCollection5.ToXml(omitXmlDeclaration: true).String2Base64();
			expandableCollection5 = null;
			break;
		}
		case "MultiImageControl":
		{
			if (!(xmlElement.Attributes.GetNamedItem("MultiImageData") is XmlAttribute xmlAttribute21) || string.IsNullOrWhiteSpace(xmlAttribute21.Value))
			{
				break;
			}
			ExpandableCollection<DataMultiImageItem> expandableCollection7 = XElement.Parse(xmlAttribute21.Value.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<DataMultiImageItem>>();
			if (expandableCollection7 == null)
			{
				break;
			}
			foreach (DataMultiImageItem item2 in expandableCollection7)
			{
				if (!string.IsNullOrWhiteSpace(item2.ImageSourceInfo))
				{
					item2.ImageSourceInfo = null;
					item2.BindingPath = null;
					item2.LayerOverlayInfo1 = null;
					item2.LayerOverlayInfo2 = null;
					item2.LayerOverlayInfo3 = null;
					item2.ShapeObjectPath = null;
				}
			}
			xmlAttribute21.Value = expandableCollection7.ToXml(omitXmlDeclaration: true).String2Base64();
			expandableCollection7 = null;
			break;
		}
		case "WorkStatusControl":
			if (xmlElement.Attributes.GetNamedItem("DataSourceInfo") is XmlAttribute xmlAttribute4 && !string.IsNullOrWhiteSpace(xmlAttribute4.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute4);
			}
			break;
		case "MethodButton":
			if (xmlElement.Attributes.GetNamedItem("DataPathA") is XmlAttribute xmlAttribute17 && !string.IsNullOrWhiteSpace(xmlAttribute17.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute17);
			}
			if (xmlElement.Attributes.GetNamedItem("FuncParameterA") is XmlAttribute xmlAttribute18 && !string.IsNullOrWhiteSpace(xmlAttribute18.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute18);
			}
			if (xmlElement.Attributes.GetNamedItem("MethodTypeA") is XmlAttribute xmlAttribute19 && !string.IsNullOrWhiteSpace(xmlAttribute19.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute19);
			}
			if (xmlElement.Attributes.GetNamedItem("ModuleFullNameA") is XmlAttribute xmlAttribute20 && !string.IsNullOrWhiteSpace(xmlAttribute20.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute20);
			}
			break;
		case "ImageControl":
			if (xmlElement.Attributes.GetNamedItem("ImageSourceInfo") is XmlAttribute xmlAttribute11 && !string.IsNullOrWhiteSpace(xmlAttribute11.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute11);
			}
			if (xmlElement.Attributes.GetNamedItem("ShapeObjectPath") is XmlAttribute xmlAttribute12 && !string.IsNullOrWhiteSpace(xmlAttribute12.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute12);
			}
			if (xmlElement.Attributes.GetNamedItem("LayerOverlayInfo1") is XmlAttribute xmlAttribute13 && !string.IsNullOrWhiteSpace(xmlAttribute13.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute13);
			}
			if (xmlElement.Attributes.GetNamedItem("LayerOverlayInfo2") is XmlAttribute xmlAttribute14 && !string.IsNullOrWhiteSpace(xmlAttribute14.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute14);
			}
			if (xmlElement.Attributes.GetNamedItem("LayerOverlayInfo3") is XmlAttribute xmlAttribute15 && !string.IsNullOrWhiteSpace(xmlAttribute15.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute15);
			}
			break;
		case "LabelArray":
		{
			if (!(xmlElement.Attributes.GetNamedItem("BindingPath") is XmlAttribute xmlAttribute2) || string.IsNullOrWhiteSpace(xmlAttribute2.Value))
			{
				break;
			}
			ExpandableCollection<LabelItem> expandableCollection = XElement.Parse(xmlAttribute2.Value.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<LabelItem>>();
			if (expandableCollection == null)
			{
				break;
			}
			foreach (LabelItem item3 in expandableCollection)
			{
				if (!string.IsNullOrWhiteSpace(item3.BindPath))
				{
					item3.BindPath = null;
				}
			}
			xmlAttribute2.Value = expandableCollection.ToXml(omitXmlDeclaration: true).String2Base64();
			expandableCollection = null;
			break;
		}
		case "LineDiagramArray":
		{
			if (!(xmlElement.Attributes.GetNamedItem("BindingPath") is XmlAttribute xmlAttribute7) || string.IsNullOrWhiteSpace(xmlAttribute7.Value))
			{
				break;
			}
			ExpandableCollection<LineGraphItem> expandableCollection3 = XElement.Parse(xmlAttribute7.Value.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<LineGraphItem>>();
			if (expandableCollection3 == null)
			{
				break;
			}
			foreach (LineGraphItem item4 in expandableCollection3)
			{
				if (!string.IsNullOrWhiteSpace(item4.BindPath))
				{
					item4.BindPath = null;
				}
			}
			xmlAttribute7.Value = expandableCollection3.ToXml(omitXmlDeclaration: true).String2Base64();
			expandableCollection3 = null;
			break;
		}
		case "MultilineDiagram":
		{
			if (!(xmlElement.Attributes.GetNamedItem("BindingPath") is XmlAttribute xmlAttribute22) || string.IsNullOrWhiteSpace(xmlAttribute22.Value))
			{
				break;
			}
			ExpandableCollection<LineGraphItem> expandableCollection8 = XElement.Parse(xmlAttribute22.Value.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<LineGraphItem>>();
			if (expandableCollection8 == null)
			{
				break;
			}
			foreach (LineGraphItem item5 in expandableCollection8)
			{
				if (!string.IsNullOrWhiteSpace(item5.BindPath))
				{
					item5.BindPath = null;
				}
			}
			xmlAttribute22.Value = expandableCollection8.ToXml(omitXmlDeclaration: true).String2Base64();
			expandableCollection8 = null;
			break;
		}
		case "ParamSettingsArray":
		{
			if (!(xmlElement.Attributes.GetNamedItem("BindingPath") is XmlAttribute xmlAttribute8) || string.IsNullOrWhiteSpace(xmlAttribute8.Value))
			{
				break;
			}
			ExpandableCollection<ParamItem> expandableCollection4 = XElement.Parse(xmlAttribute8.Value.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<ParamItem>>();
			if (expandableCollection4 == null)
			{
				break;
			}
			foreach (ParamItem item6 in expandableCollection4)
			{
				if (!string.IsNullOrWhiteSpace(item6.BindPath))
				{
					item6.BindPath = null;
				}
			}
			xmlAttribute8.Value = expandableCollection4.ToXml(omitXmlDeclaration: true).String2Base64();
			expandableCollection4 = null;
			break;
		}
		case "PieControl":
		{
			if (!(xmlElement.Attributes.GetNamedItem("BindingPath") is XmlAttribute xmlAttribute3) || string.IsNullOrWhiteSpace(xmlAttribute3.Value))
			{
				break;
			}
			ExpandableCollection<PieControl.LegendItem> expandableCollection2 = XElement.Parse(xmlAttribute3.Value.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<PieControl.LegendItem>>();
			if (expandableCollection2 == null)
			{
				break;
			}
			foreach (PieControl.LegendItem item7 in expandableCollection2)
			{
				if (!string.IsNullOrWhiteSpace(item7.BindPath))
				{
					item7.BindPath = null;
				}
			}
			xmlAttribute3.Value = expandableCollection2.ToXml(omitXmlDeclaration: true).String2Base64();
			expandableCollection2 = null;
			break;
		}
		case "ProductionStatistics":
		{
			if (!(xmlElement.Attributes.GetNamedItem("BindingPath") is XmlAttribute xmlAttribute16) || string.IsNullOrWhiteSpace(xmlAttribute16.Value))
			{
				break;
			}
			ExpandableCollection<StatisticalItem> expandableCollection6 = XElement.Parse(xmlAttribute16.Value.Base64StringToString().Substring(1)).DeSerialization<ExpandableCollection<StatisticalItem>>();
			if (expandableCollection6 == null)
			{
				break;
			}
			foreach (StatisticalItem item8 in expandableCollection6)
			{
				if (!string.IsNullOrWhiteSpace(item8.BindPath))
				{
					item8.BindPath = null;
				}
			}
			xmlAttribute16.Value = expandableCollection6.ToXml(omitXmlDeclaration: true).String2Base64();
			expandableCollection6 = null;
			break;
		}
		case "Label":
			if (xmlElement.Attributes.GetNamedItem("BindingPath") is XmlAttribute xmlAttribute5 && !string.IsNullOrWhiteSpace(xmlAttribute5.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute5);
			}
			if (xmlElement.Attributes.GetNamedItem("Format") is XmlAttribute xmlAttribute6 && !string.IsNullOrWhiteSpace(xmlAttribute6.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute6);
			}
			break;
		case "GroupBox":
			if (!(xmlElement.FirstChild is XmlElement { ChildNodes: not null } xmlElement4))
			{
				break;
			}
			{
				foreach (object childNode in xmlElement4.ChildNodes)
				{
					if (childNode is XmlElement xmlElement5)
					{
						CleanOneXmlElementInfo(xmlElement5);
					}
				}
				break;
			}
		case "Tab":
		{
			foreach (XmlElement childNode2 in xmlElement.ChildNodes)
			{
				if (childNode2 == null || childNode2.LocalName != "TabColumnItem" || childNode2.FirstChild == null || !(childNode2.FirstChild.LocalName == "Grid"))
				{
					continue;
				}
				XmlNodeList childNodes = childNode2.FirstChild.ChildNodes;
				if (childNodes == null)
				{
					continue;
				}
				foreach (XmlElement item9 in childNodes)
				{
					if (item9 != null)
					{
						CleanOneXmlElementInfo(item9);
					}
				}
			}
			break;
		}
		default:
			if (xmlElement.Attributes.GetNamedItem("BindingPath") is XmlAttribute xmlAttribute && !string.IsNullOrWhiteSpace(xmlAttribute.Value))
			{
				xmlElement.Attributes.Remove(xmlAttribute);
			}
			break;
		}
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		CloseSubWindow();
	}

	private void CloseSubWindow()
	{
		if (_dialog != null)
		{
			_dialog.Close();
			_dialog = null;
		}
	}

	protected override void OnLoaded()
	{
		base.OnLoaded();
		if (IsDesignMode && string.IsNullOrEmpty(Text) && GetParent != null)
		{
			Text = GetParent.GenrateSubWindowName();
		}
	}

	private void ExecuteButtonCommand()
	{
		OnClick();
	}
}
