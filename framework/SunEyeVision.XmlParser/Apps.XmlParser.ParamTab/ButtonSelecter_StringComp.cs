using System;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 字符比较表容器控件（原厂 ButtonSelecter_StringComp）。
/// Bridge 到 Input 分类的动态 IO 容器（StringCompareDynamicIO），由模板渲染行表；
/// InniterBusiness 时按 UserData 恢复真实索引（原厂 ButtonSelecter_StringComp.cs:49-56）。
/// </summary>
public class ButtonSelecter_StringComp : BridgeItemBase
{
	public override void InniterBusiness()
	{
		base.InniterBusiness();
		if (BridgeObjA is StringCompareDynamicIO container)
		{
			container.InitSource();
		}
	}
}
