using System;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs;

internal interface IFileDialogIndexedControls
{
	int SelectedIndex { get; set; }

	event EventHandler SelectedIndexChanged;

	void RaiseSelectedIndexChangedEvent();
}
