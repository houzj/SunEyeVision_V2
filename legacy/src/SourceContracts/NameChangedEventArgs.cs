using System;

namespace SunEyeVision.SourceContracts;

public class NameChangedEventArgs : EventArgs
{
	public int Index;

	public string OldName;

	public string NewName;
}
