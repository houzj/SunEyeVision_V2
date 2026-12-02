using System;

namespace SunEyeVision.Controls.Interface;

public class ModuleActionEventArgs : EventArgs
{
	public string ActionName;

	public string ModuleName;

	public string NewModuleName;
}
