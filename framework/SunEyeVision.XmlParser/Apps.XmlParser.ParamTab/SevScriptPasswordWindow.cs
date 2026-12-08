using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 脚本密码对话框（原厂 PasswordWindowUI.PasswordSetWindow / PasswordCheckWindow 的等价实现）。
///
/// 取证：ShellModuleControl.decompiled.cs:3836-3888 —— 启用时 PasswordSetWindow 取两次输入，
/// 校验时 PasswordCheckWindow 比对 OriginalPassword；两者都以 IsPasswordOK 判定是否继续。
/// 原厂窗口本身是 PasswordWindowUI 私有资源，本产品按同样的交互语义实现，不复用其资源。
/// </summary>
internal sealed class SevScriptPasswordWindow : Window
{
	private readonly PasswordBox _password = new PasswordBox();
	private readonly PasswordBox _confirm = new PasswordBox();
	private readonly string _original;
	private readonly bool _checkOnly;

	private SevScriptPasswordWindow(string title, bool checkOnly, string original)
	{
		_checkOnly = checkOnly;
		_original = original ?? string.Empty;
		Title = title;
		Width = 300;
		SizeToContent = SizeToContent.Height;
		ResizeMode = ResizeMode.NoResize;
		WindowStartupLocation = WindowStartupLocation.CenterOwner;
		ShowInTaskbar = false;

		StackPanel panel = new StackPanel { Margin = new Thickness(12) };
		panel.Children.Add(new TextBlock { Text = checkOnly ? "请输入脚本密码：" : "请输入新密码：", Margin = new Thickness(0, 0, 0, 4) });
		panel.Children.Add(_password);
		if (!checkOnly)
		{
			panel.Children.Add(new TextBlock { Text = "确认密码：", Margin = new Thickness(0, 8, 0, 4) });
			panel.Children.Add(_confirm);
		}

		StackPanel buttons = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0, 12, 0, 0)
		};
		Button ok = new Button { Content = "确定", Width = 70, IsDefault = true };
		Button cancel = new Button { Content = "取消", Width = 70, Margin = new Thickness(8, 0, 0, 0), IsCancel = true };
		ok.Click += OnOk;
		buttons.Children.Add(ok);
		buttons.Children.Add(cancel);

		panel.Children.Add(buttons);
		Content = panel;
	}

	/// <summary>密码是否通过（原厂 IsPasswordOK）。</summary>
	public bool IsPasswordOk { get; private set; }

	/// <summary>设置新密码；返回 false 表示用户取消。</summary>
	internal static bool TrySetPassword(Window owner, out string password)
	{
		SevScriptPasswordWindow window = new SevScriptPasswordWindow("脚本加密", checkOnly: false, null);
		if (owner != null)
		{
			window.Owner = owner;
		}
		window.ShowDialog();
		password = window.IsPasswordOk ? window._password.Password : null;
		return window.IsPasswordOk;
	}

	/// <summary>校验已有密码；返回 false 表示密码错误或取消。</summary>
	internal static bool Check(Window owner, string original)
	{
		SevScriptPasswordWindow window = new SevScriptPasswordWindow("脚本解密", checkOnly: true, original);
		if (owner != null)
		{
			window.Owner = owner;
		}
		window.ShowDialog();
		return window.IsPasswordOk;
	}

	private void OnOk(object sender, RoutedEventArgs e)
	{
		string password = _password.Password ?? string.Empty;
		if (_checkOnly)
		{
			if (!string.Equals(password, _original, System.StringComparison.Ordinal))
			{
				SevMessageBox.Show("密码错误！", MessageIcons.Error);
				return;
			}
			IsPasswordOk = true;
			DialogResult = true;
			return;
		}

		if (string.IsNullOrWhiteSpace(password))
		{
			SevMessageBox.Show("请输入密码！", MessageIcons.Error);
			return;
		}
		if (!string.Equals(password, _confirm.Password, System.StringComparison.Ordinal))
		{
			SevMessageBox.Show("两次输入的密码不一致！", MessageIcons.Error);
			return;
		}
		IsPasswordOk = true;
		DialogResult = true;
	}
}
