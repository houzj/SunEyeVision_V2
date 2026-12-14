using System;
using System.Linq;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 比较表「添加」按钮（原厂 AddButtonStringCompare）：
/// 在当前分类里找到字符比较表容器并追加一行（原厂在同类 StringCompare 行里找第一条不可见的复用）。
/// </summary>
public class AddButtonStringCompare : NameValueItem
{
	private DelegateCommand _clickCommand;

	public ICommand ClickCommand => _clickCommand ?? (_clickCommand = new DelegateCommand(AddRow));

	private void AddRow()
	{
		if (GetParentNode() is not Category category)
		{
			throw new InvalidOperationException("字符比较「添加」按钮未挂在参数分类下");
		}
		ButtonSelecter_StringComp table = category.ItemsA.OfType<ButtonSelecter_StringComp>().FirstOrDefault();
		if (table?.BridgeObjA is not StringCompareDynamicIO container)
		{
			throw new InvalidOperationException("字符比较「添加」按钮找不到比较表容器（检查 AlgorithmTab 的 GetCategoryOperation Input 绑定）");
		}
		container.AddIO();
	}

	public override int GetParamUnit()
	{
		return 0;
	}

	public override int SetParamUnit()
	{
		return 0;
	}
}
