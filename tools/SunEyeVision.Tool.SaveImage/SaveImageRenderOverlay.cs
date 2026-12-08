using System;
using System.Collections.Generic;
using SunEyeVision.AppInterface;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.SaveImage;

/// <summary>
/// 渲染图叠加图形采集（原厂 SaveImage.dll 的 RenderImage 分支 @0x18003c2d0 的分派输入）。
///
/// 原厂把"哪些对象要叠加"写进 SetSaveStatus（&lt;模块ID&gt;-&lt;对象名&gt;:0/1），
/// 图形本体与像素合成交给平台 SIL 运行时（日志串 "render from cv to sil"、"output from sil to shared"）。
/// 本方无 SIL 渲染通道，改为从订阅模块的 [Display] 参数根取当次图形，交给 ImageSaveOpenCvHelper 自绘。
///
/// 取数通道（三层均为接口，工具 Runtime 不引用参数页框架）：
///   IDisplayObjectList  [Display] 参数根（ParamRoot）按 &lt;模块&gt;Display.xml 产出的对象列表
///   IDisplayObject      TypeA / IsDisplayA：白名单与显示开关（原厂 SaveImageHelper.CheckObject）
///   IGetResultValue     GetValue(uint.MaxValue)：取最新一次执行结果，图形集合为 List&lt;object&gt;
/// </summary>
internal static class SaveImageRenderOverlay
{
	/// <summary>
	/// 采集订阅模块的当次图形。订阅来自 InfoConfig（空格分隔的模块 ID，参数页 AddList_SaveImage 写入）；
	/// 勾选来自 SetSaveStatus 集合体（"&lt;ID&gt;-&lt;对象名&gt;:0/1;"，参数页勾选写入并随方案持久化）。
	/// 未订阅、模块不在流程、无 [Display] 根、对象类型不在白名单、当前不可见或勾选为 0 时跳过。
	/// </summary>
	public static List<object> Collect(SevProcedure root, string infoConfig, string saveStatus)
	{
		List<object> shapes = new List<object>();
		if (root == null || string.IsNullOrWhiteSpace(infoConfig))
		{
			return shapes;
		}

		Dictionary<string, string> states = SaveImageNaming.ParseSaveStatus(saveStatus);
		foreach (string part in infoConfig.Split(' ', StringSplitOptions.RemoveEmptyEntries))
		{
			if (!uint.TryParse(part, out uint moduleId))
			{
				continue;
			}
			SevModule target = root.GetModuleByID(moduleId);
			if (target == null)
			{
				continue;
			}
			IDisplayObjectList displayRoot = SevSolution.Instance[target.FullName + ".[Display]"] as IDisplayObjectList;
			IList<object> displayList = displayRoot?.GetDisplayList();
			if (displayList == null)
			{
				continue;
			}
			foreach (object item in displayList)
			{
				if (!(item is IDisplayObject display)
					|| !SaveImageNaming.IsOverlayTarget(display.TypeA, display.IsDisplayA)
					|| !SaveImageNaming.IsSaveVisible(states, moduleId, display.NameA))
				{
					continue;
				}
				if ((item as IGetResultValue)?.GetValue(uint.MaxValue) is List<object> values)
				{
					shapes.AddRange(values);
				}
			}
		}
		return shapes;
	}
}
