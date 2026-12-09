using System;

namespace FrontendUI.WPF.Helper;

public class ControlActionEventArgs : EventArgs
{
	public string ControlName;

	public string ParamName;

	public string ParamValue;
}
