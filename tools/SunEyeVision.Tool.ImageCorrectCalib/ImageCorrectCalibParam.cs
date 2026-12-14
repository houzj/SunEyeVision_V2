using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageCorrectCalib;

/// <summary>
/// 畸变校正参数对象（原厂 ImageProcessing/IMVSImageCorrectCalibModu 的
/// <c>ImageCorrectCalibParams : CModuParamsBase</c>，IVmImageCorrectCalib.h:38-67）。
///
/// 原件只声明运行期可读写两项：
///   CalibPath（标定文件路径，IVmImageCorrectCalib.h:53-58 / AlgorithmTab.xml OpenFileForCalibDialog）；
///   CorrectModel（校正模式枚举，IVmImageCorrectCalib.h:60-65 / Algorithm.xml:3-6 默认 1）。
/// 输入图像 / RefreshSignal 是当次执行端口（IVmImageCorrectCalib.h:47-51），由 Module 从端口读取，不入本类。
/// 运行期字符串参数统一从 <c>Params</c> 读取，本类用 ParamItem 提供强类型存取，与反编译
/// ImageCorrectModuParams.cs:60-65 的构造口径一致。
/// </summary>
public class ImageCorrectCalibParam : CModuleParamBase
{
	private readonly ParamItem _calibPath;

	private readonly ParamItem _correctModel;

	public ImageCorrectCalibParam(uint moduleId)
		: base(moduleId)
	{
		// 键名逐字对齐原厂声明：AlgorithmTab.xml Name="CalibPath" / "CorrectModel"。
		_calibPath = new ParamItem(this, "CalibPath");
		_correctModel = new ParamItem(this, "CorrectModel");
	}

	/// <summary>标定文件路径（IVmImageCorrectCalib.h:53-58）。</summary>
	public string CalibPath
	{
		get { return _calibPath.GetStringValue(); }
		set { _calibPath.SetStringValue(value ?? string.Empty); }
	}

	/// <summary>校正模式（IVmImageCorrectCalib.h:60-65），默认 Linear=1（Algorithm.xml:4）。</summary>
	public CorrectModelEnum CorrectModel
	{
		get { return (CorrectModelEnum)_correctModel.GetEnumValue(); }
		set { _correctModel.SetEnumValue((int)value); }
	}
}
