using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using SunEyeVision.Data;
using SunEyeVision.ErrorCode;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Util;
using SunEyeVision.Controls;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Core;

public class IMVSGroup : SevModuleSet, ISevGroup, ISevModuleSet, ISevFrameBase, IParent, IChildren, IDisposable, ISevModule
{
	private bool isEnableLoop;

	private int MaxStackLenth = 500;

	/// <summary>
	/// 循环使能
	/// </summary>
	public bool IsEnableLoop
	{
		get
		{
			if (SevSolution.IsLoading)
			{
				Task.Run(() =>
				{
					while (SevSolution.IsLoading)
					{
						Thread.Sleep(100);
					}
					OnPropertyChanged("IsEnableLoop");
				});
				isEnableLoop = false;
				return isEnableLoop;
			}
			if (IsOnDispose)
			{
				return isEnableLoop;
			}
			isEnableLoop = bool.Parse(Params["EnableLoop"]);
			return isEnableLoop;
		}
		set
		{
			if (value != bool.Parse(Params["EnableLoop"]))
			{
				Params["EnableLoop"] = value.ToString();
				isEnableLoop = value;
			}
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	public override bool IsDynamicModu => true;

	/// <summary>
	/// IO重命名事件
	/// </summary>
	public event RenameDelegate OnModuleIONameChanged;

	/// <summary>
	/// 显示IO重命名事件
	/// </summary>
	public event RenameDelegate OnModuleDisplayParamNameChanged;

	/// <summary>
	/// 默认构造
	/// </summary>
	public IMVSGroup()
	{
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	public IMVSGroup(object param)
		: base(param, "IMVSGroup")
	{
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	public IMVSGroup(ImvsSdkDefine.IMVS_MODULE_INFO module)
		: base(module)
	{
	}

	internal override void OnModuleParamChanged(string key)
	{
		if (key == "EnableLoop")
		{
			OnPropertyChanged("IsEnableLoop");
		}
	}

	/// <summary>
	/// 导出Group(内部使用)
	/// </summary>
	protected internal override object Export()
	{
		string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
		if (!Directory.Exists(baseDirectory + "\\TempFiles"))
		{
			Directory.CreateDirectory(baseDirectory + "\\TempFiles");
		}
		string text = baseDirectory + "TempFiles\\0." + AppFileExtension.Group;
		string text2 = "." + AppFileExtension.Group;
		string directoryName = Path.GetDirectoryName(text);
		string text3 = text;
		string text4 = null;
		if (File.Exists(text3))
		{
			for (uint num = 1u; num < 800; num++)
			{
				text3 = directoryName + "\\" + num + text2;
				if (!File.Exists(text3))
				{
					text4 = text3;
					break;
				}
			}
		}
		else
		{
			text4 = text3;
		}
		string strPath = text4;
		ServerSDKManager.serverSDKManager.mCollectionManager.SyncExportGroupModule(ID, GetDeepLevel(), strPath, "");
		SevModuleDataInfo sevModuleDataInfo = new SevModuleDataInfo();
		if (Parent is SevSolution)
		{
			sevModuleDataInfo.nParentNodeID = 10999u;
			// 原厂数据契约：平台结构体里的根父名固定为 "VmSolution"，改名会让导出/导入对不上。
			sevModuleDataInfo.strParentName = "VmSolution";
		}
		else if (Parent != null)
		{
			sevModuleDataInfo.nParentNodeID = (Parent as SevModule).ID;
			sevModuleDataInfo.strParentName = (Parent as SevModule).Name;
		}
		sevModuleDataInfo.nModuleID = ID;
		sevModuleDataInfo.strModuleFullName = FullName;
		sevModuleDataInfo.strModuDisplayName = Name;
		sevModuleDataInfo.strModuTypeName = StrModuleName;
		sevModuleDataInfo.nWaitTime = 5000u;
		sevModuleDataInfo.strPath = strPath;
		return sevModuleDataInfo;
	}

	/// <summary>
	/// 循环结束后，Group内普通模块发出ValueChanged事件
	/// </summary>
	internal void RaiseGroupSubModuleValueChanged()
	{
		List<SevModule> list = SevSolution.Instance.AllModules.Values?.Where((SevModule p) => p.Parent == this)?.ToList();
		if (list == null)
		{
			return;
		}
		foreach (SevModule item in list)
		{
			if (item.ReportResultEnable)
			{
				List<SevIO> list2 = item.Outputs.leafIOsWithoutTimeStamp.Values.ToList();
				foreach (SevIO item2 in list2)
				{
					if (!item2.RaiseValueChanged)
					{
						item2.RaiseValueChanged = true;
						if (item2.GetCurValueCount() > 0)
						{
							item2.InvokeValueChangedEvent();
						}
					}
				}
			}
			if (item is IMVSGroup iMVSGroup)
			{
				iMVSGroup.RaiseGroupSubModuleValueChanged();
			}
		}
	}

	/// <summary>
	/// 设置IO参数到底层（内部使用）
	/// </summary>
	void ISevGroup.SetIoParams()
	{
		ImvsSdkDefine.IMVS_GROUP_IO_INFO_LIST groupIO = new ImvsSdkDefine.IMVS_GROUP_IO_INFO_LIST
		{
			nGroupId = ID,
			stGroupInput = new ImvsSdkDefine.IMVS_GROUP_IO_INFO[1024],
			stGroupOutput = new ImvsSdkDefine.IMVS_GROUP_IO_INFO[1024]
		};
		uint inputNum = 0u;
		uint inputNum2 = 0u;
		GetGroupIoList(Inputs, groupIO.stGroupInput, ref inputNum);
		groupIO.nInputNum = inputNum;
		GetGroupIoList(Outputs, groupIO.stGroupOutput, ref inputNum2);
		groupIO.nOutputNum = inputNum2;
		ServerSDKManager.serverSDKManager.mModuleManager.SetGroupIO(groupIO);
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	private void GetGroupIoList(SevIOCollection inputs, ImvsSdkDefine.IMVS_GROUP_IO_INFO[] stGroupInput, ref uint inputNum)
	{
		IEnumerable<DynamicSevIO> enumerable = inputs.GetAllLeafIO().OfType<DynamicSevIO>();
		foreach (DynamicSevIO item in enumerable)
		{
			if (inputNum >= 1024)
			{
				throw new SevCoreException(0, "输入输出数量超出最大限制！");
			}
			AddFilterToList(ref stGroupInput[inputNum], item);
			inputNum++;
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	private void AddFilterToList(ref ImvsSdkDefine.IMVS_GROUP_IO_INFO iMVS_GROUP_IO_INFO, SevIO item)
	{
		switch (item.TypeName)
		{
		case "int":
			iMVS_GROUP_IO_INFO.nValueType = 1u;
			break;
		case "float":
			iMVS_GROUP_IO_INFO.nValueType = 2u;
			break;
		case "string":
			iMVS_GROUP_IO_INFO.nValueType = 3u;
			break;
		case "image":
			iMVS_GROUP_IO_INFO.nValueType = 4u;
			break;
		case "pointset":
			iMVS_GROUP_IO_INFO.nValueType = 5u;
			break;
		case "byte":
			iMVS_GROUP_IO_INFO.nValueType = 6u;
			break;
		case "double":
			iMVS_GROUP_IO_INFO.nValueType = 7u;
			break;
		default:
			throw new Exception();
		}
		iMVS_GROUP_IO_INFO.strParamName = SunEyeVision.PlatformSDKCS.StringUtil.UTF8GetFixLenBytes(item.Name, 128);
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	private uint GetDeepLevel()
	{
		return 0u;
	}

	/// <summary>
	/// 去除百分号，动态io名称
	/// </summary>
	/// <returns></returns>
	private string RemovePercentSign(string name)
	{
		string text = name;
		if (!string.IsNullOrEmpty(text) && text.First() == '%' && text.Last() == '%' && text.Length > 1)
		{
			text = text.Substring(1, text.Length - 2);
		}
		return text;
	}

	/// <summary>
	/// 加载模块，内部使用，懒加载
	/// </summary>
	protected override void LoadModules()
	{
		LoadModules(20u);
	}

	/// <summary>
	/// 删除group,内部使用
	/// </summary>
	protected override void CloseModuleInterface()
	{
		ServerSDKManager.serverSDKManager.mModuleManager.DeleteGroupModule(ID);
	}

	/// <summary>
	/// 加载Group模块库（独立使用时调用）
	/// </summary>
	public static void LoadAssemblies()
	{
		string moduleName = "IMVSGroup";
		Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, moduleName + "Cs"));
		string text = string.Empty;
		if (SevSolution.ModulePathList.Keys.Contains(moduleName))
		{
			text = SevSolution.ModulePathList[moduleName];
		}
		else
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(CurrentPathHelper.Instance.GetCurrentPath() + "\\Module(sp)\\x64");
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			foreach (DirectoryInfo directoryInfo2 in directories)
			{
				if ((from p in directoryInfo2.GetDirectories()
					select p.Name).Contains(moduleName))
				{
					text = directoryInfo2.FullName + "\\" + moduleName;
					SevSolution.ModulePathList.TryAdd(moduleName, text);
					break;
				}
			}
		}
		if (File.Exists(text + "\\" + moduleName + "Cs.dll"))
		{
			ActivatorWrap.LoadAssembly(text + "\\" + moduleName + "Cs.dll");
			if (assembly == null)
			{
				assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly p) => string.Equals(p.GetName().Name, moduleName + "Cs"));
			}
		}
		if (File.Exists(text + "\\" + moduleName + "Control.dll"))
		{
			ActivatorWrap.LoadAssembly(text + "\\" + moduleName + "Control.dll");
		}
		string text2 = Path.Combine(CurrentPathHelper.Instance.GetCurrentPath(), "Module(sp)\\x64\\.CommonControl\\DynamicObjectConfigControl.dll");
		if (File.Exists(text2))
		{
			ActivatorWrap.LoadAssembly(text2);
		}
	}

	/// <summary>
	/// 内部使用
	/// </summary>
	public override object GetNode(string key)
	{
		return base.GetNode(key);
	}

	/// <summary>
	/// 模块配置状态
	/// </summary>
	public override void ReFlashReadyState()
	{
	}

	/// <summary>
	///  CH: 导出*.gro文件 | EN:Save *.gro File
	/// </summary>
	/// <param name="path">CH: 文件路径 | EN:File Path</param>
	/// <param name="password">CH: 密码 | EN:Password</param>
	/// <param name="initDir">CH: 文件夹路径 | EN:Folder Path</param>
	/// <returns>CH: 文件路径 | EN:File Path</returns>
	[Obsolete("CH: 弃用,推荐(SaveAs(string path, string passWord = null)) | EN: Obsolete,recommend(SaveAs(string path, string password = null))", false)]
	public override string ExportFile(string path = null, string password = null, bool isExportAs = false, string initDir = null)
	{
		string text = "";
		if (password == null)
		{
			if (ModuleFilePassword != null)
			{
				text = ModuleFilePassword;
			}
		}
		else
		{
			text = password;
		}
		if (path == null)
		{
			path = ((isExportAs || ModuleFilePath == null) ? ServerSDKManager.serverSDKManager.mCollectionManager.OpenExportDialog("Group文件", "|*." + AppFileExtension.Group, initDir) : ModuleFilePath);
		}
		if (path != null)
		{
			LogHelper.Info("Export group path: " + path);
			try
			{
				ServerSDKManager.serverSDKManager.mCollectionManager.ExportGroup(ID, GetDeepLevel(), path, text);
				if (string.IsNullOrEmpty(ModuleFilePath))
				{
					ModuleFilePassword = text;
					ModuleFilePath = path;
				}
				return path;
			}
			catch (SevCoreException ex)
			{
				string text2 = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
				text2 = text2 + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				LogHelper.Error("Export group error:" + text2);
				if (ex.errorCode == 0 || ex.errorCode != -536870093)
				{
					throw ex;
				}
				SevMessageBox.Show(text2, MessageIcons.Error);
			}
		}
		LogHelper.Error("Export group path is empty.");
		return null;
	}

	/// <summary>
	/// 重命名
	/// </summary>
	/// <param name="oldName">旧名称</param>
	/// <param name="newName">新名称</param>
	public override void InvokeOnModuleIONameChanged(string oldName, string newName)
	{
		oldName = RemovePercentSign(oldName);
		newName = RemovePercentSign(newName);
		OnModuleIONameChanged?.Invoke(oldName, newName);
	}

	public override void InvokeOnModuleDisplayParamNameChanged(string oldName, string newName)
	{
		oldName = RemovePercentSign(oldName);
		newName = RemovePercentSign(newName);
		OnModuleDisplayParamNameChanged?.Invoke(oldName, newName);
	}

	/// <summary>
	/// 保存Group至文件 (不支持导出方案中Group相关的连接订阅信息)
	/// </summary>
	/// <param name="strGroPath">路径</param>
	/// <param name="strPassword">密码</param>
	/// <returns></returns>
	public override string SaveAs(string strGroPath, string strPassword = null)
	{
		ServerSDKManager.serverSDKManager.mModuleManager.SyncExportGroupModule(ID, 0u, strGroPath, strPassword);
		return null;
	}
}
