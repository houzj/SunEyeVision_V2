using System;
using System.Collections;
using System.Collections.Generic;
using SunEyeVision.AppInterface;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetFrontFilterTreeByModuleClassificationOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetFrontFilterTreeByModuleClassificationOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		if (parentNode == null || string.IsNullOrEmpty(TargetName))
		{
			return;
		}
		object topBaseNode = parentNode.GetTopBaseNode();
		IOwner owner = null;
		if (topBaseNode is AlgorithmTabRoot)
		{
			owner = parentNode.GetTopBaseNode() as AlgorithmTabRoot;
		}
		if (owner == null || owner.Owner == null)
		{
			return;
		}
		SevModule vmModule = owner.Owner as SevModule;
		SevIO leafIO = vmModule.Inputs.GetLeafIO(ExtraParams[0]);
		if (leafIO == null)
		{
			leafIO = vmModule.Outputs.GetLeafIO(ExtraParams[0]);
		}
		if (leafIO == null)
		{
			return;
		}
		bool isNeedNull = true;
		SevModule vmModule2 = vmModule.GetType().GetProperty("SelectedModule")?.GetValue(vmModule) as SevModule;
		IList frontFilterTreeByOuputIO = leafIO.GetFrontFilterTreeByOuputIO((SevModule p) => true, "Output", IsIncludeSelf: false, IsIncludeInside: false, isNeedNull);
		List<Holder> list = new List<Holder>();
		if (vmModule2 != null)
		{
			foreach (Holder item in frontFilterTreeByOuputIO)
			{
				if (item.HolderTarget == vmModule2)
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
