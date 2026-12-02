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
	private static string GetError()
	{
		int nUserLan = ((AppLocalizationService.GetLangType() == "zh-cn") ? 1 : 2);
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)));
		IntPtr source = ExportMVDCode.EXP_GetErrorMsg(nUserLan, intPtr);
		int num = (int)Marshal.PtrToStructure(intPtr, typeof(int));
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		byte[] array = new byte[num];
		Marshal.Copy(source, array, 0, array.Length);
		string text = Encoding.UTF8.GetString(array, 0, array.Length);
		int num2 = text.IndexOf("\0");
		if (num2 > 0)
		{
			text = text.Substring(0, num2);
		}
		LogHelper.objLog.Info(text);
		return text;
	}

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

	public static bool ExportCodeFromData(int nIDEVersion, int nProgLan, string pszPrjName, string pszPrjDir, IEnumerable<EaSevModuleTreeNode> allSevModuleTreeNode, out string errorInfo)
	{
		errorInfo = null;
		uint[] moduleIds = allSevModuleTreeNode.Select((EaSevModuleTreeNode m) => m.ModuleID)?.ToArray();
		uint num = 10485760u;
		uint nDataLen = 0u;
		IntPtr intPtr = Marshal.AllocHGlobal((int)num);
		ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId = new ImvsSdkDefine.IMVS_MODULE_ID_LIST
		{
			nNum = 0,
			anModuleId = new uint[2064]
		};
		uint[] array = moduleIds;
		if (array != null && array.Count() > 0)
		{
			pastModuleId.nNum = moduleIds.Count();
		}
		for (int num2 = 0; num2 < pastModuleId.nNum; num2++)
		{
			pastModuleId.anModuleId[num2] = moduleIds[num2];
		}
		int num3 = ServerSDKAPI.IMVS_GetDataForExportOperator(CSevObjectBase.mhandle, ref pastModuleId, intPtr, num, ref nDataLen);
		if (num3 == -536870894)
		{
			Marshal.FreeHGlobal(intPtr);
			num = nDataLen;
			intPtr = Marshal.AllocHGlobal((int)num);
			num3 = ServerSDKAPI.IMVS_GetDataForExportOperator(CSevObjectBase.mhandle, ref pastModuleId, intPtr, num, ref nDataLen);
		}
		if (num3 != 0)
		{
			SevCoreException ex = new SevCoreException(num3);
			throw ex;
		}
		num3 = ExportMVDCode.EXP_Initialize();
		if (num3 == 0)
		{
			IEnumerable<EaSevModuleTreeNode> enumerable = allSevModuleTreeNode?.Where((EaSevModuleTreeNode v) =>
			{
				int result;
				if (v.IsSelected == true)
				{
					uint[] array2 = moduleIds;
					if (array2 != null && array2.Count() > 0)
					{
						result = (moduleIds.Contains(v.ModuleID) ? 1 : 0);
						goto IL_004a;
					}
				}
				result = 0;
				goto IL_004a;
				IL_004a:
				return (byte)result != 0;
			});
			if (enumerable != null && enumerable.Count() > 0)
			{
				foreach (EaSevModuleTreeNode item in enumerable)
				{
					int moduleID = (int)item.ModuleID;
					ExportMVDCode.ModuleConfig structure = new ExportMVDCode.ModuleConfig
					{
						byROIConfig = 1,
						byReserved = new byte[63]
					};
					IntPtr intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
					Marshal.StructureToPtr(structure, intPtr2, fDeleteOld: true);
					num3 = ExportMVDCode.EXP_SetModuleConfig(moduleID, intPtr2);
					Marshal.FreeHGlobal(intPtr2);
					if (num3 != 0)
					{
						errorInfo = GetError();
						break;
					}
				}
			}
			if (num3 == 0)
			{
				num3 = ExportMVDCode.EXP_ExportCodeFromData(nIDEVersion, nProgLan, pszPrjName, pszPrjDir, intPtr, (int)num);
			}
		}
		if (num3 != 0)
		{
			errorInfo = GetError();
		}
		Marshal.FreeHGlobal(intPtr);
		ExportMVDCode.EXP_UnInitialize();
		return num3 == 0;
	}
}
