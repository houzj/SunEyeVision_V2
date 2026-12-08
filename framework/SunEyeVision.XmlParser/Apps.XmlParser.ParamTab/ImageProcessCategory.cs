using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 图像合成工具处理列表里的一个算法类别（二值化/形态学/滤波/增强/阴影校正）。
///
/// 原厂：<c>Apps.XmlParser.ParamTab.ImageProcessCategory</c>
/// （artifacts/decomp/combine/ctrl/Apps.XmlParser.ParamTab/ImageProcessCategory.cs:6-53）。
/// 一个类别下的参数项并非都有 <c>AlgorithmIndex</c>：
/// 区间控件（<see cref="IntegerBettween"/> / <see cref="FloatBettween"/>）本身没有算法索引，
/// 其真正的算法参数挂在下级子项上，因此这里把这类子项展开收集。
/// 参数索引与实际取值见 <c>ImageProcessPanel.CreatCategory</c>。
/// </summary>
public class ImageProcessCategory : Category
{
	/// <summary>算法类别索引：1 二值化、2 形态学、3 滤波、4 增强、5 阴影校正。</summary>
	public int TypeIndex;

	/// <summary>
	/// 展开后的算法参数项缓存。原厂用 <c>Dictionary&lt;Category, List&lt;NameValueItem&gt;&gt;</c>
	/// 以自身为键缓存，效果是克隆出的类别会重建缓存；这里用 <see cref="CloneExcludeAttribute"/>
	/// 排除缓存字段，克隆后同样重建，行为一致。
	/// </summary>
	[CloneExclude]
	private List<NameValueItem> _items;

	/// <summary>
	/// 收集本类别真正带 <c>AlgorithmIndex</c> 的参数项（原厂 GetNameValueItems）。
	/// </summary>
	public List<NameValueItem> GetNameValueItems()
	{
		if (_items != null)
		{
			return _items;
		}
		List<NameValueItem> items = new List<NameValueItem>();
		foreach (object item in Items)
		{
			if (!(item is NameValueItem nameValueItem))
			{
				continue;
			}
			if (string.IsNullOrEmpty(nameValueItem.AlgorithmIndex))
			{
				List<NameValueItem> children = null;
				if (nameValueItem is IntegerBettween integerBettween)
				{
					children = integerBettween.Integers.OfType<NameValueItem>()
						.Where(p => !string.IsNullOrEmpty(p.AlgorithmIndex))
						.ToList();
				}
				else if (nameValueItem is FloatBettween floatBettween)
				{
					children = floatBettween.Floats.OfType<NameValueItem>()
						.Where(p => !string.IsNullOrEmpty(p.AlgorithmIndex))
						.ToList();
				}
				if (children != null)
				{
					items.AddRange(children);
				}
			}
			else
			{
				items.Add(nameValueItem);
			}
		}
		_items = items;
		return _items;
	}
}
