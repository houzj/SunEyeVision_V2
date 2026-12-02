using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using SunEyeVision.Data;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.Variable;
using SunEyeVision.Xml;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public static class SevModuleExtern
{
	public static string GroupParamsName = "Tab_Run Params";

	private static readonly string[] StrParamNames = new string[6] { "基本参数", "运行参数", "结果显示", "Tab_Basic Params", "Tab_Run Params", "ResultShow" };

	private static readonly string DynamicParamsKey = "DynamicParams";

	public static AlgorithmTabRoot GetParamRoot(this ModuleParam param)
	{
		if (param.Data == null)
		{
			param.Data = new AlgorithmTabRoot(param);
		}
		return param.Data as AlgorithmTabRoot;
	}

	public static void GetFrontOutputItems(this SevIO sevIO, IList allInputDiagramItem)
	{
		if (sevIO.Root.Inputs.Contains(sevIO))
		{
			sevIO.DeGetFrontOutputItems(allInputDiagramItem);
			if (sevIO.Root.Parent != null)
			{
				allInputDiagramItem.Add(sevIO.Root.Parent);
			}
			return;
		}
		foreach (object child in (sevIO.Root as ISevModuleSet).Children)
		{
			allInputDiagramItem.Add(child);
		}
	}

	public static void GetFrontOutputItemsByOutputIO(this SevIO sevIO, IList allInputDiagramItem)
	{
		sevIO.DeGetFrontOutputItems(allInputDiagramItem);
		if (sevIO.Root.Parent != null)
		{
			allInputDiagramItem.Add(sevIO.Root.Parent);
		}
	}

	public static void DeGetFrontOutputItems(this SevIO sevIO, IList allInputDiagramItem)
	{
		IList preModules = sevIO.Root.GetPreModules();
		foreach (SevModule item in preModules)
		{
			if (!allInputDiagramItem.Contains(item))
			{
				allInputDiagramItem.Add(item);
				item.DeGetFrontOutputItems(allInputDiagramItem);
			}
		}
	}

	public static List<SevModule> GetFrontParamItems(this SevIO sevIO)
	{
		List<SevModule> list = new List<SevModule>();
		sevIO.GetFrontOutputItems(list);
		return list;
	}

	public static List<SevModule> GetFrontParamItemsByOutputIO(this SevIO sevIO)
	{
		List<SevModule> list = new List<SevModule>();
		sevIO.GetFrontOutputItemsByOutputIO(list);
		return list;
	}

	public static IList GetFrontFilterTree(this SevIO sevIO, Func<SevModule, bool> predicate, string CategoryName, bool IsIncludeSelf = false, bool IsIncludeInside = false, bool IsNeedNull = true, bool IsGlobalVar = true, string SearchFilter = "", bool IsNeedTs = true)
	{
		List<SevModule> list = sevIO.GetFrontParamItems().Where(predicate).ToList();
		List<Holder> list2 = new List<Holder>();
		string[] ValueType = new string[1] { sevIO.TypeName };
		if (!sevIO.IsOutput && ValueType.Contains("string"))
		{
			Holder holder = new Holder
			{
				DisplayNameA = "外部通讯"
			};
			holder.EnumEntrysA.Add(SevSolution.ExternIO);
			list2.Add(holder);
		}
		foreach (SevModule item2 in list)
		{
			item2.AddOutputTreeNode(sevIO.Root, list2, ValueType, SearchFilter);
		}
		List<Holder> list3 = list2.OrderBy((Holder P) => P.DisplayNameA).ToList();
		if (IsGlobalVar && !sevIO.IsOutput)
		{
			SevModule globalVarModule = GetGlobalVarModule();
			bool flag = globalVarModule != null && globalVarModule.Outputs.FirstOrDefault((SevIO x) => ValueType.Contains(x.TypeName)) != null;
			bool flag2 = false;
			if (!(sevIO.Root is ISevProcedure))
			{
				ISevModule localVarModule = sevIO.Root.GetLocalVarModule(!sevIO.IsOutput);
				flag2 = localVarModule != null && (localVarModule as SevModule).Outputs.FirstOrDefault((SevIO x) => ValueType.Contains(x.TypeName)) != null;
			}
			if (flag | flag2)
			{
				Holder item = new Holder
				{
					DisplayNameA = "Lang_VariableManager",
					HolderTarget = new List<object>
					{
						ValueType,
						!sevIO.IsOutput
					}
				};
				list3.Add(item);
			}
		}
		if (IsNeedNull)
		{
			list3.Insert(0, new Holder
			{
				DisplayNameA = Holder.NullName,
				HolderTarget = "null"
			});
		}
		return list3;
	}

	public static IList GetFrontFilterTreeByOuputIO(this SevIO sevIO, Func<SevModule, bool> predicate, string CategoryName, bool IsIncludeSelf = false, bool IsIncludeInside = false, bool IsNeedNull = true, bool IsGlobalVar = true, string SearchFilter = "", bool IsNeedTs = true)
	{
		List<SevModule> list = sevIO.GetFrontParamItemsByOutputIO().Where(predicate).ToList();
		List<Holder> list2 = new List<Holder>();
		string[] ValueType = new string[1] { sevIO.TypeName };
		if (!sevIO.IsOutput && ValueType.Contains("string"))
		{
			Holder holder = new Holder
			{
				DisplayNameA = "外部通讯"
			};
			holder.EnumEntrysA.Add(SevSolution.ExternIO);
			list2.Add(holder);
		}
		foreach (SevModule item2 in list)
		{
			item2.AddOutputTreeNode(sevIO.Root, list2, ValueType, SearchFilter);
		}
		List<Holder> list3 = list2.OrderBy((Holder P) => P.DisplayNameA).ToList();
		if (IsGlobalVar && !sevIO.IsOutput)
		{
			SevModule globalVarModule = GetGlobalVarModule();
			bool flag = globalVarModule != null && globalVarModule.Outputs.FirstOrDefault((SevIO x) => ValueType.Contains(x.TypeName)) != null;
			ISevModule localVarModule = sevIO.Root.GetLocalVarModule();
			bool flag2 = localVarModule != null && (localVarModule as SevModule).Outputs.FirstOrDefault((SevIO x) => ValueType.Contains(x.TypeName)) != null;
			if (flag | flag2)
			{
				Holder item = new Holder
				{
					DisplayNameA = "Lang_VariableManager",
					HolderTarget = ValueType
				};
				list3.Add(item);
			}
		}
		if (IsNeedNull)
		{
			list3.Insert(0, new Holder
			{
				DisplayNameA = Holder.NullName,
				HolderTarget = "null"
			});
		}
		return list3;
	}

	public static IList GetFrontFilterTree(this SevModule sevModule, Func<SevModule, bool> predicate, string CategoryName, string[] ValueType, bool IsIncludeSelf = false, bool IsIncludeInside = false, bool IsNeedNull = true, bool IsGlobalVar = true, string SearchFilter = "", bool isNeedTS = true, object customObj = null)
	{
		List<SevModule> moduleInfos = sevModule.GetFrontParamItems().Where(predicate).ToList();
		List<Holder> list = new List<Holder>();
		if (isNeedTS && ValueType.Contains("string"))
		{
			Holder holder = new Holder
			{
				DisplayNameA = "外部通讯"
			};
			holder.EnumEntrysA.Add(SevSolution.ExternIO);
			list.Add(holder);
		}
		if (IsIncludeInside && sevModule is ISevModuleSet sevModuleSet)
		{
			sevModuleSet.Children.OfType<SevModule>().ToList().ForEach((SevModule p) =>
			{
				moduleInfos.Add(p);
			});
		}
		if (IsIncludeSelf)
		{
			moduleInfos.Add(sevModule);
		}
		foreach (SevModule item2 in moduleInfos)
		{
			item2.AddOutputTreeNode(sevModule, list, ValueType, SearchFilter);
		}
		List<Holder> list2 = list.OrderBy((Holder P) => P.DisplayNameA).ToList();
		if (IsGlobalVar)
		{
			SevModule globalVarModule = GetGlobalVarModule();
			bool flag = globalVarModule != null && globalVarModule.Outputs.FirstOrDefault((SevIO x) => ValueType.Contains(x.TypeName)) != null;
			ISevModule localVarModule = sevModule.GetLocalVarModule(CategoryName == "Output");
			bool flag2 = localVarModule != null && (localVarModule as SevModule).Outputs.FirstOrDefault((SevIO x) => ValueType.Contains(x.TypeName)) != null;
			object obj = null;
			obj = ((customObj == null) ? new List<object>
			{
				ValueType,
				CategoryName == "Output"
			} : new List<object> { ValueType, customObj });
			if (flag | flag2)
			{
				Holder item = new Holder
				{
					DisplayNameA = "Lang_VariableManager",
					HolderTarget = obj
				};
				list2.Add(item);
			}
		}
		if (IsNeedNull)
		{
			list2.Insert(0, new Holder
			{
				DisplayNameA = Holder.NullName,
				HolderTarget = "null"
			});
		}
		if (IsIncludeSelf)
		{
			foreach (Holder item3 in list2)
			{
				if (item3.HolderTarget is SevModule sevModule2 && sevModule2.Name.Equals(sevModule.Name))
				{
					SevIO sevIO = item3.EnumEntrysA.OfType<SevIO>().FirstOrDefault((SevIO p) => p.Name.Equals("ModuRunTime"));
					if (sevIO != null)
					{
						item3.EnumEntrysA.Remove(sevIO);
						break;
					}
				}
			}
		}
		return list2;
	}

	public static IList GetChildren(this ISevIO sevIO)
	{
		return (sevIO as SevIO).Childs;
	}

	public static IList<object> GetDisplayList(this ISevModule module)
	{
		string text = null;
		string moduleTypeName = module.ModuleTypeName;
		DirectoryInfo directoryInfo = new DirectoryInfo(Path.GetFullPath("./Module(sp)") + "\\x64");
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		foreach (DirectoryInfo directoryInfo2 in directories)
		{
			if ((from p in directoryInfo2.GetDirectories()
				select p.Name).Contains(moduleTypeName))
			{
				text = directoryInfo2.FullName;
				break;
			}
		}
		string fileName = text + "\\" + moduleTypeName + "\\" + moduleTypeName + "Display.xml";
		ParamRoot paramRoot = new ParamRoot();
		paramRoot.loadXml(fileName);
		paramRoot.Owner = module;
		return paramRoot.GetDisplayList();
	}

	public static IList GetInternalModuleSetObjectTree(this ISevModuleSet sevModule, Func<SevModule, bool> predicate, string CategoryName, Func<Object, bool> typePredicate, bool isIncludeInside = false, bool isNeedNull = true)
	{
		List<SevModule> list = sevModule.Children.OfType<IMVSGroup>().Where(predicate).ToList();
		List<Holder> list2 = new List<Holder>();
		foreach (SevModule item in list)
		{
			item.AddObjectNode(list2, typePredicate);
		}
		List<Holder> list3 = list2.OrderBy((Holder P) => P.DisplayNameA).ToList();
		if (isNeedNull)
		{
			list3.Insert(0, new Holder
			{
				DisplayNameA = Holder.NullName,
				HolderTarget = "null"
			});
		}
		return list3;
	}

	public static IList GetInternalCombinationTree(this ISevModuleSet sevModule, Func<SevModule, bool> predicate, string CategoryName, string CategoryStyle, bool isIncludeInside = false, bool isNeedNull = true)
	{
		List<SevModule> list = sevModule.Children.OfType<SevModule>().Where(predicate).ToList();
		List<Holder> list2 = new List<Holder>();
		foreach (SevModule item in list)
		{
			item.AddCombinationNode(sevModule as SevModule, list2, CategoryStyle);
		}
		List<Holder> list3 = list2.OrderBy((Holder P) => P.DisplayNameA).ToList();
		if (isNeedNull)
		{
			list3.Insert(0, new Holder
			{
				DisplayNameA = Holder.NullName,
				HolderTarget = "null"
			});
		}
		return list3;
	}

	public static IList GetParamsOfEqualTypeTree(this SevModuleSet sevModuleSet, string[] ValueType)
	{
		List<Holder> list = new List<Holder>();
		sevModuleSet.AddParamsNode(list, ValueType);
		return list.OrderBy((Holder P) => P.DisplayNameA).ToList();
	}

	public static void AddParamsNode(this SevModuleSet sevModuleSet, List<Holder> holderList, string[] valueType)
	{
		Holder paramsNode = sevModuleSet.GetParamsNode(valueType);
		if (paramsNode != null)
		{
			holderList.Add(paramsNode);
		}
	}

	public static Holder GetParamsNode(this SevModuleSet sevModuleSet, string[] styleType)
	{
		string moduleStrName = styleType[0];
		string text = styleType[1];
		string text2 = styleType[2];
		List<NameValueItem> list = new List<NameValueItem>();
		IEnumerable<SevModule> enumerable = sevModuleSet.Modules.Where((SevModule p) => !(p is ISevModuleSet) && moduleStrName == p.StrModuleName);
		foreach (SevModule item2 in enumerable)
		{
			if (item2.Params.GetParamRoot().FindBaseNodeByName(text) is NameValueItem item)
			{
				list.Add(item);
			}
		}
		foreach (SevModuleSet item3 in sevModuleSet.Modules.OfType<SevModuleSet>())
		{
			IEnumerable<NameValueItem> enumerable2 = (item3.Params.GetParamRoot().FindBaseNodeByName(GroupParamsName) as IChildren).Children.OfType<NameValueItem>();
			foreach (NameValueItem item4 in enumerable2)
			{
				string key = SevModuleSet.HeadPathPre + item4.Name;
				string[] array = StringUtil.UTF8GetString(item3.UserData[key]).Split('.');
				string text3 = array[0];
				string text4 = array[1];
				if (text3 == moduleStrName && text4 == text)
				{
					list.Add(item4);
				}
			}
		}
		List<Holder> list2 = new List<Holder>();
		if (list != null && list.Count > 0)
		{
			Holder holder = new Holder();
			holder.DisplayNameA = "%" + sevModuleSet.ID + " " + sevModuleSet.Name + "%";
			holder.HolderTarget = sevModuleSet;
			Holder holder2 = holder;
			Stack stack = new Stack();
			foreach (NameValueItem item5 in list)
			{
				Holder holder3 = holder2;
				while (stack.Count > 0)
				{
					Holder holder4 = stack.Pop() as Holder;
					if (!holder3.EnumEntrysA.Contains(holder4))
					{
						holder3.EnumEntrysA.Add(holder4);
					}
					holder3 = holder4;
				}
				string text5 = null;
				text5 = ((!(item5.ParamsSource is ISevModuleSet)) ? $"%{(item5.ParamsSource as ISevModule).ID} {(item5.ParamsSource as ISevModule).Name}.{AppLocalizationService.GetLang(item5.DisplayName)}%" : $"%{(item5.ParamsSource as ISevModule).ID} {(item5.ParamsSource as ISevModule).Name}.{AppLocalizationService.GetLang(item5.Name)}%");
				Holder holder5 = new Holder
				{
					DisplayNameA = text5,
					HolderTarget = item5
				};
				holder5.ParentTree = holder2;
				holder3.EnumEntrysA.Add(holder5);
			}
			return holder2;
		}
		return null;
	}

	public static IList GetInsideDisplayTree(this ISevModuleSet sevModule, string[] ValueType)
	{
		return (sevModule as SevModuleSet).GetInternalObjectTree(ValueType, isNeedNull: false);
	}

	public static IList GetInsideSevIOTree(this SevModule sevModule, Func<SevModule, bool> predicate, string CategoryName, string[] ValueType, bool IsIncludeSelf = false, bool IsIncludeInside = false, bool IsNeedNull = true, bool IsGlobalVar = true, string SearchFilter = "")
	{
		List<SevModule> list = (sevModule as ISevModuleSet).Children.OfType<SevModule>().Where(predicate).ToList();
		List<Holder> list2 = new List<Holder>();
		foreach (SevModule item in list)
		{
			item.AddOutputSevIOTreeNode(list2, ValueType, SearchFilter);
		}
		List<Holder> list3 = list2.OrderBy((Holder P) => P.DisplayNameA).ToList();
		if (IsNeedNull)
		{
			list3.Insert(0, new Holder
			{
				DisplayNameA = Holder.NullName,
				HolderTarget = "null"
			});
		}
		return list3;
	}

	public static void BuildBaseNodeTreePath(this BaseNode item, List<Holder> forShownList, Stack stack)
	{
		BaseNode parentObj = item.GetParentNode() as BaseNode;
		if (parentObj != null && parentObj is ISevModule)
		{
			Holder holder = forShownList.Find((Holder p) => p.HolderTarget == parentObj);
			if (holder == null)
			{
				Holder holder2 = new Holder();
				holder2.DisplayNameA = (parentObj as IName).Name;
				holder2.HolderTarget = parentObj;
				holder = holder2;
				forShownList.Add(holder);
			}
			stack.Push(holder);
			parentObj.BuildBaseNodeTreePath(forShownList, stack);
		}
	}

	public static Holder GetRunParamTreeNode(this SevModule sevModule, List<string> filterTypes)
	{
		List<NameValueItem> list = null;
		if (sevModule is SevModuleSet sevModuleSet)
		{
			list = new List<NameValueItem>();
			IEnumerable<NameValueItem> enumerable = (sevModuleSet.Params.GetParamRoot().FindBaseNodeByName(GroupParamsName) as IChildren).Children.OfType<NameValueItem>();
			foreach (NameValueItem item in enumerable)
			{
				if (filterTypes.Contains(item.GetPropertyValueByName("CloneSource").GetType().Name))
				{
					list.Add(item);
				}
			}
		}
		else
		{
			list = sevModule.Params.GetParamRoot().GetAllItems().Where((NameValueItem p) =>
			{
				NameValueItem nameValueItem;
				return p is IGroupRunParam groupRunParam && (nameValueItem = p) != null && nameValueItem.CustomVisibleA && nameValueItem.GroupRunParamEnable && filterTypes.Contains(p.GetType().Name) && (nameValueItem.AccessMode?.ToLower() == "rw" || !string.IsNullOrEmpty(groupRunParam.DisplayForGroupType));
			})
				.ToList();
		}
		List<Holder> forShownList = new List<Holder>();
		if (list != null && list.Count > 0)
		{
			Holder holder = new Holder
			{
				DisplayNameA = "%" + sevModule.Name + "%",
				HolderTarget = sevModule
			};
			Stack stack = new Stack();
			foreach (NameValueItem item2 in list)
			{
				Holder holder2 = holder;
				item2.BuildBaseNodeTreePath(forShownList, stack);
				while (stack.Count > 0)
				{
					Holder holder3 = stack.Pop() as Holder;
					if (!holder2.EnumEntrysA.Contains(holder3))
					{
						holder3.ParentTree = holder2;
						holder2.EnumEntrysA.Add(holder3);
					}
					holder2 = holder3;
				}
				Holder holder4 = new Holder
				{
					DisplayNameA = item2.DisplayNameA,
					HolderTarget = item2
				};
				holder4.ParentTree = holder2;
				holder2.EnumEntrysA.Add(holder4);
			}
			return holder;
		}
		return null;
	}

	public static void AddRunParamTreeNode(this SevModule sevModule, List<Holder> holderList, List<string> filterTypes)
	{
		Holder runParamTreeNode = sevModule.GetRunParamTreeNode(filterTypes);
		if (runParamTreeNode != null)
		{
			holderList.Add(runParamTreeNode);
		}
	}

	public static IList GetInsideRunParamTree(this SevModule sevModule, List<string> filterTypes)
	{
		List<SevModule> list = (sevModule as ISevModuleSet).Children.OfType<SevModule>().ToList();
		List<Holder> list2 = new List<Holder>();
		foreach (SevModule item in list)
		{
			item.AddRunParamTreeNode(list2, filterTypes);
		}
		return list2;
	}

	public static ImageData GetFirstData(this ISevModule module)
	{
		if (module != null)
		{
			foreach (SevIO item in from p in module.Inputs.OfType<SevIO>()
				where p.TypeName == "IMAGE"
				select p)
			{
				if (item.RelateIO != null)
				{
					object combinationValueByType = item.RelateIO.GetCombinationValueByType(uint.MaxValue);
					return combinationValueByType as ImageData;
				}
			}
		}
		return null;
	}

	public static ISevModule GetFirstParamRelationModule(this ISevModuleSet sevModuleSet, string paramName)
	{
		try
		{
			ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION_LIST? dynamicParamRelationByKey = ServerSDKManager.serverSDKManager.mModuleManager.GetDynamicParamRelationByKey((sevModuleSet as ISevModule).ID, paramName);
			if (dynamicParamRelationByKey.HasValue)
			{
				ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION_LIST value = dynamicParamRelationByKey.Value;
				if (value.nNum != 0)
				{
					for (int i = 0; i < value.nNum; i++)
					{
						ImvsSdkDefine.IMVS_DYNAMIC_PARAM_RELATION iMVS_DYNAMIC_PARAM_RELATION = value.stRelationList[i];
						uint id = iMVS_DYNAMIC_PARAM_RELATION.nObjectID;
						string paramName2 = StringUtil.UTF8GetString(iMVS_DYNAMIC_PARAM_RELATION.strName);
						ISevModule sevModule = sevModuleSet.Children.OfType<ISevModule>().FirstOrDefault((ISevModule p) => p.ID == id);
						if (sevModule is SevModuleSet sevModuleSet2)
						{
							ISevModule firstParamRelationModule = sevModuleSet2.GetFirstParamRelationModule(paramName2);
							if (firstParamRelationModule != null)
							{
								return firstParamRelationModule;
							}
							continue;
						}
						return sevModule;
					}
				}
			}
		}
		catch (SevCoreException ex)
		{
			int errorCode = ex.errorCode;
			string message = "GetFirstParamRelationModule error, " + AppLocalizationService.GetLang("errCode:") + errorCode.ToString("X") + Environment.NewLine + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(errorCode);
			LogHelper.Error(message);
			return null;
		}
		return null;
	}

	public static IList GetFrontSevIOTree(this SevModule sevModule, Func<SevModule, bool> predicate, string CategoryName, string[] ValueType, bool IsIncludeSelf = false, bool IsIncludeInside = false, bool IsNeedNull = true, bool IsGlobalVar = true, string SearchFilter = "")
	{
		List<SevModule> list = sevModule.GetFrontParamItems().Where(predicate).ToList();
		List<Holder> list2 = new List<Holder>();
		foreach (SevModule item in list)
		{
			if (sevModule.Parent == item)
			{
				item.AddInputSevIOTreeNode(list2, ValueType, SearchFilter);
			}
			else
			{
				item.AddOutputSevIOTreeNode(list2, ValueType, SearchFilter);
			}
		}
		List<Holder> list3 = list2.OrderBy((Holder P) => P.DisplayNameA).ToList();
		if (IsNeedNull)
		{
			list3.Insert(0, new Holder
			{
				DisplayNameA = Holder.NullName,
				HolderTarget = "null"
			});
		}
		return list3;
	}

	public static void AddObjectNode(this SevModule sevModule, List<Holder> holderList, string[] styleType)
	{
		Holder objectNode = sevModule.GetObjectNode(styleType);
		if (objectNode != null)
		{
			holderList.Add(objectNode);
		}
	}

	public static Holder GetObjectNode(this SevModule sevModule, string[] styleType)
	{
		if (sevModule["[Display]"] is ParamRoot paramRoot)
		{
			List<Object> list = (from p in paramRoot.GetDisplayList().OfType<Object>()
				where p.IsDisplayA && styleType.Contains(p.TypeA) && (p.TypeA == "text" || sevModule.Outputs.GetAllIO().Contains(p.GetAllTopMappingIO().FirstOrDefault()))
				select p).ToList();
			List<Holder> list2 = new List<Holder>();
			if (list != null && list.Count > 0)
			{
				Holder holder = new Holder();
				holder.DisplayNameA = "%" + sevModule.ID + " " + sevModule.Name + "%";
				holder.HolderTarget = sevModule;
				Holder holder2 = holder;
				Stack stack = new Stack();
				foreach (Object item in list)
				{
					Holder holder3 = holder2;
					while (stack.Count > 0)
					{
						Holder holder4 = stack.Pop() as Holder;
						if (!holder3.EnumEntrysA.Contains(holder4))
						{
							holder3.EnumEntrysA.Add(holder4);
						}
						holder3 = holder4;
					}
					Holder holder5 = new Holder
					{
						DisplayNameA = item.NameA,
						HolderTarget = item
					};
					holder5.ParentTree = holder2;
					holder3.EnumEntrysA.Add(holder5);
				}
				return holder2;
			}
		}
		return null;
	}

	public static IList GetInternalObjectTree(this SevModuleSet sevModuleSet, string styleType)
	{
		return sevModuleSet.GetInternalObjectTree(new string[1] { styleType });
	}

	public static IList GetInternalObjectTree(this SevModuleSet sevModuleSet, string[] styleType, bool isNeedNull = true)
	{
		SevModuleCollection<SevModule> modules = sevModuleSet.Modules;
		List<Holder> list = new List<Holder>();
		foreach (SevModule item in modules)
		{
			item.AddObjectNode(list, styleType);
		}
		List<Holder> list2 = list.OrderBy((Holder P) => P.DisplayNameA).ToList();
		if (isNeedNull)
		{
			list2.Insert(0, new Holder
			{
				DisplayNameA = Holder.NullName,
				HolderTarget = "null"
			});
		}
		return list2;
	}

	public static IList GetSelfCombinationTree(this SevModule sevModule, Func<SevModule, bool> predicate, string CategoryStyle, bool isIncludeInside = false, bool isNeedNull = true)
	{
		List<SevModule> list = new List<SevModule> { sevModule };
		List<Holder> list2 = new List<Holder>();
		foreach (SevModule item in list)
		{
			item.AddCombinationNode(sevModule, list2, CategoryStyle, includeInput: true);
		}
		List<Holder> list3 = list2.OrderBy((Holder P) => P.DisplayNameA).ToList();
		if (isNeedNull)
		{
			list3.Insert(0, new Holder
			{
				DisplayNameA = Holder.NullName,
				HolderTarget = "null"
			});
		}
		return list3;
	}

	public static IList GetSelfOutputCombinationTree(this SevModule sevModule, Func<SevModule, bool> predicate, string CategoryStyle, bool isIncludeInside = false, bool isNeedNull = true)
	{
		List<SevModule> list = new List<SevModule> { sevModule };
		List<Holder> list2 = new List<Holder>();
		foreach (SevModule item in list)
		{
			item.AddCombinationNode(sevModule, list2, CategoryStyle);
		}
		List<Holder> list3 = list2.OrderBy((Holder P) => P.DisplayNameA).ToList();
		if (isNeedNull)
		{
			list3.Insert(0, new Holder
			{
				DisplayNameA = Holder.NullName,
				HolderTarget = "null"
			});
		}
		return list3;
	}

	public static IList GetFrontCombinationTree(this SevModule sevModule, Func<SevModule, bool> predicate, string CategoryName, string CategoryStyle, bool isIncludeInside = false, bool isNeedNull = true, bool IsGlobalVar = true)
	{
		List<SevModule> list = sevModule.GetFrontParamItems().Where(predicate).ToList();
		List<Holder> list2 = new List<Holder>();
		foreach (SevModule item2 in list)
		{
			item2.AddCombinationNode(sevModule, list2, CategoryStyle);
		}
		List<Holder> list3 = list2.OrderBy((Holder P) => P.DisplayNameA).ToList();
		if (IsGlobalVar)
		{
			SevModule globalVarModule = GetGlobalVarModule();
			bool flag = globalVarModule != null && globalVarModule.Outputs.FirstOrDefault((SevIO x) => CategoryStyle == x.TypeName) != null;
			bool flag2 = false;
			if (!(sevModule is ISevProcedure))
			{
				ISevModule localVarModule = sevModule.GetLocalVarModule(CategoryName == "Output");
				flag2 = localVarModule != null && (localVarModule as SevModule).Outputs.FirstOrDefault((SevIO x) => CategoryStyle == x.TypeName) != null;
			}
			if (flag | flag2)
			{
				Holder holder = new Holder();
				holder.DisplayNameA = "Lang_VariableManager";
				holder.HolderTarget = new List<object>
				{
					new string[1] { CategoryStyle },
					CategoryName == "Output"
				};
				Holder item = holder;
				list3.Add(item);
			}
		}
		if (isNeedNull)
		{
			list3.Insert(0, new Holder
			{
				DisplayNameA = Holder.NullName,
				HolderTarget = "null"
			});
		}
		return list3;
	}

	public static IList GetInternalCombinationTree(this SevModule sevModule, Func<SevModule, bool> predicate, string CategoryName, string CategoryStyle, bool isIncludeInside = false, bool isNeedNull = true)
	{
		List<SevModule> list = (sevModule as ISevModuleSet).Children.OfType<SevModule>().Where(predicate).ToList();
		List<Holder> list2 = new List<Holder>();
		foreach (SevModule item in list)
		{
			item.AddCombinationNode(sevModule, list2, CategoryStyle);
		}
		List<Holder> list3 = list2.OrderBy((Holder P) => P.DisplayNameA).ToList();
		if (isNeedNull)
		{
			list3.Insert(0, new Holder
			{
				DisplayNameA = Holder.NullName,
				HolderTarget = "null"
			});
		}
		return list3;
	}

	public static IList GetInternalObjectTree(this ISevModuleSet sevModule, Func<SevModule, bool> predicate, string CategoryName, Func<Object, bool> typePredicate, bool isIncludeInside = false, bool isNeedNull = true, bool isIncludeSelf = false)
	{
		List<SevModule> list = sevModule.Children.OfType<SevModule>().Where(predicate).ToList();
		if (isIncludeSelf)
		{
			list.Insert(0, sevModule as SevModule);
		}
		List<Holder> list2 = new List<Holder>();
		foreach (SevModule item in list)
		{
			item.AddObjectNode(list2, typePredicate);
		}
		List<Holder> list3 = list2.OrderBy((Holder P) => P.DisplayNameA).ToList();
		if (isNeedNull)
		{
			list3.Insert(0, new Holder
			{
				DisplayNameA = Holder.NullName,
				HolderTarget = "null"
			});
		}
		return list3;
	}

	public static void AddObjectNode(this SevModule sevModule, List<Holder> holderList, Func<Object, bool> typePredicate)
	{
		Holder objectNode = sevModule.GetObjectNode(typePredicate);
		if (objectNode != null)
		{
			holderList.Add(objectNode);
		}
	}

	public static void AddCombinationNode(this SevModule sevModule, SevModule targetModule, List<Holder> holderList, string CategoryStyle, bool includeInput = false)
	{
		Holder combinationNode = sevModule.GetCombinationNode(targetModule, CategoryStyle, includeInput);
		if (combinationNode != null)
		{
			holderList.Add(combinationNode);
		}
	}

	public static Object GetObject(this SevModule sevModule, string name)
	{
		ParamRoot paramRoot = sevModule["[Display]"] as ParamRoot;
		return paramRoot.GetDisplayList().OfType<Object>().First((Object p) => p.NameA == name);
	}

	public static Holder GetObjectNode(this SevModule sevModule, Func<Object, bool> typePredicate)
	{
		object obj = sevModule["[Display]"];
		if (obj is ParamRoot paramRoot)
		{
			List<Object> list = paramRoot.GetDisplayList().OfType<Object>().ToList();
			if (sevModule is IMVSGroup)
			{
				byte[] array = sevModule.UserData["ImageSourceObjectPath"];
				if (array != null)
				{
					string sub = StringUtil.UTF8GetString(array);
					if (SevSolution.Instance[sub] is Object item)
					{
						list.Add(item);
					}
				}
				array = sevModule.UserData["ShapeObjectPath"];
				if (array != null)
				{
					string[] source = StringUtil.UTF8GetString(array)?.Split(';');
					List<Object> list2 = source.Select((string p) => SevSolution.Instance[p]).OfType<Object>().ToList();
					foreach (Object item2 in list2)
					{
						list.Add(item2);
					}
				}
			}
			list = list.Where(typePredicate).ToList();
			List<Holder> list3 = new List<Holder>();
			if (list != null && list.Count > 0)
			{
				Holder holder = new Holder
				{
					DisplayNameA = "%" + sevModule.Name + "%",
					HolderTarget = sevModule
				};
				Stack stack = new Stack();
				foreach (Object item3 in list)
				{
					Holder holder2 = new Holder
					{
						DisplayNameA = item3.NameA,
						HolderTarget = item3
					};
					holder2.ParentTree = holder;
					holder.EnumEntrysA.Add(holder2);
				}
				return holder;
			}
		}
		return null;
	}

	public static Holder GetCombinationNode(this SevModule sevModule, SevModule targetModule, string CategoryStyle, bool includeInput = false)
	{
		SevIOCollection sevIOCollection = null;
		if (targetModule.Parent == sevModule)
		{
			sevIOCollection = sevModule.Inputs;
		}
		else
		{
			sevIOCollection = ((!includeInput) ? sevModule.Outputs : new SevIOCollection(sevModule.Inputs.Concat(sevModule.Outputs)));
		}
		List<SevIO> list = (from p in sevIOCollection.GetAllTrunkIO()
			where p.TypeName == CategoryStyle && p.Visible
			select p).ToList();
		List<Holder> forShownList = new List<Holder>();
		if (list != null && list.Count > 0)
		{
			Holder holder = new Holder();
			holder.DisplayNameA = "%" + sevModule.ID + " " + sevModule.Name + "%";
			holder.HolderTarget = sevModule;
			Holder holder2 = holder;
			Stack stack = new Stack();
			foreach (SevIO item in list)
			{
				Holder holder3 = holder2;
				BuildCombinationTreePath(item, forShownList, stack);
				while (stack.Count > 0)
				{
					Holder holder4 = stack.Pop() as Holder;
					if (!holder3.EnumEntrysA.Contains(holder4))
					{
						holder3.EnumEntrysA.Add(holder4);
					}
					holder3 = holder4;
				}
				holder3.EnumEntrysA.Add(item);
			}
			return holder2;
		}
		return null;
	}

	public static void BuildCombinationTreePath(SevIO combination, List<Holder> forShownList, Stack stack)
	{
		SevIO parentObj = combination.Parent as SevIO;
		if (parentObj != null)
		{
			Holder holder = forShownList.Find((Holder p) => p.HolderTarget == parentObj);
			if (holder == null)
			{
				holder = new Holder
				{
					DisplayNameA = parentObj.Name,
					HolderTarget = parentObj
				};
				forShownList.Add(holder);
			}
			stack.Push(holder);
			BuildCombinationTreePath(parentObj, forShownList, stack);
		}
	}

	public static void AddOutputSevIOTreeNode(this SevModule sevModule, List<Holder> holderList, string[] ValueType, string SearchFilter = "")
	{
		Holder outputSevIOTreeNode = sevModule.GetOutputSevIOTreeNode(ValueType, SearchFilter);
		if (outputSevIOTreeNode != null)
		{
			holderList.Add(outputSevIOTreeNode);
		}
	}

	public static void AddInputSevIOTreeNode(this SevModule sevModule, List<Holder> holderList, string[] ValueType, string SearchFilter = "")
	{
		Holder inputSevIOTreeNode = sevModule.GetInputSevIOTreeNode(ValueType, SearchFilter);
		if (inputSevIOTreeNode != null)
		{
			holderList.Add(inputSevIOTreeNode);
		}
	}

	public static void AddOutputTreeNode(this SevModule sevModule, SevModule targetModule, List<Holder> holderList, string[] ValueType, string SearchFilter = "")
	{
		Holder outputTreeNode = sevModule.GetOutputTreeNode(targetModule, ValueType, SearchFilter);
		if (outputTreeNode != null)
		{
			holderList.Add(outputTreeNode);
		}
	}

	public static void FindAllSubNode(this SevIO filter, List<SevIO> forShownList, string[] ValueType, string SearchFilter = "")
	{
		if (ValueType.Contains(filter.TypeName) && filter.Name.Contains(SearchFilter))
		{
			forShownList.Add(filter);
		}
		foreach (SevIO child in filter.Childs)
		{
			child.FindAllSubNode(forShownList, ValueType, SearchFilter);
		}
	}

	public static void FindAllSubNodeA(this SevIO filter, List<DynamicIO> forShownList, string[] ValueType, string SearchFilter = "")
	{
		if (ValueType.Contains(filter.TypeName) && AppLocalizationService.GetLang(filter.Name).ToLower().Contains(SearchFilter.ToLower()) && !SevModule.fTimeStamp.Contains(filter.Name))
		{
			DynamicIO item = new DynamicIO
			{
				IoDataSource = filter,
				DisplayNameA = filter.Name
			};
			forShownList.Add(item);
		}
		foreach (SevIO child in filter.Childs)
		{
			child.FindAllSubNodeA(forShownList, ValueType, SearchFilter);
		}
	}

	public static Holder GetInputSevIOTreeNode(this SevModule sevModule, string[] ValueType, string SearchFilter = "")
	{
		if (sevModule.Inputs.Count > 0)
		{
			List<SevIO> list = (from p in sevModule.Inputs.GetAllLeafIO()
				where ValueType.Contains(p.TypeName) && p.CustomVisibleA && p.Visible
				select p).ToList();
			List<Holder> forShownList = new List<Holder>();
			if (list != null && list.Count > 0)
			{
				Holder holder = new Holder
				{
					DisplayNameA = "%" + sevModule.Name + "%",
					HolderTarget = sevModule
				};
				Stack stack = new Stack();
				foreach (SevIO item in list)
				{
					Holder holder2 = holder;
					item.BuildFilterTreePath(forShownList, stack);
					while (stack.Count > 0)
					{
						Holder holder3 = stack.Pop() as Holder;
						if (!holder2.EnumEntrysA.Contains(holder3))
						{
							holder3.ParentTree = holder2;
							holder2.EnumEntrysA.Add(holder3);
						}
						holder2 = holder3;
					}
					Holder holder4 = new Holder
					{
						DisplayNameA = item.Name,
						HolderTarget = item
					};
					holder4.ParentTree = holder;
					holder2.EnumEntrysA.Add(holder4);
				}
				return holder;
			}
		}
		return null;
	}

	public static Holder GetOutputSevIOTreeNode(this SevModule sevModule, string[] ValueType, string SearchFilter = "")
	{
		if (sevModule.Outputs.Count > 0)
		{
			List<SevIO> list = (from p in sevModule.Outputs.GetAllLeafIO()
				where ValueType.Contains(p.TypeName) && p.CanSubscribeA && p.Visible && !p.IsPrivate && !SevModule.fTimeStamp.Contains(p.Name)
				select p).ToList();
			List<Holder> forShownList = new List<Holder>();
			if (list != null && list.Count > 0)
			{
				Holder holder = new Holder
				{
					DisplayNameA = "%" + sevModule.Name + "%",
					HolderTarget = sevModule
				};
				Stack stack = new Stack();
				foreach (SevIO item in list)
				{
					Holder holder2 = holder;
					item.BuildFilterTreePath(forShownList, stack);
					while (stack.Count > 0)
					{
						Holder holder3 = stack.Pop() as Holder;
						if (!holder2.EnumEntrysA.Contains(holder3))
						{
							if (holder3.HolderTarget is SevIO { TypeName: "ACQUIMAGE" })
							{
								continue;
							}
							holder3.ParentTree = holder2;
							holder2.EnumEntrysA.Add(holder3);
						}
						holder2 = holder3;
					}
					Holder holder4 = new Holder
					{
						DisplayNameA = item.Name,
						HolderTarget = item
					};
					holder4.ParentTree = holder2;
					holder2.EnumEntrysA.Add(holder4);
				}
				return holder;
			}
		}
		return null;
	}

	public static Holder GetOutputTreeNode(this SevModule sevModule, SevModule targetModule, string[] ValueType, string SearchFilter = "")
	{
		if (sevModule.Outputs.Count > 0)
		{
			bool flag = targetModule.Parent == sevModule;
			SevIOCollection sevIOCollection = (flag ? sevModule.Inputs : sevModule.Outputs);
			List<SevIO> list = (from p in sevIOCollection.GetAllLeafIO()
				where ValueType.Contains(p.TypeName) && p.CanSubscribeA && p.Visible && !SevModule.fTimeStamp.Contains(p.Name)
				select p).ToList();
			if (!flag)
			{
				list = list.Where((SevIO p) => !p.IsPrivate).ToList();
			}
			if (targetModule.Parent == sevModule && sevModule is IMVSGroup iMVSGroup)
			{
				SevIO leafIO = iMVSGroup.Outputs.GetLeafIO("LoopIndex");
				if (ValueType.Contains("int"))
				{
					list.Add(leafIO);
				}
			}
			List<Holder> forShownList = new List<Holder>();
			if (list != null && list.Count > 0)
			{
				Holder holder = new Holder
				{
					DisplayNameA = AppLocalizationService.UnDoTranslate(sevModule.ID + " " + sevModule.Name),
					HolderTarget = sevModule
				};
				Stack stack = new Stack();
				foreach (SevIO item in list)
				{
					Holder holder2 = holder;
					item.BuildFilterTreePath(forShownList, stack);
					while (stack.Count > 0)
					{
						Holder holder3 = stack.Pop() as Holder;
						if (!holder2.EnumEntrysA.Contains(holder3))
						{
							holder3.ParentTree = holder2;
							holder2.EnumEntrysA.Add(holder3);
						}
						holder2 = holder3;
					}
					holder2.EnumEntrysA.Add(item);
				}
				return holder;
			}
		}
		return null;
	}

	public static Holder GetOutputTreeNodeA(this SevModule sevModule, List<DynamicIO> dylist, string[] ValueType, string SearchFilter = "")
	{
		if (sevModule.Outputs != null && sevModule.Outputs.Count > 0)
		{
			List<DynamicIO> list = new List<DynamicIO>();
			List<Holder> forShownList = new List<Holder>();
			foreach (SevIO output in sevModule.Outputs)
			{
				output.FindAllSubNodeA(dylist, ValueType, SearchFilter);
			}
			if (dylist.Count > 0)
			{
				Holder holder = new Holder
				{
					DisplayNameA = sevModule.Name,
					HolderTarget = sevModule
				};
				Stack stack = new Stack();
				foreach (DynamicIO item in dylist)
				{
					if (SevModule.fTimeStamp.Contains(item.NameA))
					{
						continue;
					}
					Holder holder2 = holder;
					item.IoDataSource.BuildFilterTreePath(forShownList, stack);
					while (stack.Count > 0)
					{
						Holder holder3 = stack.Pop() as Holder;
						if (!holder2.EnumEntrysA.Contains(holder3))
						{
							holder3.ParentTree = holder2;
							holder3.DisplayNameA = AppLocalizationService.GetLang(holder3.DisplayNameA);
							holder2.EnumEntrysA.Add(holder3);
						}
						holder2 = holder3;
					}
					item.ParentTree = holder2;
					holder2.EnumEntrysA.Add(item);
				}
				return holder;
			}
		}
		return null;
	}

	public static void BuildFilterTreePath(this SevIO filter, List<Holder> forShownList, Stack stack)
	{
		SevIO parentObj = filter.Parent as SevIO;
		if (parentObj != null)
		{
			Holder holder = forShownList.Find((Holder p) => p.HolderTarget == parentObj);
			if (holder == null)
			{
				holder = new Holder
				{
					DisplayNameA = parentObj.Name,
					HolderTarget = parentObj
				};
				forShownList.Add(holder);
			}
			stack.Push(holder);
			parentObj.BuildFilterTreePath(forShownList, stack);
		}
	}

	public static object GetInOutputByName(this SevModule sevModule, string name)
	{
		return new DynamicIOContainer<DynamicIO>
		{
			IsOutput = (name == "Output"),
			DataSource = sevModule
		};
	}

	public static DynamicSevIO AddIOByNameType(this SevModule sevModule, string intoutName, string ioName, string ioType)
	{
		DynamicSevIO dynamicSevIO = new DynamicSevIO
		{
			Name = ioName,
			TypeName = ioType,
			Root = sevModule,
			Parent = sevModule
		};
		if (intoutName == "Input")
		{
			sevModule.Inputs.Add(dynamicSevIO);
		}
		else if (intoutName == "Output")
		{
			sevModule.Outputs.Add(dynamicSevIO);
		}
		return dynamicSevIO;
	}

	public static IList<ISevIO> GetParamsDataEditSources(this SevModule module, string ValueType = "", string findByNodeName = "")
	{
		List<ISevIO> list = new List<ISevIO>();
		if (module == null || module.Params == null)
		{
			return list;
		}
		AlgorithmTabRoot paramRoot = module.Params.GetParamRoot();
		if (paramRoot == null)
		{
			return list;
		}
		ObservableCollection<object> tabs = paramRoot.Tabs;
		if (tabs == null)
		{
			return list;
		}
		string[] strParamNames = StrParamNames;
		foreach (string name in strParamNames)
		{
			Tab tab = tabs.OfType<Tab>().FirstOrDefault((Tab p) => p.Name == name);
			if (tab == null || tab.Categorys == null)
			{
				continue;
			}
			IEnumerable<Category> enumerable = tab.Categorys.OfType<Category>();
			if (enumerable == null || enumerable.Count() == 0)
			{
				return list;
			}
			if (!string.IsNullOrWhiteSpace(findByNodeName))
			{
				foreach (Category item in enumerable)
				{
					if (item.Items != null && item.Items.FirstOrDefault((object f) => (f as NameValueItem).NameA.Equals(findByNodeName)) is NameValueItem nameValueItem)
					{
						list.Add(new SevIO
						{
							Name = nameValueItem.Name,
							Root = module,
							TypeName = ValueType,
							CustomName = nameValueItem.DisplayName,
							Tag = nameValueItem
						});
					}
				}
				return list;
			}
			foreach (Category item2 in enumerable)
			{
				if (item2.Items == null)
				{
					continue;
				}
				foreach (object item3 in item2.Items)
				{
					if (!(item3 is NameValueItem nameValueItem2))
					{
						continue;
					}
					string text = AppLocalizationService.GetLang(name) + "_" + AppLocalizationService.GetLang(item2.Name) + "_" + (string.IsNullOrEmpty(nameValueItem2.DisplayName) ? nameValueItem2.Name : AppLocalizationService.GetLang(nameValueItem2.DisplayName));
					if (nameValueItem2 is IntegerBettween || nameValueItem2 is FloatBettween)
					{
						if (nameValueItem2 is IntegerBettween)
						{
							if (!string.IsNullOrWhiteSpace(ValueType) && "int" != ValueType)
							{
								continue;
							}
							IntegerBettween integerBettween = nameValueItem2 as IntegerBettween;
							if (integerBettween.IntegersA == null)
							{
								continue;
							}
							Integer[] array = (from b in integerBettween.IntegersA.OfType<Integer>()
								orderby b.NameA
								select b).ToArray();
							Integer[] array2 = array;
							foreach (Integer integer in array2)
							{
								string text2 = "[Params]." + integer.Name;
								string text3 = "int";
								if (!string.IsNullOrWhiteSpace(text2) && !string.IsNullOrWhiteSpace(text3))
								{
									SevIO sevIO = new SevIO();
									sevIO.Name = text2;
									sevIO.Root = module;
									sevIO.TypeName = text3;
									sevIO.CustomName = text + "_" + (string.IsNullOrEmpty(integer.DisplayName) ? integer.Name : AppLocalizationService.GetLang(integer.DisplayName));
									sevIO.Tag = nameValueItem2;
									list.Add(sevIO);
								}
							}
						}
						else
						{
							if (!(nameValueItem2 is FloatBettween) || (!string.IsNullOrWhiteSpace(ValueType) && "float" != ValueType))
							{
								continue;
							}
							FloatBettween floatBettween = nameValueItem2 as FloatBettween;
							if (floatBettween.FloatsA == null)
							{
								continue;
							}
							Float[] array3 = (from b in floatBettween.FloatsA.OfType<Float>()
								orderby b.NameA
								select b).ToArray();
							Float[] array4 = array3;
							foreach (Float obj in array4)
							{
								string text4 = "[Params]." + obj.Name;
								string text5 = "float";
								if (!string.IsNullOrWhiteSpace(text4) && !string.IsNullOrWhiteSpace(text5))
								{
									SevIO sevIO2 = new SevIO();
									sevIO2.Name = text4;
									sevIO2.Root = module;
									sevIO2.TypeName = text5;
									sevIO2.CustomName = text + "_" + (string.IsNullOrEmpty(obj.DisplayName) ? obj.Name : AppLocalizationService.GetLang(obj.DisplayName));
									sevIO2.Tag = nameValueItem2;
									list.Add(sevIO2);
								}
							}
						}
						continue;
					}
					SevIO sevIO3 = new SevIO();
					if (nameValueItem2 is Integer)
					{
						sevIO3.Name = "[Params]." + nameValueItem2.Name;
						sevIO3.Root = module;
						sevIO3.TypeName = "int";
						sevIO3.CustomName = text;
					}
					else if (nameValueItem2 is IntegerBettween)
					{
						IntegerBettween integerBettween2 = nameValueItem2 as IntegerBettween;
						if (integerBettween2.IntegersA == null)
						{
							continue;
						}
						Integer[] array5 = integerBettween2.IntegersA.OfType<Integer>().ToArray();
						Integer[] array6 = array5;
						foreach (Integer integer2 in array6)
						{
							Integer[] array7 = new Integer[array5.Length];
							Array.Copy(array5, array7, array5.Length);
							array7[array7.Length - 1] = integer2;
							sevIO3.Name = "[Params]." + nameValueItem2.Name;
							sevIO3.Root = module;
							sevIO3.TypeName = "int";
							sevIO3.CustomName = text + "_" + (string.IsNullOrEmpty(integer2.DisplayName) ? integer2.Name : AppLocalizationService.GetLang(integer2.DisplayName));
						}
					}
					else if (nameValueItem2 is Float)
					{
						sevIO3.Name = "[Params]." + nameValueItem2.Name;
						sevIO3.Root = module;
						sevIO3.TypeName = "float";
						sevIO3.CustomName = text;
					}
					else if (nameValueItem2 is FloatBettween)
					{
						FloatBettween floatBettween2 = nameValueItem2 as FloatBettween;
						if (floatBettween2.FloatsA == null)
						{
							continue;
						}
						Float[] array8 = floatBettween2.FloatsA.OfType<Float>().ToArray();
						Float[] array9 = array8;
						foreach (Float obj2 in array9)
						{
							Float[] array10 = new Float[array8.Length];
							Array.Copy(array8, array10, array8.Length);
							array10[array10.Length - 1] = obj2;
							sevIO3.Name = "[Params]." + nameValueItem2.Name;
							sevIO3.Root = module;
							sevIO3.TypeName = "float";
							sevIO3.CustomName = text + "_" + (string.IsNullOrEmpty(obj2.DisplayName) ? obj2.Name : AppLocalizationService.GetLang(obj2.DisplayName));
						}
					}
					else if (nameValueItem2 is Boolean)
					{
						if (nameValueItem2.Name == "Assist0")
						{
							continue;
						}
						sevIO3.Name = "[Params]." + nameValueItem2.Name;
						sevIO3.Root = module;
						sevIO3.TypeName = "bool";
						sevIO3.CustomName = text;
					}
					else if (nameValueItem2 is String)
					{
						if (nameValueItem2.Name == "FontFilterInfo")
						{
							continue;
						}
						sevIO3.Name = "[Params]." + nameValueItem2.Name;
						sevIO3.Root = module;
						sevIO3.TypeName = "string";
						sevIO3.CustomName = text;
					}
					if (string.IsNullOrWhiteSpace(sevIO3.Name) || string.IsNullOrWhiteSpace(sevIO3.TypeName))
					{
						sevIO3 = null;
					}
					else if (string.IsNullOrWhiteSpace(ValueType) || !(sevIO3.TypeName != ValueType))
					{
						sevIO3.Tag = nameValueItem2;
						list.Add(sevIO3);
					}
				}
			}
		}
		return list;
	}

	public static IEnumerable<SevIO> GetDisplaySources(this SevModule module, string ValueType = "")
	{
		ParamRoot paramRoot = SevSolution.Instance[((ISevFullPath)module).FullPath + ".[Display]"] as ParamRoot;
		IEnumerable<Object> source = from p in paramRoot.GetDisplayList().OfType<Object>()
			where p.TypeA == "image" || p.Type == "pixelinfoimage"
			select p;
		List<Object> source2 = source.Where((Object p) => (module.Parent != p.Owner && (p.Owner as ISevModule).GetSevIOByType("Outputs", "IMAGE", "PIXELIMAGE").Contains(p.GetDirectMappingIO())) || (module == p.Owner && module is ISevModuleSet && module.GetSevIOByType("Inputs", "IMAGE", "PIXELIMAGE").Contains(p.GetDirectMappingIO()))).ToList();
		return source2.Select((Object s) => new SevIO
		{
			Name = "[Display]." + s.NameA,
			Root = module,
			TypeName = ObjectTypeEnum.image.ToString(),
			CustomName = AppLocalizationService.GetLang(s.NameA)
		});
	}

	public static IList GetSevIOByType(this ISevModule iSevModule, string intoutName, params string[] ioTypes)
	{
		List<SevIO> list = new List<SevIO>();
		if (iSevModule is SevModule sevModule && sevModule[intoutName] is SevIOCollection sevIOCollection)
		{
			foreach (SevIO item in sevIOCollection)
			{
				if (ioTypes.Contains(item.TypeName))
				{
					list.Add(item);
				}
				else
				{
					if (!(item.GetChildren() is SevIOCollection sevIOCollection2))
					{
						continue;
					}
					foreach (SevIO item2 in sevIOCollection2)
					{
						if (ioTypes.Contains(item2.TypeName))
						{
							list.Add(item2);
						}
					}
				}
			}
		}
		return list;
	}

	public static object GetCombinationValueByType(this ISevIO iSevIO, uint excuteCount)
	{
		if (iSevIO is SevIO { TypeName: var typeName } sevIO && typeName == "IMAGE")
		{
			return GetImageValue(sevIO, excuteCount);
		}
		return null;
	}

	private static object GetImageValue(SevIO io, uint excuteCount)
	{
		byte[] array = null;
		string text = null;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (io.Childs != null)
		{
			object obj = io.Childs.FirstOrDefault((SevIO p) => p.TypeName == "image")?.GetValue(excuteCount, 0);
			if (obj is ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data)
			{
				ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data iMVS_MODULE_CHUNK_VALUE_EX_Data = (ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data)obj;
				if (iMVS_MODULE_CHUNK_VALUE_EX_Data.IsMemory)
				{
					text = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetRealMemoryAddress();
				}
				else
				{
					array = iMVS_MODULE_CHUNK_VALUE_EX_Data.GetData();
				}
			}
			num = (int)(io.Childs.FirstOrDefault((SevIO p) => p.Name.ToLower().Contains("height"))?.GetValue(excuteCount, 0) ?? ((object)0));
			num2 = (int)(io.Childs.FirstOrDefault((SevIO p) => p.Name.ToLower().Contains("width"))?.GetValue(excuteCount, 0) ?? ((object)0));
			num3 = (int)(io.Childs.FirstOrDefault((SevIO p) => p.Name.ToLower().Contains("format"))?.GetValue(excuteCount, 0) ?? ((object)0));
			if (num == 0 || num2 == 0 || (array == null && text == null))
			{
				return null;
			}
			ImageData imageData = new ImageData();
			imageData.ImageBuffer = array;
			imageData.MemoryAddress = text;
			imageData.Width = num2;
			imageData.Height = num;
			imageData.PixelFormat = ImageData.GetPixelFormatByProtocol((uint)num3);
			imageData.DetailedPixelFormat = (uint)num3;
			return imageData;
		}
		return null;
	}

	public static void FindSubNodeList(this SevIO filter, List<DynamicIO> forShownList, string[] ValueType, string[] exceptValuetype, string SearchFilter = "")
	{
		if (ValueType.Contains(filter.TypeName) && filter.Name.Contains(SearchFilter) && !SevModule.fTimeStamp.Contains(filter.Name) && !exceptValuetype.Contains(filter.TypeName))
		{
			DynamicIO item = new DynamicIO
			{
				IoDataSource = filter,
				DisplayNameA = filter.Name
			};
			forShownList.Add(item);
		}
		if (exceptValuetype.Contains(filter.TypeName))
		{
			return;
		}
		foreach (SevIO child in filter.Childs)
		{
			child.FindSubNodeList(forShownList, ValueType, exceptValuetype, SearchFilter);
		}
	}

	public static IList GetInputTreeNode(this SevModule sevModule, string[] ValueType, string[] exceptValuetype, string SearchFilter = "")
	{
		if (sevModule.Inputs != null && sevModule.Inputs.Count > 0)
		{
			List<DynamicIO> list = new List<DynamicIO>();
			List<Holder> list2 = new List<Holder>();
			foreach (SevIO input in sevModule.Inputs)
			{
				input.FindSubNodeList(list, ValueType, exceptValuetype, SearchFilter);
			}
			foreach (DynamicIO item in list)
			{
				list2.Add(new Holder
				{
					DisplayNameA = item.NameA,
					HolderTarget = item
				});
			}
			return list2;
		}
		return null;
	}

	public static ButtonSelecter GetButtonSelecter(this SevIO sevIO, object owner, bool isInput)
	{
		ButtonSelecter buttonSelecter = null;
		BaseNode baseNode = null;
		if (isInput)
		{
			baseNode = ((!sevIO.IsLeafNode) ? GroupsRoot.GetInstance()["SubscriptionCombinationGroup"] : GroupsRoot.GetInstance()["SubscriptionFilterGroup"]);
		}
		else
		{
			baseNode = ((!sevIO.IsLeafNode) ? GroupsRoot.GetInstance()["SubscriptionCombinationGroupOfOut"] : GroupsRoot.GetInstance()["SubscriptionFilterGroup"]);
		}
		if (baseNode is GroupInfoItem)
		{
			GroupInfoItem groupInfoItem = (baseNode as GroupInfoItem).Clone<GroupInfoItem>();
			if (groupInfoItem != null && groupInfoItem.Items != null)
			{
				using IEnumerator<object> enumerator = groupInfoItem.Items.GetEnumerator();
				if (enumerator.MoveNext())
				{
					BaseNode baseNode2 = (BaseNode)enumerator.Current;
					buttonSelecter = baseNode2 as ButtonSelecter;
				}
			}
		}
		if (buttonSelecter != null)
		{
			buttonSelecter.SetParentNode(owner);
			buttonSelecter.DropOpenSetter.OperationParams = sevIO.TypeName;
			if (sevIO.IsLeafNode)
			{
				buttonSelecter.DropOpenSetter.OperationParams = sevIO.Name;
			}
			buttonSelecter.Triggers.OfType<Trigger>().First().Setters.OfType<Setter>().First().OperationParams = sevIO.Name;
			buttonSelecter.Initers.OfType<Setter>().First().OperationParams = sevIO.Name;
			buttonSelecter.InniterBusiness();
			return buttonSelecter;
		}
		return null;
	}

	public static ButtonSelecter GetButtonSelecterFromGroup(this Object displayObj, object owner)
	{
		ButtonSelecter buttonSelecter = null;
		BaseNode baseNode = GroupsRoot.GetInstance()["ObjectSubscriptionCombinationGroup"];
		if (baseNode is GroupInfoItem)
		{
			GroupInfoItem groupInfoItem = (baseNode as GroupInfoItem).Clone<GroupInfoItem>();
			if (groupInfoItem != null && groupInfoItem.Items != null)
			{
				using IEnumerator<object> enumerator = groupInfoItem.Items.GetEnumerator();
				if (enumerator.MoveNext())
				{
					BaseNode baseNode2 = (BaseNode)enumerator.Current;
					buttonSelecter = baseNode2 as ButtonSelecter;
				}
			}
		}
		string typeA = displayObj.TypeA;
		if (buttonSelecter != null)
		{
			buttonSelecter.SetParentNode(owner);
			buttonSelecter.DropOpenSetter.OperationParams = typeA;
			buttonSelecter.Triggers.OfType<Trigger>().First().Setters.OfType<Setter>().First().OperationParams = displayObj.Name;
			buttonSelecter.Initers.OfType<Setter>().First().OperationParams = displayObj.Name;
			buttonSelecter.InniterBusiness();
			return buttonSelecter;
		}
		return null;
	}

	public static string RealName(this SevIO sevIO)
	{
		try
		{
			if (sevIO == null)
			{
				return "";
			}
			if (string.IsNullOrEmpty(sevIO.Name))
			{
				return null;
			}
			string name = sevIO.Name;
			if (name.First() == '%' && name.Last() == '%' && name.Length > 1)
			{
				return name.Substring(1, name.Length - 2);
			}
			return name;
		}
		catch
		{
			return "";
		}
	}

	public static void BindingGlobalVariable(this ISevIO io, string strGlobalVariableName, object varModule = null)
	{
		LogHelper.objLog.Info("输出参数" + io.FullName + " try Binding GlobalVariable " + strGlobalVariableName);
		ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST stGlobalVarInfo = ConvertToBindRelationStruct(io, strGlobalVariableName, varModule);
		if (stGlobalVarInfo.nNum != 0)
		{
			try
			{
				ServerSDKManager.serverSDKManager.mGlobalModuleManager.BindGlobalVarParam(stGlobalVarInfo);
			}
			catch (Exception ex)
			{
				if (!(ex is SevCoreException ex2))
				{
					throw ex;
				}
				if (ex2.errorCode != -536870089)
				{
					throw ex;
				}
			}
			io.Tag = new VarItem
			{
				Owner = varModule,
				Name = strGlobalVariableName
			};
			(io as ModelBase).OnPropertyChanged("Tag");
			return;
		}
		throw new Exception(AppLocalizationService.GetLang("Lang_GlobalVariableGetModuleListERR"));
	}

	private static ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO? ConvertToVarBindRelationStruct(ISevIO subIO, ISevIO pubIo)
	{
		if (subIO == null || pubIo == null)
		{
			return null;
		}
		ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO value = new ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO
		{
			nModuleId = pubIo.Owner.ID,
			strParamName = StringUtil.UTF8GetFixLenBytes(pubIo.Name, 128),
			stBindValue = new ImvsSdkDefine.IMVS_SUBSCRIBE_MODU_PARAM_INFO
			{
				eVarType = ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE,
				stVariableValue = new ImvsSdkDefine.IMVS_VARIABLE_VALUE_INFO
				{
					eIndexType = ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_ALL,
					strIndexConstant = StringUtil.UTF8GetFixLenBytes("All", 256),
					stModuleParam = new ImvsSdkDefine.IMVS_SUBSCRIBE_MODULE_PARAM_INFO
					{
						nModuleId = (int)subIO.Owner.ID,
						byParamName = StringUtil.UTF8GetFixLenBytes(subIO.Name, 128)
					}
				}
			}
		};
		switch (subIO.TypeName)
		{
		case "int":
			value.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_INT;
			break;
		case "float":
			value.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_FLOAT;
			break;
		case "string":
			value.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_STRING;
			break;
		case "double":
			value.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_DOUBLE;
			break;
		case "pointset":
			value.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_CHUNK;
			break;
		case "image":
			value.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_IMAGE;
			break;
		case "byte":
			value.eGlobalVarType = ImvsSdkDefine.IMVS_ENUM_MODULE_RESULT_TYPE.IMVS_MODURES_TYPE_BYTEARRAY;
			break;
		}
		return value;
	}

	private static void ConvertToVarBindRelationStructList(ISevIO subIO, ISevIO pubIo, ref List<ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO> bindinfoList)
	{
		if ((subIO as SevIO).IsLeafNode && (subIO as SevIO).IsLeafNode)
		{
			ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO? iMVS_BIND_GLOBALVAR_PARAM_INFO = ConvertToVarBindRelationStruct(subIO, pubIo);
			if (iMVS_BIND_GLOBALVAR_PARAM_INFO.HasValue)
			{
				bindinfoList.Add(iMVS_BIND_GLOBALVAR_PARAM_INFO.Value);
			}
		}
		else if ((subIO as SevIO).Childs.Count == (pubIo as SevIO).Childs.Count)
		{
			for (int i = 0; i < (subIO as SevIO).Childs.Count; i++)
			{
				ConvertToVarBindRelationStructList((subIO as SevIO).Childs[i], (pubIo as SevIO).Childs[i], ref bindinfoList);
			}
		}
	}

	private static ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST ConvertToBindRelationStruct(ISevIO subio, string GlobalVarName, object varModule)
	{
		ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST result = default;
		if (varModule is SevModule sevModule && subio.Owner != null)
		{
			int iD = (int)sevModule.ID;
			SevIO sevIO = sevModule.Outputs.FirstOrDefault((SevIO x) => x.Name == GlobalVarName);
			if (sevIO == null)
			{
				LogHelper.Error("ConvertToBindRelationStruct is error:io name is not exit:" + GlobalVarName);
				return result;
			}
			List<ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO> bindinfoList = new List<ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO>();
			ConvertToVarBindRelationStructList(subio, sevIO, ref bindinfoList);
			result.astBindGlobalVarList = new ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO[128];
			for (int num = 0; num < bindinfoList.Count; num++)
			{
				result.astBindGlobalVarList[num] = bindinfoList[num];
			}
			result.nNum = (uint)bindinfoList.Count;
		}
		else
		{
			result.nNum = 0u;
		}
		return result;
	}

	public static DynamicSevIO AddIO(this SevModule module, object obj, object parent, IList parentList)
	{
		if (obj is Combination combination)
		{
			DynamicSevIO dynamicSevIO = new DynamicSevIO
			{
				Root = module,
				Parent = parent,
				Name = combination.Name,
				TypeName = combination.Style
			};
			parentList.Add(dynamicSevIO);
			foreach (object filter2 in combination.Filters)
			{
				module.AddIO(filter2, dynamicSevIO, dynamicSevIO.Childs);
			}
			return dynamicSevIO;
		}
		if (obj is Filter filter)
		{
			AddLeafIO(module, filter.ValueTypeA, parent, parentList, (obj as Filter).Name);
		}
		return null;
	}

	public static DynamicSevIO AddLeafIO(SevModule module, string typeName, object parent, IList parentList, string ioName)
	{
		DynamicSevIO dynamicSevIO = new DynamicSevIO
		{
			Root = module,
			Parent = parent,
			Name = ioName,
			TypeName = typeName
		};
		parentList.Add(dynamicSevIO);
		return dynamicSevIO;
	}

	public static SevModule GetFrontModuleByFullName(this SevModule owner, string fullName)
	{
		List<SevModule> frontParamItems = owner.GetFrontParamItems();
		return frontParamItems.FirstOrDefault((SevModule p) => p.FullName == fullName);
	}

	public static SevModule GetModuleByPath(this SevModuleSet set, string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		int num = str.IndexOf(' ', 0);
		if (num < 0)
		{
			return null;
		}
		string s = str.Substring(0, num);
		int id = -1;
		if (!int.TryParse(s, out id))
		{
			return null;
		}
		List<SevModule> list = new List<SevModule>();
		set.GetAllModule(list);
		return list.FirstOrDefault((SevModule p) => p.ID == id);
	}

	public static SevIO GetIoByPath(this SevModuleSet set, string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		if (!str.Contains('.'))
		{
			return null;
		}
		SevModule moduleByPath = set.GetModuleByPath(str);
		if (moduleByPath == null)
		{
			return null;
		}
		string[] source = str.Split('.');
		string sub = source.Last();
		return moduleByPath[sub] as SevIO;
	}

	private static SevModule GetVarIo(this SevModule node, int id)
	{
		if (id == 13000)
		{
			return GetGlobalVarModule();
		}
		if (node.Parent is SevModuleSet sevModuleSet)
		{
			if (!(((ISevModuleSet)sevModuleSet).LocalVariablModule is SevModule sevModule))
			{
				return null;
			}
			return (sevModule.ID == id) ? sevModule : null;
		}
		return null;
	}

	public static SevModule GetAroundModuleById(this SevModule node, int id)
	{
		if (node.ID == id)
		{
			return node;
		}
		SevModule varIo = node.GetVarIo(id);
		if (varIo != null)
		{
			return varIo;
		}
		if (node.Parent is SevModuleSet sevModuleSet)
		{
			SevModule sevModule = sevModuleSet.Modules.FirstOrDefault((SevModule p) => p.ID == id);
			if (sevModule != null)
			{
				return sevModule;
			}
			if (sevModuleSet.ID == id)
			{
				return sevModuleSet;
			}
		}
		if (node is SevModuleSet sevModuleSet2)
		{
			SevModule sevModule2 = sevModuleSet2.Modules.FirstOrDefault((SevModule p) => p.ID == id);
			if (sevModule2 != null)
			{
				return sevModule2;
			}
		}
		return null;
	}

	public static SevModule GetModuleByPathFromAround(this SevModule node, string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		int num = str.IndexOf(' ', 0);
		if (num < 0)
		{
			return null;
		}
		string s = str.Substring(0, num);
		int result = -1;
		if (!int.TryParse(s, out result))
		{
			return null;
		}
		return node.GetAroundModuleById(result);
	}

	public static SevIO GetIoByPathFromAround(this SevModule node, string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		if (!str.Contains('.'))
		{
			return null;
		}
		SevModule moduleByPathFromAround = node.GetModuleByPathFromAround(str);
		if (moduleByPathFromAround == null)
		{
			return null;
		}
		string[] source = str.Split('.');
		string paramName = source.Last();
		SevIO sevIO = (from p in moduleByPathFromAround.Outputs.GetAllIO()
			where (p.Name == paramName || AppLocalizationService.GetLang(p.Name) == paramName) && p.Visible
			select p).FirstOrDefault();
		if (sevIO == null)
		{
			sevIO = (from p in moduleByPathFromAround.Inputs.GetAllIO()
				where (p.Name == paramName || AppLocalizationService.GetLang(p.Name) == paramName) && p.Visible
				select p).FirstOrDefault();
		}
		return sevIO;
	}

	public static string GetIdName(this SevModule m)
	{
		return m.ID + " " + m.Name;
	}

	public static List<string> GetDynamicIOParamsByTypeEx(this SevModule module, string ValueType = "", string findByNodeName = "")
	{
		List<string> list = new List<string>();
		if (module == null || module.Params == null)
		{
			return list;
		}
		try
		{
			byte[] bt = ((IUserBytesData)module.Params)[DynamicParamsKey];
			string text = StringUtil.UTF8GetString(bt);
			if (!string.IsNullOrWhiteSpace(text))
			{
				string[] array = text.Trim(';').Split(';');
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					string[] array3 = text2.Split(',');
					if (array3.Count() >= 2 && (string.IsNullOrWhiteSpace(ValueType) || !(array3[1] != ValueType)))
					{
						list.Add(array3[0]);
					}
				}
			}
			return list;
		}
		catch (Exception message)
		{
			LogHelper.Error(message);
			return list;
		}
	}

	public static ISevModule GetRelatedImageSourceModule(this ISevModule module)
	{
		List<SevIO> obj = module?.GetSevIOByType("Inputs", "IMAGE") as List<SevIO>;
		SevModule sevModule = ((obj != null) ? obj.FirstOrDefault() : null)?.RelateIO?.Root;
		bool flag = ((sevModule is ISubjectModel subjectModel) ? (subjectModel.DepositModule is IImageSourceNode) : (sevModule is IImageSourceNode));
		while (!flag)
		{
			if (sevModule == null || sevModule is ISevModuleSet)
			{
				return null;
			}
			List<SevIO> obj2 = sevModule.GetSevIOByType("Inputs", "IMAGE") as List<SevIO>;
			sevModule = ((obj2 != null) ? obj2.FirstOrDefault() : null)?.RelateIO?.Root;
			flag = ((sevModule is ISubjectModel subjectModel2) ? (subjectModel2.DepositModule is IImageSourceNode) : (sevModule is IImageSourceNode));
		}
		return sevModule;
	}

	public static bool RunCheck(this SevProcedure procedure, ref string workStateInfo)
	{
		if (procedure.IsReady != true)
		{
			if (!procedure.IsReady.HasValue)
			{
				workStateInfo = AppLocalizationService.GetLang("等待添加组件");
			}
			if (procedure.IsReady == false)
			{
				workStateInfo = ((ISevModuleSet)procedure).UnReadyModuleID + " " + ((ISevModuleSet)procedure).UnReadyModuleName + " " + AppLocalizationService.GetLang("Param not Complete");
			}
			return false;
		}
		return true;
	}

	public static ExternModule GetCustomModule(this SevSolution solution)
	{
		if (!(((ISevSolution)solution).CustomModule is ExternModule))
		{
			((ISevSolution)solution).CustomModule = new ExternModule();
		}
		return ((ISevSolution)solution).CustomModule as ExternModule;
	}

	public static void UpdateROI(this ISevModule sevModule)
	{
		AlgorithmTabRoot paramRoot = (sevModule as SevModule).Params.GetParamRoot();
		paramRoot.UpdateROI();
	}

	public static SevModule GetGlobalVarModule()
	{
		return SevSolution.Instance.Modules.FirstOrDefault((SevModule x) => x.ID == 13000);
	}

	public static ISevModule GetLocalVarModule(this ISevModule sevModule, bool isInput = false)
	{
		if (sevModule == null)
		{
			return null;
		}
		if (isInput && sevModule is ISevGroup)
		{
			return (sevModule.Parent as ISevModuleSet)?.LocalVariablModule;
		}
		return (sevModule is ISevModuleSet) ? (sevModule as ISevModuleSet).LocalVariablModule : (sevModule.Parent as ISevModuleSet)?.LocalVariablModule;
	}

	public static void SetLinkWithVarNull(this SevModule node, string bindValue, int paramModueId, string paramName, string paramType)
	{
		if (string.IsNullOrEmpty(bindValue))
		{
			return;
		}
		string text = "";
		int num = bindValue.IndexOf('[', 0);
		if (num > 0)
		{
			text = bindValue.Substring(num);
			text = text.Replace("[", "").Replace("]", "");
			bindValue = bindValue.Remove(bindValue.IndexOf('[', 0));
		}
		SevIO ioByPathFromAround = node.GetIoByPathFromAround(bindValue);
		if (ioByPathFromAround != null)
		{
			ISevModule root = ioByPathFromAround.Root;
			if (root.ModuleType == 5 || root.ModuleType == 25)
			{
				VariableManager variableManager = new VariableManager(ioByPathFromAround.Root);
				variableManager.ModifyLinkModuleByParamBind(ioByPathFromAround.Name, new VarRunParamInfo
				{
					Name = paramName,
					Type = paramType,
					nModuleID = paramModueId
				}, isBind: false);
			}
		}
	}

	public static void SetLinkWithVar(this SevModule node, string paramName, string paramType, SevIO vario)
	{
		if (!string.IsNullOrEmpty(paramName) && !string.IsNullOrEmpty(paramType))
		{
			ISevModule root = vario.Root;
			if (root.ModuleType == 5 || root.ModuleType == 25)
			{
				VariableManager variableManager = new VariableManager(vario.Root);
				variableManager.ModifyLinkModuleByParamBind(vario.Name, new VarRunParamInfo
				{
					Name = paramName,
					Type = paramType,
					nModuleID = (int)node.ID
				}, isBind: true);
			}
		}
	}
}
