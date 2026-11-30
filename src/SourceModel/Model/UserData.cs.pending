using System;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Threading;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceCommon.UtilSpace;
using SunEyeVision.SourceCommon.PlatformSDKCS;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 数据给到服务
/// </summary>
public class UserData : IUserData
{
	public VmModule Parent;

	public bool isUsedForDynamicUIParam;

	public const string SplitStr = "&?;?";

	private static string[] SplitStrs = new string[1] { "&?;?" };

	public virtual byte[] this[string key]
	{
		get
		{
			if (!Parent.IsActive || Parent.IsOnDispose)
			{
				return null;
			}
			try
			{
				LogHelper.Info($"获取userdata模块ID名为{Parent.ID} {Parent.Name},key为{key}");
				return GetUIParamValue(key);
			}
			catch (VmException ex)
			{
				LogHelper.Error(ex.errorMessage);
				throw ex;
			}
			catch (Exception ex2)
			{
				LogHelper.Error(ex2.Message);
				throw VmSolution.GetVmException(ex2);
			}
		}
		set
		{
			if (Parent == null || Parent.IsOnDispose)
			{
				return;
			}
			if (Parent.IsGlobalModu || key == "CheckedImages" || key == "DESIGNERBUFFER" || key == "ConfigAvailable")
			{
				SetUIParamValue(key, value);
			}
			else if (Parent.IsDynamicModu)
			{
				IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
				if (unRedoService != null && unRedoService.ValiteType("ModifyConfig"))
				{
					RecordAllUserData();
					SetUIParamValue(key, value);
					return;
				}
				IUnRedoService unRedoService2 = Ioc.Get<IUnRedoService>();
				if (unRedoService2 == null || !unRedoService2.ValiteType("DeleteModule"))
				{
					IUnRedoService unRedoService3 = Ioc.Get<IUnRedoService>();
					if (unRedoService3 == null || !unRedoService3.ValiteType("CopyModule"))
					{
						if (key.Contains("DynamicIO"))
						{
							SetUIParamValue(key, value);
							return;
						}
						byte[] uIParamValue = GetUIParamValue(key);
						SetUIParamValue(key, value);
						RecordSingleData(uIParamValue, value, key);
						return;
					}
				}
				if (key.Contains("SourceIndex") || key.Contains("TargetIndex") || key.Contains("Position"))
				{
					byte[] uIParamValue2 = GetUIParamValue(key);
					RecordSingleData(uIParamValue2, value, key);
				}
				else
				{
					RecordAllUserData();
				}
				SetUIParamValue(key, value);
			}
			else
			{
				byte[] uIParamValue3 = GetUIParamValue(key);
				SetUIParamValue(key, value);
				if (uIParamValue3 != value && (!(key == "CheckItemParamReady") || (uIParamValue3 != null && (uIParamValue3 == null || value == null || !(SunEyeVision.SourceCommon.UtilSpace.StringUtil.UTF8GetString(uIParamValue3) == SunEyeVision.SourceCommon.UtilSpace.StringUtil.UTF8GetString(value))))))
				{
					RecordSingleData(uIParamValue3, value, key);
				}
			}
		}
	}

	private void RecordAllUserData()
	{
		Expression<Func<object>> oldValue = () => Parent.GetAllUserData();
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + AppLocalizationService.GetLang("界面数据") + ":" + Parent.FullName.Substring(Parent.FullName.LastIndexOf(',') + 1) + "ALL_USERDATA";
		Ioc.Get<IUnRedoService>()?.Register(new UserDataUnRedoOperation(UserData_Redo, UserData_Undo, new UnRedo_UserData
		{
			ModuleFullName = Parent.FullName,
			IsAllUserData = true,
			PropertyKey = "ALL_USERDATA",
			OldValue = oldValue,
			NewValue = null
		}, UserData_Update), displayName, (IBuilder builder, IUnRedoOperation operation) => CanRegisterUserData(builder, operation));
	}

	private void RecordSingleData(object oldValue, object newValue, string key)
	{
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + AppLocalizationService.GetLang("界面数据") + ":" + Parent.FullName.Substring(Parent.FullName.LastIndexOf(',') + 1) + key;
		Ioc.Get<IUnRedoService>()?.Register(new UserDataUnRedoOperation(UserData_Redo, UserData_Undo, new UnRedo_UserData
		{
			ModuleFullName = Parent.FullName,
			IsAllUserData = false,
			PropertyKey = key,
			OldValue = oldValue,
			NewValue = newValue
		}), displayName);
	}

	private byte[] GetUIParamValue(string key)
	{
		if (isUsedForDynamicUIParam)
		{
			string[] array = key.Split(SplitStrs, StringSplitOptions.None);
			return ServerSDKManager.serverSDKManager.mModuleManager.GetDynamicUIParamValue(Parent.ID, array[0], (array.Count() > 1) ? array[1] : "");
		}
		return ServerSDKManager.serverSDKManager.mModuleManager.GetUIParamValueByKey(Parent.ID, key);
	}

	private void SetUIParamValue(string key, byte[] value)
	{
		if (isUsedForDynamicUIParam)
		{
			string[] array = key.Split(SplitStrs, StringSplitOptions.None);
			ServerSDKManager.serverSDKManager.mModuleManager.SetDynamicUIParamValue(Parent.ID, array[0], value, (array.Count() > 1) ? array[1] : "");
		}
		else
		{
			ServerSDKManager.serverSDKManager.mModuleManager.SetUIParamValue(Parent.ID, key, value);
		}
	}

	internal bool CanRegisterUserData(IBuilder builder, IUnRedoOperation unRedoOperation)
	{
		IUnRedoDataDone<UnRedo_UserData> unRedoDone = unRedoOperation as IUnRedoDataDone<UnRedo_UserData>;
		if (builder.Actions.FirstOrDefault((IUnRedoActionOperation p) => p is IUnRedoDataDone<UnRedo_UserData> unRedoDataDone && unRedoDataDone.Data.IsAllUserData && unRedoDataDone.Data.ModuleFullName == unRedoDone.Data.ModuleFullName) != null)
		{
			return false;
		}
		IRootParam rootParam = builder as IRootParam;
		if (rootParam.RootOperType != "ModifyConfig" && rootParam.RootOperType != "DeleteModule" && rootParam.RootOperType != "CopyModule")
		{
			return false;
		}
		if (unRedoDone.Data.OldValue is Expression<Func<object>> expression)
		{
			unRedoDone.Data.OldValue = expression.Compile()();
		}
		return true;
	}

	internal void UserData_Undo(UnRedo_UserData data, IUnRedoParams unRedoParams)
	{
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			UnRedo_UserData unRedo_UserData = data;
			object obj = VmSolution.Instance[unRedo_UserData.ModuleFullName];
			if (obj != null)
			{
				(obj as VmModule).SetUserData(unRedo_UserData.PropertyKey, unRedo_UserData.OldValue, data.IsEnd);
			}
		});
	}

	internal void UserData_Redo(UnRedo_UserData data, IUnRedoParams unRedoParams)
	{
		(unRedoParams.Dispatcher as Dispatcher).Invoke(() =>
		{
			UnRedo_UserData unRedo_UserData = data;
			object obj = VmSolution.Instance[unRedo_UserData.ModuleFullName];
			if (obj != null)
			{
				(obj as VmModule).SetUserData(unRedo_UserData.PropertyKey, unRedo_UserData.NewValue, data.IsEnd);
			}
		});
	}

	internal void UserData_Update(UnRedo_UserData data)
	{
		object newValue = ((VmModule)VmSolution.Instance[data.ModuleFullName])?.GetAllUserData();
		data.NewValue = newValue;
	}
}
