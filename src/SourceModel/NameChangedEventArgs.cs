using System;

namespace SunEyeVision.SourceModel;

public class NameChangedEventArgs : EventArgs
{
	public int Index;

	public string OldName;

	public string NewName;
}
