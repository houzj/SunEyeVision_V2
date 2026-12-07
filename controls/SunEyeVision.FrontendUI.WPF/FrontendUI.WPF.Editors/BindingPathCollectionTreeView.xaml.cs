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
using SunEyeVision.FrontendUI.WPF.Controls;
using SunEyeVision.FrontendUI.WPF.Helper;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.WPF.Editors;

public partial class BindingPathCollectionTreeView : BaseWindow, IComponentConnector
{
	private List<DataSourceEditorType> dataSource = new List<DataSourceEditorType>();

	private string _strFilterType = string.Empty;

	private bool _isDisplayParamsAreRequired = true;

	private bool _isInputAndOutputParametersAreRequired = true;

	private bool _isTabParamsDataAreRequired = true;

	private bool _showGlobalVar = false;

	private bool _showSolutionPath = false;

	public DataSourceEditorType SelectedItem { get; set; }

	public BindingPathCollectionTreeView(string strFilterType, bool isDisplayParamsAreRequired, bool isInputAndOutputParametersAreRequired, bool isTabParamsDataAreRequired, bool showGlobalVar, bool showSolutionPath)
	{
		InitializeComponent();
		_strFilterType = strFilterType;
		_isDisplayParamsAreRequired = isDisplayParamsAreRequired;
		_isInputAndOutputParametersAreRequired = isInputAndOutputParametersAreRequired;
		_isTabParamsDataAreRequired = isTabParamsDataAreRequired;
		_showGlobalVar = showGlobalVar;
		_showSolutionPath = showSolutionPath;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			dataSource = GetAllDataEditSources(_strFilterType, _isDisplayParamsAreRequired, _isInputAndOutputParametersAreRequired, _isTabParamsDataAreRequired, _showGlobalVar, _showSolutionPath);
			treeView.SetItemsSourceData(dataSource, (DataSourceEditorType p) => p.ShowName, (DataSourceEditorType p) => p.Id, (DataSourceEditorType p) => p.ParentId);
		}
		catch (Exception ex)
		{
			SevMessageBox.Show(ex.Message.ToString(), MessageIcons.Warning);
			LogHelper.frontedLog.Error((object)ex);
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
		if (!string.IsNullOrWhiteSpace(getSelectedStr))
		{
			SelectedItem = dataSource.FirstOrDefault((DataSourceEditorType f) => f.BindingPathString == getSelectedStr);
			string globalVariableModuleKey = GetGlobalVariableModuleKey();
			if (getSelectedStr == globalVariableModuleKey)
			{
				string text = FrontendWindowInstanceHelper._globalvariableselectdlgFunction(_strFilterType);
				SelectedItem.BindingPathString = globalVariableModuleKey + "." + text;
			}
			if (SelectedItem.IsCanSelected)
			{
				DialogResult = true;
				Close();
			}
		}
	}

	public static IList<ISevIO> GetAllDataEditSources2()
	{
		List<ISevIO> list = new List<ISevIO>();
		IEnumerable<SevProcedure> enumerable = SevSolution.Instance.Modules.OfType<SevProcedure>();
		if (enumerable == null || enumerable.Count() == 0)
		{
			return list;
		}
		foreach (SevProcedure item in enumerable)
		{
			if (item == null || item.Modules == null || item.Modules.Count == 0)
			{
				continue;
			}
			foreach (SevModule module in item.Modules)
			{
				list.AddRange(module.GetParamsDataEditSources());
			}
		}
		return list;
	}

	public static List<DataSourceEditorType> GetAllDataEditSources(string strFilterType, bool isDisplayParamsAreRequired, bool isInputAndOutputParametersAreRequired, bool isTabParamsDataAreRequired, bool showGlobalVar, bool showSolutionPath)
	{
		List<DataSourceEditorType> list = new List<DataSourceEditorType>();
		List<ISevModule> allModule = ((ISevSolution)SevSolution.Instance).GetAllModule();
		IEnumerable<SevProcedure> enumerable = allModule.OfType<SevProcedure>();
		foreach (SevProcedure item11 in enumerable)
		{
			if (item11 == null || item11.Modules == null || item11.Modules.Count == 0 || !int.TryParse(item11.ID.ToString(), out var _))
			{
				continue;
			}
			GetSingleModuleInfo(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, list, item11, item11);
			foreach (SevModule module in item11.Modules)
			{
				if (module is SevModuleSet vmProcedure)
				{
					RecursiveGetInfo(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, list, item11, vmProcedure);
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
				DataSourceEditorType item = new DataSourceEditorType
				{
					Id = ResourceBinding.FindResoure("Lang_CameraSet"),
					ParentId = null,
					BindingPathString = "GlobalCameraManager",
					ShowName = ResourceBinding.FindResoure("Lang_CameraSet"),
					IsCanSelected = true
				};
				DataSourceEditorType item2 = new DataSourceEditorType
				{
					Id = ResourceBinding.FindResoure("Lang_CommSet"),
					ParentId = null,
					BindingPathString = "GlobalCommunicationManager",
					ShowName = ResourceBinding.FindResoure("Lang_CommSet"),
					IsCanSelected = true
				};
				DataSourceEditorType item3 = new DataSourceEditorType
				{
					Id = ResourceBinding.FindResoure("Lang_LightSet"),
					ParentId = null,
					BindingPathString = "GlobalLightSourceManagement",
					ShowName = ResourceBinding.FindResoure("Lang_LightSet"),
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
					Id = ResourceBinding.FindResoure("Lang_Log"),
					ParentId = null,
					BindingPathString = "UILogManager",
					ShowName = ResourceBinding.FindResoure("Lang_Log"),
					IsCanSelected = true
				};
				list.Add(item);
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
				string globalVariableModuleKey = GetGlobalVariableModuleKey();
				if (!string.IsNullOrWhiteSpace(globalVariableModuleKey))
				{
					DataSourceEditorType item9 = new DataSourceEditorType
					{
						Id = globalVariableModuleKey,
						ParentId = null,
						BindingPathString = globalVariableModuleKey,
						ShowName = globalVariableModuleKey,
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

	private static void RecursiveGetInfo(string strFilterType, bool isDisplayParamsAreRequired, bool isInputAndOutputParametersAreRequired, bool isTabParamsDataAreRequired, List<DataSourceEditorType> bindSources, SevModule parentModule, SevModuleSet vmProcedure)
	{
		GetSingleModuleInfo(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, bindSources, parentModule, vmProcedure);
		foreach (SevModule module in vmProcedure.Modules)
		{
			if (module is SevModuleSet vmProcedure2)
			{
				RecursiveGetInfo(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, bindSources, vmProcedure, vmProcedure2);
			}
			else
			{
				GetSingleModuleInfo(strFilterType, isDisplayParamsAreRequired, isInputAndOutputParametersAreRequired, isTabParamsDataAreRequired, bindSources, vmProcedure, module);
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
				ShowName = module.Name + "." + ResourceBinding.FindResoure("信号灯"),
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
					where s.TypeName == ValueType && !SevModule.fTimeStamp.Contains(s.Name)
					select new DataSourceEditorType
					{
						Id = s.Name,
						ParentId = module.ID.ToString(),
						BindingPathString = s.FullName,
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
						BindingPathString = s.FullName,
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
						BindingPathString = s.FullName,
						ShowName = s.CustomName,
						TypeName = s.TypeName,
						IsCanSelected = true
					}).ToList();
				bindSources.AddRange(collection4);
			}
			if (module.StrModuleName == "CalculatorModule" && ValueType == "calculator")
			{
				string[] filternames = new string[4] { "模块状态", "Status", "ModuStatus", "ResultShow" };
				List<DataSourceEditorType> collection5 = (from s in module.Outputs.GetAllLeafIO()
					where !filternames.Contains(s.Name) && !SevModule.fTimeStamp.Contains(s.Name)
					select new DataSourceEditorType
					{
						Id = s.Name,
						ParentId = module.ID.ToString(),
						BindingPathString = s.FullName,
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
			LogHelper.frontedLog.ErrorFormat("Load Module Source Failed:" + ex.ToString(), Array.Empty<object>());
		}
	}

	private static string GetGlobalVariableModuleKey()
	{
		List<ISevModule> allModule = ((ISevSolution)SevSolution.Instance).GetAllModule();
		ISevModule vmModule = allModule.FirstOrDefault((ISevModule f) => f.ID == 13000);
		if (vmModule != null)
		{
			return vmModule.Name;
		}
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}
}
