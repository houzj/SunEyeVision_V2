using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.Data;
using SunEyeVision.ErrorCode;
using SunEyeVision.Log;
using SunEyeVision.PcUi.Controls;
using MvCamCtrl.NET;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Wpf.Controls;

public partial class CameraPreviewControl : BaseControl, IComponentConnector
{
	public const string CValueType = "camera";

	private MyCamera.cbOutputExdelegate m_cbImage = null;

	private MyCamera.MV_CC_DEVICE_INFO_LIST m_stDeviceList = default;

	private MyCamera m_MyCamera = new MyCamera();

	private const uint MV_GVSP_PIX_ID_MASK = 65535u;

	private const uint MV_GVSP_PIX_COLOR_MASK = 4278190080u;

	private const uint MV_GVSP_PIX_COLOR = 33554432u;

	public int _imageNum = 0;

	private int _LostPackgeNum;

	private ImageData imageSource;

	public int ImageNum
	{
		get
		{
			return _imageNum;
		}
		set
		{
			if (_imageNum != value)
			{
				_imageNum = value;
				OnPropertyChanged("ImageNum");
			}
		}
	}

	public int LostPackgeNum
	{
		get
		{
			return _LostPackgeNum;
		}
		set
		{
			if (_LostPackgeNum != value)
			{
				_LostPackgeNum = value;
				OnPropertyChanged("LostPackgeNum");
			}
		}
	}

	public ImageData ImageSource
	{
		get
		{
			return imageSource;
		}
		set
		{
			if (imageSource != value)
			{
				imageSource = value;
				OnPropertyChanged("ImageSource");
			}
		}
	}

	public CameraPreviewControl()
	{
		InitializeComponent();
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[5] { "Margin", "Size", "Background", "BorderBrush", "FitSize" };
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (m_MyCamera != null)
		{
			m_MyCamera.MV_CC_StopGrabbing_NET();
			m_MyCamera.MV_CC_CloseDevice_NET();
			m_MyCamera.MV_CC_DestroyDevice_NET();
		}
	}

	private void BtnToolZoomOut_Click(object sender, RoutedEventArgs e)
	{
		imageView.Enlarge();
	}

	private void BtnToolZoomIn_Click(object sender, RoutedEventArgs e)
	{
		imageView.Shrink();
	}

	private void BtnToolRegionScale_Click(object sender, RoutedEventArgs e)
	{
		imageView.Init();
	}

	private void m_btnFullScreen_Click(object sender, RoutedEventArgs e)
	{
		FullScreen fullScreen = new FullScreen();
		fullScreen.DataContext = viewbox.DataContext;
		viewbox.Children.Remove(imageView);
		fullScreen.SetChild(imageView);
		fullScreen.ShowDialog();
		fullScreen.RemoveChild();
		viewbox.Children.Add(imageView);
	}

	private void bnOpen_Click(object sender, RoutedEventArgs e)
	{
		if (m_stDeviceList.nDeviceNum == 0 || cmbDeviceList.SelectedIndex == -1)
		{
			return;
		}
		MyCamera.MV_CC_DEVICE_INFO stDevInfo = (MyCamera.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[cmbDeviceList.SelectedIndex], typeof(MyCamera.MV_CC_DEVICE_INFO));
		if (m_MyCamera == null)
		{
			m_MyCamera = new MyCamera();
			if (m_MyCamera == null)
			{
				return;
			}
		}
		int num = m_MyCamera.MV_CC_CreateDevice_NET(ref stDevInfo);
		if (num != 0)
		{
			SevMessageBox.Show($"{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})", MessageIcons.Error);
			LogHelper.frontedLog.Error((object)$"Device create fail:{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})");
			return;
		}
		num = m_MyCamera.MV_CC_OpenDevice_NET();
		if (num != 0)
		{
			m_MyCamera.MV_CC_DestroyDevice_NET();
			SevMessageBox.Show($"{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})", MessageIcons.Error);
			LogHelper.frontedLog.Error((object)$"Device open fail:{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})");
			return;
		}
		if (stDevInfo.nTLayerType == 1)
		{
			int num2 = m_MyCamera.MV_CC_GetOptimalPacketSize_NET();
			if (num2 > 0)
			{
				num = m_MyCamera.MV_CC_SetIntValue_NET("GevSCPSPacketSize", (uint)num2);
				if (num != 0)
				{
					SevMessageBox.Show($"{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})", MessageIcons.Error);
					LogHelper.frontedLog.Error((object)$"Set Packet Size failed:{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})");
				}
			}
			else
			{
				SevMessageBox.Show($"{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})", MessageIcons.Error);
				LogHelper.frontedLog.Error((object)$"Get Packet Size failed:{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})");
			}
		}
		num = m_MyCamera.MV_CC_SetEnumValue_NET("AcquisitionMode", 2u);
		if (num != 0)
		{
			SevMessageBox.Show($"{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})", MessageIcons.Error);
			LogHelper.frontedLog.Error((object)$"Set Continues Aquisition Mode fail:{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})");
			return;
		}
		num = m_MyCamera.MV_CC_SetEnumValue_NET("TriggerMode", 0u);
		if (num != 0)
		{
			SevMessageBox.Show($"{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})", MessageIcons.Error);
			LogHelper.frontedLog.Error((object)$"Set Trigger Mode fail:{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})");
		}
	}

	private void bnClose_Click(object sender, RoutedEventArgs e)
	{
		int num = m_MyCamera.MV_CC_CloseDevice_NET();
		if (num != 0)
		{
			SevMessageBox.Show($"{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})", MessageIcons.Error);
			LogHelper.frontedLog.Error((object)$"Close device Fail:{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})");
			return;
		}
		num = m_MyCamera.MV_CC_DestroyDevice_NET();
		if (num != 0)
		{
			SevMessageBox.Show($"{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})", MessageIcons.Error);
			LogHelper.frontedLog.Error((object)$"Destroy device Fail:{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})");
		}
	}

	private void bnStartGrab_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			int selectedIndex = cmbDeviceList.SelectedIndex;
			if (selectedIndex < 0)
			{
				return;
			}
			MyCamera.MV_CC_DEVICE_INFO mV_CC_DEVICE_INFO = (MyCamera.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[selectedIndex], typeof(MyCamera.MV_CC_DEVICE_INFO));
			int num = 0;
			m_cbImage = ImageCallBack;
			num = m_MyCamera.MV_CC_RegisterImageCallBackEx_NET(m_cbImage, IntPtr.Zero);
			if (num != 0)
			{
				SevMessageBox.Show($"{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})", MessageIcons.Error);
				LogHelper.frontedLog.Error((object)$"MV_CC_RegisterImageCallBackEx_NET:{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})");
				return;
			}
			num = m_MyCamera.MV_CC_StartGrabbing_NET();
			if (num != 0)
			{
				SevMessageBox.Show($"{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})", MessageIcons.Error);
				LogHelper.frontedLog.Error((object)$"MV_CC_StartGrabbing_NET:{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})");
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private void bnStopGrab_Click(object sender, RoutedEventArgs e)
	{
		int num = m_MyCamera.MV_CC_StopGrabbing_NET();
		if (num != 0)
		{
			SevMessageBox.Show($"{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})", MessageIcons.Error);
			LogHelper.frontedLog.Error((object)$"MV_CC_StopGrabbing_NET:{ErrorCodeInfo.GetErrorInfo(num)}({num:x8})");
		}
	}

	private void find_Click(object sender, RoutedEventArgs e)
	{
		DeviceListAcq();
	}

	private void DeviceListAcq()
	{
		GC.Collect();
		cmbDeviceList.Items.Clear();
		m_stDeviceList.nDeviceNum = 0u;
		if (MyCamera.MV_CC_EnumDevices_NET(5u, ref m_stDeviceList) != 0)
		{
			return;
		}
		for (int i = 0; i < m_stDeviceList.nDeviceNum; i++)
		{
			MyCamera.MV_CC_DEVICE_INFO mV_CC_DEVICE_INFO = (MyCamera.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[i], typeof(MyCamera.MV_CC_DEVICE_INFO));
			if (mV_CC_DEVICE_INFO.nTLayerType == 1)
			{
				MyCamera.MV_GIGE_DEVICE_INFO mV_GIGE_DEVICE_INFO = (MyCamera.MV_GIGE_DEVICE_INFO)MyCamera.ByteToStruct(mV_CC_DEVICE_INFO.SpecialInfo.stGigEInfo, typeof(MyCamera.MV_GIGE_DEVICE_INFO));
				if (mV_GIGE_DEVICE_INFO.chUserDefinedName != "")
				{
					cmbDeviceList.Items.Add("GEV: " + mV_GIGE_DEVICE_INFO.chUserDefinedName + " (" + mV_GIGE_DEVICE_INFO.chSerialNumber + ")");
				}
				else
				{
					cmbDeviceList.Items.Add("GEV: " + mV_GIGE_DEVICE_INFO.chManufacturerName + " " + mV_GIGE_DEVICE_INFO.chModelName + " (" + mV_GIGE_DEVICE_INFO.chSerialNumber + ")");
				}
			}
			else if (mV_CC_DEVICE_INFO.nTLayerType == 4)
			{
				MyCamera.MV_USB3_DEVICE_INFO mV_USB3_DEVICE_INFO = (MyCamera.MV_USB3_DEVICE_INFO)MyCamera.ByteToStruct(mV_CC_DEVICE_INFO.SpecialInfo.stUsb3VInfo, typeof(MyCamera.MV_USB3_DEVICE_INFO));
				if (mV_USB3_DEVICE_INFO.chUserDefinedName != "")
				{
					cmbDeviceList.Items.Add("U3V: " + mV_USB3_DEVICE_INFO.chUserDefinedName + " (" + mV_USB3_DEVICE_INFO.chSerialNumber + ")");
				}
				else
				{
					cmbDeviceList.Items.Add("U3V: " + mV_USB3_DEVICE_INFO.chManufacturerName + " " + mV_USB3_DEVICE_INFO.chModelName + " (" + mV_USB3_DEVICE_INFO.chSerialNumber + ")");
				}
			}
		}
		if (m_stDeviceList.nDeviceNum != 0)
		{
			cmbDeviceList.SelectedIndex = 0;
		}
	}

	private void ImageCallBack(IntPtr pData, ref MyCamera.MV_FRAME_OUT_INFO_EX pFrameInfo, IntPtr pUser)
	{
		try
		{
			ImageData cbImage = new ImageData();
			uint num = (uint)(pFrameInfo.enPixelType & (MyCamera.MvGvspPixelType)0xFFFF);
			bool flag = (pFrameInfo.enPixelType & (MyCamera.MvGvspPixelType)(-16777216)) == (MyCamera.MvGvspPixelType)33554432 || (num >= 8 && num <= 19) || (num >= 38 && num <= 49);
			cbImage.PixelFormat = (flag ? PixelFormats.Rgb24 : PixelFormats.Gray8);
			cbImage.Width = pFrameInfo.nWidth;
			cbImage.Height = pFrameInfo.nHeight;
			int num2 = pFrameInfo.nWidth * pFrameInfo.nHeight * ((!flag) ? 1 : 3);
			if ((cbImage.ImageBuffer?.Length ?? 0) < num2)
			{
				cbImage.ImageBuffer = new byte[num2];
			}
			if (pFrameInfo.enPixelType != (MyCamera.MvGvspPixelType)ImageData.GetPixelFormatProtocolCode(cbImage.PixelFormat))
			{
				ConvertPixelFormat(ref pFrameInfo, pData, ref cbImage);
			}
			else
			{
				Marshal.Copy(pData, cbImage.ImageBuffer, 0, (int)pFrameInfo.nFrameLen);
			}
			int tempLostPackgeNum = System.Convert.ToInt32(pFrameInfo.nLostPacket);
			int tempImageNum = System.Convert.ToInt32(pFrameInfo.nFrameNum);
			Dispatcher.BeginInvoke((Action)(() =>
			{
				ImageSource = cbImage;
				LostPackgeNum = tempLostPackgeNum;
				ImageNum = tempImageNum;
			}));
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)(ex.Message + ex.StackTrace));
		}
	}

	private void ConvertPixelFormat(ref MyCamera.MV_FRAME_OUT_INFO_EX pFrameInfo, IntPtr pData, ref ImageData dstImage)
	{
		MyCamera.MV_PIXEL_CONVERT_PARAM pstCvtParam = new MyCamera.MV_PIXEL_CONVERT_PARAM
		{
			enDstPixelType = (MyCamera.MvGvspPixelType)ImageData.GetPixelFormatProtocolCode(dstImage.PixelFormat),
			enSrcPixelType = pFrameInfo.enPixelType,
			nHeight = pFrameInfo.nHeight,
			nWidth = pFrameInfo.nWidth,
			nSrcDataLen = pFrameInfo.nFrameLen,
			pSrcData = pData,
			nDstBufferSize = (uint)dstImage.ImageBuffer.Length
		};
		GCHandle gCHandle = GCHandle.Alloc(dstImage.ImageBuffer, GCHandleType.Pinned);
		IntPtr pDstBuffer = gCHandle.AddrOfPinnedObject();
		pstCvtParam.pDstBuffer = pDstBuffer;
		int? num = m_MyCamera?.MV_CC_ConvertPixelType_NET(ref pstCvtParam);
		if (num != 0)
		{
			LogHelper.frontedLog.Error((object)("MV_CC_ConvertPixelType_NET:" + num));
		}
		if (gCHandle.IsAllocated)
		{
			gCHandle.Free();
		}
	}
}
