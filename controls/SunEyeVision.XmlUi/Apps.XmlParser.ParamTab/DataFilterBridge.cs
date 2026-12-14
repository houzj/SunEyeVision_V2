// 本方适配层：原厂 ConditionItem.BettweenSubData 通过 VmModule.GetPropertyValueByName("BettweenSubData")
// 读写模块级「Substitute data」字典；本仓 SevModule 无该动态属性通道。
// 用 ConditionalWeakTable 把字典按模块实例保存，语义等价（生命周期随模块），不涉及落库格式变化。
// 与 DataClassificationBridge 各自持有独立表：两个工具的 Substitute 数据互不干扰（忠实原厂按模块隔离）。
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

internal static class DataFilterBridge
{
	private static readonly ConditionalWeakTable<SevModule, Dictionary<string, string>> SubData =
		new ConditionalWeakTable<SevModule, Dictionary<string, string>>();

	internal static Dictionary<string, string> GetBettweenSubData(SevModule module)
	{
		if (module == null)
		{
			return null;
		}
		return SubData.GetValue(module, _ => new Dictionary<string, string>());
	}
}
