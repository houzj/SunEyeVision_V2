namespace Script.Methods;

public class VarModule : VarBaseModule
{
	public VarModule(int varModuleid, int nOwnerModuleID)
		: base(varModuleid, nOwnerModuleID)
	{
	}

	public override object GetValue(string param)
	{
		string varValue = "";
		if (GetVarValueString(param, ref varValue) != 0)
		{
			return null;
		}
		return varValue;
	}

	public override int SetValue(string param, string paramValue)
	{
		return SetVarValueString(param, paramValue);
	}
}
