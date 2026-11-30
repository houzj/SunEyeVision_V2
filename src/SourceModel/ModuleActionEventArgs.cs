using System;

namespace SunEyeVision.SourceModel;

public class ModuleActionEventArgs : EventArgs
{
	public string ActionName;

	public string ModuleName;

	public string NewModuleName;
}
