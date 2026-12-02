using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using SunEyeVision.Data;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.DirectoryBrowser;
using SunEyeVision.PcUi.Commom;
using Microsoft.Win32;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class BottomCommand : Command
{
	public bool NeedPopTip = false;

	public string ToolTipMessage = string.Empty;

	private bool cancel = false;

	private Task continuousSelfExecuteTask = null;

	private bool isModuleCallBackArrived = true;

	private object _lock = new object();

	protected virtual bool IsBusy => ((ISevRun)SevSolution.Instance).IsRunning;

	public void CloseParamsTabControl()
	{
		SystemCommands.CloseWindowCommand.Execute(null, null);
	}

	private void StartContinuousSelfExecute()
	{
		cancel = false;
		if (continuousSelfExecuteTask != null)
		{
			return;
		}
		CurrentUIHelper.Instance.Dispatcher.Invoke(() =>
		{
		});
		continuousSelfExecuteTask = new Task(() =>
		{
			while (!cancel)
			{
				ContinuousSelfExcute();
				Thread.Sleep(300);
			}
		}, TaskCreationOptions.LongRunning);
		LogHelper.objLog.Info("ContinuousSelfExecute task is start");
		continuousSelfExecuteTask.Start();
	}

	public void StopContinuousSelfExecute()
	{
		LogHelper.Debug("StopContinuousSelfExecute");
		cancel = true;
		if (continuousSelfExecuteTask != null)
		{
			continuousSelfExecuteTask.Wait();
			continuousSelfExecuteTask = null;
		}
		LogHelper.Debug("ContinuousSelfExecute task is cancel");
		if ((GetTopBaseNode() as AlgorithmTabRoot)?.Owner is ISevModule sevModule)
		{
			sevModule.ModuleResultCallBackArrived -= OnModuleCallBackArrived;
		}
		else
		{
			LogHelper.Debug("module is null");
		}
		lock (_lock)
		{
			isModuleCallBackArrived = true;
		}
	}

	public void SelfExcuteModule()
	{
		if (IsBusy)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_PlzLoopStop"), MessageIcons.Error);
			return;
		}
		try
		{
			if (!(GetTopBaseNode() is AlgorithmTabRoot { Owner: SevModule { IsReady: var isReady } owner }))
			{
				return;
			}
			if ((!isReady) ?? false)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Param not Complete"), MessageIcons.Error);
			}
			else
			{
				if (((ISevSolution)SevSolution.Instance).IsLoading)
				{
					return;
				}
				IList<object> list = ((owner["[Display]"] is ParamRoot paramRoot) ? paramRoot.GetDisplayList() : null);
				if (list != null)
				{
					foreach (object item in list)
					{
						(item as Object)?.ClearValueStore();
					}
				}
				owner.Run();
			}
		}
		catch (SevCoreException ex)
		{
			string errorInfo = ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			SevMessageBox.Show(errorInfo, MessageIcons.Error);
		}
	}

	public void ContinuousSelfExcute()
	{
		SevModule sevModule = (GetTopBaseNode() as AlgorithmTabRoot)?.Owner as SevModule;
		if (!isModuleCallBackArrived || (sevModule != null && sevModule.Root?.IsRunning == true))
		{
			Thread.Sleep(300);
		}
		else if (((ISevSolution)SevSolution.Instance).IsContinuousSelfExecute)
		{
			if (sevModule != null)
			{
				try
				{
					lock (_lock)
					{
						isModuleCallBackArrived = false;
					}
					if (((ISevSolution)SevSolution.Instance).IsLoading)
					{
						((ISevSolution)SevSolution.Instance).IsContinuousSelfExecute = false;
					}
					else
					{
						IList<object> list = ((sevModule["[Display]"] is ParamRoot paramRoot) ? paramRoot.GetDisplayList() : null);
						if (list != null)
						{
							foreach (object item in list)
							{
								(item as Object)?.ClearValueStore();
							}
						}
						sevModule.Run();
					}
					return;
				}
				catch (SevCoreException ex)
				{
					((ISevSolution)SevSolution.Instance).IsContinuousSelfExecute = false;
					string msg = ErrorCodeInfo.GetErrorInfo(ex.errorCode);
					CurrentUIHelper.Instance.Dispatcher.Invoke(() =>
					{
						SevMessageBox.Show(msg, MessageIcons.Error);
					});
					Task.Run(() =>
					{
						StopContinuousSelfExecute();
					});
					return;
				}
			}
			LogHelper.objLog.Error("ContinuousSelfExecute CurrentModuleInfo is null");
		}
		else
		{
			Task.Run(() =>
			{
				StopContinuousSelfExecute();
			});
		}
	}

	private bool NeedExecuteProcess(SevProcedure procedure)
	{
		ISevProcedure sevProcedure;
		if ((sevProcedure = procedure) != null && (procedure.ExecuteCount == 0 || !sevProcedure.CanModuleSelfExecute))
		{
			return true;
		}
		return false;
	}

	public void ContinuousSelfExcuteModule()
	{
		if (IsBusy)
		{
			((ISevSolution)SevSolution.Instance).IsContinuousSelfExecute = false;
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_PlzLoopStop"), MessageIcons.Error);
		}
		else if ((GetTopBaseNode() as AlgorithmTabRoot)?.Owner is ISevModule { IsReady: var isReady } sevModule)
		{
			if ((!isReady) ?? false)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Param not Complete"), MessageIcons.Error);
				return;
			}
			((ISevSolution)SevSolution.Instance).IsContinuousSelfExecute = true;
			sevModule.ModuleResultCallBackArrived -= OnModuleCallBackArrived;
			sevModule.ModuleResultCallBackArrived += OnModuleCallBackArrived;
			StartContinuousSelfExecute();
		}
		else
		{
			LogHelper.objLog.Error("ContinuousSelfExecute CurrentModuleInfo is null");
		}
	}

	public void OnModuleCallBackArrived(object sender, EventArgs e)
	{
		lock (_lock)
		{
			isModuleCallBackArrived = true;
		}
	}

	public void StopSelfExcuteModule()
	{
		if (GetTopBaseNode() is AlgorithmTabRoot { Owner: not null } algorithmTabRoot)
		{
			SevModule sevModule = algorithmTabRoot.Owner as SevModule;
			((ISevSolution)SevSolution.Instance).IsContinuousSelfExecute = false;
		}
	}

	private IBottomCommand GetFormat()
	{
		IBottomCommand result = null;
		try
		{
			if (GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot)
			{
				result = algorithmTabRoot.FindBaseNodeByName("StringInput") as IBottomCommand;
			}
		}
		catch
		{
		}
		return result;
	}

	public void TestExpression_FormatModule()
	{
		GetFormat()?.ExecuteFunction("OKCommand");
	}

	public void Save_FormatModule()
	{
		IBottomCommand format = GetFormat();
		if (format == null || format.ExecuteFunction("OKCommand").ToString() == "False")
		{
			return;
		}
		AlgorithmTabRoot algorithmTabRoot = GetTopBaseNode() as AlgorithmTabRoot;
		SevModule sevModule = null;
		if (algorithmTabRoot != null)
		{
			sevModule = algorithmTabRoot.Owner as SevModule;
			if (sevModule != null)
			{
				sevModule.NeedConfirm = false;
			}
		}
		CloseParamsTabControl();
		if (sevModule != null)
		{
			sevModule.NeedConfirm = true;
		}
	}

	public void Cancel_FormatModule()
	{
		AlgorithmTabRoot algorithmTabRoot = GetTopBaseNode() as AlgorithmTabRoot;
		SevModule sevModule = null;
		if (algorithmTabRoot != null)
		{
			sevModule = algorithmTabRoot.Owner as SevModule;
			if (sevModule != null)
			{
				sevModule.NeedConfirm = false;
			}
		}
		CloseParamsTabControl();
		if (sevModule != null)
		{
			sevModule.NeedConfirm = true;
		}
	}

	private IBottomCommand GetCalculator()
	{
		IBottomCommand result = null;
		try
		{
			if (GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot)
			{
				result = algorithmTabRoot.FindBaseNodeByName("CalculatorPro") as IBottomCommand;
			}
		}
		catch
		{
		}
		return result;
	}

	public void Rest_CalculateModule()
	{
		GetCalculator()?.ExecuteFunction();
	}

	public void Execute_CalculateModule()
	{
		GetCalculator()?.ExecuteFunction("RunOnceCommand");
	}

	public void Close_CalculateModule()
	{
		IBottomCommand calculator = GetCalculator();
		if (calculator != null && !(calculator.ExecuteFunction("OKCommand").ToString() == "False"))
		{
			CloseParamsTabControl();
		}
	}

	private void SetDicByFilter(Dictionary<Filter, IndexFilter> dic, Filter filter, Filter outputFilter)
	{
		if (dic.Keys.Contains(filter))
		{
			dic[filter] = new IndexFilter(filter.RelativeIndexStringName, outputFilter);
		}
	}

	public void SaveCalibPath()
	{
		if (!(GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot))
		{
			return;
		}
		foreach (Tab tab in algorithmTabRoot.Tabs)
		{
			object obj = tab.FindBaseNodeByName("SaveCalibPath");
			if (obj != null && obj is SaveFileDialog)
			{
				(obj as SaveFileDialog).DoSaveFile();
				break;
			}
		}
	}

	public void RealTimeImgAcq()
	{
		if (!(GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot))
		{
			return;
		}
		foreach (Tab tab in algorithmTabRoot.Tabs)
		{
			object obj = tab.FindBaseNodeByName("RealTimeImgAcq");
		}
	}

	public new void Clear()
	{
		if (!(GetTopBaseNode() is AlgorithmTabRoot { Owner: SevModule owner }))
		{
			return;
		}
		try
		{
			owner.Params["Clear"] = "1";
			if (NeedPopTip)
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_ClearImageSuc", MessageButtons.Normal, MessageIcons.Ok, isTranslate: true);
			}
		}
		catch
		{
			if (NeedPopTip)
			{
				SevMessageBox.Show("Lang_Err", "Lang_ClearImageErr", MessageButtons.Normal, MessageIcons.Error, isTranslate: true);
			}
		}
	}

	public void ClearCalibPoint()
	{
		if (!(GetTopBaseNode() is AlgorithmTabRoot { Owner: SevModule owner }))
		{
			return;
		}
		try
		{
			owner.Params["Clear"] = "0";
			if (NeedPopTip)
			{
				SevMessageBox.Show("Lang_InfoTips", "Lang_ClearCalibPointSuc", MessageButtons.Normal, MessageIcons.Ok, isTranslate: true);
			}
		}
		catch
		{
			if (NeedPopTip)
			{
				SevMessageBox.Show("Lang_Err", "Lang_ClearCalibPointErr", MessageButtons.Normal, MessageIcons.Error, isTranslate: true);
			}
		}
	}

	public void SaveFilePath()
	{
		DoSaveTextFile();
	}

	public void DoSaveTextFile()
	{
		if (!(GetTopBaseNode() is AlgorithmTabRoot { Owner: SevModule owner }))
		{
			return;
		}
		string empty = string.Empty;
		try
		{
			empty = owner.Params["OutputType"];
		}
		catch
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_FileSaveFail"), MessageIcons.Error);
			return;
		}
		if (empty != "0" && empty != "1")
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_FileSaveFail"), MessageIcons.Error);
			return;
		}
		try
		{
			if (RemoteOperate.IsRemoteMode)
			{
				string text = ConfigurationHelper.INIGetDefaultOpenRemotePath(((ISevModule)owner)?.ModuleDir);
				SunEyeVision.DirectoryBrowser.SaveFileDialog saveFileDialog = new SunEyeVision.DirectoryBrowser.SaveFileDialog
				{
					Filter = ((empty == "0") ? "txt|*.txt" : "csv|*.csv")
				};
				if (text != null)
				{
					saveFileDialog.InitialDirectory = text;
				}
				if (saveFileDialog.ShowDialog() == true)
				{
					string filePath = saveFileDialog.FilePath;
					try
					{
						owner.Params["SaveTempFile"] = filePath;
						SevMessageBox.Show(AppLocalizationService.GetLang("Lang_FileSaveSuc"), MessageIcons.Ok);
					}
					catch
					{
						SevMessageBox.Show(AppLocalizationService.GetLang("Lang_FileSaveFail"), MessageIcons.Error);
						return;
					}
					string directoryName = saveFileDialog.GetDirectoryName();
					ConfigurationHelper.INISetDefaultOpenRemotePath(directoryName, ((ISevModule)owner)?.ModuleDir);
				}
				return;
			}
			string text2 = ConfigurationHelper.INIGetDefaultOpenPath(((ISevModule)owner)?.ModuleDir);
			Microsoft.Win32.SaveFileDialog saveFileDialog2 = new Microsoft.Win32.SaveFileDialog
			{
				Filter = ((empty == "0") ? "txt|*.txt" : "csv|*.csv"),
				FilterIndex = 1,
				RestoreDirectory = true
			};
			if (text2 != null)
			{
				saveFileDialog2.InitialDirectory = text2;
			}
			if (saveFileDialog2.ShowDialog() == true)
			{
				string fileName = saveFileDialog2.FileName;
				try
				{
					owner.Params["SaveTempFile"] = fileName;
					SevMessageBox.Show(AppLocalizationService.GetLang("Lang_FileSaveSuc"), MessageIcons.Ok);
				}
				catch
				{
					SevMessageBox.Show(AppLocalizationService.GetLang("Lang_FileSaveFail"), MessageIcons.Error);
					return;
				}
				ConfigurationHelper.INISetDefaultOpenPath(Path.GetDirectoryName(fileName), ((ISevModule)owner)?.ModuleDir);
			}
		}
		catch (SevCoreException ex)
		{
			string[] strArrMsg = new string[3]
			{
				AppLocalizationService.GetLang("Lang_SysErr"),
				":",
				ErrorCodeInfo.GetErrorInfo(ex.errorCode)
			};
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_FileSaveFail"), strArrMsg, MessageIcons.Error);
		}
		catch (Exception ex2)
		{
			string[] strArrMsg2 = new string[3]
			{
				AppLocalizationService.GetLang("Lang_SysErr"),
				":",
				ex2.Message
			};
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_FileSaveFail"), strArrMsg2, MessageIcons.Error);
		}
	}

	public void CompileShellCode()
	{
		if (!(GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot))
		{
			return;
		}
		foreach (Tab tab in algorithmTabRoot.Tabs)
		{
			object obj = tab.FindBaseNodeByName("ShellContent");
			if (obj != null)
			{
				bool flag = (bool)(obj as IBottomCommand).ExecuteFunction();
				break;
			}
		}
	}

	public void SaveShellCode()
	{
		if (!(GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot))
		{
			return;
		}
		bool flag = false;
		foreach (Tab tab in algorithmTabRoot.Tabs)
		{
			if (tab.FindBaseNodeByName("ShellContent") is IBottomCommand bottomCommand)
			{
				flag = (bool)bottomCommand.ExecuteFunction(true);
				break;
			}
		}
		if ((algorithmTabRoot.Owner != null) & flag)
		{
			CloseParamsTabControl();
		}
	}

	public void ClearStitchImageBuffer()
	{
		if (((ISevRun)SevSolution.Instance).IsRunning)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_PlzLoopStop"), MessageIcons.Error);
		}
		else if (GetTopBaseNode() is AlgorithmTabRoot { Owner: not null } algorithmTabRoot)
		{
			ISevModule sevModule = algorithmTabRoot.Owner as ISevModule;
			try
			{
				((IUserStringData)sevModule.Params)["ClearImageBuffer"] = "";
				SevMessageBox.Show("Lang_ImageIsEmpty", MessageIcons.Ok, isTranslate: true);
			}
			catch (SevCoreException ex)
			{
				string errorInfo = ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				SevMessageBox.Show(errorInfo, MessageIcons.Error);
			}
		}
	}

	public void SetCommand()
	{
		if (!(GetTopBaseNode() is AlgorithmTabRoot { Owner: SevModule owner }))
		{
			return;
		}
		try
		{
			owner.Params[Name] = CurValueA;
			if (NeedPopTip)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang(ToolTipMessage), MessageIcons.Ok);
			}
		}
		catch (SevCoreException ex)
		{
			MyItemState = ItemState.SetParamErro;
			string errorInfo = ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			string lang = AppLocalizationService.GetLang(errorInfo);
			SevMessageBox.Show(lang, MessageIcons.Error);
			LogHelper.Error("设置参数：" + ComName + "失败：" + lang);
		}
		catch (Exception ex2)
		{
			MyItemState = ItemState.SetParamErro;
			int nErrorCode = 0;
			try
			{
				nErrorCode = Convert.ToInt32(ex2.Message, 16);
			}
			catch
			{
			}
			string errorInfo2 = ErrorCodeInfo.GetErrorInfo(nErrorCode);
			string lang2 = AppLocalizationService.GetLang(errorInfo2);
			SevMessageBox.Show(lang2, MessageIcons.Error);
			LogHelper.Error("设置参数：" + ComName + "失败：" + ex2.Message + lang2);
		}
	}

	public void InitFrameTrack()
	{
		if (((ISevRun)SevSolution.Instance).IsRunning)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_PlzLoopStop"), MessageIcons.Error);
		}
		else if (GetTopBaseNode() is AlgorithmTabRoot { Owner: not null } algorithmTabRoot)
		{
			ISevModule sevModule = algorithmTabRoot.Owner as ISevModule;
			try
			{
				((IUserStringData)sevModule.Params)["InitFrameTrack"] = "";
				SevMessageBox.Show("InitSuccess", MessageIcons.Ok, isTranslate: true);
			}
			catch (SevCoreException ex)
			{
				string errorInfo = ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				SevMessageBox.Show(errorInfo, MessageIcons.Error);
			}
		}
	}
}
