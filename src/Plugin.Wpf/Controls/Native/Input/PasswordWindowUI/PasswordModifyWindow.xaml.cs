using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.PasswordWindowUI;

public partial class PasswordModifyWindow : BaseWindow, IComponentConnector
{
	private bool isPasswordOK;

	private bool ifShowPassword;

	private bool ifShowPasswordNew;

	private bool ifShowPasswordRepeat;

	private Regex re = new Regex("^[0-9a-zA-Z]*$");

	public bool IsPasswordOK => isPasswordOK;

	public bool IfShowPassword
	{
		get
		{
			return ifShowPassword;
		}
		set
		{
			if (ifShowPassword != value)
			{
				if (value)
				{
					tbPassword.Text = passwordBox.Password;
					tbPassword.Visibility = Visibility.Visible;
					passwordBox.Visibility = Visibility.Collapsed;
				}
				else
				{
					passwordBox.Password = tbPassword.Text;
					tbPassword.Visibility = Visibility.Collapsed;
					passwordBox.Visibility = Visibility.Visible;
				}
				ifShowPassword = value;
			}
		}
	}

	public bool IfShowPasswordNew
	{
		get
		{
			return ifShowPasswordNew;
		}
		set
		{
			if (ifShowPasswordNew != value)
			{
				if (value)
				{
					tbPasswordNew.Text = passwordNewBox.Password;
					tbPasswordNew.Visibility = Visibility.Visible;
					passwordNewBox.Visibility = Visibility.Collapsed;
				}
				else
				{
					passwordNewBox.Password = tbPasswordNew.Text;
					tbPasswordNew.Visibility = Visibility.Collapsed;
					passwordNewBox.Visibility = Visibility.Visible;
				}
				ifShowPasswordNew = value;
			}
		}
	}

	public bool IfShowPasswordRepeat
	{
		get
		{
			return ifShowPasswordRepeat;
		}
		set
		{
			if (ifShowPasswordRepeat != value)
			{
				if (value)
				{
					tbPasswordRepeat.Text = passwordBoxRepeat.Password;
					tbPasswordRepeat.Visibility = Visibility.Visible;
					passwordBoxRepeat.Visibility = Visibility.Collapsed;
				}
				else
				{
					passwordBoxRepeat.Password = tbPasswordRepeat.Text;
					tbPasswordRepeat.Visibility = Visibility.Collapsed;
					passwordBoxRepeat.Visibility = Visibility.Visible;
				}
				ifShowPasswordRepeat = value;
			}
		}
	}

	public string OriginalPassword { get; set; }

	public string ModifiedPassword { get; set; } = string.Empty;

	public PasswordModifyWindow(string orgpsw)
	{
		InitializeComponent();
		OriginalPassword = orgpsw;
	}

	private void btnOk_Click(object sender, RoutedEventArgs e)
	{
		bool? flag = CheckPassword(passwordBox.Password);
		bool? flag2 = CheckPassword(passwordNewBox.Password, passwordBoxRepeat.Password);
		if (!flag.HasValue || !flag2.HasValue)
		{
			txtPasswordNull.Visibility = Visibility.Visible;
			txtPasswordError.Visibility = Visibility.Collapsed;
			txtOldPasswordError.Visibility = Visibility.Collapsed;
			isPasswordOK = false;
			return;
		}
		bool? flag3 = flag;
		bool flag4 = true;
		if (flag3 == true == flag4 && flag3.HasValue && flag2 == true)
		{
			isPasswordOK = true;
			ModifiedPassword = passwordNewBox.Password;
			Close();
		}
		else if (flag == true)
		{
			txtOldPasswordError.Visibility = Visibility.Collapsed;
			txtPasswordNull.Visibility = Visibility.Collapsed;
			txtPasswordError.Visibility = Visibility.Visible;
			isPasswordOK = false;
		}
		else
		{
			txtOldPasswordError.Visibility = Visibility.Visible;
			txtPasswordNull.Visibility = Visibility.Collapsed;
			txtPasswordError.Visibility = Visibility.Collapsed;
			isPasswordOK = false;
		}
	}

	private bool? CheckPassword(string pwd)
	{
		if (string.IsNullOrWhiteSpace(pwd))
		{
			return null;
		}
		if (pwd == OriginalPassword)
		{
			return true;
		}
		return false;
	}

	private bool? CheckPassword(string pwd, string pwdRepeat)
	{
		if (string.IsNullOrWhiteSpace(pwd) || string.IsNullOrWhiteSpace(pwdRepeat))
		{
			return null;
		}
		if (pwd == pwdRepeat)
		{
			return true;
		}
		return false;
	}

	private void tb_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = !re.IsMatch(e.Text);
	}

	private void text_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Space)
		{
			e.Handled = true;
		}
	}

	private void CommandBinding_CanExecute(object sender, CanExecuteRoutedEventArgs e)
	{
		e.Handled = true;
	}

	private void TextChanged(object sender, TextChangedEventArgs e)
	{
		TextBox textBox = sender as TextBox;
		TextChange[] array = new TextChange[e.Changes.Count];
		e.Changes.CopyTo(array, 0);
		int offset = array[0].Offset;
		if (array[0].AddedLength > 0)
		{
			string text = textBox.Text;
			if (!re.IsMatch(text))
			{
				textBox.Text = textBox.Text.Remove(offset, array[0].AddedLength);
				textBox.Select(offset, 0);
			}
		}
	}
}
