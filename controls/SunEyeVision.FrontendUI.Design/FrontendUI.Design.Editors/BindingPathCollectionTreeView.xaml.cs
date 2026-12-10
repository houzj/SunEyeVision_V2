using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class BindingPathCollectionTreeView : BaseWindow, IComponentConnector
{
	private List<DataSourceEditorType> dataSource = new List<DataSourceEditorType>();

	private string _strFilterType = string.Empty;

	private bool _isDisplayParamsAreRequired = true;

	private bool _isInputAndOutputParametersAreRequired = true;

	private bool _isTabParamsDataAreRequired = true;

	private bool _showGlobalVar = false;

	private bool _showSolutionPath = false;

	private bool _showLocalVar = false;

	public DataSourceEditorType SelectedItem { get; set; }

	public BindingPathCollectionTreeView()
	{
		InitializeComponent();
	}

	public BindingPathCollectionTreeView(string strFilterType, bool isDisplayParamsAreRequired, bool isInputAndOutputParametersAreRequired, bool isTabParamsDataAreRequired, bool showGlobalVar, bool showSolutionPath, bool showLocalVar = false)
	{
		InitializeComponent();
		_strFilterType = strFilterType;
		_isDisplayParamsAreRequired = isDisplayParamsAreRequired;
		_isInputAndOutputParametersAreRequired = isInputAndOutputParametersAreRequired;
		_isTabParamsDataAreRequired = isTabParamsDataAreRequired;
		_showGlobalVar = showGlobalVar;
		_showSolutionPath = showSolutionPath;
		_showLocalVar = showLocalVar;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			dataSource = GetAllDataEditSources(_strFilterType, _isDisplayParamsAreRequired, _isInputAndOutputParametersAreRequired, _isTabParamsDataAreRequired, _showGlobalVar, _showSolutionPath, _showLocalVar);
			treeView.SetItemsSourceData(dataSource, (DataSourceEditorType p) => p.ShowName, (DataSourceEditorType p) => p.Id, (DataSourceEditorType p) => p.ParentId);
		}
		catch (Exception ex)
		{
			SevMessageBox.Show(ex.Message.ToString(), MessageIcons.Warning);
			LogHelper.frontedLog.Error(ex);
		}
	}

	private void TreeView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (e == null || e.OriginalSource == null)
		{
			return;
		}
		CommonTreeViewItemModel commonTreeViewItemModel = null;
		if (!(e.OriginalSource is TextBlock))
		{
			if (!(e.OriginalSource is Border) || !((e.OriginalSource as Border).Child is Grid) || !((e.OriginalSource as Border).Child is Grid grid) || grid.Children.Count < 3 || !(grid.Children[1] is FrameworkElement) || !((grid.Children[1] as FrameworkElement).DataContext is CommonTreeViewItemModel))
			{
				return;
			}
			commonTreeViewItemModel = (grid.Children[1] as FrameworkElement).DataContext as CommonTreeViewItemModel;
		}
		else
		{
			if ((e.OriginalSource as TextBlock).DataContext == null || !((e.OriginalSource as TextBlock).DataContext is CommonTreeViewItemModel))
			{
				return;
			}
			commonTreeViewItemModel = (e.OriginalSource as TextBlock).DataContext as CommonTreeViewItemModel;
		}
		if (commonTreeViewItemModel == null)
		{
			return;
		}
		string getSelectedStr = (commonTreeViewItemModel.Tag as DataSourceEditorType)?.BindingPathString;
		if (string.IsNullOrWhiteSpace(getSelectedStr))
		{
			return;
		}
		SelectedItem = dataSource.FirstOrDefault((DataSourceEditorType f) => f.BindingPathString == getSelectedStr);
		if (SelectedItem == null)
		{
			return;
		}
		if (int.TryParse(SelectedItem.Id, out var result))
		{
			if (result == 13000)
			{
				string globalVariableModuleKey = GetGlobalVariableModuleKey();
				if (getSelectedStr == globalVariableModuleKey)
				{
					if (FrontendWindowData._globalvariableselectdlgFunction == null)
					{
						return;
					}
					string text = FrontendWindowData._globalvariableselectdlgFunction(_strFilterType);
					if (string.IsNullOrWhiteSpace(text))
					{
						return;
					}
					SelectedItem.BindingPathString = $"{globalVariableModuleKey}.({text})";
				}
			}
			else if (ServerSDKManager.serverSDKManager.mModuleManager.CheckLocalVariableModule(result))
			{
				string bindingPathString = SelectedItem.BindingPathString;
				if (string.IsNullOrWhiteSpace(bindingPathString))
				{
					return;
				}
				ISevModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(bindingPathString);
				if (loaclVariableFromFullNamePath == null)
				{
					return;
				}
				string localVariableSelectDlg = FrontendWindowData.GetLocalVariableSelectDlg(loaclVariableFromFullNamePath, _strFilterType);
				if (string.IsNullOrWhiteSpace(localVariableSelectDlg))
				{
					return;
				}
				SelectedItem.BindingPathString = $"{bindingPathString}.({localVariableSelectDlg})";
			}
		}
		if (SelectedItem.IsCanSelected)
		{
			DialogResult = true;
			Close();
		}
	}

	public static List<DataSourceEditorType> GetAllDataEditSources(string strFilterType, bool isDisplayParamsAreRequired, bool isInputAndOutputParametersAreRequired, bool isTabParamsDataAreRequired, bool showGlobalVar, bool showSolutionPath, bool showLocalVar)
	{
		List<DataSourceEditorType> list = new List<DataSourceEditorType>();
		SevModuleCollection<SevModule> modules = SevSolution.Instance.Modules;
		IEnumerable<SevProcedure> enumerable = modules.OfType<SevProcedure>();
		foreach (SevProcedure item11 in enumerable)
		{
			if (item11 == null || !int.TryParse(item11.ID.ToString(), out var _))
			{
				continue;
			}
			GetSingleModuleInfo(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, list, item11, item11);
			if (showLocalVar)
			{
				ISevModule localVarModule = item11.GetLocalVarModule();
				if (localVarModule != null)
				{
					DataSourceEditorType item = new DataSourceEditorType
					{
						Id = localVarModule.ID.ToString(),
						ParentId = item11.ID.ToString(),
						BindingPathString = string.Format("{0}.{1}", item11.FullName, "[UserVar]"),
						ShowName = localVarModule.Name,
						IsCanSelected = true
					};
					list.Add(item);
				}
			}
			if (item11.Modules == null || item11.Modules.Count == 0)
			{
				continue;
			}
			foreach (SevModule module in item11.Modules)
			{
				if (module is SevModuleSet iMVSGroup)
				{
					RecursiveGetInfo(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, showLocalVar, list, item11, iMVSGroup);
				}
				else
				{
					GetSingleModuleInfo(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, list, item11, module);
				}
			}
		}
		if (!string.IsNullOrWhiteSpace(strFilterType))
		{
			if (strFilterType.Equals("command"))
			{
				DataSourceEditorType item2 = new DataSourceEditorType
				{
					Id = ResourceBinding.FindResoure("Lang_CameraSet"),
					ParentId = null,
					BindingPathString = "GlobalCameraManager",
					ShowName = ResourceBinding.FindResoure("Lang_CameraSet"),
					IsCanSelected = true
				};
				DataSourceEditorType item3 = new DataSourceEditorType
				{
					Id = ResourceBinding.FindResoure("Lang_CommSet"),
					ParentId = null,
					BindingPathString = "GlobalCommunicationManager",
					ShowName = ResourceBinding.FindResoure("Lang_CommSet"),
					IsCanSelected = true
				};
				DataSourceEditorType item4 = new DataSourceEditorType
				{
					Id = ResourceBinding.FindResoure("Lang_GlobalVariable"),
					ParentId = null,
					BindingPathString = "GlobalVariableManagement",
					ShowName = ResourceBinding.FindResoure("Lang_GlobalVariable"),
					IsCanSelected = true
				};
				DataSourceEditorType item5 = new DataSourceEditorType
				{
					Id = ResourceBinding.FindResoure("界面日志"),
					ParentId = null,
					BindingPathString = "UILogManager",
					ShowName = ResourceBinding.FindResoure("界面日志"),
					IsCanSelected = true
				};
				list.Add(item2);
				list.Add(item3);
				list.Add(item4);
				list.Add(item5);
			}
			else if (strFilterType.Equals("command2"))
			{
				DataSourceEditorType item6 = new DataSourceEditorType
				{
					Id = ResourceBinding.FindResoure("RunParam_SelectAll") + ResourceBinding.FindResoure("Tab_Calculator"),
					ParentId = null,
					BindingPathString = "AllCalculators",
					ShowName = ResourceBinding.FindResoure("RunParam_SelectAll") + ResourceBinding.FindResoure("Tab_Calculator"),
					IsCanSelected = true
				};
				DataSourceEditorType item7 = new DataSourceEditorType
				{
					Id = ResourceBinding.FindResoure("RunParam_SelectAll") + ResourceBinding.FindResoure("Lang_DataQueue"),
					ParentId = null,
					BindingPathString = "AllDataQueueModules",
					ShowName = ResourceBinding.FindResoure("RunParam_SelectAll") + ResourceBinding.FindResoure("Lang_DataQueue"),
					IsCanSelected = true
				};
				DataSourceEditorType item8 = new DataSourceEditorType
				{
					Id = ResourceBinding.FindResoure("Lang_SaveSol"),
					ParentId = null,
					BindingPathString = "SaveSolution",
					ShowName = ResourceBinding.FindResoure("Lang_SaveSol"),
					IsCanSelected = true
				};
				list.Add(item6);
				list.Add(item7);
				list.Add(item8);
			}
			else if ((strFilterType.Equals("string") || strFilterType.Equals("int") || strFilterType.Equals("float")) & showGlobalVar)
			{
				ISevModule globalVariableModule = GetGlobalVariableModule();
				if (globalVariableModule != null)
				{
					DataSourceEditorType item9 = new DataSourceEditorType
					{
						Id = globalVariableModule.ID.ToString(),
						ParentId = null,
						BindingPathString = globalVariableModule.Name,
						ShowName = globalVariableModule.Name,
						IsCanSelected = true
					};
					list.Add(item9);
				}
			}
			if (strFilterType.Equals("string") & showSolutionPath)
			{
				DataSourceEditorType item10 = new DataSourceEditorType
				{
					Id = ResourceBinding.FindResoure("Lang_SolutionPath"),
					ParentId = null,
					BindingPathString = "SolutionPath",
					ShowName = ResourceBinding.FindResoure("Lang_SolutionPath"),
					IsCanSelected = true
				};
				list.Add(item10);
			}
		}
		return list;
	}

	private static void RecursiveGetInfo(string strFilterType, bool isDisplayParamsAreRequired, bool isInputAndOutputParametersAreRequired, bool isTabParamsDataAreRequired, bool showLocalVar, List<DataSourceEditorType> bindSources, SevModule parentModule, SevModuleSet iMVSGroup)
	{
		GetSingleModuleInfo(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, bindSources, parentModule, iMVSGroup);
		if (showLocalVar)
		{
			ISevModule localVarModule = iMVSGroup.GetLocalVarModule();
			if (localVarModule != null)
			{
				DataSourceEditorType item = new DataSourceEditorType
				{
					Id = localVarModule.ID.ToString(),
					ParentId = iMVSGroup.ID.ToString(),
					BindingPathString = string.Format("{0}.{1}", iMVSGroup.FullName, "[UserVar]"),
					ShowName = localVarModule.Name,
					IsCanSelected = true
				};
				bindSources.Add(item);
			}
		}
		foreach (SevModule module in iMVSGroup.Modules)
		{
			if (module is SevModuleSet iMVSGroup2)
			{
				RecursiveGetInfo(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, showLocalVar, bindSources, iMVSGroup, iMVSGroup2);
			}
			else
			{
				GetSingleModuleInfo(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, bindSources, iMVSGroup, module);
			}
		}
	}

	private static void GetSingleModuleInfo(string strFilterType, bool isDisplayParamsAreRequired, bool isInputAndOutputParametersAreRequired, bool isTabParamsDataAreRequired, List<DataSourceEditorType> bindSources, SevModule parentModule, SevModule module)
	{
		if (string.IsNullOrWhiteSpace(strFilterType) || bindSources == null || parentModule == null || module == null)
		{
			return;
		}
		DataSourceEditorType dataSourceEditorType = new DataSourceEditorType();
		dataSourceEditorType.Id = module.ID.ToString();
		dataSourceEditorType.ParentId = ((module is ISevProcedure) ? null : parentModule.ID.ToString());
		dataSourceEditorType.BindingPathString = module.Name;
		dataSourceEditorType.ShowName = module.Name;
		dataSourceEditorType.IsCanSelected = false;
		DataSourceEditorType item = dataSourceEditorType;
		bindSources.Add(item);
		if (strFilterType.Equals("command2") && module.StrModuleName != "CalculatorModule")
		{
			return;
		}
		if (strFilterType.Equals("command"))
		{
			DataSourceEditorType item2 = new DataSourceEditorType
			{
				Id = module.FullName + ResourceBinding.FindResoure("Lang_ParamSet"),
				ParentId = module.ID.ToString(),
				BindingPathString = module.FullName + "ParameterSetting",
				ShowName = module.Name + ResourceBinding.FindResoure("Lang_ParamSet"),
				IsCanSelected = true
			};
			bindSources.Add(item2);
		}
		else if (strFilterType.Equals("command2"))
		{
			DataSourceEditorType item3 = new DataSourceEditorType
			{
				Id = module.FullName + ResourceBinding.FindResoure("参数重置"),
				ParentId = module.ID.ToString(),
				BindingPathString = module.FullName + "ParameterReset",
				ShowName = module.Name + ResourceBinding.FindResoure("参数重置"),
				IsCanSelected = true
			};
			bindSources.Add(item3);
		}
		else if (strFilterType.Equals("ModuleStatus") && !(module is ISevProcedure))
		{
			DataSourceEditorType item4 = new DataSourceEditorType
			{
				Id = module.FullName + "." + ResourceBinding.FindResoure("Status"),
				ParentId = module.ID.ToString(),
				BindingPathString = module.FullName + "." + ResourceBinding.FindResoure("Status"),
				ShowName = module.Name + "." + ResourceBinding.FindResoure("Status"),
				IsCanSelected = true
			};
			bindSources.Add(item4);
		}
		string ValueType = strFilterType;
		try
		{
			if (isInputAndOutputParametersAreRequired)
			{
				List<DataSourceEditorType> collection = (from s in module.Outputs.GetAllLeafIO()
					where s.TypeName == ValueType && s.CanSubscribeA && s.Visible && !SevModule.fTimeStamp.Contains(s.Name)
					select new DataSourceEditorType
					{
						Id = s.Name,
						ParentId = module.ID.ToString(),
						BindingPathString = ((ISevFullPath)s).FullPath,
						ShowName = ResourceBinding.FindResoure(s.Name),
						TypeName = s.TypeName,
						IsCanSelected = true
					}).ToList();
				bindSources.AddRange(collection);
			}
			if (isTabParamsDataAreRequired)
			{
				List<DataSourceEditorType> collection2 = (from s in module.GetParamsDataEditSources(ValueType)
					select new DataSourceEditorType
					{
						Id = s.Name,
						ParentId = module.ID.ToString(),
						BindingPathString = (s as ISevFullPath).FullPath,
						ShowName = s.CustomName,
						TypeName = s.TypeName,
						IsCanSelected = true,
						Tag = s.Tag
					}).ToList();
				bindSources.AddRange(collection2);
				if (module.IsDynamicModu)
				{
					List<DataSourceEditorType> collection3 = (from s in module.GetDynamicIOParamsByTypeEx(ValueType)
						select new DataSourceEditorType
						{
							Id = "[Params]." + s,
							ParentId = module.ID.ToString(),
							BindingPathString = module.FullName + ".[Params]." + s,
							ShowName = s,
							TypeName = ValueType,
							IsCanSelected = true
						}).ToList();
					bindSources.AddRange(collection3);
				}
			}
			if (isDisplayParamsAreRequired)
			{
				List<DataSourceEditorType> collection4 = (from s in module.GetDisplaySources(ValueType)
					select new DataSourceEditorType
					{
						Id = s.Name,
						ParentId = module.ID.ToString(),
						BindingPathString = ((ISevFullPath)s).FullPath,
						ShowName = s.CustomName,
						TypeName = s.TypeName,
						IsCanSelected = true
					}).ToList();
				bindSources.AddRange(collection4);
			}
			if (module.StrModuleName == "CalculatorModule" && ValueType == "calculator")
			{
				List<DataSourceEditorType> collection5 = (from s in module.Outputs.GetAllLeafIO().OfType<DynamicSevIO>()
					select new DataSourceEditorType
					{
						Id = s.Name,
						ParentId = module.ID.ToString(),
						BindingPathString = ((ISevFullPath)s).FullPath,
						ShowName = ResourceBinding.FindResoure(s.Name),
						TypeName = s.TypeName,
						IsCanSelected = true
					}).ToList();
				bindSources.AddRange(collection5);
			}
		}
		catch (Exception ex)
		{
			SevMessageBox.Show(ex.Message.ToString(), MessageIcons.Warning);
			LogHelper.frontedLog.ErrorFormat("Load Module Source Failed:" + ex.ToString());
		}
	}

	private static string GetGlobalVariableModuleKey()
	{
		ISevModule globalVariableModule = GetGlobalVariableModule();
		if (globalVariableModule != null)
		{
			return globalVariableModule.Name;
		}
		return string.Empty;
	}

	private static ISevModule GetGlobalVariableModule()
	{
		SevModuleCollection<SevModule> modules = SevSolution.Instance.Modules;
		ISevModule vmModule = modules.FirstOrDefault((SevModule f) => f.ID == 13000);
		if (vmModule != null)
		{
			return vmModule;
		}
		return null;
	}

}
