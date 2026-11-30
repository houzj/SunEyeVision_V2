using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public class FileDialogMenu : FileDialogControl
{
	private string text;

	private readonly Collection<FileDialogMenuItem> items;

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

	public IReadOnlyList<FileDialogMenuItem> Items => items;

	public FileDialogMenu(string text, params FileDialogMenuItem[] menuItems)
		: this(string.Empty, text, menuItems)
	{
	}

	public FileDialogMenu(string name, string text, params FileDialogMenuItem[] menuItems)
		: base(name)
	{
		this.text = text ?? string.Empty;
		items = ((menuItems == null) ? new Collection<FileDialogMenuItem>() : new Collection<FileDialogMenuItem>(menuItems));
	}

	internal override void Attach(FileDialogBase dialog)
	{
		base.Attach(dialog);
		Dialog.AddMenu(this, text);
		foreach (FileDialogMenuItem item in items)
		{
			item.Menu = this;
			Dialog.AddMenuItem(this, item, item.Text);
			item.Attach(dialog);
		}
	}
}
