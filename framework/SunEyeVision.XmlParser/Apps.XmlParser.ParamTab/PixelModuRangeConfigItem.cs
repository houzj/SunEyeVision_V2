using System.Collections.ObjectModel;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 像素统计阈值范围条目（原厂 <c>PixelModuRangeConfigItem : IntegerBettween</c> 逐行迁移）。
/// 显示名 = 列表序号（缩进格式），值承载 min_Threshold_i / max_Threshold_i。
/// </summary>
public class PixelModuRangeConfigItem : IntegerBettween
{
	public override string DisplayNameA
	{
		get
		{
			ObservableCollection<object> configList = GetParentNode<PixelModuRangeConfigList>().ConfigList;
			return $"    {configList.IndexOf(this)}";
		}
		set
		{
		}
	}
}
