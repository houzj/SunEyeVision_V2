using System;

namespace SunEyeVision.GlobalScriptUI;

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
		case RefrencesType.Core:
			text = RefrencesAssemblyManager.PlatformInstallPath;
			break;
		case RefrencesType.Platform:
			text = RefrencesAssemblyManager.PlatformPath;
			break;
		}
		return text.TrimEnd('\\') + "\\" + Name;
	}
}
