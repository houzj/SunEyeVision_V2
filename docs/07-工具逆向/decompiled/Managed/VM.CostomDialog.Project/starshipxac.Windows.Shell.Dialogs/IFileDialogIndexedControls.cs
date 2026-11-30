using System;

namespace starshipxac.Windows.Shell.Dialogs;

internal interface IFileDialogIndexedControls
{
	int SelectedIndex { get; set; }

	event EventHandler SelectedIndexChanged;

	void RaiseSelectedIndexChangedEvent();
}
