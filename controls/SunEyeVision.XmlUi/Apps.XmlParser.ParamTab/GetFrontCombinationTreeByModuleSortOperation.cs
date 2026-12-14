// 来源：原厂 DataSortModuleControl/Apps.XmlParser.ParamTab/GetFrontCombinationTreeByModuleSortOperation.cs（87 行）
//   原厂 Group.xml:3334 声明本 Operation（SubscriptionCombinationSort，DropOpenSetter，排序模块组合订阅）。
//   注意：此前已迁移的是 ByModule（非 Sort）与 SingleCombineVmIO 版，本 Sort 版是独立类。
//   本文件为原厂实现逐行照搬，仅机械改名：Apps.Interface→SunEyeVision.AppInterface、
//   Hik.Xml→SunEyeVision.Xml、VM.Core→SunEyeVision.Core、VmModule→SevModule、VmModuleSet→SevModuleSet。
using System;
using System.Collections;
using System.Collections.Generic;
using SunEyeVision.AppInterface;
using SunEyeVision.Xml;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetFrontCombinationTreeByModuleSortOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetFrontCombinationTreeByModuleSortOperation(string TName)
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
			DataSortParam dataSortParam = ((vmModule2.Params.Data as AlgorithmTabRoot).Tabs[0] as Tab).Collection[0] as DataSortParam;
			foreach (Holder item in frontCombinationTree)
			{
				if (item.HolderTarget == dataSortParam.SelectedModule)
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
