using System.Reflection;
using DesignerModifyDataSource;

namespace FrontendUI.Design;

public class MothodButtonFuncInfo : FuncInfo
{
	public string CurSelectedMethodType { get; set; }

	public string CurSelectedModuleFullName { get; set; }

	public string CurSelectedModuleCommand { get; internal set; }

	public MothodButtonFuncInfo(object ownerObj, MethodInfo prop, string strDisplayName, string strDataPath, string strValueDisplayName)
		: base(ownerObj, prop, strDisplayName, strDataPath, strValueDisplayName)
	{
	}

	public MothodButtonFuncInfo(FuncInfo funcInfo)
		: base(funcInfo.OwnerObjA, funcInfo.TA, funcInfo.DisplayNameA, funcInfo.DataPathA, funcInfo.ValueDisplayNameA)
	{
	}
}
