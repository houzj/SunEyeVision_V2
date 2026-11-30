using System;

namespace SunEyeVision.SourceContracts;

public class ParamValueChangedEventArgs : EventArgs
{
	public string ParamName { get; set; }

	public string OldValue { get; set; }

	public string NewValue { get; set; }
}
