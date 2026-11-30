using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.PcUI;

public partial class Decryption : BaseWindow, IComponentConnector
{
	private bool ifShowCode;

	private string _accessAdministatorCode = string.Empty;

	public bool IfShowCode
	{
		get
		{
			return ifShowCode;
		}
		set
		{
			if (ifShowCode == value)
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
			ifShowCode = value;
		}
	}

	public string AccessAdministatorCode => _accessAdministatorCode;

	public string SolutionPath { get; set; }

	public double TextWidth => (AppLocalizationService.GetLang("Language") == "English") ? 153.0 : 125.0;

	public Decryption()
	{
		InitializeComponent();
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		base.OnKeyDown(e);
		if (e.Key == Key.Return && e.OriginalSource is PasswordBox)
		{
			Apply();
		}
	}

	private void ApplyButtonClick(object sender, RoutedEventArgs e)
	{
		Apply();
	}

	private void Apply()
	{
		int nIsCorrect = 0;
		ServerSDKManager.serverSDKManager.mSolutionManager.CheckPassword(SolutionPath, textCodeSet.Password, ref nIsCorrect);
		if (nIsCorrect == 0)
		{
			txtCodeErrorTips.Text = AppLocalizationService.GetLang("密码输入错误");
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
		DialogResult = false;
	}

	private void tb_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		Regex regex = new Regex("^[0-9a-zA-Z]*$");
		e.Handled = !regex.IsMatch(e.Text);
	}

	private void text_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Space)
		{
			e.Handled = true;
		}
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
			txtCodeErrorTips.Text = AppLocalizationService.GetLang("Lang_PasteTextError");
			txtCodeErrorTips.Visibility = Visibility.Visible;
		}
	}
}
