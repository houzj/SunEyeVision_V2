using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Hik.Util;
using Hik.Xml;
using VM.Core;
using VM.PlatformSDKCS;
using VMControls.BaseInterface;
using VMControls.Interface;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: AssemblyTitle("ImageSourceModuleCs")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("ImageSourceModuleCs")]
[assembly: AssemblyCopyright("Copyright ©  2020")]
[assembly: AssemblyTrademark("")]
[assembly: ComVisible(false)]
[assembly: Guid("6a235094-c877-4368-b38a-3b4e05e22804")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.6.1", FrameworkDisplayName = ".NET Framework 4.6.1")]
[assembly: AssemblyVersion("1.0.0.0")]
namespace ImageSourceModuleCs;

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
/// \addtogroup 图像源
/// @{
/// <summary>
/// @~chinese 图像源结果 @~english Image Source Result
/// </summary>
public class ImageSourceResult : CModuleResultBase
{
	/// @endcond
	/// <summary>
	/// @~chinese 图像 @~english ImageData
	/// </summary>
	public ImageBaseData ImageData { get; internal set; }

	/// <summary>
	/// @~chinese 灰度图像 @~english Mono8 Image
	/// </summary>
	public ImageBaseData ImageDataMono8 { get; internal set; }

	/// <summary>
	/// @~chinese 当前图像路径 @~english Current Image Path
	/// </summary>
	public string CurImagePath { get; internal set; }

	/// <summary>
	/// @~chinese 当前图像名称 @~english Current Image Name
	/// </summary>
	public string CurImageName { get; internal set; }

	/// <summary>
	/// @~chinese 帧号 @~english FrameNum
	/// </summary>
	public int FrameNum { get; internal set; }

	/// <summary>
	/// @~chinese 丢帧数 @~english LostFrameCount
	/// </summary>
	public int LostFrameCount { get; internal set; }

	/// <summary>
	/// @~chinese 丢包数 @~english Lost Packet Count
	/// </summary>
	public int LostPacketCount { get; internal set; }

	/// <summary>
	/// @~chinese 相机获取失败次数 @~english Times of getting cameras failed.
	/// </summary>
	public int GetCameraFailCount { get; internal set; }

	/// <summary>
	/// @~chinese SN码 @~english SN code
	/// </summary>
	public int SNCode { get; internal set; }

	/// @cond
	/// <summary>
	/// @~chinese 构造函数 @~english Constructor
	/// </summary>
	public ImageSourceResult()
	{
		ImageData = new ImageBaseData();
		ImageDataMono8 = new ImageBaseData();
		CurImagePath = "";
		CurImageName = "";
		FrameNum = 0;
		LostFrameCount = 0;
		LostPacketCount = 0;
		GetCameraFailCount = 0;
		SNCode = 0;
	}
}
/// \addtogroup 图像源
/// @{
/// <summary>
/// @~chinese 图像源工具 @~english Image Source Tool
/// </summary>
public class ImageSourceModuleTool : VmModule, IImageSourceNode
{
	/// @endcond
	private CModuleResultBase _result;

	/// <summary>
	/// @~chinese 模块结果对象 @~english Module Result Object
	/// </summary>
	public ImageSourceResult ModuResult
	{
		get
		{
			_result = new ImageSourceResult();
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX? iMVS_MODULE_RESULT_INFO_LIST_EX = ServerSDKManager.serverSDKManager.mModuleManager.QueryModuleOneResult(ID);
			if (iMVS_MODULE_RESULT_INFO_LIST_EX.HasValue)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX stModuleResult = iMVS_MODULE_RESULT_INFO_LIST_EX.Value;
				ServerSDKManager.serverSDKManager.mModuleResultManager.SetModuleResult(ref stModuleResult, ref _result, ModuResultMemType);
			}
			return (ImageSourceResult)_result;
		}
	}

	/// <summary>
	/// @~chinese 模块参数对象 @~english Module Param Object
	/// </summary>
	public ImageSourceParam ModuParams { get; set; }

	/// @cond
	public override bool IsContainsModel => true;

	public event EventHandler ModelChanged;

	/// @cond
	public ImageSourceModuleTool()
	{
		ModuParams = new ImageSourceParam(ID);
	}

	public ImageSourceModuleTool(object param)
		: base(param, "ImageSourceModule")
	{
		ModuParams = new ImageSourceParam(ID);
	}

	public ImageSourceModuleTool(ISubjectModel proxyModule)
		: base(proxyModule)
	{
		ModuParams = new ImageSourceParam(ID);
	}

	/// <summary>
	/// @~chinese 模块自执行 @~english Module Self Run
	/// </summary>
	public new void Run()
	{
		ServerSDKManager.serverSDKManager.mModuleManager.SyncSelfRun(ID);
	}

	public override byte[] GetModel()
	{
		ImageSelectParam imageSelectParam = new ImageSelectParam();
		try
		{
			string autoPlay = ((IUserStringData)Params)["AutoPlay"];
			string selectedPath = ((IUserStringData)Params)["GetAllExecutePic"];
			imageSelectParam.SelectedPath = selectedPath;
			imageSelectParam.AutoPlay = autoPlay;
			imageSelectParam.ModelData = ((IUserBytesData)Params)["GetModelData"];
		}
		catch
		{
		}
		return ByteUtil.GetBytes(imageSelectParam.ToXmlStringWithHead());
	}

	public override void ImportModel(object model)
	{
		((IUserStringData)Params)["DelAllExecutePic"] = "";
		ImageSelectParam imageSelectParam = new ImageSelectParam();
		try
		{
			imageSelectParam.loadXml((byte[])model);
			if (imageSelectParam.ModelData == null)
			{
				((IUserStringData)Params)["DeleteModel"] = "";
				return;
			}
			if (!string.IsNullOrEmpty(imageSelectParam.AutoPlay))
			{
				((IUserStringData)Params)["AutoPlay"] = imageSelectParam.AutoPlay;
			}
			((IUserBytesData)Params)["SetModelData"] = imageSelectParam.ModelData;
			string[] array = imageSelectParam.SelectedPath?.Split('|');
			if (array != null)
			{
				string[] array2 = array;
				foreach (string value in array2)
				{
					if (!string.IsNullOrEmpty(value))
					{
						((IUserStringData)Params)["SelectExecutePic"] = value;
					}
				}
			}
			OnModelChanged();
		}
		catch
		{
		}
	}

	public void OnModelChanged()
	{
		if (ModelChanged != null)
		{
			ModelChanged(this, new EventArgs());
		}
	}

	public override void ReFlashReadyState()
	{
		List<VmIO> source = ((IEnumerable<VmIO>)Inputs).ToList();
		IsReady = source.FirstOrDefault((VmIO p) => p != null && !p.IsReady) != null || CheckItemParamReady();
	}

	public bool CheckItemParamReady()
	{
		byte[] array = UserData["CheckItemParamReady"];
		if (array != null)
		{
			string text = VM.PlatformSDKCS.StringUtil.UTF8GetString(array);
			if (text == "true")
			{
				return true;
			}
			if (text == "false")
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// 设置参数值
	/// </summary>
	private void SetParamValue(string strParam, string strPath)
	{
		ServerSDKManager.serverSDKManager.mModuleManager.SetParamValueForImageSource(ID, strParam, strPath);
	}

	public void SetImagePath(string strPath)
	{
		ImvsSdkDefine.IMVS_PF_INPUT_IMAGE_INFO imageData = new ImvsSdkDefine.IMVS_PF_INPUT_IMAGE_INFO
		{
			nDataType = 1,
			nModuleID = ID,
			strImagePath = strPath
		};
		ServerSDKManager.serverSDKManager.mModuleManager.SetImageData(imageData);
	}

	public void SetImageData(ImageBaseData stImgData, bool bIsWaitCopy = true)
	{
		if (stImgData == null || (17301505 == stImgData.Pixelformat && stImgData.DataLen < (uint)stImgData.Width * stImgData.Height) || ((35127316 == stImgData.Pixelformat || 35127329 == stImgData.Pixelformat) && stImgData.DataLen < (uint)stImgData.Width * stImgData.Height * 3))
		{
			throw new VmException(-536870911);
		}
		ImvsSdkDefine.IMVS_PF_INPUT_IMAGE_INFO imageData = default;
		imageData.nDataType = 0;
		imageData.nModuleID = ID;
		imageData.stImageDataInfo.iHeight = stImgData.Height;
		imageData.stImageDataInfo.iImgDataLen = (int)stImgData.DataLen;
		imageData.stImageDataInfo.iImgFormat = stImgData.Pixelformat;
		imageData.stImageDataInfo.iWidth = stImgData.Width;
		imageData.nIsP2PSend = 0;
		imageData.nIsWaitCopy = Convert.ToInt32(bIsWaitCopy);
		imageData.stImageDataInfo.pImgData = stImgData.ImageDataPtr;
		ServerSDKManager.serverSDKManager.mModuleManager.SetImageData(imageData);
		imageData.stImageDataInfo.pImgData = IntPtr.Zero;
	}

	public void SetImageDataP2P(ImageBaseData stImgData, bool bIsWaitCopy = true)
	{
		if (stImgData == null || (17301505 == stImgData.Pixelformat && stImgData.DataLen < stImgData.Width * stImgData.Height) || ((35127316 == stImgData.Pixelformat || 35127329 == stImgData.Pixelformat) && stImgData.DataLen < stImgData.Width * stImgData.Height * 3))
		{
			throw new VmException(-536870911);
		}
		ImvsSdkDefine.IMVS_PF_INPUT_IMAGE_INFO imageData = default;
		imageData.nDataType = 0;
		imageData.nModuleID = ID;
		imageData.stImageDataInfo.iHeight = stImgData.Height;
		imageData.stImageDataInfo.iImgDataLen = (int)stImgData.DataLen;
		imageData.stImageDataInfo.iImgFormat = stImgData.Pixelformat;
		imageData.stImageDataInfo.iWidth = stImgData.Width;
		imageData.nIsP2PSend = 1;
		imageData.nIsWaitCopy = Convert.ToInt32(bIsWaitCopy);
		imageData.stImageDataInfo.pImgData = stImgData.ImageDataPtr;
		ServerSDKManager.serverSDKManager.mModuleManager.SetImageData(imageData);
		imageData.stImageDataInfo.pImgData = IntPtr.Zero;
	}

	/// <summary>
	/// 通过路径添加图像
	/// @~english Add image by path
	/// </summary>
	/// <param name="strPath">图像路径</param>
	public void AddInputImageByPath(string strPath)
	{
		string strParam = "AddImageCheck";
		SetParamValue(strParam, strPath);
	}

	/// <summary>
	/// 通过路径删除图像
	/// @~english Delete image by path
	/// </summary>
	/// <param name="strPath">图像路径</param>
	public void DeleteInputImageByPath(string strPath)
	{
		string strParam = "DeleteImage";
		SetParamValue(strParam, strPath);
	}

	/// <summary>
	/// 清空所有输入图像
	/// @~english Clear all image
	/// </summary>
	public void ClearAllInputImage()
	{
		string strParamName = "ClearImage";
		string strParamValue = "";
		ServerSDKManager.serverSDKManager.mModuleManager.SetParamValue(ID, strParamName, strParamValue, bThrowException: true);
	}
}
/// @cond
public class ImageSelectParam : BaseNode
{
	public string SelectedPath;

	public string AutoPlay;

	public byte[] ModelData;
}
