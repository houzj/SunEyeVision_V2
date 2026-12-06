// 来源：原厂 DynamicObjectConfigControl/CommonParam.cs:6-25
//   public class CommonParam : NameValueItem
//   CommonItems 为虚属性（默认抛 NotImplementedException，由子类给出行集合）；
//   InniterBusiness 在基类初始化后遍历 CommonItems 中的 IButtonSelecter，逐个初始化选择器。
// 原厂程序集 DynamicObjectConfigControl → 本方新建同名职责程序集 SunEyeVision.DynamicObjectConfigControl；
// 命名空间沿用 SunEyeVision.XmlParser.ParamTab（与原厂 Apps.XmlParser.ParamTab 同形）。
using System;
using System.Collections;
using System.Linq;

namespace SunEyeVision.XmlParser.ParamTab;

public class CommonParam : NameValueItem
{
	public virtual IList CommonItems
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override void InniterBusiness()
	{
		base.InniterBusiness();
		foreach (IButtonSelecter item in CommonItems.OfType<IButtonSelecter>())
		{
			item.Selecter.InniterBusiness();
		}
	}
}
