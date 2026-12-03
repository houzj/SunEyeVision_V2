using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.XmlParser.ParamTab;

namespace SunEyeVision.XmlParser.GlobalModules;

/// <summary>
/// 全局相机模块（相机管理）。
/// 来源：原厂 GlobalCameraModuleCs.dll（sha256 ac55d46c07e4d7a2fab176bc52174f16c4bd1297e427a6c753e0f9550b449a90）
/// 的 GlobalCameraModuleTool.cs，逐语句迁移并按中立口径改名（原厂前缀类型→Sev 前缀）。
/// </summary>
public class SevGlobalCameraModule : SevModule
{
	/// <summary>
	/// 模块参数对象
	/// </summary>
	public SevGlobalCameraParam ModuParams { get; set; }

	public override bool IsGlobalModu => true;

	/// <summary>
	/// 模块显示名称：改名后通知全局相机列表刷新
	/// </summary>
	public override string Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			string oldName = base.Name;
			base.Name = value;
			((ISevSolution)SevSolution.Instance)?.InvokeGlobalCameraModuleAddedOrDeleted(IsParastic ? HostModule : this, 3, new NameChangedEventArgs
			{
				Index = (int)ID,
				OldName = oldName,
				NewName = base.Name
			});
		}
	}

	public SevGlobalCameraModule()
	{
		ModuParams = new SevGlobalCameraParam(ID);
	}

	public SevGlobalCameraModule(object param)
		: base(param, "GlobalCameraModule")
	{
		ModuParams = new SevGlobalCameraParam(ID);
		((ISevSolution)SevSolution.Instance)?.InvokeGlobalCameraModuleAddedOrDeleted(this, 1, null);
	}

	public SevGlobalCameraModule(ISubjectModel proxyModule)
		: base(proxyModule)
	{
		ModuParams = new SevGlobalCameraParam(ID);
		((ISevSolution)SevSolution.Instance)?.InvokeGlobalCameraModuleAddedOrDeleted(proxyModule as SevModule, 1, null);
	}

	/// <summary>
	/// 设置出图是否触发流程运行
	/// </summary>
	public void SetTriggerProcessEnable(bool value)
	{
		string strParamValue = (value ? "True" : "False");
		ServerSDKManager.serverSDKManager.mModuleManager.SetParamValue(ID, "TriggerProcessRunStatus", strParamValue);
	}

	/// <summary>
	/// 获取出图触发流程使能状态
	/// </summary>
	public bool GetTriggerProcessEnable()
	{
		try
		{
			string strValue = "";
			ServerSDKManager.serverSDKManager.mModuleManager.GetParamValue(ID, "TriggerProcessRunStatus", ref strValue);
			if ("True" == strValue)
			{
				return true;
			}
			return false;
		}
		catch (SevCoreException)
		{
		}
		catch (Exception)
		{
		}
		return false;
	}

	/// <summary>
	/// 相机是否处于连接状态
	/// </summary>
	public bool bIsCameraConnect()
	{
		try
		{
			string strValue = "";
			ServerSDKManager.serverSDKManager.mModuleManager.GetParamValue(ID, "CameraName", ref strValue);
			List<string> list = strValue.Split('$').ToList();
			if (0 >= list.Count)
			{
				return false;
			}
			int num = 0;
			num = int.Parse(list[0]);
			if (num > 0)
			{
				return true;
			}
		}
		catch (SevCoreException)
		{
		}
		catch (Exception)
		{
		}
		return false;
	}

	/// <summary>
	/// 保存参数到用户集 1
	/// </summary>
	public void SaveParamToUser1()
	{
		string strParamValue = "1";
		ServerSDKManager.serverSDKManager.mModuleManager.SetParamValue(ID, "SaveParams", strParamValue, bThrowException: true);
	}

	/// <summary>
	/// 删除模块时把引用该相机的图像类模块的选择项复位为 -1
	/// </summary>
	public override void Dispose()
	{
		((ISevSolution)SevSolution.Instance)?.InvokeGlobalCameraModuleAddedOrDeleted(IsParastic ? HostModule : this, 2, null);
		base.Dispose();
		List<SevModule> list = new List<SevModule>();
		if (Parent is SevModuleSet sevModuleSet)
		{
			sevModuleSet.GetAllModuleByType(list, "ImageSourceModule");
			sevModuleSet.GetAllModuleByType(list, "CameraIOModule");
			sevModuleSet.GetAllModuleByType(list, "ImageAcquisitionModule");
		}
		if (list == null)
		{
			return;
		}
		foreach (SevModule item in list)
		{
			object data = item.Params.Data;
			if (data == null)
			{
				continue;
			}
			foreach (NameValueItem item2 in (data as AlgorithmTabRoot)?.GetModuleSelector())
			{
				if (item2.Value == ID.ToString())
				{
					item2.Value = "-1";
					item2.SetParamUnit();
				}
			}
		}
	}
}
