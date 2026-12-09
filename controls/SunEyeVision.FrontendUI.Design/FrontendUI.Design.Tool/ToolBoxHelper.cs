using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.FrontendUI.Design.Tool;

public class ToolBoxHelper : SingletonBase<ToolBoxHelper>
{
	private List<string> _showToolsLst = new List<string>();

	private Assembly[] _assemblies;

	private List<ToolBoxItemInfo> _toolBoxItems = null;

	private readonly string _strDesignerToolItemIconFoler = CurrentPathHelper.Instance.GetCurrentPath() + "/Resources/Frontend/";

	private ToolBoxHelper()
	{
	}

	private Assembly GetAssembly(string name)
	{
		_assemblies = _assemblies ?? AppDomain.CurrentDomain.GetAssemblies();
		return (_assemblies == null) ? null : _assemblies.FirstOrDefault((Assembly p) => p.FullName.Equals(name));
	}

	private List<ToolBoxItemInfo> getToolBoxIemsByCrDic(ConcurrentDictionary<string, IReflectionResult> crDic, string strCategory, string TypeName)
	{
		List<ToolBoxItemInfo> list = new List<ToolBoxItemInfo>();
		foreach (string key in crDic.Keys)
		{
			crDic.TryGetValue(key, out var value);
			if (!(value is ClassReflection classReflection) || (strCategory == "基础" && classReflection.CategoryNameA != "基础") || (strCategory == "Layout" && classReflection.CategoryNameA != "Layout") || (strCategory == "其他" && classReflection.CategoryNameA != "其他") || (strCategory == "Chart" && classReflection.CategoryNameA != "Chart"))
			{
				continue;
			}
			string controlIcon = getControlIcon(strCategory, classReflection.DisplayNameA, classReflection.TypeA);
			string category = strCategory;
			if (!string.IsNullOrEmpty(classReflection.CategoryNameA))
			{
				category = classReflection.CategoryNameA;
			}
			string paramObj = key;
			Type type = classReflection.TypeA;
			switch (strCategory)
			{
			default:
				if (!(strCategory == "Chart"))
				{
					if (strCategory == "组件")
					{
						type = typeof(CustomControl);
					}
					else if (strCategory == "数据")
					{
						type = typeof(ExpendChartControl);
					}
					break;
				}
				goto case "基础";
			case "基础":
			case "Layout":
			case "其他":
				paramObj = null;
				break;
			}
			ToolBoxItemInfo item = new ToolBoxItemInfo
			{
				Name = classReflection.DisplayNameA,
				Category = category,
				Type = type,
				TypeName = ((TypeName == "") ? classReflection.TypeA.FullName : ("SunEyeVision.FrontendUI.Design.Controls." + TypeName)),
				Source = controlIcon,
				ParamObj = paramObj,
				IndexGroup = classReflection.IndexGroup
			};
			list.Add(item);
		}
		return list;
	}

	private string getControlIcon(string category, string name, Type viewBoxType)
	{
		string result = _strDesignerToolItemIconFoler + "数据/数据通用.png";
		switch (category)
		{
		case "组件":
			result = _strDesignerToolItemIconFoler + "组件/组件通用.png";
			break;
		case "基础":
			result = _strDesignerToolItemIconFoler + "控件/控件通用.png";
			break;
		case "Layout":
			result = _strDesignerToolItemIconFoler + "容器/容器通用.png";
			break;
		case "其他":
			result = _strDesignerToolItemIconFoler + "控件/控件通用.png";
			break;
		case "Chart":
			result = _strDesignerToolItemIconFoler + "控件/控件通用.png";
			break;
		}
		switch (category)
		{
		case "数据":
		{
			IViewLayoutData viewLayoutData = SingletonBase<ExpendChartViewBoxTypeHelper>.Instance.CreateViewLayoutDataByViewBoxType(viewBoxType);
			if (viewLayoutData != null)
			{
				result = viewLayoutData.IconFilePath;
			}
			break;
		}
		case "组件":
		{
			string text5 = _strDesignerToolItemIconFoler + "Component/" + SwitchImageSourceName(name) + ".png";
			if (File.Exists(text5))
			{
				result = text5;
			}
			break;
		}
		case "Layout":
		{
			string text2 = _strDesignerToolItemIconFoler + "Container/" + SwitchImageSourceName(name) + ".png";
			if (File.Exists(text2))
			{
				result = text2;
			}
			break;
		}
		case "基础":
		{
			string text4 = _strDesignerToolItemIconFoler + "BaseControl/" + SwitchImageSourceName(name) + ".png";
			if (File.Exists(text4))
			{
				result = text4;
			}
			break;
		}
		case "其他":
		{
			string text3 = _strDesignerToolItemIconFoler + "Other/" + SwitchImageSourceName(name) + ".png";
			if (File.Exists(text3))
			{
				result = text3;
			}
			break;
		}
		case "Chart":
		{
			string text = _strDesignerToolItemIconFoler + "ChartControl/" + SwitchImageSourceName(name) + ".png";
			if (File.Exists(text))
			{
				result = text;
			}
			break;
		}
		}
		return result;
	}

	private string SwitchImageSourceName(string controlName)
	{
		string result = string.Empty;
		if (!string.IsNullOrWhiteSpace(controlName))
		{
			result = $"ic_fronted_{controlName}_normal";
		}
		return result;
	}

	private List<ToolBoxItemInfo> getBaseControlToolBoxItems()
	{
		ConcurrentDictionary<string, IReflectionResult> resultDic = SingletonBase<DesignerDataSourceHelper>.Instance.GetResultDic(ReflectionType.BaseControl);
		List<ToolBoxItemInfo> toolBoxIemsByCrDic = getToolBoxIemsByCrDic(resultDic, "基础", "");
		toolBoxIemsByCrDic.Sort((ToolBoxItemInfo x, ToolBoxItemInfo y) =>
		{
			if (x.IndexGroup > y.IndexGroup)
			{
				return 1;
			}
			return (x.IndexGroup == y.IndexGroup) ? x.TypeName.CompareTo(y.TypeName) : (-1);
		});
		return toolBoxIemsByCrDic;
	}

	private List<ToolBoxItemInfo> getContainerToolBoxItems()
	{
		ConcurrentDictionary<string, IReflectionResult> resultDic = SingletonBase<DesignerDataSourceHelper>.Instance.GetResultDic(ReflectionType.BaseControl);
		List<ToolBoxItemInfo> toolBoxIemsByCrDic = getToolBoxIemsByCrDic(resultDic, "Layout", "");
		toolBoxIemsByCrDic.Sort((ToolBoxItemInfo x, ToolBoxItemInfo y) =>
		{
			if (x.IndexGroup > y.IndexGroup)
			{
				return 1;
			}
			return (x.IndexGroup == y.IndexGroup) ? x.TypeName.CompareTo(y.TypeName) : (-1);
		});
		return toolBoxIemsByCrDic;
	}

	private List<ToolBoxItemInfo> getExpendViewBoxToolBoxItems()
	{
		ConcurrentDictionary<string, IReflectionResult> resultDic = SingletonBase<DesignerDataSourceHelper>.Instance.GetResultDic(ReflectionType.ExpendViewBox);
		List<ToolBoxItemInfo> toolBoxIemsByCrDic = getToolBoxIemsByCrDic(resultDic, "数据", "ExpendChartControl");
		toolBoxIemsByCrDic.Sort();
		return toolBoxIemsByCrDic;
	}

	private List<ToolBoxItemInfo> getCustomControlToolBoxItems()
	{
		ConcurrentDictionary<string, IReflectionResult> resultDic = SingletonBase<DesignerDataSourceHelper>.Instance.GetResultDic(ReflectionType.CustomControl);
		List<ToolBoxItemInfo> toolBoxIemsByCrDic = getToolBoxIemsByCrDic(resultDic, "组件", "CustomControl");
		toolBoxIemsByCrDic.Sort();
		return toolBoxIemsByCrDic;
	}

	private List<ToolBoxItemInfo> getOtherControlToolBoxItems()
	{
		ConcurrentDictionary<string, IReflectionResult> resultDic = SingletonBase<DesignerDataSourceHelper>.Instance.GetResultDic(ReflectionType.BaseControl);
		List<ToolBoxItemInfo> toolBoxIemsByCrDic = getToolBoxIemsByCrDic(resultDic, "其他", "");
		toolBoxIemsByCrDic.Sort((ToolBoxItemInfo x, ToolBoxItemInfo y) =>
		{
			if (x.IndexGroup > y.IndexGroup)
			{
				return 1;
			}
			return (x.IndexGroup == y.IndexGroup) ? x.TypeName.CompareTo(y.TypeName) : (-1);
		});
		return toolBoxIemsByCrDic;
	}

	private List<ToolBoxItemInfo> GetChartControlToolBoxItems()
	{
		ConcurrentDictionary<string, IReflectionResult> resultDic = SingletonBase<DesignerDataSourceHelper>.Instance.GetResultDic(ReflectionType.BaseControl);
		List<ToolBoxItemInfo> toolBoxIemsByCrDic = getToolBoxIemsByCrDic(resultDic, "Chart", "");
		toolBoxIemsByCrDic.Sort((ToolBoxItemInfo x, ToolBoxItemInfo y) =>
		{
			if (x.IndexGroup > y.IndexGroup)
			{
				return 1;
			}
			return (x.IndexGroup == y.IndexGroup) ? x.TypeName.CompareTo(y.TypeName) : (-1);
		});
		return toolBoxIemsByCrDic;
	}

	private List<ToolBoxItemInfo> getAllToolBoxItems()
	{
		SingletonBase<DesignerDataSourceHelper>.Instance.UpdateSourceInfo(bVMLoadSuccess: false);
		List<ToolBoxItemInfo> list = new List<ToolBoxItemInfo>();
		list.InsertRange(0, getOtherControlToolBoxItems());
		list.InsertRange(0, GetChartControlToolBoxItems());
		list.InsertRange(0, getContainerToolBoxItems());
		list.InsertRange(0, getBaseControlToolBoxItems());
		list.InsertRange(0, getExpendViewBoxToolBoxItems());
		list.InsertRange(0, getCustomControlToolBoxItems());
		return list;
	}

	public void OnlyShowToolsByCatgorty(string strCatgorty)
	{
		if (_toolBoxItems == null)
		{
			_toolBoxItems = getAllToolBoxItems();
		}
		_showToolsLst = (from t in _toolBoxItems
			where t.Category == strCatgorty
			select t.Name).ToList();
	}

	public void ShowToolsByName(string[] strToolNames)
	{
		if (strToolNames != null)
		{
			if (_toolBoxItems == null)
			{
				_toolBoxItems = getAllToolBoxItems();
			}
			_showToolsLst = (from t in _toolBoxItems
				where strToolNames.Contains(t.Name)
				select t.Name).ToList();
		}
	}

	public void ShowAllTools()
	{
		if (_toolBoxItems == null)
		{
			_toolBoxItems = getAllToolBoxItems();
		}
		_showToolsLst = _toolBoxItems.Select((ToolBoxItemInfo t) => t.Name).ToList();
	}

	public List<ToolBoxItemInfo> GetToolBoxItems()
	{
		if (_toolBoxItems == null)
		{
			_toolBoxItems = getAllToolBoxItems();
		}
		if (_showToolsLst.Count == 0)
		{
			return _toolBoxItems;
		}
		return _toolBoxItems.Where((ToolBoxItemInfo t) => _showToolsLst.Contains(t.Name)).ToList();
	}

	public bool IsControlTypeInToolBoxItems(FrameworkElement fe)
	{
		return IsControlTypeInToolBoxItems(fe.GetType());
	}

	public bool IsControlTypeInToolBoxItems(Type controlType)
	{
		List<ToolBoxItemInfo> toolBoxItems = SingletonBase<ToolBoxHelper>.Instance.GetToolBoxItems();
		ToolBoxItemInfo toolBoxItemInfo = toolBoxItems.FirstOrDefault((ToolBoxItemInfo t) => t.Type == controlType);
		return toolBoxItemInfo != null;
	}
}
