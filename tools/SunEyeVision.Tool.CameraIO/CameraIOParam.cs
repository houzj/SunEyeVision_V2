using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.CameraIO;

/// <summary>
/// 相机IO通信参数对象（原厂 CameraIOModuleCs.CameraIOParam : CModuleParamBase，
/// CameraIOModuleCs.decompiled.cs:110-260）。
///
/// 原厂构造只建立 5 个 ParamItem：CameraType、DurationTimeEnable、
/// IODurationTime（max=10000,min=1）、IOEnableElectricalLevel、IOOutType
/// （CameraIOModuleCs.decompiled.cs:251-259）；CameraID 只由参数页/Algorithm.xml 提供，
/// 不在这里建 ParamItem，保持原厂行为。
/// </summary>
public class CameraIOParam : CModuleParamBase
{
	public CameraIOParam(uint moduleId)
		: base(moduleId)
	{
		new ParamItem(this, CameraIOLogic.CameraTypeKey);
		new ParamItem(this, CameraIOLogic.DurationTimeEnableKey);
		new ParamItem(this, CameraIOLogic.IODurationTimeKey, 10000.0, 1.0);
		new ParamItem(this, CameraIOLogic.IOEnableElectricalLevelKey);
		new ParamItem(this, CameraIOLogic.IOOutTypeKey);
	}
}
