using System;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public class FileDialogCheckBox : FileDialogControl
{
	private string text;

	private bool isChecked;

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

	public bool IsChecked
	{
		get
		{
			if (Dialog != null)
			{
				isChecked = Dialog.GetCheckBoxChecked(this);
			}
			return isChecked;
		}
		set
		{
			if (isChecked != value)
			{
				isChecked = value;
				if (Dialog != null)
				{
					Dialog.SetCheckBoxChecked(this, isChecked);
				}
			}
		}
	}

	public event EventHandler Checked;

	public event EventHandler Unchecked;

	public FileDialogCheckBox(string text, bool isChecked = false)
		: this(string.Empty, text, isChecked)
	{
	}

	public FileDialogCheckBox(string name, string text, bool isChecked)
		: base(name)
	{
		this.text = text ?? string.Empty;
		this.isChecked = isChecked;
	}

	protected virtual void OnChecked(EventArgs args)
	{
		if (Checked != null)
		{
			Checked(this, args);
		}
	}

	protected virtual void OnUnchecked(EventArgs args)
	{
		if (Unchecked != null)
		{
			Unchecked(this, args);
		}
	}

	internal void RaiseCheckedChangedEvent(bool bChecked)
	{
		if (Enabled)
		{
			if (bChecked)
			{
				OnChecked(EventArgs.Empty);
			}
			else
			{
				OnUnchecked(EventArgs.Empty);
			}
		}
	}

	internal override void Attach(FileDialogBase dialog)
	{
		base.Attach(dialog);
		Dialog.AddCheckBox(this);
		Dialog.SetControlLabel(this, text);
		Dialog.SetCheckBoxChecked(this, isChecked);
	}

	internal override void Detach()
	{
		isChecked = Dialog.GetCheckBoxChecked(this);
		base.Detach();
	}
}
