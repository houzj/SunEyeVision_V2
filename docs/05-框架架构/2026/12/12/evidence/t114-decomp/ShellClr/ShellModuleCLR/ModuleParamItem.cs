using System;

namespace ShellModuleCLR;

[Serializable]
public class ModuleParamItem
{
	public string Name;

	public string StructName;

	public string ValueType;

	public bool IsForce;

	public bool IsShow;
}
