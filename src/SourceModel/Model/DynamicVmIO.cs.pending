using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.ErrorCodes;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceCommon.ExternalCall.Common;
using SunEyeVision.SourceCommon.PlatformSDKCS;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 动态IO
/// </summary>
public class DynamicVmIO : VmIO
{
	/// <summary>
	/// 值类型IO的类型名称数组
	/// </summary>
	private static readonly string[] ioValueTypeStrings = new string[7] { "int", "float", "string", "image", "pointset", "byte", "double" };

	public override bool Visible
	{
		get
		{
			return visible;
		}
		set
		{
			if (visible != value)
			{
				visible = value;
				OnPropertyChanged("Visible");
				OnVisibleChanged();
			}
		}
	}

	public override string Name
	{
		get
		{
			if (!string.IsNullOrEmpty(name) && (name[0] != '%' || name[name.Length - 1] != '%'))
			{
				name = AppLocalizationService.UnDoTranslate(name);
			}
			return name;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && (value[0] != '%' || value[value.Length - 1] != '%'))
			{
				value = AppLocalizationService.UnDoTranslate(value);
			}
			if (!Check(value) || !(Name != value))
			{
				return;
			}
			VmIO oldRelateIO = null;
			VmIO oldRelateIndex = null;
			List<Tuple<int, VmIO, VmIO>> nextSubIO = null;
			if (CollectionParent != null)
			{
				oldRelateIO = RelateIO;
				oldRelateIndex = RelateIndex;
				if (IsLeafNode)
				{
					nextSubIO = ClearRelation();
				}
			}
			string oldName = Name;
			string fullName = FullName;
			name = value;
			OnPropertyChanged("Name");
			OnNameChanged(oldName, oldRelateIO, oldRelateIndex, nextSubIO);
			Root?.InvokeOnModuleIONameChanged(oldName, name);
			if (!string.IsNullOrWhiteSpace(fullName) && !string.IsNullOrWhiteSpace(FullName))
			{
				((IVmSolution)VmSolution.Instance).OnModuleActionChanged("ReName", fullName, FullName);
			}
		}
	}

	public override string TypeName
	{
		get
		{
			return typeName;
		}
		set
		{
			if (value != typeName)
			{
				if (CollectionParent != null && IsLeafNode)
				{
					ClearRelation();
				}
				typeName = value;
				OnPropertyChanged("TypeName");
				OnTypeNameChanged();
			}
		}
	}

	internal bool IsLoading { get; set; }

	private void UpdateRunParamSubscribe(string oldName)
	{
		try
		{
			ImvsSdkDefine.IMVS_MODULE_SUBSCRIBE_INFO_LIST iMVS_MODULE_SUBSCRIBE_INFO_LIST = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleIOBeSubscribedByRunParams(Root.ID, oldName);
			if (iMVS_MODULE_SUBSCRIBE_INFO_LIST.nNum <= 0)
			{
				return;
			}
			ServerSDKManager.serverSDKManager.mModuleManager.DeleteIOBeSubscribedByParams(Root.ID, oldName);
			ImvsSdkDefine.IMVS_SUBSCRIBE_INFO[] array = iMVS_MODULE_SUBSCRIBE_INFO_LIST.pstSubscribeInfo();
			for (int i = 0; i < iMVS_MODULE_SUBSCRIBE_INFO_LIST.nNum; i++)
			{
				ImvsSdkDefine.IMVS_SUBSCRIBE_INFO subScribeInfo = array[i];
				List<VmModule> subScribeVisible = Root.GetSubScribeVisible(Root.ID == 13000);
				VmModule vmModule = subScribeVisible.Single((VmModule p) => p.ID == subScribeInfo.nSubModuleID);
				if (vmModule.Params.Data != null)
				{
					string paramName = StringUtil.UTF8GetString(subScribeInfo.strSubInput);
					string newSubscribe = ModulePathName + "[]";
					(vmModule.Params.Data as IUpdateItemRoot).UpdateRunParamSubscribe(paramName, newSubscribe);
				}
			}
		}
		catch (VmException ex)
		{
			string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + "\r\n";
			text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
			LogHelper.Error("Update running param subscribe error, " + text);
		}
		catch (Exception ex2)
		{
			LogHelper.Error("Update running param subscribe error: " + ex2.Message + "\n" + ex2.StackTrace);
		}
	}

	private bool Check(string value)
	{
		if (value.Contains(".") || value.Contains("`") || value.Contains("{") || value.Contains("}") || value.Contains("[") || value.Contains("]") || value.Contains("(") || value.Contains(")") || value.Contains("<") || value.Contains(">"))
		{
			return false;
		}
		return true;
	}

	public void SetIsForce(bool value)
	{
		IsForce = value;
	}

	/// <summary>
	/// 显示修改时
	/// </summary>
	private void OnVisibleChanged()
	{
		VmIOCollection collectionParent = CollectionParent;
		UpdateDynamciIOInfo(collectionParent);
	}

	/// <summary>
	/// 类型修改时
	/// </summary>
	/// <param name="oldTypeName"></param>
	private void OnTypeNameChanged()
	{
		VmIOCollection collectionParent = CollectionParent;
		UpdateDynamciIOInfo(collectionParent);
	}

	/// <summary>
	/// 名称修改时
	/// </summary>
	private void OnNameChanged(string oldName, VmIO oldRelateIO, VmIO oldRelateIndex, List<Tuple<int, VmIO, VmIO>> nextSubIO)
	{
		if (IsLoading)
		{
			return;
		}
		VmIOCollection collectionParent = CollectionParent;
		if (collectionParent == null)
		{
			return;
		}
		VmModule vmModule = null;
		bool? flag = null;
		if (collectionParent.Parent is VmModule vmModule2)
		{
			vmModule = vmModule2;
			flag = collectionParent == vmModule.Inputs;
			if (IsLeafNode)
			{
				RelateIO = oldRelateIO;
				RelateIndex = oldRelateIndex;
				if (nextSubIO != null)
				{
					foreach (Tuple<int, VmIO, VmIO> item7 in nextSubIO)
					{
						int item = item7.Item1;
						VmIO item2 = item7.Item2;
						VmIO item3 = item7.Item3;
						switch (item)
						{
						case 0:
							item2.RelateIO = this;
							item2.RelateIndex = item3;
							break;
						case 1:
							item2.RelateIndex = this;
							break;
						case 2:
							item2.RelateIO = this;
							item2.RelateIndex = this;
							break;
						}
					}
				}
			}
		}
		else if (collectionParent.Parent is VmIO)
		{
			if (IsLeafNode)
			{
				if (oldRelateIO != null)
				{
					RelateIO = null;
					RelateIO = oldRelateIO;
				}
				if (oldRelateIndex != null)
				{
					RelateIndex = null;
					RelateIndex = oldRelateIndex;
				}
			}
			if (nextSubIO != null)
			{
				foreach (Tuple<int, VmIO, VmIO> item8 in nextSubIO)
				{
					int item4 = item8.Item1;
					VmIO item5 = item8.Item2;
					VmIO item6 = item8.Item3;
					switch (item4)
					{
					case 0:
						item5.RelateIO = this;
						item5.RelateIndex = item6;
						break;
					case 1:
						item5.RelateIndex = this;
						break;
					case 2:
						item5.RelateIO = this;
						item5.RelateIndex = this;
						break;
					}
				}
			}
		}
		UpdateDynamciIOInfo(collectionParent);
	}

	/// <summary>
	/// 增加时
	/// </summary>
	/// <param name="vmIOCollection"></param>
	internal override void OnAddCollection(VmIOCollection vmIOCollection)
	{
		base.OnAddCollection(vmIOCollection);
		UpdateDynamciIOInfo(vmIOCollection);
	}

	/// <summary>
	/// 更新动态IO数据到模块底层
	/// </summary>
	/// <param name="vmIOCollection"></param>
	private void UpdateDynamciIOInfo(VmIOCollection vmIOCollection)
	{
		if (IsLoading || vmIOCollection == null)
		{
			return;
		}
		VmModule vmModule = null;
		bool? flag = null;
		if (vmIOCollection.Parent is VmModule vmModule2)
		{
			vmModule = vmModule2;
			flag = vmIOCollection == vmModule.Inputs;
		}
		else if (vmIOCollection.Parent is VmIO vmIO)
		{
			vmModule = vmIO.Root;
			flag = vmModule.Inputs.GetAllTrunkIO().Contains(vmIO);
		}
		if (vmModule == null || !flag.HasValue)
		{
			return;
		}
		if (flag.Value)
		{
			IUnRedoService unRedoService = Ioc.Get<IUnRedoService>();
			if (unRedoService != null && unRedoService.ValiteType("ModifyConfig"))
			{
				vmModule.RegisterInputIOToIoc();
				RegisterSubscribeToIoc(vmModule);
			}
			ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST dynamicIoCollection = GetDynamicIoCollection(vmModule.Inputs);
			dynamicIoCollection.nIoClass = 1;
			if (!Root.IsOnDispose)
			{
				ServerSDKManager.serverSDKManager.mModuleManager.SetModuInputIOInfo(vmModule.ID, dynamicIoCollection);
			}
			return;
		}
		IUnRedoService unRedoService2 = Ioc.Get<IUnRedoService>();
		if (unRedoService2 != null && unRedoService2.ValiteType("ModifyConfig"))
		{
			vmModule.RegisterOutputIOToIoc();
			RegisterSubscribeToIoc(vmModule);
		}
		VmIOCollection vmIOCollection2 = new VmIOCollection(vmModule.Outputs);
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST dynamicIoCollection2 = GetDynamicIoCollection(vmIOCollection2);
		dynamicIoCollection2.nIoClass = 2;
		if (!Root.IsOnDispose)
		{
			ServerSDKManager.serverSDKManager.mModuleManager.SetModuOutputIOInfo(vmModule.ID, dynamicIoCollection2);
		}
	}

	private void RegisterSubscribeToIoc(VmModule module)
	{
		Expression<Func<object>> oldSubList = () => module.GetModuleAllSubscribe();
		string displayName = AppLocalizationService.GetLang("Lang_Edit") + module.FullName + AppLocalizationService.GetLang("RunParam_Subscribe");
		Ioc.Get<IUnRedoService>()?.Register(new SubscribeUnRedoAction(Subscribe_Redo, Subscribe_Undo, Subscribe_Update, new UnRedo_SubscribeData
		{
			ModuleFullName = module.FullName,
			OldSubList = oldSubList,
			NewSubList = null
		}), displayName, (IBuilder builder, IUnRedoOperation operation) => CanRegisterSubscribe(builder, operation));
	}

	/// <summary>
	/// 把动态IO集合转换为IMVS_MODULE_IO_INFO_LIST结构体
	/// </summary>
	/// <param name="vmIOCollection"></param>
	/// <returns></returns>
	private ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST GetDynamicIoCollection(VmIOCollection vmIOCollection)
	{
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST iMVS_MODULE_IO_INFO_LIST = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST();
		iMVS_MODULE_IO_INFO_LIST.nReserved = new uint[4];
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST iMVS_MODULE_IO_INFO_LIST2 = iMVS_MODULE_IO_INFO_LIST;
		try
		{
			int num = (iMVS_MODULE_IO_INFO_LIST2.nNum = vmIOCollection.Count);
			if (num > 0)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO[] array = new ImvsSdkDefine.IMVS_MODULE_IO_INFO[num];
				IntPtr intPtr = Marshal.AllocHGlobal(num * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)));
				byte[] array2 = new byte[num * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO))];
				for (int i = 0; i < num; i++)
				{
					array[i] = GetDynamicIOInfo(vmIOCollection[i]);
				}
				byte[] array3 = ExternalCallHelper.StructsToBytes(array);
				Marshal.Copy(array3, 0, intPtr, array3.Length);
				iMVS_MODULE_IO_INFO_LIST2.pstModuIoInfo = intPtr;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("Get IMVS_MODULE_IO_INFO_LIST from vmIOCollection fail:" + ex.Message + ".");
		}
		return iMVS_MODULE_IO_INFO_LIST2;
	}

	/// <summary>
	/// 释放IMVS_MODULE_IO_INFO_LIST指针内存
	/// </summary>
	/// <param name="ioInfoList"></param>
	private static void FreeIOInfoList(ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST ioInfoList)
	{
	}

	/// <summary>
	/// 释放IMVS_MODULE_IO_INFO指针内存
	/// </summary>
	/// <param name="ioInfo"></param>
	private static void FrreIOInfo(ImvsSdkDefine.IMVS_MODULE_IO_INFO ioInfo)
	{
	}

	/// <summary>
	/// IO转换为IMVS_MODULE_IO_INFO
	/// </summary>
	/// <param name="vmIO"></param>
	/// <returns></returns>
	internal ImvsSdkDefine.IMVS_MODULE_IO_INFO GetDynamicIOInfo(VmIO vmIO)
	{
		if (vmIO == null)
		{
			throw new Exception("VmIO not found");
		}
		ImvsSdkDefine.IMVS_MODULE_IO_INFO result = new ImvsSdkDefine.IMVS_MODULE_IO_INFO
		{
			szParamName = StringUtil.UTF8GetFixLenBytes(vmIO.Name, 128),
			szParamType = StringUtil.UTF8GetFixLenBytes(vmIO.TypeName, 128)
		};
		if (ioValueTypeStrings.Contains(vmIO.TypeName))
		{
			result.nDataType = 1;
			string str = $"CustomVisible={vmIO.CustomVisibleA};IsForce={vmIO.IsForce};CanSubscribe={vmIO.CanSubscribeA};IsPrefer={vmIO.IsPrefer};Visible={vmIO.Visible};VisibleInResultTree={vmIO.VisibleInResultTree};IsPrivate={vmIO.IsPrivate};IsReturnRelateValue={vmIO.IsReturnRelateValue};AllowAutoSubscribe={vmIO.AutoSubscribe};AutoSubscribeByOther={vmIO.AutoSubscribeByOther};IsResultShow={vmIO.IsResultShow};AutoSubscribeName={vmIO.autoSubscribeName}";
			result.szExtraData = StringUtil.UTF8GetFixLenBytes(str, 512);
		}
		else
		{
			result.nDataType = 2;
			string str2 = $"CanSubscribe={vmIO.CanSubscribeA};IsPrefer={vmIO.IsPrefer};Visible={vmIO.Visible};VisibleInResultTree={vmIO.VisibleInResultTree};AutoSubscribeName={vmIO.autoSubscribeName}";
			result.szExtraData = StringUtil.UTF8GetFixLenBytes(str2, 512);
			int num = (result.nNum = vmIO.Children.Count);
			if (num > 0)
			{
				ImvsSdkDefine.IMVS_MODULE_IO_INFO[] array = new ImvsSdkDefine.IMVS_MODULE_IO_INFO[num];
				IntPtr intPtr = Marshal.AllocHGlobal(num * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO)));
				byte[] array2 = new byte[num * Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO))];
				for (int i = 0; i < num; i++)
				{
					array[i] = GetDynamicIOInfo(vmIO.Children[i]);
				}
				byte[] array3 = ExternalCallHelper.StructsToBytes(array);
				Marshal.Copy(array3, 0, intPtr, array3.Length);
				result.pstCombInfo = intPtr;
			}
		}
		return result;
	}

	/// <summary>
	/// 删除时
	/// </summary>
	internal override void OnRemoveCollection()
	{
		base.OnRemoveCollection();
		ClearIOInfo();
		((IVmSolution)VmSolution.Instance).OnModuleActionChanged("DeleteVMIO", FullName, string.Empty);
	}

	private void ClearIOInfo()
	{
		VmIOCollection collectionParent = CollectionParent;
		UpdateDynamciIOInfo(collectionParent);
	}
}
