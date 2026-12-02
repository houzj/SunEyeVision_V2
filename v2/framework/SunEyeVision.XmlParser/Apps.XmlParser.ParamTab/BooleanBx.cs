using System;
using SunEyeVision.Data;
using SunEyeVision.Log;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility.SingleInstance;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

public class BooleanBx : Boolean, IDynamicCameraProperty
{
	public override string DisplayType => "Boolean";

	public override bool NeedInit => true;

	public bool IsTriggerChanged { get; set; } = false;

	public bool IsNotifyRefreshParam { get; set; } = false;

	protected override void ValueChangedCmdExecute()
	{
		if (IsTriggerChanged)
		{
			return;
		}
		base.ValueChangedCmdExecute();
		if (IsNotifyRefreshParam)
		{
			if (RemoteOperate.IsRemoteMode)
			{
				(GetTopBaseNode() as AlgorithmTabRoot).GetItemsValueUnit(isGetFromModuleInRemoteMode: true);
			}
			else
			{
				(GetTopBaseNode() as AlgorithmTabRoot).GetItemsValueUnit();
			}
		}
	}

	public override int GetParamUnit()
	{
		MyItemState = ItemState.Normal;
		int num = -1;
		SevModule sevModule = GetSevModule();
		string strValue = string.Empty;
		if (sevModule != null)
		{
			try
			{
				ServerSDKManager.serverSDKManager.mModuleManager.GetParamValue(sevModule.ID, Name, ref strValue);
			}
			catch
			{
				MyItemState = ItemState.GetParamErro;
				return -1;
			}
		}
		string[] array = strValue.Split('$');
		if (array[0].Length >= 1)
		{
			if (array[0] == "NULL")
			{
				array[0] = "False";
			}
			bool flag = Convert.ToBoolean(array[0]);
			if (CurValueA != flag)
			{
				OldValue = flag.ToString();
				CurValueA = flag;
			}
		}
		return 0;
	}

	public override int SetParamUnit()
	{
		if (MyItemState == ItemState.Normal)
		{
			SevModule sevModule = GetSevModule();
			if (sevModule != null)
			{
				try
				{
					ServerSDKManager.serverSDKManager.mModuleManager.SetParamValue(sevModule.ID, Name, Value, bThrowException: true);
				}
				catch (SevCoreException ex)
				{
					LogHelper.Error("设置失败：" + Name + " " + ex.errorCode + " " + ex.errorMessage);
					MyItemState = ItemState.SetParamErro;
					return -1;
				}
			}
			return 0;
		}
		return -1;
	}
}
