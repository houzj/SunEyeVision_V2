// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl.UI.Data/ExpendHolder.cs:1-135
//   运行参数树上的「模块」节点：展开时懒加载该模块下允许作为运行参数的参数项，
//   并按「已存在路径」把已在组里的参数预先勾上。
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.DynamicObjectConfigControl.UI.Data;

public class ExpendHolder : Holder
{
	public static List<string> CheckedParams;

	public List<string> filterTypes;

	public string searchWord;

	private bool _IsExpanded;

	private bool isLoaded;

	public IParamList ParamList { get; set; }

	public bool IsExpanded
	{
		get
		{
			return _IsExpanded;
		}
		set
		{
			if (_IsExpanded != value)
			{
				_IsExpanded = value;
				OnPropertyChanged("IsExpanded");
				if (!isLoaded & value)
				{
					OnPropertyChanged("EnumEntrysA");
				}
			}
		}
	}

	public override ObservableCollection<object> EnumEntrysA
	{
		get
		{
			if (!isLoaded)
			{
				isLoaded = true;
				List<NameValueItem> list = null;
				if (HolderTarget is SevModuleSet sevModuleSet)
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
					AlgorithmTabRoot paramRoot = (HolderTarget as SevModule).Params.GetParamRoot();
					try
					{
						paramRoot.GetItemsValueUnit();
					}
					catch (Exception ex)
					{
						LogHelper.Error((HolderTarget as SevModule).Name + " GetItemsValueUnit error: " + ex.Message);
					}
					list = paramRoot.GetAllItems().Where((NameValueItem p) =>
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
				foreach (NameValueItem item2 in list)
				{
					Holder holder = new Holder
					{
						DisplayNameA = item2.DisplayNameA,
						HolderTarget = item2
					};
					holder.ParentTree = this;
					if (ParamList != null && ParamList.ParamList.Count > 0)
					{
						foreach (string param in ParamList.ParamList)
						{
							bool flag = ((CheckedParams != null && CheckedParams.Contains(param)) ? true : false);
							if (!ParamConfigDataBase.CheckParam(holder.HolderTarget, param, flag))
							{
								continue;
							}
							if (!flag)
							{
								holder.CheckEnabled = true;
								CheckedParams?.Add(param);
							}
							break;
						}
					}
					EnumEntrys.Add(holder);
				}
			}
			return EnumEntrys;
		}
		set
		{
			if (EnumEntrys != value)
			{
				EnumEntrys = value;
			}
		}
	}
}
