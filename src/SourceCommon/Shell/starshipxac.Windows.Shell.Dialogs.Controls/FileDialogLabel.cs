namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public class FileDialogLabel : FileDialogControl
{
	private string text;

	public override string Text
	{
		get
		{
			return text;
		}
		set
		{
			if (!(text == value))
			{
				text = value;
				if (Dialog != null)
				{
					Dialog.SetControlLabel(this, text);
				}
			}
		}
	}

	public FileDialogLabel(string text)
		: this(string.Empty, text)
	{
	}

	public FileDialogLabel(string name, string text)
		: base(name)
	{
		this.text = text ?? string.Empty;
	}

	internal override void Attach(FileDialogBase dialog)
	{
		base.Attach(dialog);
		Dialog.AddLabel(this, text);
	}
}
