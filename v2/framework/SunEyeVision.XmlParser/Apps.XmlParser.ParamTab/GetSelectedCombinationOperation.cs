using System;
using SunEyeVision.Localization;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetSelectedCombinationOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetSelectedCombinationOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		int num = 0;
		if (parentNode is ButtonSelecter)
		{
			num = (parentNode as ButtonSelecter).Type;
		}
		string text = "";
		if (ExtraParams.Length == 0)
		{
			return;
		}
		text = ExtraParams[0];
		if (parentNode == null)
		{
			return;
		}
		SevModule sevModule = null;
		object topBaseNode = parentNode.GetTopBaseNode();
		if (topBaseNode is AlgorithmTabRoot algorithmTabRoot)
		{
			sevModule = algorithmTabRoot.Owner as SevModule;
		}
		if (sevModule == null)
		{
		}
		if (sevModule == null)
		{
			return;
		}
		try
		{
			SevIO sevIO = null;
			if (num == 0)
			{
				sevIO = sevModule.GetInputIOWithLeafByName(text);
				if (sevIO == null && topBaseNode is SubAlgorithmTabRoot subAlgorithmTabRoot)
				{
					sevIO = sevModule.GetInputIOWithLeafByName(AppLocalizationService.UnDoTranslate(text + "_" + subAlgorithmTabRoot.HashCode));
				}
				if (sevIO == null)
				{
					sevIO = sevModule.GetOutputIOWithLeafByName(text);
				}
			}
			if (parentNode is ButtonSelecter buttonSelecter)
			{
				buttonSelecter.ReadOnlyA = false;
			}
			string subscriptionInfo = sevIO.SubscriptionInfo;
			if (string.IsNullOrEmpty(subscriptionInfo))
			{
				subscriptionInfo = sevIO.GetSubscriptionInfo();
				if (!string.IsNullOrEmpty(subscriptionInfo) && parentNode is ButtonSelecter buttonSelecter2)
				{
					buttonSelecter2.ReadOnlyA = true;
				}
			}
			parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", subscriptionInfo);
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
