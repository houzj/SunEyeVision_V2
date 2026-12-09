using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageCorrectManual;

/// <summary>
/// 图像矫正参数对象（原厂 ImageProcessing/IMVSImageCorrectManualModu 的
/// <c>ImageCorrectManualParam : CModuleParamBase</c>）。
///
/// 原件只声明两个运行参数：
///   WarpPara（曲张量，-25600..25500，IMVSImageCorrectManualModuAlgorithmTab.xml:15-25）；
///   ZoomPara（缩放量，-25600..25500，IMVSImageCorrectManualModuAlgorithmTab.xml:26-36）。
/// 默认值 0 由包内 IMVSImageCorrectManualModuAlgorithm.xml:7-14 提供，运行期统一从 <c>Params</c> 读取，
/// 代码里不重复写一套默认值。本工具无 ROI、无模板、无标定（Algorithm.xml:3-7 的 RoiType 被原厂注释掉）。
/// </summary>
public class ImageCorrectManualParam : CModuleParamBase
{
	private readonly ParamItem _warpPara;

	private readonly ParamItem _zoomPara;

	public ImageCorrectManualParam(uint moduleId)
		: base(moduleId)
	{
		// 范围与原厂构造一致（IMVSImageCorrectManualModuCs 反编译：new ParamItem(this, "WarpPara", 25500.0, -25600.0)）。
		_warpPara = new ParamItem(this, "WarpPara", 25500.0, -25600.0);
		_zoomPara = new ParamItem(this, "ZoomPara", 25500.0, -25600.0);
	}

	/// <summary>曲张量：大于 0 矫正桶形畸变，小于 0 矫正枕形畸变（帮助页 GUID-C98C44BE-…html:106-114）。</summary>
	public int WarpPara
	{
		get { return _warpPara.GetIntValue(); }
		set { _warpPara.SetIntValue(value); }
	}

	/// <summary>缩放量：大于 0 放大图像，小于 0 缩小图像（帮助页 GUID-C98C44BE-…html:120-125）。</summary>
	public int ZoomPara
	{
		get { return _zoomPara.GetIntValue(); }
		set { _zoomPara.SetIntValue(value); }
	}
}
