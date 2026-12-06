// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl.UI.Data/RunParamPickData.cs:1-36
//   运行参数配置窗左侧参数树的数据源：按类型/搜索词/已存在路径列出子模块的运行参数。
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Core;

namespace SunEyeVision.DynamicObjectConfigControl.UI.Data;

public class RunParamPickData : PickDataBase
{
	public IParamList ParamList = null;

	public List<string> FilterTypes { get; set; }

	public string SearchWord { get; set; }

	public override void Init()
	{
		EnumEntrysA = (Node as SevModule).GetInsideRunParamTree(FilterTypes, SearchWord, ParamList);
	}

	protected override void GetLeafNode(List<object> leafNodes, IList ls)
	{
		foreach (Holder item2 in ls.OfType<Holder>())
		{
			if (item2.HolderTarget is NameValueItem item && item2.OutputEnabled)
			{
				leafNodes.Add(item);
			}
			else
			{
				GetLeafNode(leafNodes, item2.EnumEntrysA);
			}
		}
	}
}
