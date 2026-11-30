using System;

namespace VMControls.Interface;

public class NameChangedEventArgs : EventArgs
{
	public int Index;

	public string OldName;

	public string NewName;
}
