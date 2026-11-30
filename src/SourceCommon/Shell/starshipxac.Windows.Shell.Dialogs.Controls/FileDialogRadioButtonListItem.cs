namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public class FileDialogRadioButtonListItem
{
	public string Text { get; set; }

	public FileDialogRadioButtonListItem()
		: this(string.Empty)
	{
	}

	public FileDialogRadioButtonListItem(string text)
	{
		Text = text;
	}
}
