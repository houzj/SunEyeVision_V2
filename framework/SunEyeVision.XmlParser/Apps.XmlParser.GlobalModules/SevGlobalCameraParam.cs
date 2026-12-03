using System;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SdkParamItem = SunEyeVision.PlatformSDKCS.ParamItem;

namespace SunEyeVision.XmlParser.GlobalModules;

/// <summary>
/// 全局相机模块参数。
/// 来源：原厂 GlobalCameraModuleCs.dll（sha256 ac55d46c07e4d7a2fab176bc52174f16c4bd1297e427a6c753e0f9550b449a90）
/// 的 GlobalCameraParam.cs，逐语句迁移并按中立口径改名（原厂异常类型→SevCoreException）。
/// 相机列表由服务端按「相机名(序列号)」逐行回填；本产品的设备枚举生产者尚未接入（见台账 pending）。
/// </summary>
public class SevGlobalCameraParam : CModuleParamBase
{
	public enum GammaSelectorEnum
	{
		USER = 1,
		SRGB
	}

	public enum CameraMoldEnum
	{
		/// <summary>
		/// 普通相机
		/// </summary>
		CommonCamera = 1,
		/// <summary>
		/// 智能相机
		/// </summary>
		SmartCamera,
		/// <summary>
		/// 线阵相机
		/// </summary>
		DalsaCamera
	}

	public enum ElectricalLevelEnum
	{
		High = 1,
		Low
	}

	private SevGlobalCameraParamItem width;

	private SevGlobalCameraParamItem height;

	private SevGlobalCameraParamItem exposureTime;

	private SevGlobalCameraParamItem pixelFormat;

	private SevGlobalCameraParamItem triggerSource;

	private SevGlobalCameraParamItem triggerDelay;

	private SevGlobalCameraParamItem conditionalTriggerNumber;

	private SevGlobalCameraParamItem conditionalTriggerTimeOut;

	private SevGlobalCameraParamItem gain;

	private SdkParamItem gammaEnable;

	private SdkParamItem gammaSelector;

	private SdkParamItem cameraMold;

	private SdkParamItem electricalLevel;

	private SdkParamItem cameraInfoList;

	private SdkParamItem getChosenCameraSN;

	private SdkParamItem setChosenCameraSN;

	/// <summary>
	/// 图像宽度
	/// </summary>
	public int Width
	{
		get
		{
			return width.GetGlobalCameraIntValue();
		}
		set
		{
			width.SetIntValue(value);
		}
	}

	/// <summary>
	/// 图像高度
	/// </summary>
	public int Height
	{
		get
		{
			return height.GetGlobalCameraIntValue();
		}
		set
		{
			height.SetIntValue(value);
		}
	}

	/// <summary>
	/// 曝光时间
	/// </summary>
	public double ExposureTime
	{
		get
		{
			return exposureTime.GetGlobalCameraDoubleValue();
		}
		set
		{
			exposureTime.SetDoubleValue(value);
		}
	}

	/// <summary>
	/// 像素格式
	/// </summary>
	public int PixelFormat
	{
		get
		{
			return pixelFormat.GetGlobalCameraEnumValue();
		}
		set
		{
			pixelFormat.SetEnumValue(value);
		}
	}

	/// <summary>
	/// 触发源
	/// </summary>
	public int TriggerSource
	{
		get
		{
			return triggerSource.GetGlobalCameraEnumValue();
		}
		set
		{
			triggerSource.SetEnumValue(value);
		}
	}

	/// <summary>
	/// 触发延迟
	/// </summary>
	public double TriggerDelay
	{
		get
		{
			return triggerDelay.GetGlobalCameraDoubleValue();
		}
		set
		{
			triggerDelay.SetDoubleValue(value);
		}
	}

	/// <summary>
	/// 条件触发数量
	/// </summary>
	public double ConditionalTriggerNumber
	{
		get
		{
			return conditionalTriggerNumber.GetGlobalCameraDoubleValue();
		}
		set
		{
			conditionalTriggerNumber.SetDoubleValue(value);
		}
	}

	/// <summary>
	/// 条件触发延时
	/// </summary>
	public double ConditionalTriggerTimeOut
	{
		get
		{
			return conditionalTriggerTimeOut.GetGlobalCameraDoubleValue();
		}
		set
		{
			conditionalTriggerTimeOut.SetDoubleValue(value);
		}
	}

	/// <summary>
	/// 增益
	/// </summary>
	public double Gain
	{
		get
		{
			return gain.GetGlobalCameraDoubleValue();
		}
		set
		{
			gain.SetDoubleValue(value);
		}
	}

	/// <summary>
	/// Gamma 使能
	/// </summary>
	public bool GammaEnable
	{
		get
		{
			return gammaEnable.GetBoolValue();
		}
		set
		{
			gammaEnable.SetBoolValue(value);
		}
	}

	/// <summary>
	/// Gamma 选择器
	/// </summary>
	public GammaSelectorEnum GammaSelector
	{
		get
		{
			return (GammaSelectorEnum)gammaSelector.GetEnumValue();
		}
		set
		{
			gammaSelector.SetEnumValue((int)value);
		}
	}

	/// <summary>
	/// 相机类型
	/// </summary>
	public CameraMoldEnum CameraMold
	{
		get
		{
			return (CameraMoldEnum)cameraMold.GetEnumValue();
		}
		set
		{
			cameraMold.SetEnumValue((int)value);
		}
	}

	/// <summary>
	/// 电平类型
	/// </summary>
	public ElectricalLevelEnum ElectricalLevel
	{
		get
		{
			return (ElectricalLevelEnum)electricalLevel.GetEnumValue();
		}
		set
		{
			electricalLevel.SetEnumValue((int)value);
		}
	}

	/// <summary>
	/// 获取相机信息列表：服务端按「相机名(序列号)」逐行回填，行尾带 $$$$Close 的表示已占用。
	/// </summary>
	public CameraInfoList GetCameraInfoList()
	{
		CameraInfoList result = new CameraInfoList
		{
			astCameraInfo = new CameraInformation[256]
		};
		string text = "";
		byte[] data = null;
		int binaryData = ServerSDKManager.serverSDKManager.mModuleManager.GetBinaryData(ModuleID, cameraInfoList.Name, ref data, 60000u);
		if (binaryData != 0)
		{
			throw new SevCoreException(binaryData);
		}
		text = StringUtil.UTF8GetString(data);
		string[] array = text.Split('\r');
		for (int i = 0; i < array.Length && i < 256; i++)
		{
			if (!array[i].Contains("$$$$Close"))
			{
				int num = array[i].IndexOf('(');
				int num2 = array[i].LastIndexOf(')');
				if (num < 0 || num2 < 0)
				{
					return result;
				}
				string strCameraName = array[i].Substring(0, num);
				string strCameraSN = array[i].Substring(num + 1, num2 - num - 1);
				result.astCameraInfo[result.nNum].strCameraName = strCameraName;
				result.astCameraInfo[result.nNum].strCameraSN = strCameraSN;
				result.nNum++;
			}
		}
		return result;
	}

	/// <summary>
	/// 获取选择相机 SN
	/// </summary>
	public string GetChosenCameraSN()
	{
		return getChosenCameraSN.GetStringValue();
	}

	/// <summary>
	/// 设置选择相机 SN
	/// </summary>
	public void SetChosenCameraSN(string value)
	{
		setChosenCameraSN.SetStringValue(value);
	}

	public SevGlobalCameraParam(uint moduleID)
		: base(moduleID)
	{
		width = new SevGlobalCameraParamItem(this, "Width", 999999999.0, 1.0);
		height = new SevGlobalCameraParamItem(this, "Height", 999999999.0, 1.0);
		exposureTime = new SevGlobalCameraParamItem(this, "ExposureTime", 999999999.0);
		pixelFormat = new SevGlobalCameraParamItem(this, "PixelFormat", 999999999.0);
		triggerSource = new SevGlobalCameraParamItem(this, "TriggerSource", 999999999.0);
		triggerDelay = new SevGlobalCameraParamItem(this, "TriggerDelay", 999999999.0);
		conditionalTriggerNumber = new SevGlobalCameraParamItem(this, "ConditionalTriggerNumber", 10000.0);
		conditionalTriggerTimeOut = new SevGlobalCameraParamItem(this, "ConditionalTriggerTimeOut", 10000.0);
		gain = new SevGlobalCameraParamItem(this, "Gain", 999999999.0);
		gammaEnable = new SdkParamItem(this, "GammaEnable");
		gammaSelector = new SdkParamItem(this, "GammaSelector");
		cameraMold = new SdkParamItem(this, "CameraMold");
		electricalLevel = new SdkParamItem(this, "IOEnableElectricalLevel");
		cameraInfoList = new SdkParamItem(this, "CameraName");
		getChosenCameraSN = new SdkParamItem(this, "SerialNumber");
		setChosenCameraSN = new SdkParamItem(this, "CameraName");
	}
}
