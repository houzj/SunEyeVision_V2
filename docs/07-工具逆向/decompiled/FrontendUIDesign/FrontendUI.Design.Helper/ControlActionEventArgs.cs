using System;

namespace FrontendUI.Design.Helper;

public class ControlActionEventArgs : EventArgs
{
	public string ControlName;

	public string ParamName;

	public string ParamValue;
}
