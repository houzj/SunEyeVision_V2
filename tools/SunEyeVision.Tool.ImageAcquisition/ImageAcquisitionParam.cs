using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageAcquisition;

/// <summary>
/// 多图采集参数对象（原厂 Collection/ImageAcquisitionModule 的 ImageAcquisitionParams : CModuParamsBase）。
/// 参数名与取值照搬 IVmImageAcquisition.h:20-76 与 ImageAcquisitionModuleAlgorithm.xml：
///   ImageSourceType  LocalImage=0x1 / Camera=0x2（:23/:26，默认 2）
///   CameraID         关联相机（默认 -1）
///   Interval         取图间隔 [0,1000]（:52，AlgorithmTab 0，Algorithm.xml 1000）
///   ImageCount       取图数量 [3,8]（:59，默认 4）
///   ImageDir         本地图像文件夹（ImagePath，SetImageDirPath :76）
///   SolSaveImageData 方案是否随图保存（Algorithm.xml）
///   DelayAfterTriggerLight 触发光源后延时（Algorithm.xml）
/// 本类仅承载参数对象身份；默认值由声明包（Algorithm.xml / AlgorithmTab.xml）提供。
/// </summary>
public class ImageAcquisitionParam : CModuleParamBase
{
	public ImageAcquisitionParam(uint moduleId)
		: base(moduleId)
	{
	}
}

/// <summary>图像源类型，照搬 IVmImageAcquisition.h:20-28 ImageSourceTypeEnum。</summary>
public enum ImageSourceType
{
	LocalImage = 0x1,
	Camera = 0x2
}
