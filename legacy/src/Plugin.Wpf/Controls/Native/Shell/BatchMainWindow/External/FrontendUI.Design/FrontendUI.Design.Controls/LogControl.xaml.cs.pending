using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Apps.Localization;
using Apps.Log;
using DesignerModifyDataSource;
using HandyControl.Interface;
using HnadyControl.CustomAttribute;

namespace FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("界面日志", "其他", IndexGroup = 3)]
[ShowInGroupGrid("Layout", 1)]
[ShowInGroupGrid("Lang_Appearance", 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Title", DisplayNameA = "Title", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleTextColor", DisplayNameA = "Lang_TitleBarContent", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TitleColor", DisplayNameA = "Lang_TitleBar", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ShowTitleBar", DisplayNameA = "Lang_DisplayTileBar", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "GridHeadTextColor", DisplayNameA = "Lang_ColumnHeaderColor", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "GridHeadColor", DisplayNameA = "Lang_ColumnHeaderBackground", SortNumberA = 5)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "GridBackgroud", DisplayNameA = "Lang_RowBackground", SortNumberA = 6)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ZebraStripeColor", DisplayNameA = "Lang_AlternatingRowBackground", SortNumberA = 7)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ForeColor", DisplayNameA = "Foreground", SortNumberA = 8)]
public partial class LogControl : BaseControl, IComponentConnector
{
	public enum PageShowType
	{
		ShowFirstPage,
		NoChange,
		ImmediateChange
	}

	public ObservableCollection<LogContect> logInfoShow = LogUIBridge.GetInstance().GetShowLogList();

	private const int MAXLOGITEM = 100;

	private bool IsLoadLog = true;

	private Brush _titleColor = new SolidColorBrush(Color.FromRgb(89, 89, 89));

	private Brush _titleTextColor = new SolidColorBrush(Color.FromRgb(217, 217, 217));

	private Brush _gridHeadColor = new SolidColorBrush(Color.FromRgb(112, 112, 112));

	private Brush _gridHeadTextColor = new SolidColorBrush(Color.FromRgb(217, 217, 217));

	private Brush _gridBackgroud = new SolidColorBrush(Color.FromRgb(69, 69, 69));

	private Brush _zebraStripeColor = new SolidColorBrush(Color.FromRgb(82, 82, 82));

	private Brush _foreColor = new SolidColorBrush(Color.FromRgb(217, 217, 217));

	public static readonly DependencyProperty ShowTitleBarProperty = DependencyProperty.Register("ShowTitleBar", typeof(bool), typeof(LogControl), new PropertyMetadata(true));

	private string _title = AppLocalizationService.GetLang("界面日志");

	private List<LogContect> tempLogList = new List<LogContect>();

	private List<LogContect> sysytemLogList = new List<LogContect>();

	public static readonly DependencyProperty BindItemsProperty = DependencyProperty.Register("BindItems", typeof(ObservableCollection<LogContect>), typeof(LogControl), new PropertyMetadata((object)null));

	public static readonly DependencyProperty ItemsTotalCountProperty = DependencyProperty.Register("ItemsTotalCount", typeof(int), typeof(LogControl), new PropertyMetadata(0));

	private int _CurrentPageNum = 0;

	private int totalPageNum = 0;

	public string _PageNumShowStatus = "Visible";

	private const string Visiable = "Visible";

	private const string Collapsed = "Collapsed";

	private int _pageCount = 12;

	private object _lock = new object();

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

	public Brush GridHeadColor
	{
		get
		{
			return _gridHeadColor;
		}
		set
		{
			_gridHeadColor = value;
			OnPropertyChanged("GridHeadColor");
		}
	}

	public Brush GridHeadTextColor
	{
		get
		{
			return _gridHeadTextColor;
		}
		set
		{
			_gridHeadTextColor = value;
			OnPropertyChanged("GridHeadTextColor");
		}
	}

	public Brush GridBackgroud
	{
		get
		{
			return _gridBackgroud;
		}
		set
		{
			_gridBackgroud = value;
			OnPropertyChanged("GridBackgroud");
		}
	}

	public Brush ZebraStripeColor
	{
		get
		{
			return _zebraStripeColor;
		}
		set
		{
			_zebraStripeColor = value;
			OnPropertyChanged("ZebraStripeColor");
		}
	}

	public Brush ForeColor
	{
		get
		{
			return _foreColor;
		}
		set
		{
			_foreColor = value;
			OnPropertyChanged("ForeColor");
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

	public double DataGridWidth
	{
		get
		{
			if (RenderSize.Width < 16.0)
			{
				return 0.0;
			}
			return RenderSize.Width - 16.0;
		}
	}

	public ObservableCollection<LogContect> BindItems
	{
		get
		{
			return (ObservableCollection<LogContect>)GetValue(BindItemsProperty);
		}
		set
		{
			SetValue(BindItemsProperty, value);
		}
	}

	public int ItemsTotalCount
	{
		get
		{
			return (int)GetValue(ItemsTotalCountProperty);
		}
		set
		{
			SetValue(ItemsTotalCountProperty, value);
		}
	}

	public int CurrentPageNum
	{
		get
		{
			return _CurrentPageNum;
		}
		set
		{
			if (_CurrentPageNum != value)
			{
				_CurrentPageNum = value;
				OnPropertyChanged("CurrentPageNum");
				SetBindData(tempLogList);
			}
		}
	}

	public string PageNumShowStatus
	{
		get
		{
			return _PageNumShowStatus;
		}
		set
		{
			if (_PageNumShowStatus != value)
			{
				_PageNumShowStatus = value;
				OnPropertyChanged("PageNumShowStatus");
			}
		}
	}

	public int PageCount
	{
		get
		{
			return _pageCount;
		}
		set
		{
			if (_pageCount != value)
			{
				_pageCount = value;
				OnPropertyChanged("PageCount");
				CurrentPageNum = 0;
				ItemsTotalCount = 0;
				UpdatePageData(tempLogList);
			}
		}
	}

	public LogControl()
	{
		InitializeComponent();
		HidePropertyLstA.Add(new FilterProperty("Font", "Font", "Lang_Appearance"));
		DataGridType.Header = AppLocalizationService.GetLang("类别");
		DataGridTime.Header = AppLocalizationService.GetLang("Lang_Time");
		DataGridEvent.Header = AppLocalizationService.GetLang("事件");
		BindItems = new ObservableCollection<LogContect>();
		if (IsLoadLog)
		{
			GetLogFromFile();
		}
		tempLogList = sysytemLogList;
		if (BindItems != null)
		{
			UpdatePageData(tempLogList);
			SetBindData(tempLogList);
		}
		SetAutoStrechADefaultValue();
	}

	public int logCreate(string logtype, string logevent, bool ifLang = true)
	{
		if (ifLang)
		{
			logevent = AppLocalizationService.GetLang(logevent);
		}
		switch (logtype)
		{
		case "信息":
			LogHelper.pageCreateLog.Info(logevent);
			break;
		case "错误":
			LogHelper.pageCreateLog.Error(logevent);
			break;
		case "警告":
			LogHelper.pageCreateLog.Warn(logevent);
			break;
		default:
			LogHelper.pageCreateLog.Debug(logevent);
			break;
		}
		LogContect logContect = new LogContect();
		DateTime dateTime = default;
		logContect.LogInfoTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		logContect.LogType = logtype;
		logContect.LogEvent = logevent;
		logInfoShow.Add(logContect);
		if (logInfoShow.Count > 100)
		{
			int num = logInfoShow.Count - 100;
			for (int i = 0; i < num; i++)
			{
				logInfoShow.RemoveAt(0);
			}
		}
		return 0;
	}

	private void RadioButton_Checked(object sender, RoutedEventArgs e)
	{
		if (logshow == null)
		{
			return;
		}
		switch ((sender as FrameworkElement).Name)
		{
		case "radio_allinfo":
			tempLogList = sysytemLogList;
			break;
		case "radio_err":
			tempLogList = sysytemLogList.Where((LogContect p) => p.LogType == "ERROR").ToList();
			break;
		case "radio_warning":
			tempLogList = sysytemLogList.Where((LogContect p) => p.LogType == "WARN").ToList();
			break;
		case "radio_info":
			tempLogList = sysytemLogList.Where((LogContect p) => p.LogType == "INFO").ToList();
			break;
		default:
			tempLogList = sysytemLogList;
			break;
		}
		if (BindItems != null)
		{
			UpdatePageData(tempLogList);
			SetBindData(tempLogList);
		}
	}

	public void GetLogFromFile()
	{
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log/UI/SystemLog.log");
			if (!File.Exists(path))
			{
				return;
			}
			sysytemLogList.Clear();
			using (StreamReader streamReader = new StreamReader(path))
			{
				string text;
				while ((text = streamReader.ReadLine()) != null)
				{
					LogContect logContect = new LogContect();
					if (!Regex.IsMatch(text, "^\\d{4}-\\d{2}-\\d{2} \\d{2}:\\d{2}:\\d{2}"))
					{
						continue;
					}
					logContect.LogInfoTime = text.Substring(0, 19);
					string[] array = text.Substring(20).Replace("  ", " ").Split(' ');
					if (array.Count() > 1)
					{
						logContect.LogType = array[0];
						List<string> list = new List<string>();
						for (int i = 1; i < array.Count(); i++)
						{
							list.Add(array[i]);
						}
						logContect.LogEvent = string.Join(" ", list);
					}
					sysytemLogList.Add(logContect);
				}
			}
			UpdatePageData(sysytemLogList);
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error("读取Systemlog失败," + ex.Message);
		}
	}

	private ICollectionView GetFamilyView()
	{
		if (!(TryFindResource("LogType") is LogContect source))
		{
			return null;
		}
		return CollectionViewSource.GetDefaultView(source);
	}

	public int LogCreate(string logtype, string logevent, bool ifLang = true)
	{
		return logCreate(logtype, logevent, ifLang);
	}

	private void UpdatePageData(List<LogContect> logContects, PageShowType type = PageShowType.ImmediateChange)
	{
		lock (_lock)
		{
			int count = logContects.Count;
			if (count > 0)
			{
				PageNumShowStatus = "Visible";
			}
			else if (count == 0)
			{
				PageNumShowStatus = "Collapsed";
				BindItems.Clear();
			}
			if (ItemsTotalCount == count)
			{
				return;
			}
			int num = 0;
			ItemsTotalCount = count;
			if (PageCount > 0)
			{
				num = ((ItemsTotalCount % PageCount <= 0) ? (ItemsTotalCount / PageCount) : (ItemsTotalCount / PageCount + 1));
			}
			totalPageNum = num;
			if (type == PageShowType.ShowFirstPage && num > 0)
			{
				CurrentPageNum = 1;
			}
			else if (type == PageShowType.NoChange)
			{
				if (CurrentPageNum > num)
				{
					CurrentPageNum = num;
				}
			}
			else
			{
				CurrentPageNum = num;
			}
		}
	}

	private void SetBindData(List<LogContect> logContects)
	{
		if (CurrentPageNum <= 0)
		{
			return;
		}
		int num = (CurrentPageNum - 1) * PageCount;
		int num2 = ((CurrentPageNum < totalPageNum) ? (num + PageCount) : logContects.Count);
		BindItems.Clear();
		for (int i = num; i < num2; i++)
		{
			if (i < logContects.Count)
			{
				BindItems.Add(logContects[i]);
			}
		}
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		bool exit = false;
		UIElement uIElement = sender as UIElement;
		VisualTreeHelper.HitTest(uIElement, (DependencyObject potentialHitTestTarget) =>
		{
			if (potentialHitTestTarget is AdornerLayer)
			{
				return HitTestFilterBehavior.ContinueSkipSelfAndChildren;
			}
			if (potentialHitTestTarget is ComboBox)
			{
				exit = true;
				return HitTestFilterBehavior.Stop;
			}
			return HitTestFilterBehavior.Continue;
		}, (HitTestResult result) => HitTestResultBehavior.Stop, new PointHitTestParameters(e.GetPosition(uIElement)));
		if (exit)
		{
			return;
		}
		ScrollViewer scrollViewer = this.scrollViewer;
		if (scrollViewer != null)
		{
			double num = Math.Abs(e.Delta / 2);
			double num2 = 0.0;
			num2 = ((e.Delta <= 0) ? Math.Min(scrollViewer.ScrollableHeight, scrollViewer.VerticalOffset + num) : Math.Max(0.0, scrollViewer.VerticalOffset - num));
			if (num2 != scrollViewer.VerticalOffset)
			{
				scrollViewer.ScrollToVerticalOffset(num2);
				e.Handled = true;
			}
		}
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		BindItems.Clear();
		BindItems = null;
		logInfoShow.Clear();
		logInfoShow = null;
		tempLogList.Clear();
		tempLogList = null;
		sysytemLogList.Clear();
		sysytemLogList = null;
	}

	private void logControl_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		OnPropertyChanged("DataGridWidth");
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
