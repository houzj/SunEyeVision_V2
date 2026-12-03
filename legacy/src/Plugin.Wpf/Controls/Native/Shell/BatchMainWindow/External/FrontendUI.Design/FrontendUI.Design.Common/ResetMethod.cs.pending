using System;
using System.Linq;
using Apps.XmlParser.ParamTab;
using DesignerModifyDataSource;
using Frontend.Base.Interface;
using FrontendUI.Design.Helper;
using Hik.Xml;
using VM.Controls;
using VM.Core;
using VMControls.BaseInterface;
using VMControls.Interface;

namespace FrontendUI.Design.Common;

[ShowInDesignerAsDataSource("Reset", false, "", 0, true)]
public class ResetMethod : SingletonBase<ResetMethod>
{
	[ShowInDesignerAsDataSource("CalculatorModule", false, "", 0, true)]
	public void ResetCalculatorModules(string strModuleFullName)
	{
		if (string.IsNullOrWhiteSpace(strModuleFullName))
		{
			return;
		}
		if (strModuleFullName.Equals("AllCalculators"))
		{
			foreach (VmProcedure item in VmSolution.Instance.Modules.OfType<VmProcedure>())
			{
				if (item == null || item.Modules == null || item.Modules.Count == 0)
				{
					continue;
				}
				foreach (VmModule module in item.Modules)
				{
					if (module is VmModuleSet iMVSGroup)
					{
						ResetGroupCalculators(iMVSGroup);
					}
					else
					{
						ResetOneCalculators(module);
					}
				}
			}
			ResetLabelControlShow();
			Console.WriteLine("触发一次重置变量计算");
			return;
		}
		if (!(VmSolution.Instance?[strModuleFullName] is VmModule { Params: var moduleParam }))
		{
			HikMessageBox.Show(ResourceBinding.FindResoure("模块不存在"), MessageIcons.Warning, MessageButtons.NoButton, 1000u);
			return;
		}
		AlgorithmTabRoot algorithmTabRoot = moduleParam?.GetParamRoot();
		if (algorithmTabRoot != null)
		{
			BaseNode baseNode = algorithmTabRoot.FindBaseNodeByName("CalculatorPro");
			if (baseNode != null && baseNode is IBottomCommand bottomCommand)
			{
				bottomCommand.ExecuteFunction();
				ResetLabelControlShow(strModuleFullName);
			}
		}
	}

	private void ResetGroupCalculators(VmModuleSet iMVSGroup)
	{
		if (iMVSGroup == null)
		{
			return;
		}
		foreach (VmModule module in iMVSGroup.Modules)
		{
			if (module is VmModuleSet iMVSGroup2)
			{
				ResetGroupCalculators(iMVSGroup2);
			}
			else
			{
				ResetOneCalculators(module);
			}
		}
	}

	private void ResetOneCalculators(VmModule module)
	{
		if (module != null && module.StrModuleName != null && module.StrModuleName.Equals("CalculatorModule"))
		{
			AlgorithmTabRoot algorithmTabRoot = module.Params?.GetParamRoot();
			if (algorithmTabRoot != null && algorithmTabRoot.FindBaseNodeByName("CalculatorPro") is IBottomCommand bottomCommand)
			{
				bottomCommand.ExecuteFunction();
			}
		}
	}

	private void ResetLabelControlShow(string moduleFullName = "")
	{
		((IControlsActionHelper)ControlsActionHelper.Instance).OnControlsActionChanged("Label", "ResetLabelControlShow", moduleFullName);
	}

	[ShowInDesignerAsDataSource("DataQueueModule", false, "", 0, true)]
	public void ResetQueueModules(string strModuleFullName)
	{
		if (!(strModuleFullName == "AllDataQueueModules"))
		{
			return;
		}
		foreach (VmModule item in VmSolution.Instance.Modules.Where((VmModule w) => w.StrModuleName.Equals("DataQueueModule")))
		{
			IVmModule vmModule;
			if (item != null && (vmModule = item) != null)
			{
				((IUserStringData)vmModule.Params)["Clear"] = "1";
			}
		}
	}
}
