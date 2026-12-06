// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl.UI.Data/ModulesPickData.cs:1-37
//   「关联模块」批量选择的数据源：按参数类型/名称列出可关联的模块与参数节点。
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.DynamicObjectConfigControl.UI.Data;

public class ModulesPickData : PickDataBase
{
	public string StrModuleName { get; set; }

	public string ParamName { get; internal set; }

	public string ParamDisplayName { get; internal set; }

	public override void Init()
	{
		EnumEntrysA = (Node as SevModuleSet).GetParamsOfEqualTypeTree(new string[3] { StrModuleName, ParamName, ParamDisplayName });
	}

	protected override void GetLeafNode(List<object> leafNodes, IList ls)
	{
		foreach (Holder item in ls.OfType<Holder>())
		{
			if (item.HolderTarget is ISevModuleSet)
			{
				GetLeafNode(leafNodes, item.EnumEntrysA);
			}
			else
			{
				leafNodes.Add(item.HolderTarget);
			}
		}
	}
}
