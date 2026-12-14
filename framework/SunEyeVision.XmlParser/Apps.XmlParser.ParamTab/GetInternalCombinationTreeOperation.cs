// 来源：原厂 DynamicObjectConfigControl/Apps.XmlParser.ParamTab/GetInternalCombinationTreeOperation.cs（72 行）
//   原厂 Group.xml:3022 声明本 Operation（SubscriptionCombinationGroupOfOut，DropOpenSetter）。
//   本文件为原厂实现逐行照搬，仅机械改名：Apps.Interface→SunEyeVision.AppInterface、
//   Hik.Xml→SunEyeVision.Xml、VM.Core→SunEyeVision.Core、VmModule→SevModule。
using System;
using System.Collections;
using SunEyeVision.AppInterface;
using SunEyeVision.Xml;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetInternalCombinationTreeOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetInternalCombinationTreeOperation(string TName)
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
			IList internalCombinationTree = vmModule.GetInternalCombinationTree((SevModule p) => true, "Output", text);
			try
			{
				parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", internalCombinationTree);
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
