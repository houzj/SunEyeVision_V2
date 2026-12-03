namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public class FileDialogComboBoxItem
{
	public string Text { get; set; }

	public FileDialogComboBoxItem(string text)
	{
		Text = (string.IsNullOrWhiteSpace(text) ? string.Empty : text);
	}
}
