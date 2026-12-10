using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Data;
using System.Windows.Forms.Integration;
using System.Windows.Interop;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.Util;
using SunEyeVision.Xml;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf;
using SunEyeVision.Controls.Wpf.GlobalUI;

namespace SunEyeVision.FrontendUI.Design.Common;

[ShowInDesignerAsDataSource("Lang_ParamSet", false, "", 0, true)]
public class ParameterConfiguration : SingletonBase<ParameterConfiguration>
{
	[ShowInDesignerAsDataSource("Open", false, "", 0, true)]
	public void OpenParameterConfiguration(string strModuleFullName, FrameworkElement element)
	{
		if (string.IsNullOrWhiteSpace(strModuleFullName) || element == null)
		{
			return;
		}
		Window parentWindow = FrontendWindowData.GetParentWindow(element);
		if (!(SevSolution.Instance?[strModuleFullName] is SevModule vmModule))
		{
			SevMessageBox.Show(ResourceBinding.FindResoure("模块不存在"), MessageIcons.Warning, MessageButtons.NoButton, 1000u);
		}
		else if (ServerSDKManager.serverSDKManager.mModuleManager.CheckLocalVariableModule((int)vmModule.ID))
		{
			OpenLocalVarModuleConfig(vmModule, parentWindow, element);
		}
		else if (vmModule is ISevModuleSet)
		{
			TabWinBase externTabWin = GetExternTabWin(vmModule);
			if (externTabWin != null)
			{
				externTabWin.SetBinding(TabWinBase.IsEditStateProperty, new Binding("IsParamsEditState")
				{
					Source = element
				});
				SetWindowOwnerProperty(externTabWin, parentWindow, element);
				externTabWin.ParamsConfig = vmModule.Params;
				externTabWin.ShowInTaskbar = true;
				ElementHost.EnableModelessKeyboardInterop(externTabWin);
				externTabWin.ShowDialog();
			}
		}
		else
		{
			OpenModuleConfig(vmModule, parentWindow, element);
		}
	}

	private static void SetWindowOwnerProperty(BaseWindow paramsConfigWindow, Window parentWindow, FrameworkElement element)
	{
		if (parentWindow != null)
		{
			paramsConfigWindow.Owner = parentWindow;
			return;
		}
		try
		{
			if (element != null && PresentationSource.FromDependencyObject(element) is HwndSource hwndSource)
			{
				WindowInteropHelper windowInteropHelper = new WindowInteropHelper(paramsConfigWindow)
				{
					Owner = hwndSource.Handle
				};
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private TabWinBase GetExternTabWin(ISevModule vmModule)
	{
		string moduleName = vmModule.ModuleTypeName;
		Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, $"{moduleName}Control"));
		if (assembly == null)
		{
			string text = Path.GetDirectoryName(vmModule.Params.XmlPath) + $"\\{moduleName}Control.dll";
			if (File.Exists(text))
			{
				ActivatorWrap.LoadAssembly(text);
				assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, $"{moduleName}Control")) ?? AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, $"{moduleName.Remove(moduleName.LastIndexOf('C'))}Control"));
			}
		}
		if (assembly != null)
		{
			List<Type> list = (from p in assembly.GetTypes()
				where typeof(TabWinBase).IsAssignableFrom(p)
				select p).ToList();
			if (list.Count > 0)
			{
				return ActivatorWrap.CreateInstance(list[0]) as TabWinBase;
			}
		}
		return null;
	}

	private static void OpenLocalVarModuleConfig(ISevModule localVariableModule, Window parentWindow, FrameworkElement element)
	{
		GlobalVariableDialog globalVariableDialog = new GlobalVariableDialog
		{
			DecorateSource = localVariableModule
		};
		SetWindowOwnerProperty(globalVariableDialog, parentWindow, element);
		globalVariableDialog.ShowDialog();
	}

	private static void OpenModuleConfig(SevModule module, Window parentWindow, FrameworkElement element)
	{
		if (FrontendWindowData.Instance._paramsTabControl != null)
		{
			if (FrontendWindowData.Instance._paramsTabControl.Visibility == Visibility.Visible)
			{
				FrontendWindowData.Instance._paramsTabControl.Close();
			}
			FrontendWindowData.Instance._paramsTabControl.Closed -= ParamsConfigWithRender_Closed;
			FrontendWindowData.Instance._paramsTabControl = null;
		}
		ParamsConfigWithRenderControlBaseShow(module, parentWindow, element as MethodButton);
	}

	public void OpenParameterConfiguration(ParameterConfigurationObject configurationObject)
	{
		if (configurationObject == null)
		{
			return;
		}
		string strModuleFullName = configurationObject.StrModuleFullName;
		if (string.IsNullOrWhiteSpace(strModuleFullName))
		{
			return;
		}
		if (!(SevSolution.Instance?[strModuleFullName] is SevModule module))
		{
			SevMessageBox.Show(ResourceBinding.FindResoure("模块不存在"), MessageIcons.Warning, MessageButtons.NoButton, 1000u);
			return;
		}
		if (FrontendWindowData.Instance._paramsTabControl != null)
		{
			if (FrontendWindowData.Instance._paramsTabControl.Visibility == Visibility.Visible)
			{
				FrontendWindowData.Instance._paramsTabControl.Close();
			}
			FrontendWindowData.Instance._paramsTabControl.Closed -= ParamsConfigWithRender_Closed;
			FrontendWindowData.Instance._paramsTabControl = null;
		}
		Window parentWindow = FrontendWindowData.GetParentWindow(configurationObject.ControlObject);
		ParamsConfigWithRenderControlBaseShow(module, parentWindow, configurationObject.ControlObject as MethodButton);
	}

	private static void ParamsConfigWithRenderControlBaseShow(SevModule module, Window curFrontendWindow, MethodButton methodButton = null)
	{
		ParamsConfigWithResultViewControl paramsConfigWithResultViewControl = new ParamsConfigWithResultViewControl
		{
			ModuleSource = module
		};
		if (methodButton != null)
		{
			paramsConfigWithResultViewControl.SetBinding(ParamsConfigWithResultViewControl.IsParamsEditStateProperty, new Binding("IsParamsEditState")
			{
				Source = methodButton
			});
		}
		if (module is SevModuleSet)
		{
			BaseNode source = ((module.Params.Data is AlgorithmTabRoot algorithmTabRoot) ? algorithmTabRoot.FindBaseNodeByName(SevModuleExtern.GroupParamsName) : null);
			Binding binding = new Binding("SelectedModule")
			{
				Source = source
			};
			paramsConfigWithResultViewControl.ChangeResultViewModuleSourceBinding(binding);
		}
		paramsConfigWithResultViewControl.Width = 1080.0;
		paramsConfigWithResultViewControl.Height = 600.0;
		paramsConfigWithResultViewControl.Title = module.Name;
		paramsConfigWithResultViewControl.Closed += ParamsConfigWithRender_Closed;
		paramsConfigWithResultViewControl.ShowInTaskbar = true;
		SetWindowOwnerProperty(paramsConfigWithResultViewControl, curFrontendWindow, methodButton);
		ElementHost.EnableModelessKeyboardInterop(paramsConfigWithResultViewControl);
		paramsConfigWithResultViewControl.ShowDialog();
		FrontendWindowData.Instance._paramsTabControl = paramsConfigWithResultViewControl;
	}

	private static void ParamsConfigWithRender_Closed(object sender, EventArgs e)
	{
		ParamsConfigWithResultViewControl paramsConfigWithResultViewControl = sender as ParamsConfigWithResultViewControl;
		ISevModule moduleSource = paramsConfigWithResultViewControl.ModuleSource;
		if (moduleSource is ISevModuleSet)
		{
			BaseNode baseNode = (((moduleSource as SevModule).Params.Data is AlgorithmTabRoot algorithmTabRoot) ? algorithmTabRoot.FindBaseNodeByName(SevModuleExtern.GroupParamsName) : null);
			(baseNode as IResetConfig)?.ResetModule();
		}
	}
}
