using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.SourceCommon.UtilSpace;
using SunEyeVision.SourceModel.Model;
using SunEyeVision.SourceCommon.PlatformSDKCS;
using SunEyeVision.SourceContracts;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.Tool.ImageSource.Native;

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
			string text = SunEyeVision.SourceCommon.PlatformSDKCS.StringUtil.UTF8GetString(array);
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
