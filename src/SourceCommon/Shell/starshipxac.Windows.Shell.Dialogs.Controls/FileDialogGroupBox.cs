using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public class FileDialogGroupBox : FileDialogControl
{
	private string text;

	private readonly Collection<FileDialogControl> items;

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

	public IReadOnlyList<FileDialogControl> Items => items;

	public FileDialogGroupBox(params FileDialogControl[] controls)
		: this(string.Empty, null, controls)
	{
	}

	public FileDialogGroupBox(string text, params FileDialogControl[] controls)
		: this(string.Empty, text, controls)
	{
	}

	public FileDialogGroupBox(string name, string text, params FileDialogControl[] controls)
		: base(name)
	{
		this.text = text ?? string.Empty;
		items = ((controls == null) ? new Collection<FileDialogControl>() : new Collection<FileDialogControl>(controls));
	}

	internal override void Attach(FileDialogBase dialog)
	{
		base.Attach(dialog);
		Dialog.StartVisualGroup(this, text);
		foreach (FileDialogControl item in Items)
		{
			item.Attach(Dialog);
		}
		Dialog.EndVisualGroup();
	}

	internal override void Detach()
	{
		foreach (FileDialogControl item in Items)
		{
			item.Detach();
		}
		base.Detach();
	}
}
