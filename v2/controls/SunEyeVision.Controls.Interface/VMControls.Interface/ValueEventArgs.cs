using System;

namespace SunEyeVision.Controls.Interface;

public class ValueEventArgs : EventArgs
{
	public object Value;

	public uint ExecuteCount;

	public string ValueType;
}
