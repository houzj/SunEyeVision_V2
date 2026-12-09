using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Windows.Input;
using SunEyeVision.Localization;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Controls;
using SunEyeVision.Frontend.Data;
using ICSharpCode.WpfDesign.Designer;
using Mvvm.Commands;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Editors.FrameEditor;

public class ModuleInfoModel : NotifyPropertyChangedBaseNode
{
	private SingleItemDataModel _parent;

	private string _ParentCurMethodType;

	private string _ParentDataPathA;

	private object _moduleSources = null;

	private object _ModuleMethods;

	private string _curSelectedModuleFullName;

	private string _CurSelectedModuleCommand;

	private bool isDropDownOpen;

	private bool readOnlyA = true;

	private DelegateCommand<ObjectEventArgs> _ModuleClickCommand = null;

	public SingleItemDataModel Parent
	{
		get
		{
			return _parent;
		}
		set
		{
			_parent = value;
		}
	}

	public string ParentCurMethodType
	{
		get
		{
			return _ParentCurMethodType;
		}
		set
		{
			_ParentCurMethodType = value;
		}
	}

	public string ParentDataPathA
	{
		get
		{
			return _ParentDataPathA;
		}
		set
		{
			_ParentDataPathA = value;
			_moduleSources = null;
			OnPropertyChanged("EnumEntrysA");
		}
	}

	public virtual object EnumEntrysA => ModuleSources;

	public virtual object ModuleSources
	{
		get
		{
			if (_moduleSources == null && !string.IsNullOrWhiteSpace(ParentDataPathA))
			{
				string[] array = ParentDataPathA.Split('.');
				if (array[0] == "ExecuteMethod" && array[1] == "ExecuteModuleCommand")
				{
					_moduleSources = GetRelationMethodInfo(ParentDataPathA, 0, out var instance)?.Invoke(instance, new object[0]);
				}
				else
				{
					_moduleSources = GetEnumEntrysList();
				}
			}
			return _moduleSources;
		}
		set
		{
			if (_moduleSources != value)
			{
				_moduleSources = value;
				OnPropertyChanged("ModuleSources");
			}
		}
	}

	public object ModuleMethods
	{
		get
		{
			if (_ModuleMethods == null && ParentDataPathA != null)
			{
				string[] array = ParentDataPathA.Split('.');
				if (array[0] == "ExecuteMethod" && array[1] == "ExecuteModuleCommand")
				{
					ModuleMethods = GetRelationMethodInfo(ParentDataPathA, 1, out var instance)?.Invoke(instance, new object[1] { CurSelectedModuleFullName });
				}
			}
			return _ModuleMethods;
		}
		set
		{
			if (_ModuleMethods != value)
			{
				_ModuleMethods = value;
				OnPropertyChanged("ModuleMethods");
			}
		}
	}

	public virtual string CurSelectedModuleFullName
	{
		get
		{
			return _curSelectedModuleFullName;
		}
		set
		{
			if (_curSelectedModuleFullName != value)
			{
				_curSelectedModuleFullName = value;
				OnPropertyChanged("CurSelectedModuleFullName");
			}
		}
	}

	public string CurSelectedModuleCommand
	{
		get
		{
			return _CurSelectedModuleCommand;
		}
		set
		{
			if (_CurSelectedModuleCommand != value)
			{
				_CurSelectedModuleCommand = value;
				OnPropertyChanged("CurSelectedModuleCommand");
			}
		}
	}

	public bool IsDropDownOpen
	{
		get
		{
			return isDropDownOpen;
		}
		set
		{
			if (isDropDownOpen != value)
			{
				isDropDownOpen = value;
				OnPropertyChanged("IsDropDownOpen");
			}
		}
	}

	public bool ReadOnlyA
	{
		get
		{
			return readOnlyA;
		}
		set
		{
			readOnlyA = value;
		}
	}

	public ICommand ModuleClickCommand => (ICommand)(_ModuleClickCommand ?? (_ModuleClickCommand = new DelegateCommand<ObjectEventArgs>((Action<ObjectEventArgs>)ModuleClickCommandCmdExecute)));

	public ModuleInfoModel()
	{
	}

	public ModuleInfoModel(SingleItemDataModel singleItemDataModel)
	{
		Parent = singleItemDataModel;
	}

	protected virtual void ModuleClickCommandCmdExecute(ObjectEventArgs e)
	{
		if (!(e?.Param is SubTreeNode subTreeNode))
		{
			return;
		}
		IsDropDownOpen = false;
		if (subTreeNode.HolderTarget is ISevSolution)
		{
			CurSelectedModuleFullName = "AllProcess";
		}
		else if (subTreeNode.HolderTarget is ISevModule vmModule)
		{
			if (vmModule.ModuleType == 25)
			{
				CurSelectedModuleFullName = (vmModule as ISevFullPath).FullPath.Replace(vmModule.Name, "[UserVar]");
			}
			else
			{
				CurSelectedModuleFullName = (vmModule as ISevFullPath).FullPath;
			}
		}
		else if (subTreeNode.HolderTarget == null && !string.IsNullOrWhiteSpace(subTreeNode.DisplayNameA))
		{
			CurSelectedModuleFullName = subTreeNode.DisplayNameA;
		}
		UpdateModuleMethods();
	}

	private void UpdateModuleMethods()
	{
		_ModuleMethods = null;
		OnPropertyChanged("ModuleMethods");
	}

	private MethodInfo GetRelationMethodInfo(string dataPath, int step, out object instance)
	{
		string[] infos = dataPath.Split('.');
		List<ClassReflection> source = Parent.MethodTypeSources as List<ClassReflection>;
		ClassReflection classReflection = source.FirstOrDefault((ClassReflection p) => p.TypeA.Name == infos[0]);
		FuncInfo funcInfo = classReflection.FuncsLstA.FirstOrDefault((FuncInfo p) => p.DataPathA == dataPath);
		instance = funcInfo.OwnerObjA;
		string text = ((funcInfo.TA.GetCustomAttribute(typeof(RelationMethodAttribute)) is RelationMethodAttribute relationMethodAttribute) ? relationMethodAttribute.RelationMethodName[step] : null);
		if (text == null)
		{
			return null;
		}
		return funcInfo.OwnerObjA?.GetType()?.GetMethod(text);
	}

	private IList GetEnumEntrysList()
	{
		if (ParentDataPathA == string.Format("{0}.{1}", "ResetMethod", "ResetCalculatorModules"))
		{
			return MethodSourceHelper.GetAllCalculatorModules((object p) => MethodSourceHelper.IsCalculatorModuleAction(p as SevModule));
		}
		if (ParentDataPathA == string.Format("{0}.{1}", "ResetMethod", "ResetQueueModules"))
		{
			return MethodSourceHelper.GetAllDataQueueModules((object p) => true);
		}
		if (ParentDataPathA == string.Format("{0}.{1}", "ExecuteMethod", "ExecuteOnce"))
		{
			ObservableCollection<SubTreeNode> observableCollection = new ObservableCollection<SubTreeNode>
			{
				new SubTreeNode
				{
					DisplayNameA = AppLocalizationService.GetLang("Lang_AllProcess"),
					ParentNode = null,
					HolderTarget = SevSolution.Instance
				}
			};
			ExtensionMethods.AddRange<SubTreeNode>((ICollection<SubTreeNode>)observableCollection, (IEnumerable<SubTreeNode>)(MethodSourceHelper.GetAllModules((object p) => MethodSourceHelper.CanExecuteOnceAction(p as SevModule)) as ObservableCollection<SubTreeNode>));
			return observableCollection;
		}
		if (ParentDataPathA == string.Format("{0}.{1}", "ExecuteMethod", "TurnOnContinuousRun") || ParentDataPathA == string.Format("{0}.{1}", "ExecuteMethod", "StopContinuousRun"))
		{
			ObservableCollection<SubTreeNode> observableCollection2 = new ObservableCollection<SubTreeNode>
			{
				new SubTreeNode
				{
					DisplayNameA = AppLocalizationService.GetLang("Lang_AllProcess"),
					ParentNode = null,
					HolderTarget = SevSolution.Instance
				}
			};
			ObservableCollection<SubTreeNode> observableCollection3 = new ObservableCollection<SubTreeNode>((from s in SevSolution.Instance.Modules.OfType<SevProcedure>()
				select new SubTreeNode
				{
					DisplayNameA = s.Name,
					ParentNode = null,
					HolderTarget = s
				}).ToList());
			ExtensionMethods.AddRange<SubTreeNode>((ICollection<SubTreeNode>)observableCollection2, (IEnumerable<SubTreeNode>)observableCollection3);
			return observableCollection2;
		}
		if (ParentDataPathA == "" || ParentDataPathA == string.Format("{0}.{1}", "ParameterConfiguration", "OpenParameterConfiguration"))
		{
			return MethodSourceHelper.GetAllModules((object p) => true, needProcedureNode: true, needLocalVarModuleNode: true);
		}
		return new ObservableCollection<SubTreeNode>();
	}
}
