// 来源：原厂 XmlParser/Apps.XmlParser/Apps.XmlParser.ParamTab/GetFrontVmIOTreeOperation.cs（65 行，Managed/Apps.XmlParser.Project 同款）
//   原厂 Group.xml:3053 声明本 Operation（GroupInfoItem SubscriptionFilterGroup，DropOpenSetter）。
//   注意与已迁移的 GetFrontSevIOTreeOperation 是不同类（后者取模块 IO，本类取 leafIO 的前置过滤树）。
//   本文件为原厂实现逐行照搬，仅机械改名：Apps.Interface→SunEyeVision.AppInterface、
//   VM.Core→SunEyeVision.Core、VmModule→SevModule、VmIO→SevIO。
using System;
using System.Collections;
using SunEyeVision.AppInterface;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class GetFrontVmIOTreeOperation : IOperation
{
	public string TargetName = "";

	private bool _Working = false;

	public bool Working => _Working;

	public Setter Executor { get; set; }

	public GetFrontVmIOTreeOperation(string TName)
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
		try
		{
			bool isNeedNull = true;
			IList frontFilterTree = leafIO.GetFrontFilterTree((SevModule p) => true, "Output", IsIncludeSelf: false, IsIncludeInside: false, isNeedNull);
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
