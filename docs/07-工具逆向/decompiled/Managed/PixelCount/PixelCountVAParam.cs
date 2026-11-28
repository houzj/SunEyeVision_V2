using System;
using System.Collections.Generic;
using VM.PlatformSDKCS;

namespace IMVSPixelCountModuVACs;

/// <summary>
/// @~chinese 像素统计参数 @~english Pixel Count Param
/// </summary>
public class PixelCountVAParam : CModuleParamBase
{
	private InputItem inputImage;

	private ParamItem countLimitEnable;

	private ParamItem countLimitLow;

	private ParamItem countLimitHigh;

	private ParamItem ratioLimitEnable;

	private ParamItem ratioLimitLow;

	private ParamItem ratioLimitHigh;

	private Dictionary<string, ParamItem> dynamicParams;

	public ImageBaseData InputImage
	{
		set
		{
			inputImage.SetInputValue(value);
		}
	}

	/// <summary>
	/// @~chinese ROI管理器 @~english ROI Manager
	/// </summary>
	public PixelCountVARoiManager ModuRoiManager { get; internal set; }

	/// <summary>
	/// @~chinese 数量判断 @~english Quantity Check
	/// </summary>
	public bool CountLimitEnable
	{
		get
		{
			return countLimitEnable.GetBoolValue();
		}
		set
		{
			countLimitEnable.SetBoolValue(value);
		}
	}

	/// <summary>
	/// @~chinese 数量范围，范围：[0,999999999] @~english Quantity Range, Range:[0,999999999]
	/// </summary>
	public int CountLimitLow
	{
		get
		{
			return countLimitLow.GetIntValue();
		}
		set
		{
			countLimitLow.SetIntValue(value);
		}
	}

	/// <summary>
	/// @~chinese 数量范围，范围：[0,999999999] @~english Quantity Range, Range:[0,999999999]
	/// </summary>
	public int CountLimitHigh
	{
		get
		{
			return countLimitHigh.GetIntValue();
		}
		set
		{
			countLimitHigh.SetIntValue(value);
		}
	}

	/// <summary>
	/// @~chinese 比率判断 @~english Ratio Check
	/// </summary>
	public bool RatioLimitEnable
	{
		get
		{
			return ratioLimitEnable.GetBoolValue();
		}
		set
		{
			ratioLimitEnable.SetBoolValue(value);
		}
	}

	/// <summary>
	/// @~chinese 比率范围，范围：[0,1] @~english Ratio Range, Range:[0,1]
	/// </summary>
	public double RatioLimitLow
	{
		get
		{
			return ratioLimitLow.GetDoubleValue();
		}
		set
		{
			ratioLimitLow.SetDoubleValue(value);
		}
	}

	/// <summary>
	/// @~chinese 比率范围，范围：[0,1] @~english Ratio Range, Range:[0,1]
	/// </summary>
	public double RatioLimitHigh
	{
		get
		{
			return ratioLimitHigh.GetDoubleValue();
		}
		set
		{
			ratioLimitHigh.SetDoubleValue(value);
		}
	}

	/// <summary>
	/// CH: 动态参数集合 | EN: Dynamic Parameters Set
	/// </summary>
	private Dictionary<string, ParamItem> DynamicParams
	{
		get
		{
			int num = -536870657;
			string strValue = "";
			num = ServerSDKAPI.IMVS_GetParamValue(CVmObjectBase.mhandle, ModuleID, "DynamicParams", ref strValue);
			if (num != 0)
			{
				throw new VmException(num);
			}
			dynamicParams.Clear();
			if (!string.IsNullOrEmpty(strValue))
			{
				string[] array = strValue.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					if (!string.IsNullOrEmpty(text))
					{
						dynamicParams["max_Threshold_" + text] = new ParamItem(this, "max_Threshold_" + text, 255.0);
						dynamicParams["min_Threshold_" + text] = new ParamItem(this, "min_Threshold_" + text, 255.0);
					}
				}
			}
			return dynamicParams;
		}
	}

	/// @cond
	/// <summary>
	/// @~chinese 构造函数 @~english Constructor
	/// </summary>
	public PixelCountVAParam(uint moduleID)
		: base(moduleID)
	{
		inputImage = new InputItem(this, InputItem.InputType.INPUT_TYPE_IMAGE, new string[4] { "InImage", "InImageWidth", "InImageHeight", "InImagePixelFormat" });
		ModuRoiManager = new PixelCountVARoiManager(this, "RoiType", "Full Box SectorRing Sector");
		countLimitEnable = new ParamItem(this, "CountLimitEnable");
		countLimitLow = new ParamItem(this, "CountLimitLow", 999999999.0);
		countLimitHigh = new ParamItem(this, "CountLimitHigh", 999999999.0);
		ratioLimitEnable = new ParamItem(this, "RatioLimitEnable");
		ratioLimitLow = new ParamItem(this, "RatioLimitLow", 1.0);
		ratioLimitHigh = new ParamItem(this, "RatioLimitHigh", 1.0);
		dynamicParams = new Dictionary<string, ParamItem>();
	}

	/// @cond
	/// <summary> 
	/// CH: 获取阈值范围动态参数项数量  | EN: Get The Number Of Threshold Range Dynamic Parameter Items
	/// </summary>
	private uint GetThresholdRangeItemNum()
	{
		return (uint)(dynamicParams.Count / 2);
	}

	public ThresholdRangeItemParam GetThresholdRangeItemParam(string strName)
	{
		if (string.IsNullOrEmpty(strName))
		{
			throw new VmException(-536870902);
		}
		_ = DynamicParams;
		if (dynamicParams.ContainsKey("max_Threshold_" + strName))
		{
			return new ThresholdRangeItemParam(dynamicParams["max_Threshold_" + strName], dynamicParams["min_Threshold_" + strName]);
		}
		return null;
	}
}
