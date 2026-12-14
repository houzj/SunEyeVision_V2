using System;
using System.Collections;
using System.Collections.Generic;
using SunEyeVision.AppInterface;
using SunEyeVision.Xml;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetFrontCombinationTreeByModuleClassificationOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetFrontCombinationTreeByModuleClassificationOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		string text = "";
		if (ExtraParams.Length != 0)
		{
			text = ExtraParams[0];
		}
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		if (parentNode == null || string.IsNullOrEmpty(text))
		{
			return;
		}
		SevModule vmModule = null;
		object topBaseNode = parentNode.GetTopBaseNode();
		if (topBaseNode is AlgorithmTabRoot)
		{
			AlgorithmTabRoot algorithmTabRoot = topBaseNode as AlgorithmTabRoot;
			if (algorithmTabRoot.Owner != null)
			{
				vmModule = algorithmTabRoot.Owner as SevModule;
			}
		}
		else if (topBaseNode is BaseNode)
		{
			BaseNode baseNode = topBaseNode as BaseNode;
			vmModule = (baseNode as IOwner).Owner as SevModule;
		}
		if (vmModule == null)
		{
			return;
		}
		SevModule vmModule2 = vmModule;
		IList frontCombinationTree = vmModule.GetFrontCombinationTree((SevModule p) => true, "Output", text);
		List<Holder> list = new List<Holder>();
		if (vmModule2 != null)
		{
			DataClassificationParam dataClassificationParam = ((vmModule2.Params.Data as AlgorithmTabRoot).Tabs[0] as Tab).Collection[0] as DataClassificationParam;
			foreach (Holder item in frontCombinationTree)
			{
				if (item.HolderTarget == dataClassificationParam.SelectedModule)
				{
					list.Add(item);
				}
			}
		}
		try
		{
			parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", list);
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
