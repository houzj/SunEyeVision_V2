using System;
using System.Linq;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.Xml;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Common;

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
			foreach (SevProcedure item in SevSolution.Instance.Modules.OfType<SevProcedure>())
			{
				if (item == null || item.Modules == null || item.Modules.Count == 0)
				{
					continue;
				}
				foreach (SevModule module in item.Modules)
				{
					if (module is SevModuleSet iMVSGroup)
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
		if (!(SevSolution.Instance?[strModuleFullName] is SevModule { Params: var moduleParam }))
		{
			SevMessageBox.Show(ResourceBinding.FindResoure("模块不存在"), MessageIcons.Warning, MessageButtons.NoButton, 1000u);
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

	private void ResetGroupCalculators(SevModuleSet iMVSGroup)
	{
		if (iMVSGroup == null)
		{
			return;
		}
		foreach (SevModule module in iMVSGroup.Modules)
		{
			if (module is SevModuleSet iMVSGroup2)
			{
				ResetGroupCalculators(iMVSGroup2);
			}
			else
			{
				ResetOneCalculators(module);
			}
		}
	}

	private void ResetOneCalculators(SevModule module)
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
		foreach (SevModule item in SevSolution.Instance.Modules.Where((SevModule w) => w.StrModuleName.Equals("DataQueueModule")))
		{
			ISevModule vmModule;
			if (item != null && (vmModule = item) != null)
			{
				((IUserStringData)vmModule.Params)["Clear"] = "1";
			}
		}
	}
}
