using System;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript;

[Serializable]
public class ShellRefrences
{
	public string Name { get; set; }

	public RefrencesType refrencesType { get; set; }

	public string FullName()
	{
		string text = "";
		switch (refrencesType)
		{
		case RefrencesType.System:
			text = RefrencesAssemblyManager.SyetemPath;
			break;
		case RefrencesType.GlobalScript:
			text = RefrencesAssemblyManager.GlobalScriptPath;
			break;
		case RefrencesType.GlobalScriptCustom:
			text = RefrencesAssemblyManager.GlobalScriptCustomPath;
			break;
		case RefrencesType.ShellScript:
			text = RefrencesAssemblyManager.ShellScriptPath;
			break;
		case RefrencesType.ShellScriptCustom:
			text = RefrencesAssemblyManager.ShellScriptCusotmPath;
			break;
		case RefrencesType.VM:
			text = RefrencesAssemblyManager.VMPath;
			break;
		case RefrencesType.VmPlatfrom:
			text = RefrencesAssemblyManager.VMPlatformPath;
			break;
		}
		return text + "\\" + Name;
	}
}
