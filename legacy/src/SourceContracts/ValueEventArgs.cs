using System;

namespace SunEyeVision.SourceContracts;

public class ValueEventArgs : EventArgs
{
	public object Value;

	public uint ExecuteCount;

	public string ValueType;
}
