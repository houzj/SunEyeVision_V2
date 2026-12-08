using System;
using System.Collections.Generic;
using SunEyeVision.Core;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 分类判断条件的订阅参数树（原厂 GetFrontSingleCombineVmIOTreeClassificationOperation，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataClassificationModuleControl/Apps.XmlParser.ParamTab/）。
/// 只列本模块自身的输入端口叶子（原厂 module.Inputs.GetAllLeafIO()）。
/// </summary>
public class GetFrontSingleCombineVmIOTreeClassificationOperation : IOperation
{
	public string TargetName = "";

	private bool _working = false;

	public bool Working => _working;

	public Setter Executor { get; set; }

	public GetFrontSingleCombineVmIOTreeClassificationOperation(string TName)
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
		ClassificationConditionItem condition = parentNode.GetParentNode() as ClassificationConditionItem;
		if (condition == null)
		{
			return;
		}
		SevModule module = condition.GetSevModule();
		if (module == null)
		{
			return;
		}
		string[] types = ExtraParams != null && ExtraParams.Length > 0
			? ExtraParams
			: new[] { condition.TypeName };
		List<Holder> tree = SubscriptionTreeBuilder.Build(module, module.Inputs.GetAllLeafIO(), types);
		try
		{
			parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", tree);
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
