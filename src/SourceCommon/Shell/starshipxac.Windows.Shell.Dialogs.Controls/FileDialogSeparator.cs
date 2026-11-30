using System;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public class FileDialogSeparator : FileDialogControl
{
	public override string Text
	{
		get
		{
			return string.Empty;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public FileDialogSeparator()
		: base(string.Empty)
	{
	}

	internal override void Attach(FileDialogBase dialog)
	{
		base.Attach(dialog);
		Dialog.AddSeparator(this);
	}
}
