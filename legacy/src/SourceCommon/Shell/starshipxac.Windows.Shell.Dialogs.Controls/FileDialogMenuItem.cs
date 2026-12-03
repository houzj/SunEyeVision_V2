using System;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public class FileDialogMenuItem : FileDialogControl
{
	private string text;

	public FileDialogMenu Menu { get; internal set; }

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

	public event EventHandler Click;

	public FileDialogMenuItem(string text)
		: this(string.Empty, text)
	{
	}

	public FileDialogMenuItem(string name, string text)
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
		if (Enabled && Click != null)
		{
			Click(this, EventArgs.Empty);
		}
	}
}
