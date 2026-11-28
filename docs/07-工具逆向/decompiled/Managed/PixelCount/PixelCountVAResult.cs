using System.Collections.Generic;
using VM.PlatformSDKCS;

namespace IMVSPixelCountModuVACs;

/// \addtogroup 像素统计
/// @{
/// <summary>
/// @~chinese 像素统计结果 @~english Pixel Count Result
/// </summary>
public class PixelCountVAResult : CModuleResultBase
{
	/// @endcond
	/// <summary>
	/// @~chinese 模块状态 @~english ModuStatus
	/// </summary>
	public int ModuStatus { get; internal set; }

	/// <summary>
	/// @~chinese 像素数量 @~english Count
	/// </summary>
	public List<int> Count { get; internal set; }

	/// <summary>
	/// @~chinese 比率 @~english Ratio
	/// </summary>
	public List<float> Ratio { get; internal set; }

	/// <summary>
	/// @~chinese 检测区域 @~english ROI
	/// </summary>
	public RectBox ROI { get; internal set; }

	/// <summary>
	/// @~chinese ROI圆弧 @~english ROIAnnulus
	/// </summary>
	public Annulus ROIAnnulus { get; internal set; }

	/// <summary>
	/// @~chinese 输出掩膜 @~english Output Mask
	/// </summary>
	public ImageBaseData OutputMask { get; internal set; }

	/// @cond
	/// <summary>
	/// @~chinese 构造函数 @~english Constructor
	/// </summary>
	public PixelCountVAResult()
	{
		ModuStatus = 0;
		Count = new List<int>();
		Ratio = new List<float>();
		ROI = new RectBox();
		ROIAnnulus = new Annulus();
		OutputMask = new ImageBaseData();
	}
}
