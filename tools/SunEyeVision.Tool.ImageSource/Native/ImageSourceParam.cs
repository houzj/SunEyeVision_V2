using System.Collections.Generic;
using SunEyeVision.SourceModel.Model;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageSource.Native;

/// \addtogroup 图像源
/// @{
/// <summary>
/// @~chinese 图像源参数 @~english Image Source Param
/// </summary>
public class ImageSourceParam : CModuleParamBase
{
	/// <summary>
	/// @~chinese 图像源 @~english Image Source
	/// </summary>
	public enum ImageSourceTypeEnum
	{
		/// <summary>
		/// @~chinese 本地图像 @~english Local Image
		/// </summary>
		LocalImage = 1,
		/// <summary>
		/// @~chinese 相机 @~english Camera
		/// </summary>
		Camera,
		/// <summary>
		/// @~chinese SDK @~english SDK
		/// </summary>
		SDK
	}

	/// <summary>
	/// @~chinese 像素格式 @~english Pixel Format
	/// </summary>
	public enum PixelFormatEnum
	{
		/// <summary>
		/// @~chinese MONO8 @~english MONO8
		/// </summary>
		MONO8 = 1,
		/// <summary>
		/// @~chinese RGB24 @~english RGB24
		/// </summary>
		RGB24
	}

	private InputItem triggerString;

	private InputItem triggerFilter;

	private InputItem exposureTimeInput;

	private InputItem gainInput;

	private InputItem clearTriggerValue;

	private ParamItem imageSourceType;

	private ParamItem pixelFormat;

	private ParamItem interval;

	private ParamItem solSaveImageData;

	private ParamItem showImageName;

	private ParamItem initialSN;

	private ParamItem pathCache;

	private ParamItem outMono8;

	private ParamItem stitchEnable;

	private ParamItem stitchStartHeight;

	private ParamItem stitchHeight;

	private ParamItem clearTrigger;

	private ParamItem autoPlay;

	private ParamItem autoStop;

	private ParamItem triggerStringEnable;

	private ParamItem isSubscribeFolderMode;

	private ParamItem subscribeFolderPath;

	private ParamItem refreshImage;

	private ParamItem triggerProcessRun;

	private ParamItem cameraID;

	public List<string> TriggerString
	{
		set
		{
			triggerString.SetInputValue(value);
		}
	}

	public List<string> TriggerFilter
	{
		set
		{
			triggerFilter.SetInputValue(value);
		}
	}

	public List<float> ExposureTimeInput
	{
		set
		{
			exposureTimeInput.SetInputValue(value);
		}
	}

	public List<float> GainInput
	{
		set
		{
			gainInput.SetInputValue(value);
		}
	}

	public List<int> ClearTriggerValue
	{
		set
		{
			clearTriggerValue.SetInputValue(value);
		}
	}

	/// <summary>
	/// @~chinese 图像源 @~english Image Source
	/// </summary>
	public ImageSourceTypeEnum ImageSourceType
	{
		get
		{
			return (ImageSourceTypeEnum)imageSourceType.GetEnumValue();
		}
		set
		{
			imageSourceType.SetEnumValue((int)value);
		}
	}

	/// <summary>
	/// @~chinese 像素格式 @~english Pixel Format
	/// </summary>
	public PixelFormatEnum PixelFormat
	{
		get
		{
			return (PixelFormatEnum)pixelFormat.GetEnumValue();
		}
		set
		{
			pixelFormat.SetEnumValue((int)value);
		}
	}

	/// <summary>
	/// @~chinese 取图间隔，范围：[0,1000] @~english Acquisition Rate, Range:[0,1000]
	/// </summary>
	public int Interval
	{
		get
		{
			return interval.GetIntValue();
		}
		set
		{
			interval.SetIntValue(value);
		}
	}

	/// <summary>
	/// @~chinese 方案存图 @~english Save Image
	/// </summary>
	public bool SolSaveImageData
	{
		get
		{
			return solSaveImageData.GetBoolValue();
		}
		set
		{
			solSaveImageData.SetBoolValue(value);
		}
	}

	/// <summary>
	/// @~chinese 显示图像名称 @~english Show Image Name
	/// </summary>
	public bool ShowImageName
	{
		get
		{
			return showImageName.GetBoolValue();
		}
		set
		{
			showImageName.SetBoolValue(value);
		}
	}

	/// <summary>
	/// @~chinese SN初始值，范围：[0,100000] @~english Initial SN, Range:[0,100000]
	/// </summary>
	public int InitialSN
	{
		get
		{
			return initialSN.GetIntValue();
		}
		set
		{
			initialSN.SetIntValue(value);
		}
	}

	/// <summary>
	/// @~chinese 图片缓存，范围：[0,5] @~english PathCache, Range:[0,5]
	/// </summary>
	public int PathCache
	{
		get
		{
			return pathCache.GetIntValue();
		}
		set
		{
			pathCache.SetIntValue(value);
		}
	}

	/// <summary>
	/// @~chinese 输出Mono8 @~english Output Mono8
	/// </summary>
	public bool OutMono8
	{
		get
		{
			return outMono8.GetBoolValue();
		}
		set
		{
			outMono8.SetBoolValue(value);
		}
	}

	/// <summary>
	/// @~chinese 拼接使能 @~english Stitch Enable
	/// </summary>
	public bool StitchEnable
	{
		get
		{
			return stitchEnable.GetBoolValue();
		}
		set
		{
			stitchEnable.SetBoolValue(value);
		}
	}

	/// <summary>
	/// @~chinese 起始高度，范围：[0,20000] @~english Start Height, Range:[0,20000]
	/// </summary>
	public int StitchStartHeight
	{
		get
		{
			return stitchStartHeight.GetIntValue();
		}
		set
		{
			stitchStartHeight.SetIntValue(value);
		}
	}

	/// <summary>
	/// @~chinese 拼接高度，范围：[0,20000] @~english Stitch Height, Range:[0,20000]
	/// </summary>
	public int StitchHeight
	{
		get
		{
			return stitchHeight.GetIntValue();
		}
		set
		{
			stitchHeight.SetIntValue(value);
		}
	}

	/// <summary>
	/// @~chinese 触发清空 @~english Trigger Clear
	/// </summary>
	public bool ClearTrigger
	{
		get
		{
			return clearTrigger.GetBoolValue();
		}
		set
		{
			clearTrigger.SetBoolValue(value);
		}
	}

	/// <summary>
	/// @~chinese 自动切换 @~english Auto Switch
	/// </summary>
	public bool AutoPlay
	{
		get
		{
			return autoPlay.GetBoolValue();
		}
		set
		{
			autoPlay.SetBoolValue(value);
		}
	}

	/// <summary>
	/// @~chinese 最后一张停止 @~english The last one stops
	/// </summary>
	public bool AutoStop
	{
		get
		{
			return autoStop.GetBoolValue();
		}
		set
		{
			autoStop.SetBoolValue(value);
		}
	}

	/// <summary>
	/// @~chinese 字符触发过滤 @~english Character Trigger Filter
	/// </summary>
	public bool TriggerStringEnable
	{
		get
		{
			return triggerStringEnable.GetBoolValue();
		}
		set
		{
			triggerStringEnable.SetBoolValue(value);
		}
	}

	/// <summary>
	/// @~chinese 订阅文件夹 @~english Subscribe Folder
	/// </summary>
	public bool IsSubscribeFolderMode
	{
		get
		{
			return isSubscribeFolderMode.GetBoolValue();
		}
		set
		{
			isSubscribeFolderMode.SetBoolValue(value);
		}
	}

	/// <summary>
	/// @~chinese 图像路径 @~english Image Path
	/// </summary>
	public string SubscribeFolderPath
	{
		get
		{
			return subscribeFolderPath.GetStringValue();
		}
		set
		{
			subscribeFolderPath.SetStringValue(value);
		}
	}

	/// <summary>
	/// @~chinese 更新缩略图 @~english Refresh Image
	/// </summary>
	public bool RefreshImage
	{
		get
		{
			return refreshImage.GetBoolValue();
		}
		set
		{
			refreshImage.SetBoolValue(value);
		}
	}

	/// <summary>
	/// @~chinese 触发流程执行 @~english Trigger Process Run
	/// </summary>
	public bool TriggerProcessRun
	{
		get
		{
			return triggerProcessRun.GetBoolValue();
		}
		set
		{
			triggerProcessRun.SetBoolValue(value);
		}
	}

	/// @endcond
	/// <summary>
	/// @~chinese 关联相机 @~english Associated Camera
	/// </summary>
	public string CameraName
	{
		get
		{
			return IdToName(cameraID.GetIntValue());
		}
		set
		{
			cameraID.SetIntValue(NameToId(value));
		}
	}

	/// @cond
	/// <summary>
	/// @~chinese 构造函数 @~english Constructor
	/// </summary>
	public ImageSourceParam(uint moduleID)
		: base(moduleID)
	{
		triggerString = new InputItem(this, InputItem.InputType.INPUT_TYPE_STRING, new string[1] { "TriggerString" });
		triggerFilter = new InputItem(this, InputItem.InputType.INPUT_TYPE_STRING, new string[1] { "TriggerFilter" });
		exposureTimeInput = new InputItem(this, InputItem.InputType.INPUT_TYPE_FLOAT, new string[1] { "ExposureTimeInput" });
		gainInput = new InputItem(this, InputItem.InputType.INPUT_TYPE_FLOAT, new string[1] { "GainInput" });
		clearTriggerValue = new InputItem(this, InputItem.InputType.INPUT_TYPE_INT, new string[1] { "ClearTriggerValue" });
		imageSourceType = new ParamItem(this, "ImageSourceType");
		pixelFormat = new ParamItem(this, "PixelFormat");
		interval = new ParamItem(this, "Interval", 1000.0);
		solSaveImageData = new ParamItem(this, "SolSaveImageData");
		showImageName = new ParamItem(this, "ShowImageName");
		initialSN = new ParamItem(this, "InitialSN", 100000.0);
		pathCache = new ParamItem(this, "PathCache", 5.0);
		outMono8 = new ParamItem(this, "OutMono8");
		stitchEnable = new ParamItem(this, "StitchEnable");
		stitchStartHeight = new ParamItem(this, "StitchStartHeight", 20000.0);
		stitchHeight = new ParamItem(this, "StitchHeight", 20000.0);
		clearTrigger = new ParamItem(this, "ClearTrigger");
		autoPlay = new ParamItem(this, "AutoPlay");
		autoStop = new ParamItem(this, "AutoStop");
		triggerStringEnable = new ParamItem(this, "TriggerStringEnable");
		isSubscribeFolderMode = new ParamItem(this, "IsSubscribeFolderMode");
		subscribeFolderPath = new ParamItem(this, "SubscribeFolderPath");
		refreshImage = new ParamItem(this, "RefreshImage");
		triggerProcessRun = new ParamItem(this, "TriggerProcessRun");
		cameraID = new ParamItem(this, "CameraID", 10000.0);
	}

	/// @cond
	private int NameToId(string strCameraName)
	{
		ModuleInfoList allModuleList = VmSolution.Instance.GetAllModuleList();
		for (int i = 0; i < allModuleList.nNum; i++)
		{
			if (allModuleList.astModuleInfo[i].strModuleName == "GlobalCameraModule" && strCameraName == allModuleList.astModuleInfo[i].strDisplayName)
			{
				return (int)allModuleList.astModuleInfo[i].nModuleID;
			}
		}
		return -1;
	}

	private string IdToName(int nId)
	{
		ModuleInfoList allModuleList = VmSolution.Instance.GetAllModuleList();
		for (int i = 0; i < allModuleList.nNum; i++)
		{
			if (allModuleList.astModuleInfo[i].nModuleID == nId)
			{
				return allModuleList.astModuleInfo[i].strDisplayName;
			}
		}
		return "";
	}
}
