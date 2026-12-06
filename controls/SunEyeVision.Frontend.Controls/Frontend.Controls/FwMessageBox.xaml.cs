using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using SunEyeVision.Localization;

namespace SunEyeVision.Frontend.Controls;

public partial class FwMessageBox : BaseWindow, INotifyPropertyChanged, IComponentConnector
{
	private readonly MessageButtons _buttons;

	private readonly MessageIcons _icons = MessageIcons.None;

	private string _message;

	private DialogResult _dialogResult;

	private static int _alivecount = 0;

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
		string queryString = $"select CommandLine from Win32_Process where ProcessID={id}";
		using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(queryString))
		{
			using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementObject item in managementObjectCollection)
			{
				list.Add((string)item["CommandLine"]);
			}
		}
		return list;
	}

	public static string MsgFindResoure(string strMsg)
	{
		try
		{
			return AppLocalizationService.GetLang(strMsg);
		}
		catch (Exception)
		{
			return strMsg;
		}
	}

	public static DialogResult Show(string strMsg)
	{
		string MsgContent = MsgFindResoure(strMsg);
		if (Application.Current == null)
		{
			return new FwMessageBox(MsgContent).ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(MsgContent)
		{
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		}.ShowDialog());
	}

	public static DialogResult Show(string[] strArrMsg)
	{
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(strMsg);
	}

	public static DialogResult Show(string strMsg, MessageButtons messageButtons)
	{
		string strtemp = MsgFindResoure(strMsg);
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp, messageButtons).ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp, messageButtons)
		{
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		}.ShowDialog());
	}

	public static DialogResult Show(string[] strArrMsg, MessageButtons messageButtons)
	{
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(strMsg, messageButtons);
	}

	public static DialogResult Show(string strMsg, MessageButtons messageButtons, MessageIcons icons)
	{
		string strtemp = MsgFindResoure(strMsg);
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp, messageButtons, icons).ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp, messageButtons, icons)
		{
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		}.ShowDialog());
	}

	public static DialogResult Show(string[] strArrMsg, MessageButtons messageButtons, MessageIcons icons)
	{
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(strMsg, messageButtons, icons);
	}

	public static DialogResult Show(string strMsg, MessageIcons icons)
	{
		string strtemp = MsgFindResoure(strMsg);
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp, icons).ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp, icons)
		{
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		}.ShowDialog());
	}

	public static DialogResult Show(string[] strArrMsg, MessageIcons icons)
	{
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(strMsg, icons);
	}

	public static FwMessageBox CreateMessageBox(string strMsg, MessageIcons icons)
	{
		string strtemp = MsgFindResoure(strMsg);
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp, icons);
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp, icons)
		{
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		});
	}

	public static FwMessageBox CreateMessageBox(string[] strArrMsg, MessageIcons icons)
	{
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return CreateMessageBox(strMsg, icons);
	}

	public static DialogResult Show(Window owner, string title, string strMsg)
	{
		string strtemp = MsgFindResoure(strMsg);
		string strtitemp = MsgFindResoure(title);
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp)
			{
				Title = strtitemp,
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp)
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
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp, messageButtons)
			{
				Title = strtitemp,
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp, messageButtons)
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
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp, messageButtons, icons)
			{
				Title = strtitemp,
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp, messageButtons, icons)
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
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp, icons)
			{
				Title = strtitemp,
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp, icons)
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
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp)
			{
				Title = strtitemp
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp)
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
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp, messageButtons)
			{
				Title = strtitemp
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp, messageButtons)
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
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp, messageButtons, icons)
			{
				Title = strtitemp
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp, messageButtons, icons)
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
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp, icons)
			{
				Title = strtitemp
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp, icons)
		{
			Title = strtitemp,
			Owner = ((Application.Current == null) ? null : ((Application.Current.MainWindow == null) ? null : (Application.Current.MainWindow.IsActive ? Application.Current.MainWindow : null)))
		}.ShowDialog());
	}

	public static DialogResult Show(string title, string[] strArrMsg, MessageIcons icons)
	{
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		string title2 = MsgFindResoure(title);
		return Show(title2, strMsg, icons);
	}

	public static DialogResult Show(Window owner, string strMsg)
	{
		string strtemp = MsgFindResoure(strMsg);
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp)
			{
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp)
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
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp, messageButtons)
			{
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp, messageButtons)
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
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp, messageButtons, icons)
			{
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp, messageButtons, icons)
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
		if (Application.Current == null)
		{
			return new FwMessageBox(strtemp, icons)
			{
				Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
			}.ShowDialog();
		}
		return Application.Current.Dispatcher.Invoke(() => new FwMessageBox(strtemp, icons)
		{
			Owner = ((owner == null) ? null : (owner.IsActive ? owner : null))
		}.ShowDialog());
	}

	public static DialogResult Show(Window owner, string[] strArrMsg, MessageIcons icons)
	{
		string strMsg = strArrMsg.Aggregate((string first, string next) => MsgFindResoure(first) + MsgFindResoure(next));
		return Show(owner, strMsg, icons);
	}

	private FwMessageBox()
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
			FWButton yesBtn4 = YesBtn;
			FWButton noBtn2 = NoBtn;
			Visibility visibility6 = (CancelBtn.Visibility = Visibility.Collapsed);
			Visibility visibility = (noBtn2.Visibility = visibility6);
			yesBtn4.Visibility = visibility;
			break;
		}
		case MessageButtons.YesOrNoOrCancel:
		{
			OkBtn.Visibility = Visibility.Collapsed;
			FWButton yesBtn3 = YesBtn;
			FWButton noBtn = NoBtn;
			Visibility visibility6 = (CancelBtn.Visibility = Visibility.Visible);
			Visibility visibility = (noBtn.Visibility = visibility6);
			yesBtn3.Visibility = visibility;
			break;
		}
		case MessageButtons.YesOrNo:
		{
			FWButton cancelBtn2 = CancelBtn;
			Visibility visibility = (OkBtn.Visibility = Visibility.Collapsed);
			cancelBtn2.Visibility = visibility;
			FWButton yesBtn2 = YesBtn;
			visibility = (NoBtn.Visibility = Visibility.Visible);
			yesBtn2.Visibility = visibility;
			break;
		}
		case MessageButtons.OkOrCancel:
		{
			FWButton yesBtn = YesBtn;
			Visibility visibility = (NoBtn.Visibility = Visibility.Collapsed);
			yesBtn.Visibility = visibility;
			FWButton cancelBtn = CancelBtn;
			visibility = (OkBtn.Visibility = Visibility.Visible);
			cancelBtn.Visibility = visibility;
			break;
		}
		}
		switch (_icons)
		{
		case MessageIcons.None:
			Icon.Visibility = Visibility.Visible;
			Icon.Source = new BitmapImage(new Uri("/SunEyeVision.Frontend.Resources;component/ImageResources/default.png", UriKind.Relative));
			break;
		case MessageIcons.Question:
			Icon.Visibility = Visibility.Visible;
			Icon.Source = new BitmapImage(new Uri("/SunEyeVision.Frontend.Resources;component/ImageResources/ask.png", UriKind.Relative));
			break;
		case MessageIcons.Warning:
			Icon.Source = new BitmapImage(new Uri("/SunEyeVision.Frontend.Resources;component/ImageResources/waring.png", UriKind.Relative));
			Icon.Visibility = Visibility.Visible;
			break;
		case MessageIcons.Error:
			Icon.Source = new BitmapImage(new Uri("/SunEyeVision.Frontend.Resources;component/ImageResources/error.png", UriKind.Relative));
			Icon.Visibility = Visibility.Visible;
			Width = 390.0;
			Height = 256.0;
			MsgRow.Height = new GridLength(155.0);
			MsgScroll.MaxHeight = 155.0;
			Msg.MaxWidth = 388.0;
			break;
		case MessageIcons.Ok:
			Icon.Source = new BitmapImage(new Uri("/SunEyeVision.Frontend.Resources;component/ImageResources/ok.png", UriKind.Relative));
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
			foreach (Button button in array2)
			{
				button.Width = 66.0;
			}
		}
	}

	private FwMessageBox(string strMsg)
	{
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		Message = strMsg;
		Initialize();
	}

	private FwMessageBox(string strMsg, MessageButtons messageButtons)
	{
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		Message = strMsg;
		_buttons = messageButtons;
		Initialize();
	}

	private FwMessageBox(string strMsg, MessageButtons messageButtons, MessageIcons icon)
	{
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		Message = strMsg;
		_buttons = messageButtons;
		_icons = icon;
		Initialize();
	}

	private FwMessageBox(string strMsg, MessageIcons icon)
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
		_alivecount++;
		base.ShowDialog();
		return DialogResult;
	}

	private void Close_OnClick(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void GetInfo_Click(object sender, RoutedEventArgs e)
	{
		string path = AppDomain.CurrentDomain.BaseDirectory + "\\log\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + "ExternError.txt";
		TextWriter textWriter = null;
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			textWriter = File.CreateText(path);
			string message = Message;
			textWriter.Write(message);
			textWriter.Flush();
		}
		finally
		{
			textWriter?.Close();
		}
		try
		{
			Process.Start("explorer.exe", Path.GetFullPath(path));
		}
		catch
		{
		}
	}

}
