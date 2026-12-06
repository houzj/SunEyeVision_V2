// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl.UI.Data/DisplayPickData.cs:1-18
//   组/流程显示参数「多选」的数据源：取本模块内部所有显示对象（按 ObjectTypeEnum 全集过滤）。
//   原厂该类与其窗口 Picker 同属 DynamicObjectConfigControl 程序集。
using System;
using System.Linq;
using SunEyeVision.XmlParser;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.DynamicObjectConfigControl.UI.Data;

public class DisplayPickData : PickDataBase
{
	public static readonly string[] allType = (from p in Enum.GetValues(typeof(ObjectTypeEnum)).OfType<ObjectTypeEnum>()
		select p.ToString()).ToArray();

	public override void Init()
	{
		EnumEntrysA = (Node as ISevModuleSet).GetInsideDisplayTree(allType);
	}
}
