using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Data;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Editors.FrameEditor;

public class MethodSourceHelper
{
	private static List<ClassReflection> getControlMethodClassReflection(List<ClassReflection> methodClassReflection, DesignContext designContext)
	{
		if (methodClassReflection == null)
		{
			return null;
		}
		List<ClassReflection> list = new List<ClassReflection>();
		IEnumerable<IGrouping<Type, object>> enumerable = ModelTools.GetAllDesignItems(designContext)?.Select((DesignItem x) => x.Component).GroupBy((object x) => x.GetType());
		if (enumerable == null)
		{
			return null;
		}
		IGrouping<Type, object> grouping = enumerable.FirstOrDefault((IGrouping<Type, object> t) => t.Key == typeof(CustomControl));
		foreach (ClassReflection tem in methodClassReflection)
		{
			IGrouping<Type, object> grouping2 = enumerable.FirstOrDefault((IGrouping<Type, object> t) => t.Key == tem.TypeA);
			if (grouping2 != null)
			{
				foreach (object item3 in grouping2)
				{
					if (!(item3 is FrameworkElement frameworkElement) || string.IsNullOrEmpty(frameworkElement.Name))
					{
						continue;
					}
					bool flag = true;
					if (frameworkElement is IControlMethodEnable controlMethodEnable)
					{
						flag = controlMethodEnable.IsMethodEnable();
					}
					ClassReflection classReflection = new ClassReflection(tem.TypeA, item3, (item3 as FrameworkElement).Name);
					List<FuncInfo> list2 = new List<FuncInfo>();
					foreach (FuncInfo funcsLstum in tem.FuncsLstA)
					{
						string strValueDisplayName = frameworkElement.Name + funcsLstum.ValueDisplayNameA;
						string strDataPath = "(" + frameworkElement.Name + ")" + funcsLstum.DataPathA;
						FuncInfo item = new FuncInfo(frameworkElement, funcsLstum.TA, funcsLstum.DisplayNameA, strDataPath, strValueDisplayName);
						list2.Add(item);
					}
					if (list2.Count > 0)
					{
						classReflection.FuncsLstA = list2;
						list.Add(classReflection);
					}
				}
			}
			else
			{
				if (grouping == null)
				{
					continue;
				}
				IEnumerable<object> enumerable2 = grouping.Where((object t) => !string.IsNullOrEmpty((t as CustomControl)?.Name) && (t as CustomControl)?.Child?.GetType() == tem.TypeA);
				if (enumerable2 == null)
				{
					continue;
				}
				foreach (object item4 in enumerable2)
				{
					if (!(item4 is CustomControl customControl))
					{
						continue;
					}
					ClassReflection classReflection2 = new ClassReflection(tem.TypeA, customControl, customControl.Name);
					List<FuncInfo> list3 = new List<FuncInfo>();
					foreach (FuncInfo funcsLstum2 in tem.FuncsLstA)
					{
						string strValueDisplayName2 = customControl.Name + funcsLstum2.ValueDisplayNameA;
						string strDataPath2 = "(" + customControl.Name + ")" + funcsLstum2.DataPathA;
						FuncInfo item2 = new FuncInfo(customControl.Child, funcsLstum2.TA, funcsLstum2.DisplayNameA, strDataPath2, strValueDisplayName2);
						list3.Add(item2);
					}
					if (list3.Count > 0)
					{
						classReflection2.FuncsLstA = list3;
						list.Add(classReflection2);
					}
				}
			}
		}
		list.Sort();
		return list;
	}

	public static List<ClassReflection> GetButtonMethodSource(DesignContext designContext)
	{
		List<ClassReflection> customDataSourceInfo = SingletonBase<DesignerDataSourceHelper>.Instance.GetCustomDataSourceInfo(ReflectionType.Method);
		if (customDataSourceInfo == null)
		{
			return null;
		}
		List<ClassReflection> customDataSourceInfo2 = SingletonBase<DesignerDataSourceHelper>.Instance.GetCustomDataSourceInfo(ReflectionType.ControlMethod);
		List<ClassReflection> controlMethodClassReflection = getControlMethodClassReflection(customDataSourceInfo2, designContext);
		if (controlMethodClassReflection != null)
		{
			return customDataSourceInfo.Concat(controlMethodClassReflection)?.ToList();
		}
		return customDataSourceInfo.ToList();
	}

	public static void GetSubModules(object module, Func<object, bool> predicate, SubTreeNode parentTreeNode, bool needLocalVarModuleNode = false)
	{
		if (module == null)
		{
			return;
		}
		if (module is ISevModuleSet vmModuleSet)
		{
			SubTreeNode subTreeNode = new SubTreeNode();
			if (predicate(module))
			{
				SubTreeNode value = new SubTreeNode
				{
					DisplayNameA = vmModuleSet.Name,
					ParentNode = subTreeNode,
					HolderTarget = vmModuleSet
				};
				if (subTreeNode.EnumEntrysA == null)
				{
					subTreeNode.EnumEntrysA = new ObservableCollection<SubTreeNode>();
				}
				subTreeNode.EnumEntrysA.Add(value);
			}
			if (needLocalVarModuleNode)
			{
				ISevModule localVarModule = (vmModuleSet as ISevModule).GetLocalVarModule();
				if (localVarModule != null)
				{
					SubTreeNode value2 = new SubTreeNode
					{
						DisplayNameA = localVarModule.Name,
						ParentNode = subTreeNode,
						HolderTarget = localVarModule
					};
					subTreeNode.EnumEntrysA.Add(value2);
				}
			}
			foreach (object child in vmModuleSet.Children)
			{
				GetSubModules(child, predicate, subTreeNode, needLocalVarModuleNode);
			}
			if (subTreeNode.EnumEntrysA != null && subTreeNode.EnumEntrysA.Count > 0)
			{
				subTreeNode.DisplayNameA = vmModuleSet.Name;
				subTreeNode.ParentNode = parentTreeNode;
				subTreeNode.HolderTarget = vmModuleSet;
				if (parentTreeNode.EnumEntrysA == null)
				{
					parentTreeNode.EnumEntrysA = new ObservableCollection<SubTreeNode>();
				}
				parentTreeNode.EnumEntrysA.Add(subTreeNode);
			}
		}
		else if (module is ISevModule vmModule && predicate(module))
		{
			SubTreeNode value3 = new SubTreeNode
			{
				DisplayNameA = vmModule.Name,
				ParentNode = parentTreeNode,
				HolderTarget = vmModule
			};
			if (parentTreeNode.EnumEntrysA == null)
			{
				parentTreeNode.EnumEntrysA = new ObservableCollection<SubTreeNode>();
			}
			parentTreeNode.EnumEntrysA.Add(value3);
		}
	}

	public static IList GetAllModules(Func<object, bool> predicate, bool needProcedureNode = true, bool needLocalVarModuleNode = false)
	{
		ObservableCollection<SubTreeNode> observableCollection = new ObservableCollection<SubTreeNode>();
		foreach (SevProcedure item in SevSolution.Instance.Modules.OfType<SevProcedure>())
		{
			SubTreeNode enumEntry = new SubTreeNode();
			if (needProcedureNode)
			{
				SubTreeNode value = new SubTreeNode
				{
					DisplayNameA = item.Name,
					ParentNode = enumEntry,
					HolderTarget = item
				};
				if (enumEntry.EnumEntrysA == null)
				{
					enumEntry.EnumEntrysA = new ObservableCollection<SubTreeNode>();
				}
				enumEntry.EnumEntrysA.Add(value);
			}
			if (needLocalVarModuleNode)
			{
				ISevModule localVarModule = item.GetLocalVarModule();
				if (localVarModule != null)
				{
					SubTreeNode value2 = new SubTreeNode
					{
						DisplayNameA = localVarModule.Name,
						ParentNode = enumEntry,
						HolderTarget = localVarModule
					};
					enumEntry.EnumEntrysA.Add(value2);
				}
			}
			item.Modules.ToList().ForEach((SevModule x) =>
			{
				GetSubModules(x, predicate, enumEntry, needLocalVarModuleNode);
			});
			if (enumEntry.EnumEntrysA != null && enumEntry.EnumEntrysA.Count > 0)
			{
				enumEntry.DisplayNameA = item.Name;
				enumEntry.ParentNode = null;
				enumEntry.HolderTarget = item;
				observableCollection.Add(enumEntry);
			}
		}
		return observableCollection;
	}

	public static IList GetAllCalculatorModules(Func<object, bool> predicate)
	{
		ObservableCollection<SubTreeNode> observableCollection = new ObservableCollection<SubTreeNode>();
		SubTreeNode item = new SubTreeNode
		{
			DisplayNameA = "AllCalculators",
			ParentNode = null,
			HolderTarget = null
		};
		observableCollection.Add(item);
		foreach (SevProcedure item2 in SevSolution.Instance.Modules.OfType<SevProcedure>())
		{
			SubTreeNode enumEntry = new SubTreeNode();
			item2.Modules.ToList().ForEach((SevModule x) =>
			{
				GetSubModules(x, predicate, enumEntry);
			});
			if (enumEntry.EnumEntrysA != null && enumEntry.EnumEntrysA.Count > 0)
			{
				enumEntry.DisplayNameA = item2.Name;
				enumEntry.ParentNode = null;
				enumEntry.HolderTarget = item2;
				observableCollection.Add(enumEntry);
			}
		}
		return observableCollection;
	}

	public static IList GetAllDataQueueModules(Func<object, bool> predicate)
	{
		ObservableCollection<SubTreeNode> observableCollection = new ObservableCollection<SubTreeNode>();
		SubTreeNode item = new SubTreeNode
		{
			DisplayNameA = "AllDataQueueModules",
			ParentNode = null,
			HolderTarget = null
		};
		observableCollection.Add(item);
		return observableCollection;
	}

	public static ObservableCollection<SubTreeNode> GetAllProcess()
	{
		ObservableCollection<SubTreeNode> observableCollection = new ObservableCollection<SubTreeNode>();
		foreach (SevProcedure item in SevSolution.Instance.Modules.OfType<SevProcedure>())
		{
			observableCollection.Add(new SubTreeNode
			{
				DisplayNameA = item.FullName,
				ParentNode = null,
				HolderTarget = item
			});
		}
		if (observableCollection.Count > 0)
		{
			observableCollection.Insert(0, new SubTreeNode
			{
				DisplayNameA = "AllProcess",
				ParentNode = null,
				HolderTarget = null
			});
		}
		return observableCollection;
	}

	public static bool IsCalculatorModuleAction(SevModule vmModule)
	{
		if (vmModule == null)
		{
			return false;
		}
		return vmModule.StrModuleName == "CalculatorModule";
	}

	public static bool CanExecuteOnceAction(SevModule vmModule)
	{
		if (vmModule == null)
		{
			return false;
		}
		if (vmModule is IMVSGroup)
		{
			return false;
		}
		return true;
	}

	public static bool CanContinuousRunAction(SevModule vmModule)
	{
		if (vmModule == null)
		{
			return false;
		}
		if (vmModule is SevProcedure)
		{
			return true;
		}
		return false;
	}
}
