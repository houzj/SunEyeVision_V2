using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.SourceCommon.PcUI;

public partial class Encryption : BaseWindow, IComponentConnector
{
	private bool ifShowCheckCode;

	private bool ifShowSetCode;

	private string _accessAdministatorCode = string.Empty;

	public bool IfShowCheckCode
	{
		get
		{
			return ifShowCheckCode;
		}
		set
		{
			if (ifShowCheckCode == value)
			{
				return;
			}
			if (value)
			{
				passwordCheck.Text = textCodeCheck.Password;
				passwordCheck.Visibility = Visibility.Visible;
				textCodeCheck.Visibility = Visibility.Collapsed;
			}
			else
			{
				textCodeCheck.Password = passwordCheck.Text;
				passwordCheck.Visibility = Visibility.Collapsed;
				textCodeCheck.Visibility = Visibility.Visible;
				if (txtCodeErrorTips.Visibility == Visibility.Visible)
				{
					txtCodeErrorTips.Visibility = Visibility.Collapsed;
				}
			}
			ifShowCheckCode = value;
		}
	}

	public bool IfShowSetCode
	{
		get
		{
			return ifShowSetCode;
		}
		set
		{
			if (ifShowSetCode == value)
			{
				return;
			}
			if (value)
			{
				passwordSet.Text = textCodeSet.Password;
				passwordSet.Visibility = Visibility.Visible;
				textCodeSet.Visibility = Visibility.Collapsed;
			}
			else
			{
				textCodeSet.Password = passwordSet.Text;
				passwordSet.Visibility = Visibility.Collapsed;
				textCodeSet.Visibility = Visibility.Visible;
				if (txtCodeErrorTips.Visibility == Visibility.Visible)
				{
					txtCodeErrorTips.Visibility = Visibility.Collapsed;
				}
			}
			ifShowSetCode = value;
		}
	}

	public string AccessAdministatorCode => _accessAdministatorCode;

	public Encryption()
	{
		InitializeComponent();
	}

	private void ApplyButtonClick(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrEmpty(textCodeSet.Password))
		{
			txtCodeErrorTips.Text = AppLocalizationService.GetLang("密码为空");
			txtCodeErrorTips.Visibility = Visibility.Visible;
		}
		else if (textCodeSet.Password != textCodeCheck.Password)
		{
			txtCodeErrorTips.Text = AppLocalizationService.GetLang("Lang_Err") + ": " + AppLocalizationService.GetLang("两次密码不一致");
			txtCodeErrorTips.Visibility = Visibility.Visible;
		}
		else
		{
			_accessAdministatorCode = textCodeSet.Password;
			DialogResult = true;
		}
	}

	private void CancelButtonClick(object sender, RoutedEventArgs e)
	{
		_accessAdministatorCode = "";
		DialogResult = true;
	}

	private void text_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Space)
		{
			e.Handled = true;
		}
	}

	private void tb_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		Regex regex = new Regex("^[0-9a-zA-Z]*$");
		e.Handled = !regex.IsMatch(e.Text);
	}

	private void text_TextChanged(object sender, TextChangedEventArgs e)
	{
		TextBox textBox = sender as TextBox;
		Regex regex = new Regex("^[0-9a-zA-Z]*$");
		if (!regex.IsMatch(textBox.Text))
		{
			TextChange[] array = new TextChange[e.Changes.Count];
			e.Changes.CopyTo(array, 0);
			DelPasteText(textBox, array);
		}
		else if (txtCodeErrorTips.Visibility == Visibility.Visible)
		{
			txtCodeErrorTips.Visibility = Visibility.Collapsed;
		}
	}

	private void CommandBinding_CanExecute(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		e.Handled = true;
	}

	private void DelPasteText(TextBox tb, TextChange[] change)
	{
		if (tb.Text.Length >= change[0].AddedLength)
		{
			int offset = change[0].Offset;
			tb.Text = tb.Text.Remove(offset, change[0].AddedLength);
			tb.Select(offset, 0);
			txtCodeErrorTips.Text = AppLocalizationService.GetLang("Lang_Err") + ": " + AppLocalizationService.GetLang("Lang_PasteTextError");
			txtCodeErrorTips.Visibility = Visibility.Visible;
		}
	}
}
