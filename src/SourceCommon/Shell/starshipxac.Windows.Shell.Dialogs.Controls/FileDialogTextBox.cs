namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public class FileDialogTextBox : FileDialogControl
{
	private string text;

	public override string Text
	{
		get
		{
			if (Dialog != null)
			{
				text = Dialog.GetEditBoxText(this);
			}
			return text;
		}
		set
		{
			if (!(text == value))
			{
				text = value;
				if (Dialog != null)
				{
					Dialog.SetEditBoxText(this, text);
				}
			}
		}
	}

	public FileDialogTextBox(string text)
		: this(string.Empty, text)
	{
	}

	public FileDialogTextBox(string name, string text)
		: base(name)
	{
		this.text = text ?? string.Empty;
	}

	internal override void Attach(FileDialogBase dialog)
	{
		base.Attach(dialog);
		Dialog.AddEditBox(this, text);
	}

	internal override void Detach()
	{
		text = Dialog.GetEditBoxText(this);
		base.Detach();
	}
}
