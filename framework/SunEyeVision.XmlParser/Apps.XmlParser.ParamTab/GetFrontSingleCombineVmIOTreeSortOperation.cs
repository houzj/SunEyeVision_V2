using System;
using System.Collections;
using System.Collections.Generic;
using SunEyeVision.AppInterface;
using SunEyeVision.Core;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 排序规则的订阅参数树（原厂 GetFrontSingleCombineVmIOTreeSortOperation，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataSortModuleControl/Apps.XmlParser.ParamTab/）。
/// 只列本模块自身的输出端口叶子；point 规则按 float 过滤（pointx/pointy），与原厂 4 列取数一致。
/// </summary>
public class GetFrontSingleCombineVmIOTreeSortOperation : IOperation
{
	public string TargetName = "";

	private bool _working = false;

	public bool Working => _working;

	public Setter Executor { get; set; }

	public GetFrontSingleCombineVmIOTreeSortOperation(string TName)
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
		DataSortRule rule = parentNode.GetParentNode() as DataSortRule;
		if (rule == null)
		{
			return;
		}
		SevModule module = rule.GetSevModule();
		if (module == null)
		{
			return;
		}
		string[] types = ExtraParams != null && ExtraParams.Length > 0
			? ExtraParams
			: new[] { rule.TypeName };
		if (types.Length == 1 && string.Equals(types[0], "point", StringComparison.OrdinalIgnoreCase))
		{
			types = new[] { "float" };
		}
		List<Holder> tree = SubscriptionTreeBuilder.Build(module, module.Outputs.GetAllLeafIO(), types);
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
