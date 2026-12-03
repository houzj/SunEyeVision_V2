using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.PasswordWindowUI;

public partial class PasswordCheckWindow : BaseWindow, IComponentConnector
{
	private bool isPasswordOK;

	private bool ifShowPassword;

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

	public string OriginalPassword { get; set; }

	public PasswordCheckWindow()
	{
		InitializeComponent();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		isPasswordOK = false;
		Close();
	}

	private void btnOk_Click(object sender, RoutedEventArgs e)
	{
		bool? flag = CheckPassword(passwordBox.Password);
		if (!flag.HasValue)
		{
			txtPasswordNull.Visibility = Visibility.Visible;
			txtPasswordError.Visibility = Visibility.Collapsed;
			isPasswordOK = false;
		}
		else if (flag == true)
		{
			isPasswordOK = true;
			Close();
		}
		else
		{
			txtPasswordNull.Visibility = Visibility.Collapsed;
			txtPasswordError.Visibility = Visibility.Visible;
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

	private void tbPassword_TextChanged(object sender, TextChangedEventArgs e)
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
