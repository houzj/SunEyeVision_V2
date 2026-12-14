// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GetInternalObjectsTreeOperation.cs（73 行）
//   原厂 Group.xml:3086 声明本 Operation（ObjectSubscriptionCombinationGroup，DropOpenSetter）。
//   本文件为原厂实现逐行照搬，仅机械改名：Apps.Interface→SunEyeVision.AppInterface、
//   Hik.Xml→SunEyeVision.Xml、VM.Core→SunEyeVision.Core、VmModule→SevModule、VmModuleSet→SevModuleSet。
using System;
using System.Collections;
using SunEyeVision.AppInterface;
using SunEyeVision.Xml;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetInternalObjectsTreeOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetInternalObjectsTreeOperation(string TName)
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
		if (vmModule != null && vmModule != null)
		{
			SevModuleSet obj = vmModule as SevModuleSet;
			IList value = ((obj != null) ? obj.GetInternalObjectTree(text) : null);
			try
			{
				parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", value);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
