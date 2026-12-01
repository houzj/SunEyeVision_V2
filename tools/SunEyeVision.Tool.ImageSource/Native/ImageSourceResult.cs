using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.Tool.ImageSource.Native;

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
