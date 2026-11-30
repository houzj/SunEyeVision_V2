using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.PasswordWindowUI;

public partial class PasswordSetWindow : BaseWindow, IComponentConnector
{
	private bool isPasswordOK;

	private bool ifShowPassword;

	private bool ifShowPasswordRepeat;

	private string txtChWidth = "50,10,0,0";

	private string txtEnWidth = "20,10,0,0";

	private Regex re = new Regex("^[0-9a-zA-Z]*$");

	public string Password { get; set; }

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

	public string TxtWidth
	{
		get
		{
			if (AppLocalizationService.GetLangParm() == "en-us")
			{
				return txtEnWidth;
			}
			return txtChWidth;
		}
	}

	public PasswordSetWindow()
	{
		InitializeComponent();
	}

	private void btnOk_Click(object sender, RoutedEventArgs e)
	{
		bool? flag = CheckPassword(passwordBox.Password, passwordBoxRepeat.Password);
		if (!flag.HasValue)
		{
			txtPasswordNull.Visibility = Visibility.Visible;
			txtPasswordError.Visibility = Visibility.Collapsed;
			isPasswordOK = false;
		}
		else if (flag == true)
		{
			isPasswordOK = true;
			Password = passwordBox.Password;
			Close();
		}
		else
		{
			txtPasswordNull.Visibility = Visibility.Collapsed;
			txtPasswordError.Visibility = Visibility.Visible;
			isPasswordOK = false;
		}
	}

	private bool? CheckPassword(string pwd, string pwdRepeat)
	{
		if (string.IsNullOrWhiteSpace(pwd) && string.IsNullOrEmpty(pwdRepeat))
		{
			return null;
		}
		if (pwd == pwdRepeat)
		{
			return true;
		}
		return false;
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		isPasswordOK = false;
		Close();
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

	private void CommandBinding_CanExecute(object sender, CanExecuteRoutedEventArgs e)
	{
		e.Handled = true;
	}
}
