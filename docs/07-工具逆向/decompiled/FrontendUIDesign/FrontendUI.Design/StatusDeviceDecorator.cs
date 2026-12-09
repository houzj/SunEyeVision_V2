using System;
using System.Runtime.InteropServices;
using System.Windows;
using Apps.Data;
using Apps.UIHelper.Extern;
using Apps.XmlParser.ParamTab;
using FrontendUI.Design.Tool;
using VM.Core;
using VM.PlatformSDKCS;
using VMControls.Interface;
using VMControls.WPF.GlobalUI;

namespace FrontendUI.Design;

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
					VmModule vmModule = VmSolution.Instance.GetObjectByGUIDPath(cameraDeviceDecorator.Path) as VmModule;
					id = vmModule.ID;
					WeakEventManager<IVmSolution, ObjectEventArgs>.AddHandler(VmSolution.Instance, "OnCameraConnectStatusCallBackEvent", VmSolution_OnCameraConnectStatusCallBackEvent);
					IsConnected = GlobalCameraManager.Instance.GetCameraState(vmModule);
				}
				else if (device is DeviceManagerHelper.GateWayDeviceDecorator gateWayDeviceDecorator)
				{
					EnumEntry enumEntry = gateWayDeviceDecorator.Source as EnumEntry;
					id = (uint)enumEntry.Value;
					WeakEventManager<IVmSolution, ObjectEventArgs>.AddHandler(VmSolution.Instance, "OnCommunicationStatusCallBackEvent", VmSolution_OnCommunicationStatusCallBackEvent);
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

	private void VmSolution_OnCameraConnectStatusCallBackEvent(object sender, ObjectEventArgs e)
	{
		ImvsSdkDefine.IMVS_CAMERA_CONNECT_STATUS_INFO iMVS_CAMERA_CONNECT_STATUS_INFO = (ImvsSdkDefine.IMVS_CAMERA_CONNECT_STATUS_INFO)e.Param;
		if (iMVS_CAMERA_CONNECT_STATUS_INFO.nCameraID == id)
		{
			IsConnected = iMVS_CAMERA_CONNECT_STATUS_INFO.nConnectStatus == 1;
		}
	}

	private void VmSolution_OnCommunicationStatusCallBackEvent(object sender, ObjectEventArgs e)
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
		WeakEventManager<IVmSolution, ObjectEventArgs>.RemoveHandler(VmSolution.Instance, "OnCameraConnectStatusCallBackEvent", VmSolution_OnCameraConnectStatusCallBackEvent);
		WeakEventManager<IVmSolution, ObjectEventArgs>.RemoveHandler(VmSolution.Instance, "OnCommunicationStatusCallBackEvent", VmSolution_OnCommunicationStatusCallBackEvent);
	}
}
