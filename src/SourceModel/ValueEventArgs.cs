using System;

namespace SunEyeVision.SourceModel;

public class ValueEventArgs : EventArgs
{
	public object Value;

	public uint ExecuteCount;

	public string ValueType;
}
