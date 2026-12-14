namespace Script.Methods;

public class ModuleGroup : ModuleBase
{
	public ModuleBase GetModule(string name)
	{
		ModuleBase moduleBase = new ModuleGroup();
		moduleBase.NodeName = name;
		moduleBase.ParentNode = this;
		moduleBase.objAlgorithm = objAlgorithm;
		return moduleBase;
	}
}
