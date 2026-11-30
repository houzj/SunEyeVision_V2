using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using SunEyeVision.SourceCommon.HikCostomDialog;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public class FileDialogRadioButtonList : FileDialogControl, IFileDialogIndexedControls
{
	private readonly Collection<FileDialogRadioButtonListItem> items;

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

	public IReadOnlyList<FileDialogRadioButtonListItem> Items => items;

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
				throw new ArgumentOutOfRangeException(ErrorMessages.RadioButtonListIndexOutOfBounds);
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

	public FileDialogRadioButtonList(params FileDialogRadioButtonListItem[] items)
		: this(string.Empty, items)
	{
	}

	public FileDialogRadioButtonList(string name, params FileDialogRadioButtonListItem[] items)
		: base(name)
	{
		this.items = ((items == null) ? new Collection<FileDialogRadioButtonListItem>() : new Collection<FileDialogRadioButtonListItem>(items));
	}

	public virtual void OnSelectedIndexChanged(EventArgs args)
	{
		Interlocked.CompareExchange(ref SelectedIndexChanged, null, null)?.Invoke(this, args);
	}

	public void RaiseSelectedIndexChangedEvent()
	{
		OnSelectedIndexChanged(EventArgs.Empty);
	}

	internal override void Attach(FileDialogBase dialog)
	{
		base.Attach(dialog);
		Dialog.AddRadioButtonList(this);
		for (int i = 0; i < items.Count; i++)
		{
			FileDialogRadioButtonListItem fileDialogRadioButtonListItem = items[i];
			Dialog.AddControlItem(this, i, fileDialogRadioButtonListItem.Text);
		}
		if (0 <= selectedIndex && selectedIndex < items.Count)
		{
			Dialog.SetControlSelectedIndex(this, SelectedIndex);
		}
	}

	internal override void Detach()
	{
		selectedIndex = Dialog.GetControlSelectedIndex(this);
		base.Detach();
	}
}
