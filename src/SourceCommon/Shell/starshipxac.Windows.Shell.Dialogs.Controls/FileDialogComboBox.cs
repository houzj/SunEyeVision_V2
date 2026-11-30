using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using SunEyeVision.SourceCommon.HikCostomDialog;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public class FileDialogComboBox : FileDialogControl, IFileDialogIndexedControls
{
	private readonly Collection<FileDialogComboBoxItem> items;

	private int selectedIndex = -1;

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

	public IReadOnlyList<FileDialogComboBoxItem> Items => items;

	public int SelectedIndex
	{
		get
		{
			if (Dialog != null)
			{
				selectedIndex = Dialog.GetControlSelectedIndex(this);
			}
			return selectedIndex;
		}
		set
		{
			if (value < 0 || items.Count <= value)
			{
				throw new ArgumentOutOfRangeException(ErrorMessages.ComboBoxIndexOutsideBounds);
			}
			if (selectedIndex != value)
			{
				selectedIndex = value;
				if (Dialog != null)
				{
					Dialog.SetControlSelectedIndex(this, selectedIndex);
				}
			}
		}
	}

	public event EventHandler SelectedIndexChanged;

	public FileDialogComboBox(params FileDialogComboBoxItem[] items)
		: this(string.Empty, items)
	{
	}

	public FileDialogComboBox(string name, params FileDialogComboBoxItem[] items)
		: base(name)
	{
		this.items = ((items == null) ? new Collection<FileDialogComboBoxItem>() : new Collection<FileDialogComboBoxItem>(items));
	}

	void IFileDialogIndexedControls.RaiseSelectedIndexChangedEvent()
	{
		if (Enabled && SelectedIndexChanged != null)
		{
			SelectedIndexChanged(this, EventArgs.Empty);
		}
	}

	internal override void Attach(FileDialogBase dialog)
	{
		base.Attach(dialog);
		Dialog.AddComboBox(this);
		for (int i = 0; i < items.Count; i++)
		{
			FileDialogComboBoxItem fileDialogComboBoxItem = items[i];
			Dialog.AddControlItem(this, i, fileDialogComboBoxItem.Text);
		}
		selectedIndex = 0;
		if (0 <= selectedIndex && selectedIndex < items.Count)
		{
			Dialog.SetControlSelectedIndex(this, selectedIndex);
		}
	}

	internal override void Detach()
	{
		selectedIndex = Dialog.GetControlSelectedIndex(this);
		base.Detach();
	}
}
