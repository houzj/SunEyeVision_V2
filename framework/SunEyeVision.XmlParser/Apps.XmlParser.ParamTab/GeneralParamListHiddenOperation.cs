// 来源：原厂 ImageSourceModuleControl/Apps.XmlParser.ParamTab/GeneralParamListHiddenOperation.cs（41 行）
//   原厂 ImageSourceModuleAlgorithmTab.xml:135,185 声明本 Operation（Trigger）。
//   只改 namespace Apps.XmlParser.ParamTab→SunEyeVision.XmlParser.ParamTab；
//   Apps.Data→SunEyeVision.Data（PropertyManager.DisplayExecute 实际位于此命名空间，非 BaseData）。
//   Executor.TargetObj.GetVmModule→GetSevModule（本仓改名）。
using SunEyeVision.Data;

namespace SunEyeVision.XmlParser.ParamTab;

public class GeneralParamListHiddenOperation : IOperation
{
	public string TargetName = "";

	public bool OriginalValue { get; set; }

	public bool Working { get; private set; } = false;

	public Setter Executor { get; set; }

	public GeneralParamListHiddenOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (Executor?.TargetObj?.GetSevModule() != null && Params.Length != 0)
		{
			PropertyManager.DisplayExecute("ImageSourceType", Params[0].ToString());
		}
		Working = true;
	}

	public void ReOperate()
	{
		if (Executor?.TargetObj?.GetSevModule() != null)
		{
		}
		Working = false;
	}

	public void GetOriginalValue()
	{
		OriginalValue = false;
	}
}
