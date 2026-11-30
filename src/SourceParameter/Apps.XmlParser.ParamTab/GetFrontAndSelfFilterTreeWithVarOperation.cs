using System;
using System.Collections;
using SunEyeVision.SourceContracts;
using SunEyeVision.SourceCommon.Xml;
using SunEyeVision.SourceModel.Model;

using SunEyeVision.SourceCommon.Interface;

namespace SunEyeVision.SourceParameter.ParamTab;

public class GetFrontAndSelfFilterTreeWithVarOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetFrontAndSelfFilterTreeWithVarOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (ExtraParams == null || ExtraParams.Length < 1)
		{
			return;
		}
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		if (parentNode == null || !(parentNode.GetTopBaseNode() is BaseNode baseNode) || (baseNode as IOwner).Owner == null)
		{
			return;
		}
		VmModule vmModule = (baseNode as IOwner).Owner as VmModule;
		VmModule customObj = (vmModule as VmModuleSet).ProcedureCommunicaitonModule as VmModule;
		IList frontFilterTree = vmModule.GetFrontFilterTree((VmModule p) => true, "Output", ExtraParams, IsIncludeSelf: true, IsIncludeInside: true, IsNeedNull: false, IsGlobalVar: true, "", isNeedTS: true, customObj);
		try
		{
			parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", frontFilterTree);
		}
		catch (Exception ex)
		{
			throw new Exception(ex.Message);
		}
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
