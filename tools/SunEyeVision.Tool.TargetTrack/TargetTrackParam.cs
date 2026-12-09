using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.TargetTrack;

/// <summary>
/// 目标跟踪参数对象（原厂 IMVSTargetTrackModuCs 的 <c>TargetTrackParam : CModuleParamBase</c>）。
///
/// 原件构造（artifacts/decompile/Location-TargetTrack/IMVSTargetTrackModuCs/IMVSTargetTrackModuCs/TargetTrackParam.cs:258-276）：
///   · <c>new InputItem(this, INPUT_TYPE_IMAGE, "InImage"/"InImageWidth"/"InImageHeight"/"InImagePixelFormat")</c>（:261）；
///   · <c>new InputItem(this, INPUT_TYPE_BOX, "BoxCenterx"/"BoxCentery"/"BoxWidth"/"BoxHeight"/"BoxAngle")</c>（:262）；
///   · 13 项 ParamItem（:263-275），默认值与范围由包内 IMVSTargetTrackModuAlgorithm.xml 逐项给出，
///     运行期统一从 <c>Params</c> 读取，代码不重复声明默认值（同已交付 RectFind/Caliper 口径）。
///   · 原件没有为 InputROI（roicenterx/roicentery/roiwidth/roiheight/roiangle）建 InputItem——
///     该端口是框架级 ROI 继承通道（同 RectFind 的 roicenterx 族），执行期按端口存在性读取，不是幽灵端口。
///
/// 出厂默认值（IMVSTargetTrackModuAlgorithm.xml）：TrackSpeedX/TrackSpeedY=1（:19-26）、
/// FrameNum=0（:111-121）、TrackOverlap=30（:122-132），三组限值默认 False、Low=0、High=99999。
/// 注意 IMVSTargetTrackModuAlgorithmTab.xml:73/84 的 CurValue=0.30 与 Algorithm.xml 及手册（.tools/vm-manual.txt:8612-8614）
/// 冲突，本实现以 Algorithm.xml 的 1.00 为默认值，报告登记该冲突。
/// </summary>
public class TargetTrackParam : CModuleParamBase
{
	/// <summary>检测区域管理器（原厂参数页 ROISelecter Name="RoiType"，ROISelection=LineBox）。</summary>
	public RoiManager RoiManager { get; }

	public TargetTrackParam(uint moduleId)
		: base(moduleId)
	{
		// 原厂检测区只允许 0 度矩形（CTrackInitInput.TrackRect 对 Angle<>0 直接抛异常）；
		// RoiManager 的关键字表不含 "LineBox"，这里用 "Full Box" 让全新方案默认整幅图，
		// 与原生 CTrackInitInput.TrackRect==null 时按整幅图初始化一致（CTrackTool.cs:210-215）。
		RoiManager = new RoiManager(this, "RoiType", "Full Box");
	}
}
