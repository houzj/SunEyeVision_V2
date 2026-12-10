using System;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class CheckedChangeEventArgs : EventArgs
{
	public bool Cancel { get; set; }

	public bool OldValue { get; private set; }

	public bool NewValue { get; private set; }

	public CheckedChangeEventArgs(bool oldValue, bool newValue)
	{
		OldValue = oldValue;
		NewValue = newValue;
	}
}
