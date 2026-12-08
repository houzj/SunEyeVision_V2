using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.AppInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.Log;
using SunEyeVision.XmlParser;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 显示元素勾选列表（原厂 GetModuleDisplayList_FrontDisplayOperation.cs:11-101）。
///
/// 由编辑按钮打开：读目标模块的 [Display] 定义，按白名单筛出可保存的显示元素，
/// 再按订阅方已存的 ModuleDisplayStatus（"对象名:0/1;"）恢复勾选状态，供 FrontDisplayItem 展示。
/// 打开时把当前目标模块 ID 写入订阅方参数 ModuleId。
/// </summary>
public class GetModuleDisplayList_FrontDisplayOperation : IOperation
{
	public string TargetName = string.Empty;

	private bool _working;

	public bool Working => _working;

	public Setter Executor { get; set; }

	public GetModuleDisplayList_FrontDisplayOperation(string TName)
	{
		TargetName = TName;
	}

	public void Operate(object[] Params, string[] ExtraParams)
	{
		if (ExtraParams == null || ExtraParams.Length < 1)
		{
			return;
		}

		NameValueItem parentNode = Executor.GetParentNode<NameValueItem>();
		if (parentNode == null
			|| !(parentNode.GetTopBaseNode() is AlgorithmTabRoot root)
			|| !(root.Owner is SevModule owner)
			|| !(parentNode.GetParentNode() is SubData subData)
			|| subData.EnumEntrys == null)
		{
			return;
		}

		ButtonSelecter_DisplayObject selector = subData.EnumEntrys.OfType<ButtonSelecter_DisplayObject>().FirstOrDefault();
		if (selector == null)
		{
			return;
		}

		SevModule target = owner.Root.GetModuleByPath(selector.CurValueA);
		if (target == null)
		{
			return;
		}

		owner.Params["ModuleId"] = target.ID.ToString();
		string status = owner.Params["ModuleDisplayStatus"];
		LogHelper.objLog.Info("ModuleDisplayStatus:" + status);

		Dictionary<string, string> states = new Dictionary<string, string>();
		foreach (string pair in (status ?? string.Empty).Split(';'))
		{
			string[] kv = pair.Split(':');
			if (kv.Length == 2)
			{
				states[kv[0]] = kv[1];
			}
		}

		ParamRoot displayRoot = SevSolution.Instance[(target as ISevFullPath).FullPath + ".[Display]"] as ParamRoot;
		if (displayRoot == null)
		{
			return;
		}

		List<FrontDisplayItem> items = new List<FrontDisplayItem>();
		foreach (Object display in displayRoot.GetDisplayList())
		{
			if (!SaveImageDisplayHelper.CheckObject(display) || !SaveImageDisplayHelper.CheckObjectIsDisplay(target, display.NameA))
			{
				continue;
			}
			bool isDisplay = !(states.ContainsKey(display.Name) && states[display.Name] == "0");
			items.Add(new FrontDisplayItem
			{
				Source = display,
				Owner = target,
				Requester = owner,
				IsDisplay = isDisplay
			});
		}

		parentNode.SetPropertyValueByNameNotrigger(TargetName + "A", items);
	}

	public void ReOperate()
	{
	}

	public void GetOriginalValue()
	{
	}
}
