using System;
using SunEyeVision.AppInterface;
using SunEyeVision.Localization;
using SunEyeVision.Xml;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetSelectedFilterProcedureCommOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetSelectedFilterProcedureCommOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (ExtraParams == null)
		{
			return;
		}
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		int num = 0;
		if (parentNode is ButtonSelecter)
		{
			num = (parentNode as ButtonSelecter).Type;
		}
		string text = "";
		if (ExtraParams.Length != 0)
		{
			text = ExtraParams[0];
		}
		if (parentNode == null)
		{
			return;
		}
		BaseNode baseNode = parentNode.GetTopBaseNode() as BaseNode;
		if ((baseNode as IOwner)?.Owner is SevModule sevModule)
		{
			SevIO sevIO = null;
			sevIO = sevModule.Inputs.GetLeafIO(text);
			if (sevIO == null && baseNode is SubAlgorithmTabRoot subAlgorithmTabRoot)
			{
				sevIO = sevModule.Inputs.GetLeafIO(AppLocalizationService.UnDoTranslate(text + "_" + subAlgorithmTabRoot.HashCode));
			}
			if (sevIO == null && sevModule is SevModuleSet sevModuleSet)
			{
				sevModule = sevModuleSet.ProcedureCommunicaitonModule as SevModule;
				sevIO = sevModule.Inputs.GetLeafIO(text);
			}
			if (sevIO == null)
			{
				sevIO = sevModule.Outputs.GetLeafIO(text);
			}
			GetOutputSelectedFilter(sevIO, parentNode, TargetName);
		}
	}

	public static void GetOutputSelectedFilter(SevIO thisFilter, NameValueItem parentItem, string TargetName)
	{
		if (thisFilter == null || parentItem == null)
		{
			return;
		}
		string value = null;
		SevIO relateIO = thisFilter.RelateIO;
		if (relateIO != null)
		{
			value = ((!(relateIO is SevConstantIO)) ? thisFilter.SubscriptionInfo : relateIO.Name);
		}
		try
		{
			parentItem.SetPropertyValueByNameNotrigger(TargetName + "A", value);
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
