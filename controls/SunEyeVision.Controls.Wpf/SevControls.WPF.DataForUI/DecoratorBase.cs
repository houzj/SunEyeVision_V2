using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using SunEyeVision.Data;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.XmlUi;
using SunEyeVision.DirectoryBrowser;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Wpf.DataForUI;

public class DecoratorBase : NotifyPropertyChangedBase, IDecorate
{
	private object _DecorateSource;

	/// <summary>
	/// 是否远端模式
	/// </summary>
	public bool IsRemoteMode => RemoteOperate.IsRemoteMode;

	/// <summary>
	/// 源数据
	/// </summary>
	public object DecorateSource
	{
		get
		{
			return _DecorateSource;
		}
		set
		{
			if (value != _DecorateSource)
			{
				if (_DecorateSource is INotifyPropertyChanged source)
				{
					PropertyChangedEventManager.RemoveHandler(source, DecorateSourcePropertyChanged, "");
				}
				_DecorateSource = value;
				if (_DecorateSource is INotifyPropertyChanged source2)
				{
					PropertyChangedEventManager.AddHandler(source2, DecorateSourcePropertyChanged, "");
				}
			}
		}
	}

	protected virtual void DecorateSourcePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		OnPropertyChanged(e.PropertyName);
	}

	/// <summary>
	/// 检查是否正在运行
	/// </summary>
	/// <returns></returns>
	public static bool CheckRunning(ISevRun vMRun)
	{
		if (vMRun.IsRunning)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_OpeRun"), MessageIcons.Error);
			return false;
		}
		return true;
	}

	public void DeleteItemsCommandExecute(IList obj)
	{
		if (!CheckRunning(DecorateSource as ISevRun))
		{
			return;
		}
		IList list = obj.OfType<IDecorate>().ToList();
		int num = 0;
		string text = "";
		bool flag = false;
		int num2 = 0;
		foreach (IDecorate item in list)
		{
			if (item.DecorateSource is ISevProcedure)
			{
				num2++;
			}
			if (num < 3 && item.DecorateSource is ISevModule { IsGlobalModu: false })
			{
				text = text + (item.DecorateSource as ISevFrameBase).Name + ",";
			}
			if (num == 2 && text.Length > 0)
			{
				text = text.Substring(0, text.Length - 1);
				text += "...";
			}
			num++;
		}
		flag = num2 > 0;
		bool isForbid = (list as List<IDecorate>).Any((IDecorate x) => x.DecorateSource is ISevModule { IsLoadFailed: var isLoadFailed } && isLoadFailed != false);
		if (obj.OfType<SevModuleBaseDecorator>().Any((SevModuleBaseDecorator p) => p.DecorateSource is ISevModuleSet) && SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ConfirmDelete"), "", MessageButtons.YesOrNo, MessageIcons.Question) != DialogResult.Yes)
		{
			return;
		}
		if (this is SevSolutionDecorator)
		{
			UILogManager.logCreate("信息", AppLocalizationService.GetLang("删除多个流程") + string.Join(AppLocalizationService.GetPunctuation("，"), from x in obj.OfType<SevModuleBaseDecorator>().ToList()
				select x.SevModule.FullName));
		}
		else
		{
			UILogManager.logCreate("信息", AppLocalizationService.GetLang("删除多个模块") + string.Join(AppLocalizationService.GetPunctuation("，"), from x in obj.OfType<SevModuleBaseDecorator>().ToList()
				select x.SevModule.FullName));
		}
		if (num2 <= 1)
		{
			if (flag)
			{
				Ioc.Get<IUnRedoService>()?.Register(new RootOperation
				{
					ForbidBuild = isForbid
				}, AppLocalizationService.GetLang("删除流程") + ": " + text);
			}
			else
			{
				Ioc.Get<IUnRedoService>()?.Register(new RootOperation
				{
					ForbidBuild = isForbid,
					RootOperType = "DeleteModule"
				}, AppLocalizationService.GetLang("删除模块") + ": " + text);
			}
			obj.OfType<SevModuleBaseDecorator>().ToList().ForEach((SevModuleBaseDecorator p) =>
			{
				p.DeleteItemCommandExecute(isShowWarn: false);
			});
		}
		else
		{
			obj.OfType<SevModuleBaseDecorator>().ToList().ForEach((SevModuleBaseDecorator p) =>
			{
				if (p.DecorateSource is ISevProcedure)
				{
					Ioc.Get<IUnRedoService>()?.Register(new RootOperation
					{
						ForbidBuild = isForbid
					}, AppLocalizationService.GetLang("删除流程") ?? "");
				}
				else
				{
					Ioc.Get<IUnRedoService>()?.Register(new RootOperation
					{
						ForbidBuild = isForbid,
						RootOperType = "DeleteModule"
					}, AppLocalizationService.GetLang("删除模块") ?? "");
				}
				p.DeleteItemCommandExecute(isShowWarn: false);
			});
		}
		Ioc.Get<IUnRedoService>()?.RemoveEmptyOperation();
	}

	protected static void AutoLinkData(ISevModule source, ISevModule target)
	{
		target.AutoLinkData(source);
	}

	protected void DropItemsCommandExecute(ObjectEventArgs ts)
	{
		int num = 0;
		string text = "";
		DecoratorBase decoratorBase = null;
		foreach (object[] item in ts.Param as IList)
		{
			SevModuleBaseDecorator sevModuleBaseDecorator = item[0] as SevModuleBaseDecorator;
			Point position = (Point)item[1];
			if (item.Length > 2)
			{
				decoratorBase = item[2] as DecoratorBase;
			}
			if (sevModuleBaseDecorator.DecorateSource is IToolBoxData toolBoxData)
			{
				if (!CheckRunning(DecorateSource as ISevRun))
				{
					break;
				}
				SevConnectionDecorator sevConnectionDecorator = null;
				if (toolBoxData.Tag is SevConnectionDecorator sevConnectionDecorator2)
				{
					sevConnectionDecorator = sevConnectionDecorator2;
				}
				if (toolBoxData.DirPath.Contains("GroupTools"))
				{
					string text2 = toolBoxData.DirPath.Substring(toolBoxData.DirPath.LastIndexOf('\\'));
					string strPath = toolBoxData.DirPath + text2 + "." + AppFileExtension.Group;
					UILogManager.logCreate("信息", "拖入自定义工具包");
					IMVSGroup iMVSGroup = SevSolution.LoadGroup(DecorateSource as ISevModuleSet, strPath);
					if (iMVSGroup != null)
					{
						SevModuleDecorator sevModuleDecorator = new SevModuleDecorator
						{
							DecorateSource = iMVSGroup
						};
						sevModuleDecorator.Position = position;
					}
				}
				else
				{
					try
					{
						if (toolBoxData.Info == "IMVSGroup" && DecorateSource is ISevGroup vMGroup)
						{
							int level = SevGroupDecorator.GetLevel(vMGroup);
							if (level >= 2)
							{
								SevMessageBox.Show(AppLocalizationService.GetLang("Lang_GroupMuch"), MessageButtons.Normal, MessageIcons.Warning);
								break;
							}
						}
						if (this is SevSolutionDecorator)
						{
							Ioc.Get<IUnRedoService>()?.Register(new RootOperation(), AppLocalizationService.GetLang("添加流程") ?? "");
						}
						else
						{
							Ioc.Get<IUnRedoService>()?.Register(new RootOperation(), AppLocalizationService.GetLang("添加模块") ?? "");
						}
						object obj = toolBoxData.AddNewItem(DecorateSource);
						LogHelper.Info("工具箱拖入创建:" + (obj as ISevModule)?.FullName);
						if (obj is ISevProcedure)
						{
							sevModuleBaseDecorator = new SevProcedureDecorator
							{
								DecorateSource = obj
							};
							UILogManager.logCreate("信息", AppLocalizationService.GetLang("添加流程") + AppLocalizationService.GetPunctuation("：") + (obj as ISevModule)?.FullName);
						}
						else
						{
							sevModuleBaseDecorator = new SevModuleDecorator
							{
								DecorateSource = obj
							};
							UILogManager.logCreate("信息", AppLocalizationService.GetLang("添加模块") + AppLocalizationService.GetPunctuation("：") + (obj as ISevModule)?.FullName);
						}
						if ((obj as ISevModule).Parent is ISevModuleSet sevModuleSet && sevModuleSet.Children.Count == 1)
						{
							AutoLinkData(sevModuleSet as ISevModule, obj as ISevModule);
						}
						Ioc.Get<IUnRedoService>()?.ModifyDisplayInfo((obj as ISevFrameBase).Name);
						sevModuleBaseDecorator.Position = position;
						if (obj is ISevModule { IsGlobalModu: not false })
						{
							Ioc.Get<IUnRedoService>()?.DeleteLastOperation();
						}
						if (decoratorBase != null)
						{
							SevModuleBaseDecorator.AddConnection(decoratorBase.DecorateSource as ISevModule, obj as ISevModule);
							SevConnectionDecorator sevConnectionDecorator3 = new SevConnectionDecorator();
							sevConnectionDecorator3.ConnectionSource = decoratorBase.DecorateSource as ISevModule;
							sevConnectionDecorator3.DecorateSource = obj as ISevModule;
							SevConnectionDecorator sevConnectionDecorator4 = sevConnectionDecorator3;
							sevConnectionDecorator4.SourceIndex = 3;
							sevConnectionDecorator4.TargetIndex = 1;
						}
						if (sevConnectionDecorator != null)
						{
							sevConnectionDecorator.InsertModule(obj as ISevModule);
							toolBoxData.Tag = null;
						}
					}
					catch (SevCoreException ex)
					{
						ShowMessage.ShowSevExceptionMessage(ex);
						UILogManager.logCreate("错误", ErrorCodeInfo.GetErrorInfo(ex.errorCode));
						LogHelper.Error(ex.errorMessage);
						Ioc.Get<IUnRedoService>()?.DeleteLastOperation();
						break;
					}
					catch (Exception ex2)
					{
						// 反射创建模块时异常会被包成 TargetInvocationException：对话框与日志都要露出真正的内部异常，
						// 否则只看到「Exception has been thrown by the target of an invocation」这种无信息的话。
						string reason = ex2.InnerException == null
							? ex2.Message
							: ex2.InnerException.GetType().Name + "：" + ex2.InnerException.Message;
						SevMessageBox.Show(reason, MessageIcons.Error);
						UILogManager.logCreate("错误", reason, ifLang: false);
						LogHelper.Error(ex2.ToString());
						Ioc.Get<IUnRedoService>()?.DeleteLastOperation();
						break;
					}
				}
			}
			else
			{
				if (sevModuleBaseDecorator.DecorateSource is ISevModule { IsGlobalModu: false })
				{
					if (num == 0)
					{
						Ioc.Get<IUnRedoService>()?.Register(new RootOperation(), AppLocalizationService.GetLang("调整位置") + ": " + (sevModuleBaseDecorator.DecorateSource as ISevFrameBase).Name);
						text = (sevModuleBaseDecorator.DecorateSource as ISevFrameBase).Name;
					}
					else if (num < 3)
					{
						text = text + "," + (sevModuleBaseDecorator.DecorateSource as ISevFrameBase).Name;
					}
					if (num + 1 == (ts.Param as IList).Count)
					{
						Ioc.Get<IUnRedoService>()?.ModifyDisplayInfo(text);
					}
				}
				try
				{
					sevModuleBaseDecorator.Position = position;
				}
				finally
				{
					Ioc.Get<IUnRedoService>()?.RemoveEmptyOperation();
				}
			}
			num++;
		}
	}

	/// <summary>
	/// 导入Group
	/// </summary>
	public static void ImportGroup(ISevModuleSet moduleSet, Point point, bool isRemoteMode = false)
	{
		if (!CheckRunning(moduleSet as ISevRun))
		{
			return;
		}
		LogHelper.Info("Import group start.");
		string text = null;
		if (isRemoteMode)
		{
			string text2 = ConfigurationHelper.INIGetStringValue("OpenGroupRemote");
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				CheckFileExists = true,
				Filter = "Group文件|*.grox"
			};
			if (openFileDialog.ShowDialog() == true)
			{
				text = openFileDialog.FileNames.First();
				string directoryName = openFileDialog.GetDirectoryName();
				ConfigurationHelper.INISetStringValue("OpenGroupRemote", directoryName);
			}
		}
		else
		{
			string initPath = ConfigurationHelper.INIGetStringValue("OpenGroup");
			text = ServerSDKManager.serverSDKManager.mCollectionManager.OpenImportDialog("Group文件", "|*." + AppFileExtension.Group, initPath);
			if (File.Exists(text))
			{
				ConfigurationHelper.INISetStringValue("OpenGroup", Path.GetDirectoryName(text));
			}
		}
		if (text != null)
		{
			IMVSGroup iMVSGroup = SevSolution.LoadGroup(moduleSet, text);
			if (iMVSGroup != null)
			{
				SevModuleDecorator sevModuleDecorator = new SevModuleDecorator
				{
					DecorateSource = iMVSGroup
				};
				sevModuleDecorator.Position = point;
				UILogManager.logCreate("信息", AppLocalizationService.GetLang("Lang_ImportGroup") + AppLocalizationService.GetPunctuation("：") + iMVSGroup.ModuleFilePath);
			}
			LogHelper.Info("Import group end.");
		}
	}

	public static void ImportProcedure(Point point, bool isRemoteImport = false)
	{
		if (!CheckRunning(SevSolution.Instance))
		{
			return;
		}
		string text = null;
		if (isRemoteImport)
		{
			string text2 = ConfigurationHelper.INIGetStringValue("OpenProcessRemote");
			OpenFileDialog openFileDialog = new OpenFileDialog();
			string text3 = AppLocalizationService.GetLang("导入");
			if (AppLocalizationService.GetLang("Language") == "English")
			{
				text3 += " ";
			}
			text3 += AppLocalizationService.GetLang("Lang_ProcessFile");
			openFileDialog.Title = text3;
			openFileDialog.Filter = AppLocalizationService.GetLang("Lang_ProcessFile") + "|*.prcx";
			if (openFileDialog.ShowDialog() != true)
			{
				text = null;
			}
			try
			{
				text = openFileDialog.FileNames[0];
				string directoryName = openFileDialog.GetDirectoryName();
				ConfigurationHelper.INISetStringValue("OpenProcessRemote", directoryName);
			}
			catch (Exception ex)
			{
				LogHelper.Error("Import error: " + ex.Message);
				text = null;
			}
		}
		else
		{
			string initPath = ConfigurationHelper.INIGetStringValue("OpenProcess");
			text = ServerSDKManager.serverSDKManager.mCollectionManager.OpenImportDialog("Lang_ProcessFile", "|*." + AppFileExtension.Process, initPath);
			if (File.Exists(text))
			{
				ConfigurationHelper.INISetStringValue("OpenProcess", Path.GetDirectoryName(text));
			}
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			Ioc.Get<IUnRedoService>()?.Register(new RootOperation(), AppLocalizationService.GetLang("Lang_ImportProcess") ?? "");
			object obj = SevSolution.ImportProFile(ref text);
			if (obj != null)
			{
				SevModuleDecorator sevModuleDecorator = new SevModuleDecorator
				{
					DecorateSource = obj
				};
				sevModuleDecorator.Position = point;
				LogHelper.Info("Import procedure end. path: " + text);
				UILogManager.logCreate("信息", AppLocalizationService.GetLang("Lang_ImportProcess") + AppLocalizationService.GetPunctuation("：") + text);
			}
		}
	}
}
