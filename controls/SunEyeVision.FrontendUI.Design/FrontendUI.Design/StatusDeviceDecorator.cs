using System;
using System.Runtime.InteropServices;
using System.Windows;
using SunEyeVision.Data;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf.GlobalUI;

namespace SunEyeVision.FrontendUI.Design;

public class StatusDeviceDecorator : NotifyPropertyChangedBase
{
	private uint id = uint.MaxValue;

	private DeviceManagerHelper.DeviceDecorator device;

	private bool isConnected;

	public DeviceManagerHelper.DeviceDecorator Device
	{
		get
		{
			return device;
		}
		set
		{
			if (device == value)
			{
				return;
			}
			device = value;
			OnPropertyChanged("Device");
			if (!IsDesignMode)
			{
				if (device is DeviceManagerHelper.CameraDeviceDecorator cameraDeviceDecorator)
				{
					SevModule vmModule = SevSolution.Instance.GetObjectByGUIDPath(cameraDeviceDecorator.Path) as SevModule;
					id = vmModule.ID;
					WeakEventManager<ISevSolution, ObjectEventArgs>.AddHandler(SevSolution.Instance, "OnCameraConnectStatusCallBackEvent", SevSolution_OnCameraConnectStatusCallBackEvent);
					IsConnected = GlobalCameraManager.Instance.GetCameraState(vmModule);
				}
				else if (device is DeviceManagerHelper.GateWayDeviceDecorator gateWayDeviceDecorator)
				{
					EnumEntry enumEntry = gateWayDeviceDecorator.Source as EnumEntry;
					id = (uint)enumEntry.Value;
					WeakEventManager<ISevSolution, ObjectEventArgs>.AddHandler(SevSolution.Instance, "OnCommunicationStatusCallBackEvent", SevSolution_OnCommunicationStatusCallBackEvent);
					IsConnected = CommunicationMgrHelper.GetCommunicationDeviceState(id);
				}
			}
		}
	}

	public bool IsConnected
	{
		get
		{
			return isConnected;
		}
		set
		{
			if (isConnected != value)
			{
				isConnected = value;
				OnPropertyChanged("IsConnected");
			}
		}
	}

	internal bool IsDesignMode { get; set; }

	private void SevSolution_OnCameraConnectStatusCallBackEvent(object sender, ObjectEventArgs e)
	{
		ImvsSdkDefine.IMVS_CAMERA_CONNECT_STATUS_INFO iMVS_CAMERA_CONNECT_STATUS_INFO = (ImvsSdkDefine.IMVS_CAMERA_CONNECT_STATUS_INFO)e.Param;
		if (iMVS_CAMERA_CONNECT_STATUS_INFO.nCameraID == id)
		{
			IsConnected = iMVS_CAMERA_CONNECT_STATUS_INFO.nConnectStatus == 1;
		}
	}

	private void SevSolution_OnCommunicationStatusCallBackEvent(object sender, ObjectEventArgs e)
	{
		ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO iMVS_COMMU_REPORT_DATA_INFO = (ImvsSdkDefine.IMVS_COMMU_REPORT_DATA_INFO)e.Param;
		if (iMVS_COMMU_REPORT_DATA_INFO.nLen >= 2 && !(iMVS_COMMU_REPORT_DATA_INFO.pData == IntPtr.Zero))
		{
			byte[] array = new byte[iMVS_COMMU_REPORT_DATA_INFO.nLen];
			Marshal.Copy(iMVS_COMMU_REPORT_DATA_INFO.pData, array, 0, iMVS_COMMU_REPORT_DATA_INFO.nLen);
			uint num = array[1];
			if (num == id)
			{
				IsConnected = array[0] == 1;
			}
		}
	}

	internal void Release()
	{
		WeakEventManager<ISevSolution, ObjectEventArgs>.RemoveHandler(SevSolution.Instance, "OnCameraConnectStatusCallBackEvent", SevSolution_OnCameraConnectStatusCallBackEvent);
		WeakEventManager<ISevSolution, ObjectEventArgs>.RemoveHandler(SevSolution.Instance, "OnCommunicationStatusCallBackEvent", SevSolution_OnCommunicationStatusCallBackEvent);
	}
}
