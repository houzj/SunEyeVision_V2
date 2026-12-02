using System;
using System.Collections;
using SunEyeVision.AppInterface;
using SunEyeVision.Xml;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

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
		SevModule sevModule = (baseNode as IOwner).Owner as SevModule;
		SevModule customObj = (sevModule as SevModuleSet).ProcedureCommunicaitonModule as SevModule;
		IList frontFilterTree = sevModule.GetFrontFilterTree((SevModule p) => true, "Output", ExtraParams, IsIncludeSelf: true, IsIncludeInside: true, IsNeedNull: false, IsGlobalVar: true, "", isNeedTS: true, customObj);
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
