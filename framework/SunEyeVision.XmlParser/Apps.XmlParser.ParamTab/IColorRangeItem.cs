namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 颜色范围条目的最小契约：颜色抽取（<see cref="RangeInfo"/>）与颜色分割（<see cref="ColorSegmentRangeInfo"/>）
/// 两个参数页共用同一个范围列表视图（ColorRangeScrollView），视图只依赖「能否删除」这一个可写属性。
/// 原厂两个模块各自在自己的控件程序集里定义同名 RangeInfo，本方合并到一个程序集后无法同名，
/// 因此用该接口承接视图侧依赖，两个类型仍各自独立（字段与默认值保持原厂各自实现）。
/// </summary>
public interface IColorRangeItem
{
	bool CanDelete { get; set; }
}
