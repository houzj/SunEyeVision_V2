using System;
using System.Collections.ObjectModel;
using SunEyeVision.SourceCommon.HikCostomDialog;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Controls;

public sealed class FileDialogControlCollection : Collection<FileDialogControl>
{
	internal FileDialogBase Dialog { get; set; }

	public FileDialogControl this[string name]
	{
		get
		{
			foreach (FileDialogControl item in Items)
			{
				if (item.Name == name)
				{
					return item;
				}
				FileDialogGroupBox fileDialogGroupBox;
				if (!((fileDialogGroupBox = item as FileDialogGroupBox) != null))
				{
					continue;
				}
				foreach (FileDialogControl item2 in fileDialogGroupBox.Items)
				{
					if (item2.Name == name)
					{
						return item2;
					}
				}
			}
			return null;
		}
	}

	internal FileDialogControlCollection(FileDialogBase dialog)
	{
		Dialog = dialog;
	}

	protected override void InsertItem(int index, FileDialogControl control)
	{
		base.InsertItem(index, control);
		control.Attach(Dialog);
	}

	protected override void RemoveItem(int index)
	{
		throw new NotSupportedException(ErrorMessages.DialogControlCollectionCannotRemoveControls);
	}
}
