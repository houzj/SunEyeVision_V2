using System;

namespace SunEyeVision.Controls.Interface;

public class NameChangedEventArgs : EventArgs
{
	public int Index;

	public string OldName;

	public string NewName;
}
