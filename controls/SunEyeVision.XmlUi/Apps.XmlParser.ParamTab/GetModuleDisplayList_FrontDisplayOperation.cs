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
/// 再按订阅方已存的勾选状态恢复，供 FrontDisplayItem 展示。
///
/// 本方差异：原厂从平台参数 ModuleDisplayStatus 读 "<对象名>:0/1;"，并把当前模块 ID 写进 ModuleId；
/// 这两个键不在声明包里（本方平台无原生参数表，读取会抛「参数不存在」），
/// 故改为读已声明的 SetSaveStatus 集合体 "<目标ID>-<对象名>:0/1;"（见 SaveImageDisplayHelper.SetSaveStatus）。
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

		Dictionary<string, string> states = SaveImageDisplayHelper.ReadSaveStatus(owner);
		LogHelper.objLog.Info("SetSaveStatus(勾选恢复):" + target.ID);

		ParamRoot displayRoot = SevSolution.Instance[((ISevFullPath)target).FullPath + ".[Display]"] as ParamRoot;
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
			items.Add(new FrontDisplayItem
			{
				Source = display,
				Owner = target,
				Requester = owner,
				IsDisplay = SaveImageDisplayHelper.IsSaveVisible(states, target.ID, display.Name)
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
