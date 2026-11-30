using System;

namespace SunEyeVision.SourceModel;

public class ParamValueChangedEventArgs : EventArgs
{
	public string ParamName { get; set; }

	public string OldValue { get; set; }

	public string NewValue { get; set; }
}
