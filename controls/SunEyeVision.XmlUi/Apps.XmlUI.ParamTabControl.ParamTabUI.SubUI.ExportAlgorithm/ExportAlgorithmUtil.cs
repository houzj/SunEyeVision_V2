using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlUi.ParamTabControl.ParamTabUI.SubUI.ExportAlgorithm;

internal static class ExportAlgorithmUtil
{
	private static bool GetEnableSetInputROI(ISevModule sevModule)
	{
		if (sevModule != null)
		{
			string path = $"{sevModule.ModuleDir}\\{sevModule.ModuleTypeName}.xml";
			if (File.Exists(path))
			{
				string text = File.ReadAllText(path);
				if (text.Contains("\"InputROI\""))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsEnableBySevModule(this EaSevModuleTreeNode node)
	{
		if (node.ModuleType == 2 && !node.IsEnableSetInputROI)
		{
			return false;
		}
		ObservableCollection<EaSevModuleTreeNode> childrenNodes = node.ChildrenNodes;
		if (childrenNodes != null && Enumerable.Count(childrenNodes) > 0)
		{
			return node.ChildrenNodes.Where((EaSevModuleTreeNode n) => n.ModuleType == 2 && !n.IsEnableSetInputROI)?.Count() != node.ChildrenNodes.Count;
		}
		return true;
	}

	private static ObservableCollection<EaSevModuleTreeNode> GetGroupModules(SevModule subModule, EaSevModuleTreeNode moduleTreeNode)
	{
		if (subModule is IMVSGroup { Modules: { Count: >0 } } iMVSGroup)
		{
			moduleTreeNode.ModuleType = 1;
			ObservableCollection<EaSevModuleTreeNode> observableCollection = new ObservableCollection<EaSevModuleTreeNode>();
			foreach (SevModule module in iMVSGroup.Modules)
			{
				EaSevModuleTreeNode eaSevModuleTreeNode = new EaSevModuleTreeNode
				{
					ModuleID = module.ID,
					ModuleName = module.Name,
					ProcedureID = moduleTreeNode.ProcedureID,
					ParentNode = moduleTreeNode,
					IsEnableSetInputROI = GetEnableSetInputROI(module),
					ModuleType = 2
				};
				observableCollection.Add(eaSevModuleTreeNode);
				ObservableCollection<EaSevModuleTreeNode> groupModules = GetGroupModules(module, eaSevModuleTreeNode);
				eaSevModuleTreeNode.ChildrenNodes = groupModules;
			}
			return observableCollection;
		}
		return null;
	}

	public static List<EaSevModuleTreeNode> LoadSevProcessTreeNode(bool isSolution, uint anModuleId = 0u)
	{
		List<EaSevModuleTreeNode> list = new List<EaSevModuleTreeNode>();
		IEnumerable<SevProcedure> enumerable = SevSolution.Instance.Modules.Where((SevModule p) => p is SevProcedure).Cast<SevProcedure>();
		foreach (SevProcedure item2 in enumerable)
		{
			if (isSolution || (!isSolution && anModuleId == item2.ID))
			{
				ObservableCollection<EaSevModuleTreeNode> childrenNodes = new ObservableCollection<EaSevModuleTreeNode>();
				EaSevModuleTreeNode item = new EaSevModuleTreeNode
				{
					ModuleID = item2.ID,
					ModuleName = item2.Name,
					ChildrenNodes = childrenNodes,
					ModuleType = 0
				};
				list.Add(item);
			}
		}
		return list;
	}

	public static List<EaSevModuleTreeNode> LoadSevModuleTreeNode(uint anModuleId)
	{
		List<EaSevModuleTreeNode> list = new List<EaSevModuleTreeNode>();
		SevProcedure sevProcedure = SevSolution.Instance.Modules.FirstOrDefault((SevModule p) => p is SevProcedure sevProcedure2 && sevProcedure2.ID == anModuleId) as SevProcedure;
		ObservableCollection<EaSevModuleTreeNode> observableCollection = new ObservableCollection<EaSevModuleTreeNode>();
		EaSevModuleTreeNode eaSevModuleTreeNode = new EaSevModuleTreeNode
		{
			ModuleID = sevProcedure.ID,
			ModuleName = sevProcedure.Name,
			ChildrenNodes = observableCollection,
			ModuleType = 0
		};
		list.Add(eaSevModuleTreeNode);
		SevModuleCollection<SevModule> modules = sevProcedure.Modules;
		if (modules != null && Enumerable.Count(modules) > 0)
		{
			foreach (SevModule item in modules)
			{
				EaSevModuleTreeNode eaSevModuleTreeNode2 = new EaSevModuleTreeNode
				{
					ModuleID = item.ID,
					ModuleName = item.Name,
					ProcedureID = sevProcedure.ID,
					ParentNode = eaSevModuleTreeNode,
					ModuleType = 2,
					IsEnableSetInputROI = GetEnableSetInputROI(item)
				};
				eaSevModuleTreeNode2.ChildrenNodes = GetGroupModules(item, eaSevModuleTreeNode2);
				if (eaSevModuleTreeNode2.IsEnableBySevModule())
				{
					observableCollection.Add(eaSevModuleTreeNode2);
				}
			}
		}
		return list;
	}

	public static List<EaSevModuleTreeNode> GetAllSevModuleTreeNode(this IList<EaSevModuleTreeNode> sevNodes)
	{
		List<EaSevModuleTreeNode> list = new List<EaSevModuleTreeNode>();
		if (sevNodes != null && sevNodes.Count > 0)
		{
			foreach (EaSevModuleTreeNode sevNode in sevNodes)
			{
				list.Add(sevNode);
				List<EaSevModuleTreeNode> allSevModuleTreeNode = sevNode.ChildrenNodes.GetAllSevModuleTreeNode();
				if (allSevModuleTreeNode != null && allSevModuleTreeNode.Count > 0)
				{
					list.AddRange(allSevModuleTreeNode);
				}
			}
		}
		return list;
	}

	/// <summary>
	/// 导出算法代码。
	/// 本产品算法为 HALCON，不产出原厂 MVD 算法代码；原厂 ExportMVDCode.dll 不再链接。
	/// 保留调用契约：返回 false 并给出文案，由调用方按失败提示，不冒充成功。
	/// </summary>
	public static bool ExportCodeFromData(int nIDEVersion, int nProgLan, string pszPrjName, string pszPrjDir, IEnumerable<EaSevModuleTreeNode> allSevModuleTreeNode, out string errorInfo)
	{
		errorInfo = "本产品算法为 HALCON，不提供导出 MVD 算法代码的功能。";
		return false;
	}
}
