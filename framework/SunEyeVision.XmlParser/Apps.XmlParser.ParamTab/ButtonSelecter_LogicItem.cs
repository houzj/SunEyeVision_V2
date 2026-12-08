namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 逻辑运算数据行区域（原厂 ButtonSelecter_LogicItem，反编译同目录）。
/// BridgeObj 由 AlgorithmTab 的 GetCategoryOperation("Input") 创建为 <see cref="AndModuleDynamicIO"/>，
/// 初始化时同步行序号与 NOT 可用性。
/// </summary>
public class ButtonSelecter_LogicItem : BridgeItemBase
{
	public override void InniterBusiness()
	{
		base.InniterBusiness();
		if (BridgeObjA is AndModuleDynamicIO container)
		{
			container.InitSource();
		}
	}
}
