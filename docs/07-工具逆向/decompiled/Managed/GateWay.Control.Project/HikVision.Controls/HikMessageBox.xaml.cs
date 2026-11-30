using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using GateWay.Localization;
using GateWay.Util;

namespace HikVision.Controls;

public partial class HikMessageBox : BaseWindow, INotifyPropertyChanged, IComponentConnector
{
	private readonly MessageButtons _buttons;

	private readonly MessageIcons _icons;

	private string _message;

	private DialogResult _dialogResult;

	private static int _alivecount;

	public string Message
	{
		get
		{
			return _message;
		}
		set
		{
			_message = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("Message"));
			}
		}
	}

	private new DialogResult DialogResult
	{
		get
		{
			return _dialogResult;
		}
		set
		{
			_dialogResult = value;
			Close();
		}
	}

	public static bool Alive => _alivecount > 0;

	public new event PropertyChangedEventHandler PropertyChanged;

	private static IEnumerable<string> GetCommandLines(int id)
	{
		List<string> list = new List<string>();
		using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher($"select CommandLine from Win32_Process where ProcessID={id}");
		using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
		foreach (ManagementObject item in managementObjectCollection)
		{
			list.Add((string)item["CommandLine"]);
		}
		return list;
	}

	private static bool IsSdkMode()
	{
		Process currentProcess = Process.GetCurrentProcess();
		IEnumerable<string> commandLines = GetCommandLines(currentProcess.Id);
		if (commandLines.Count() > 0)
		{
			foreach (string item in commandLines)
			{
				if (item.Contains("tcp://"))
				{
					IntPtr mainWindowHandle = WindowHelper.GetMainWindowHandle(currentProcess.Id);
					if (mainWindowHandle == IntPtr.Zero)
					{
						return true;
					}
					Window windowFromHwnd = mainWindowHandle.GetWindowFromHwnd();
					if (windowFromHwnd == null)
					{
						return true;
					}
					if (windowFromHwnd.Visibility == Visibility.Visible)
					{
						return false;
					}
					return true;
				}
			}
		}
		return false;
	}

	public static string MsgFindResoure(string strMsg)
	{
		string text = "";
		object lang = AppLocalizationService.GetLang(strMsg);
		if (lang != null)
		{
			return lang.ToString();
		}
		return strMsg;
	}

	public static DialogResult Show(string strMsg)
	{
		string MsgContent = MsgFindResoure(strMsg);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(MsgContent).ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(MsgContent)
		{
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		}.ShowDialog());
	}

	public static DialogResult Show(string[] strArrMsg)
	{
		return Show(strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next)));
	}

	public static DialogResult Show(string strMsg, MessageButtons messageButtons)
	{
		string strtemp = MsgFindResoure(strMsg);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp, messageButtons).ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp, messageButtons)
		{
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		}.ShowDialog());
	}

	public static DialogResult Show(string[] strArrMsg, MessageButtons messageButtons)
	{
		return Show(strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next)), messageButtons);
	}

	public static DialogResult Show(string strMsg, MessageButtons messageButtons, MessageIcons icons)
	{
		string strtemp = MsgFindResoure(strMsg);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp, messageButtons, icons).ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp, messageButtons, icons)
		{
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		}.ShowDialog());
	}

	public static DialogResult Show(string[] strArrMsg, MessageButtons messageButtons, MessageIcons icons)
	{
		return Show(strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next)), messageButtons, icons);
	}

	public static DialogResult Show(string strMsg, MessageIcons icons)
	{
		string strtemp = MsgFindResoure(strMsg);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp, icons).ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp, icons)
		{
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		}.ShowDialog());
	}

	public static DialogResult Show(string[] strArrMsg, MessageIcons icons)
	{
		return Show(strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next)), icons);
	}

	public static HikMessageBox CreateMessageBox(string strMsg, MessageIcons icons)
	{
		string strtemp = MsgFindResoure(strMsg);
		if (IsSdkMode())
		{
			return null;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp, icons);
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp, icons)
		{
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		});
	}

	public static HikMessageBox CreateMessageBox(string[] strArrMsg, MessageIcons icons)
	{
		return CreateMessageBox(strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next)), icons);
	}

	public static DialogResult Show(Window owner, string title, string strMsg)
	{
		string strtemp = MsgFindResoure(strMsg);
		string strtitemp = MsgFindResoure(title);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp)
			{
				Title = strtitemp,
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp)
		{
			Title = strtitemp,
			Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
		}.ShowDialog());
	}

	public static DialogResult Show(Window owner, string title, string[] strArrMsg)
	{
		string title2 = MsgFindResoure(title);
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(owner, title2, strMsg);
	}

	public static DialogResult Show(Window owner, string title, string strMsg, MessageButtons messageButtons)
	{
		string strtemp = MsgFindResoure(strMsg);
		string strtitemp = MsgFindResoure(title);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp, messageButtons)
			{
				Title = strtitemp,
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp, messageButtons)
		{
			Title = strtitemp,
			Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
		}.ShowDialog());
	}

	public static DialogResult Show(Window owner, string title, string[] strArrMsg, MessageButtons messageButtons)
	{
		string title2 = MsgFindResoure(title);
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(owner, title2, strMsg, messageButtons);
	}

	public static DialogResult Show(Window owner, string title, string strMsg, MessageButtons messageButtons, MessageIcons icons)
	{
		string strtemp = MsgFindResoure(strMsg);
		string strtitemp = MsgFindResoure(title);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp, messageButtons, icons)
			{
				Title = strtitemp,
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp, messageButtons, icons)
		{
			Title = strtitemp,
			Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
		}.ShowDialog());
	}

	public static DialogResult Show(Window owner, string title, string[] strArrMsg, MessageButtons messageButtons, MessageIcons icons)
	{
		string title2 = MsgFindResoure(title);
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(owner, title2, strMsg, messageButtons, icons);
	}

	public static DialogResult Show(Window owner, string title, string strMsg, MessageIcons icons)
	{
		string strtemp = MsgFindResoure(strMsg);
		string strtitemp = MsgFindResoure(title);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp, icons)
			{
				Title = strtitemp,
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp, icons)
		{
			Title = strtitemp,
			Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
		}.ShowDialog());
	}

	public static DialogResult Show(Window owner, string title, string[] strArrMsg, MessageIcons icons)
	{
		string title2 = MsgFindResoure(title);
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(owner, title2, strMsg, icons);
	}

	public static DialogResult Show(string title, string strMsg)
	{
		string strtemp = MsgFindResoure(strMsg);
		string strtitemp = MsgFindResoure(title);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp)
			{
				Title = strtitemp
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp)
		{
			Title = strtitemp,
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		}.ShowDialog());
	}

	public static DialogResult Show(string title, string[] strArrMsg)
	{
		string title2 = MsgFindResoure(title);
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(title2, strMsg);
	}

	public static DialogResult Show(string title, string strMsg, MessageButtons messageButtons)
	{
		string strtemp = MsgFindResoure(strMsg);
		string strtitemp = MsgFindResoure(title);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp, messageButtons)
			{
				Title = strtitemp
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp, messageButtons)
		{
			Title = strtitemp,
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		}.ShowDialog());
	}

	public static DialogResult Show(string title, string[] strArrMsg, MessageButtons messageButtons)
	{
		string title2 = MsgFindResoure(title);
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(title2, strMsg, messageButtons);
	}

	public static DialogResult Show(string title, string strMsg, MessageButtons messageButtons, MessageIcons icons)
	{
		string strtemp = MsgFindResoure(strMsg);
		string strtitemp = MsgFindResoure(title);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp, messageButtons, icons)
			{
				Title = strtitemp
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp, messageButtons, icons)
		{
			Title = strtitemp,
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		}.ShowDialog());
	}

	public static DialogResult Show(string title, string[] strMsg, MessageButtons messageButtons, MessageIcons icons)
	{
		string title2 = MsgFindResoure(title);
		string strMsg2 = strMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(title2, strMsg2, messageButtons, icons);
	}

	public static DialogResult Show(string title, string strMsg, MessageIcons icons)
	{
		string strtemp = MsgFindResoure(strMsg);
		string strtitemp = MsgFindResoure(title);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp, icons)
			{
				Title = strtitemp
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp, icons)
		{
			Title = strtitemp,
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		}.ShowDialog());
	}

	public static DialogResult Show(string title, string[] strArrMsg, MessageIcons icons)
	{
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(MsgFindResoure(title), strMsg, icons);
	}

	public static DialogResult Show(Window owner, string strMsg)
	{
		string strtemp = MsgFindResoure(strMsg);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp)
			{
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp)
		{
			Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
		}.ShowDialog());
	}

	public static DialogResult Show(Window owner, string[] strArrMsg)
	{
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(owner, strMsg);
	}

	public static DialogResult Show(Window owner, string strMsg, MessageButtons messageButtons)
	{
		string strtemp = MsgFindResoure(strMsg);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp, messageButtons)
			{
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp, messageButtons)
		{
			Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
		}.ShowDialog());
	}

	public static DialogResult Show(Window owner, string[] strArrMsg, MessageButtons messageButtons)
	{
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(owner, strMsg, messageButtons);
	}

	public static DialogResult Show(Window owner, string strMsg, MessageButtons messageButtons, MessageIcons icons)
	{
		string strtemp = MsgFindResoure(strMsg);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp, messageButtons, icons)
			{
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp, messageButtons, icons)
		{
			Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
		}.ShowDialog());
	}

	public static DialogResult Show(Window owner, string[] strArrMsg, MessageButtons messageButtons, MessageIcons icons)
	{
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(owner, strMsg, messageButtons, icons);
	}

	public static DialogResult Show(Window owner, string strMsg, MessageIcons icons)
	{
		string strtemp = MsgFindResoure(strMsg);
		if (IsSdkMode())
		{
			return DialogResult.SDKModel;
		}
		if (Application.Current == null)
		{
			return new HikMessageBox(strtemp, icons)
			{
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new HikMessageBox(strtemp, icons)
		{
			Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
		}.ShowDialog());
	}

	public static DialogResult Show(Window owner, string[] strArrMsg, MessageIcons icons)
	{
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(owner, strMsg, icons);
	}

	private HikMessageBox()
	{
		Initialize();
	}

	private void Initialize()
	{
		InitializeComponent();
		MinButtonVisibility = Visibility.Collapsed;
		OkBtn.Click += (object s, RoutedEventArgs e) =>
		{
			DialogResult = DialogResult.Ok;
		};
		YesBtn.Click += (object s, RoutedEventArgs e) =>
		{
			DialogResult = DialogResult.Yes;
		};
		NoBtn.Click += (object s, RoutedEventArgs e) =>
		{
			DialogResult = DialogResult.No;
		};
		CancelBtn.Click += (object s, RoutedEventArgs e) =>
		{
			DialogResult = DialogResult.Cancel;
		};
		switch (_buttons)
		{
		case MessageButtons.Normal:
		{
			OkBtn.Visibility = Visibility.Visible;
			Button yesBtn4 = YesBtn;
			Button noBtn2 = NoBtn;
			Visibility visibility6 = (CancelBtn.Visibility = Visibility.Collapsed);
			Visibility visibility = (noBtn2.Visibility = visibility6);
			yesBtn4.Visibility = visibility;
			break;
		}
		case MessageButtons.YesOrNoOrCancel:
		{
			OkBtn.Visibility = Visibility.Collapsed;
			Button yesBtn3 = YesBtn;
			Button noBtn = NoBtn;
			Visibility visibility6 = (CancelBtn.Visibility = Visibility.Visible);
			Visibility visibility = (noBtn.Visibility = visibility6);
			yesBtn3.Visibility = visibility;
			break;
		}
		case MessageButtons.YesOrNo:
		{
			Button cancelBtn2 = CancelBtn;
			Visibility visibility = (OkBtn.Visibility = Visibility.Collapsed);
			cancelBtn2.Visibility = visibility;
			Button yesBtn2 = YesBtn;
			visibility = (NoBtn.Visibility = Visibility.Visible);
			yesBtn2.Visibility = visibility;
			break;
		}
		case MessageButtons.OkOrCancel:
		{
			Button yesBtn = YesBtn;
			Visibility visibility = (NoBtn.Visibility = Visibility.Collapsed);
			yesBtn.Visibility = visibility;
			Button cancelBtn = CancelBtn;
			visibility = (OkBtn.Visibility = Visibility.Visible);
			cancelBtn.Visibility = visibility;
			break;
		}
		}
		switch (_icons)
		{
		case MessageIcons.None:
			Icon.Visibility = Visibility.Visible;
			Icon.Source = new BitmapImage(new Uri("/GateWay.Control;component/Resources/default.png", UriKind.Relative));
			break;
		case MessageIcons.Question:
			Icon.Visibility = Visibility.Visible;
			Icon.Source = new BitmapImage(new Uri("/GateWay.Control;component/Resources/ask.png", UriKind.Relative));
			break;
		case MessageIcons.Warning:
			Icon.Source = new BitmapImage(new Uri("/GateWay.Control;component/Resources/waring.png", UriKind.Relative));
			Icon.Visibility = Visibility.Visible;
			break;
		case MessageIcons.Error:
			Icon.Source = new BitmapImage(new Uri("/GateWay.Control;component/Resources/error.png", UriKind.Relative));
			Icon.Visibility = Visibility.Visible;
			break;
		case MessageIcons.Ok:
			Icon.Source = new BitmapImage(new Uri("/GateWay.Control;component/Resources/ok.png", UriKind.Relative));
			Icon.Visibility = Visibility.Visible;
			break;
		}
		Msg.Visibility = (string.IsNullOrEmpty(Message) ? Visibility.Collapsed : Visibility.Visible);
		if (string.IsNullOrEmpty(Message))
		{
			TitleC.Margin = new Thickness(0.0, 20.0, 0.0, 0.0);
		}
		IEnumerable<Button> enumerable = from Button p in Buttons.Children
			where p.Visibility == Visibility.Visible
			select p;
		Button[] array = (enumerable as Button[]) ?? enumerable.ToArray();
		if (array.Length > 2)
		{
			Button[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				array2[num].Width = 66.0;
			}
		}
	}

	private HikMessageBox(string strMsg)
	{
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		Message = strMsg;
		Initialize();
	}

	private HikMessageBox(string strMsg, MessageButtons messageButtons)
	{
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		Message = strMsg;
		_buttons = messageButtons;
		Initialize();
	}

	private HikMessageBox(string strMsg, MessageButtons messageButtons, MessageIcons icon)
	{
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		Message = strMsg;
		_buttons = messageButtons;
		_icons = icon;
		Initialize();
	}

	private HikMessageBox(string strMsg, MessageIcons icon)
	{
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		Message = strMsg;
		_icons = icon;
		Initialize();
	}

	protected override void OnLoaded()
	{
		TitleViewer.Visibility = (string.IsNullOrEmpty(Title) ? Visibility.Collapsed : Visibility.Visible);
		if (MsgScroll.ComputedVerticalScrollBarVisibility == Visibility.Visible)
		{
			MsgScroll.Margin = new Thickness(0.0, 2.0, 0.0, 0.0);
		}
		base.OnLoaded();
	}

	protected override void OnClosed(EventArgs e)
	{
		OkBtn.RemoveEvents();
		YesBtn.RemoveEvents();
		NoBtn.RemoveEvents();
		CancelBtn.RemoveEvents();
		base.OnClosed(e);
		_alivecount--;
		this.RemoveEvents();
	}

	private new DialogResult ShowDialog()
	{
		if (IsSdkMode())
		{
			return DialogResult.None;
		}
		_alivecount++;
		Topmost = true;
		base.ShowDialog();
		return DialogResult;
	}

	private void Close_OnClick(object sender, RoutedEventArgs e)
	{
		Close();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
