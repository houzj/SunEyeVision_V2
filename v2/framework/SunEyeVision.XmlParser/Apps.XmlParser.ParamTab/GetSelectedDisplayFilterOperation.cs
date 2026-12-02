using System;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Localization;
using SunEyeVision.Xml;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetSelectedDisplayFilterOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetSelectedDisplayFilterOperation(string TName)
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
			if (sevIO == null)
			{
				sevIO = sevModule.Outputs.GetLeafIO(text);
			}
			if (sevIO == null)
			{
				sevIO = sevModule.Outputs.GetLeafIO("%" + text + "%");
			}
			if (sevIO == null)
			{
				GetDisplaySelectedFilter(sevModule, parentNode, TargetName);
			}
			else
			{
				GetOutputSelectedFilter(sevIO, parentNode, TargetName);
			}
		}
	}

	public static void GetDisplaySelectedFilter(SevModule node, NameValueItem parentItem, string TargetName)
	{
		try
		{
			Feature feature = ((SevSolution.Instance[((ISevFullPath)node).FullPath + ".[Display]"] is ParamRoot paramRoot) ? (from a in paramRoot.GetDisplayList().OfType<Object>()
				where a.Name == "Show Text"
				select a).FirstOrDefault() : null)?.Features.Where((FeatureBase a) => a.Name == parentItem.Name).FirstOrDefault() as Feature;
			parentItem.SetPropertyValueByNameNotrigger(TargetName + "A", (feature.Mapping == "NULL") ? feature.Value : node.GetIO(feature.Mapping)?.ModulePathName);
		}
		catch (Exception ex)
		{
			throw new Exception(ex.Message);
		}
	}

	public static void GetOutputSelectedFilter(SevIO thisFilter, NameValueItem parentItem, string TargetName)
	{
		if (parentItem == null || thisFilter == null)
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
