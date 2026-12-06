// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl.UI.Data/RunParamPickDataExtern.cs:1-80
//   运行参数配置窗专用的子树扩展：带搜索词与「已存在路径」标记的 3 参数版本（框架侧同名 2 参数版本保留不动）。
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.DynamicObjectConfigControl.UI.Data;

public static class RunParamPickDataExtern
{
	public static IList GetInsideRunParamTree(this SevModule sevModule, List<string> filterTypes, string searchWord, IParamList paramList)
	{
		List<SevModule> list = (sevModule as ISevModuleSet).Children.OfType<SevModule>().ToList();
		List<Holder> list2 = new List<Holder>();
		foreach (SevModule item in list)
		{
			item.AddRunParamTreeNode(list2, filterTypes, searchWord, paramList);
		}
		return list2;
	}

	public static void AddRunParamTreeNode(this SevModule sevModule, List<Holder> holderList, List<string> filterTypes, string searchWord, IParamList paramList)
	{
		Holder runParamTreeNode = sevModule.GetRunParamTreeNode(filterTypes, searchWord, paramList);
		if (runParamTreeNode != null)
		{
			holderList.Add(runParamTreeNode);
		}
	}

	public static Holder GetRunParamTreeNode(this SevModule sevModule, List<string> filterTypes, string searchWord, IParamList paramList)
	{
		List<NameValueItem> list = null;
		if (sevModule is SevModuleSet sevModuleSet)
		{
			list = new List<NameValueItem>();
			IEnumerable<NameValueItem> enumerable = (sevModuleSet.Params.GetParamRoot().FindBaseNodeByName(SevModuleExtern.GroupParamsName) as IChildren).Children.OfType<NameValueItem>();
			foreach (NameValueItem item in enumerable)
			{
				if (filterTypes.Contains(item.GetPropertyValueByName("CloneSource")?.GetType().Name) && (item.MultiLanguageDisplayNameA?.Contains(searchWord)).Value)
				{
					list.Add(item);
				}
			}
		}
		else
		{
			list = sevModule.Params.GetParamRoot().GetAllItems().Where((NameValueItem p) =>
			{
				if (p is IGroupRunParam groupRunParam)
				{
					if (p.CustomVisibleA && p.GroupRunParamEnable && filterTypes.Contains(p.GetType().Name) && (p.MultiLanguageDisplayNameA?.Contains(searchWord)).Value)
					{
						return p.AccessMode?.ToLower() == "rw" || !string.IsNullOrEmpty(groupRunParam.DisplayForGroupType);
					}
				}
				return false;
			}).ToList();
		}
		if (list != null && list.Count > 0)
		{
			return new ExpendHolder
			{
				DisplayNameA = "%" + sevModule.Name + "%",
				HolderTarget = sevModule,
				filterTypes = filterTypes,
				searchWord = searchWord,
				ParamList = paramList
			};
		}
		return null;
	}
}
