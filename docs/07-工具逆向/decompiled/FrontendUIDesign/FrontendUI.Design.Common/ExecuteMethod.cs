using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Apps.Log;
using Apps.XmlParser.ParamTab;
using DesignerModifyDataSource;
using Frontend.Data;
using FrontendUI.Design.Editors.FrameEditor;
using FrontendUI.Design.Helper;
using ICSharpCode.WpfDesign.Designer;
using VM.Controls;
using VM.Core;
using VMControls.Interface;

namespace FrontendUI.Design.Common;

[ShowInDesignerAsDataSource("Execute", false, "", 0, true)]
public class ExecuteMethod : SingletonBase<ExecuteMethod>
{
	[ShowInDesignerAsDataSource("Run Once", false, "", 0, true)]
	public void ExecuteOnce(string strModuleFullName)
	{
		if (string.IsNullOrWhiteSpace(strModuleFullName))
		{
			return;
		}
		object obj = ((!(strModuleFullName == "AllProcess")) ? VmSolution.Instance?[strModuleFullName] : VmSolution.Instance?[""]);
		try
		{
			IVMRun vMRun;
			if ((vMRun = obj as IVMRun) != null && CheckRun(obj))
			{
				Task.Run(() =>
				{
					vMRun.Run();
				});
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private bool CheckRun(object DataSource)
	{
		string message = "";
		if (DataSource is IVmSolution vmSolution && !vmSolution.CheckBeforeRun(ref message))
		{
			HikMessageBox.Show(message, MessageIcons.Error);
			return false;
		}
		return true;
	}

	[ShowInDesignerAsDataSource("Lang_TurnOnContinuousRun", false, "", 0, true)]
	public void TurnOnContinuousRun(string strModuleFullName)
	{
		if (string.IsNullOrWhiteSpace(strModuleFullName))
		{
			return;
		}
		object obj = ((!(strModuleFullName == "AllProcess")) ? VmSolution.Instance?[strModuleFullName] : VmSolution.Instance?[""]);
		try
		{
			IVMRun vMRun;
			if ((vMRun = obj as IVMRun) == null || !CheckRun(obj))
			{
				return;
			}
			Task.Run(() =>
			{
				if (!vMRun.ContinuousRunEnable)
				{
					vMRun.ContinuousRunEnable = true;
				}
			});
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	[ShowInDesignerAsDataSource("Lang_StopContinuousRun", false, "", 0, true)]
	public void StopContinuousRun(string strModuleFullName)
	{
		if (string.IsNullOrWhiteSpace(strModuleFullName))
		{
			return;
		}
		object obj = ((!(strModuleFullName == "AllProcess")) ? VmSolution.Instance?[strModuleFullName] : VmSolution.Instance?[""]);
		try
		{
			IVMRun vMRun;
			if ((vMRun = obj as IVMRun) == null || !CheckRun(obj))
			{
				return;
			}
			Task.Run(() =>
			{
				if (vMRun.ContinuousRunEnable)
				{
					vMRun.ContinuousRunEnable = false;
				}
			});
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	[ShowInDesignerAsDataSource("Lang_ModuleAction", false, "", 0, true)]
	[RelationMethod(new string[] { "GetModules", "GetCommands" })]
	public void ExecuteModuleCommand(string strModuleFullName, string strModuleCommand)
	{
		if (!string.IsNullOrWhiteSpace(strModuleFullName))
		{
			if (!(VmSolution.Instance?[strModuleFullName] is VmModule vmModule))
			{
				HikMessageBox.Show(FrontendUI.Design.Helper.ResourceBinding.FindResoure("模块不存在"), MessageIcons.Warning, MessageButtons.NoButton, 1000u);
			}
			else if (string.IsNullOrEmpty(strModuleCommand))
			{
				HikMessageBox.Show(FrontendUI.Design.Helper.ResourceBinding.FindResoure("Lang_ActionParamConfigCompli"), MessageIcons.Warning, MessageButtons.NoButton, 1000u);
			}
			else
			{
				vmModule.Params[strModuleCommand] = "0";
			}
		}
	}

	public IList GetModules()
	{
		ObservableCollection<SubTreeNode> observableCollection = new ObservableCollection<SubTreeNode>();
		ExtensionMethods.AddRange<SubTreeNode>((ICollection<SubTreeNode>)observableCollection, (IEnumerable<SubTreeNode>)(MethodSourceHelper.GetAllModules((object p) =>
		{
			int result;
			if (p is VmModule vmModule)
			{
				AlgorithmTabRoot paramRoot = vmModule.Params.GetParamRoot();
				result = ((paramRoot != null && paramRoot.GetItem((NameValueItem pt) => pt.SupportCommTrigger)?.Count() > 0) ? 1 : 0);
			}
			else
			{
				result = 0;
			}
			return (byte)result != 0;
		}, needProcedureNode: false) as ObservableCollection<SubTreeNode>));
		return observableCollection;
	}

	public IList GetCommands(string strModuleFullName)
	{
		if (string.IsNullOrWhiteSpace(strModuleFullName))
		{
			return null;
		}
		if (!(VmSolution.Instance?[strModuleFullName] is VmModule vmModule))
		{
			HikMessageBox.Show(FrontendUI.Design.Helper.ResourceBinding.FindResoure("模块不存在"), MessageIcons.Warning, MessageButtons.NoButton, 1000u);
			return null;
		}
		ObservableCollection<EnumEntry> observableCollection = new ObservableCollection<EnumEntry>();
		IEnumerable<NameValueItem> item = vmModule.Params.GetParamRoot().GetItem((NameValueItem p) => p.SupportCommTrigger);
		if (item != null)
		{
			foreach (NameValueItem item2 in item)
			{
				observableCollection.Add(new EnumEntry
				{
					DisplayNameA = item2.DisplayNameA,
					StrValue = item2.NameA
				});
			}
		}
		return observableCollection;
	}
}
