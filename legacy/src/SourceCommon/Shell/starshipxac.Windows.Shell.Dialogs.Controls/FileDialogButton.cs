using System;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public class FileDialogButton : FileDialogControl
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
				text = value ?? string.Empty;
				if (Dialog != null)
				{
					Dialog.SetControlLabel(this, text);
				}
			}
		}
	}

	public event EventHandler Click;

	public FileDialogButton(string text)
		: this(string.Empty, text)
	{
	}

	public FileDialogButton(string name, string text)
		: base(name)
	{
		this.text = text ?? string.Empty;
	}

	protected virtual void OnClick(EventArgs args)
	{
		if (Click != null)
		{
			Click(this, args);
		}
	}

	internal void RaiseClickEvent()
	{
		if (Enabled)
		{
			OnClick(EventArgs.Empty);
		}
	}

	internal override void Attach(FileDialogBase dialog)
	{
		base.Attach(dialog);
		Dialog.AddButton(this);
		Dialog.SetControlLabel(this, text);
	}
}
