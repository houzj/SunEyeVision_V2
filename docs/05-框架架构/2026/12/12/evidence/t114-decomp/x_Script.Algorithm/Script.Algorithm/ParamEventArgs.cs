using System;

namespace Script.Algorithm;

public class ParamEventArgs : EventArgs
{
	public int Status { get; set; }

	public string ParamName { get; set; }

	public string ParamValue { get; set; }
}
