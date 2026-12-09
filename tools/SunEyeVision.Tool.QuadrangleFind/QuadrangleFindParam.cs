using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.QuadrangleFind;

/// <summary>
/// 四边形查找参数对象（原厂 IMVSQuadrangleFindModuCs 的 <c>QuadrangleFindParam : CModuleParamBase</c>）。
///
/// 原件构造（artifacts/decompile/Location-QuadrangleFind/IMVSQuadrangleFindModuCs/IMVSQuadrangleFindModuCs/QuadrangleFindParam.cs:1303-1366）：
///   · <c>new InputItem(this, INPUT_TYPE_IMAGE, "InImage"/"InImageWidth"/"InImageHeight"/"InImagePixelFormat")</c>（:1306）；
///   · <c>new QuadrangleFindRoiManager(this, "RoiType", "Full Box")</c>（:1307）——注意参数页实际选择器是
///     <c>ROISelecter_Fix Name="RoiType"</c> + <c>ROISelection=QuadraBox</c>（IMVSQuadrangleFindModuAlgorithmTab.xml:25-34），
///     即「4 个矩形检测区」；原件传 "Full Box" 只影响 RoiManager 的允许类型表，几何仍按 4 个矩形条目解析。
///   · 59 项 ParamItem（:1308-1365）：4 组各 10 项链参数 + 18 项判据参数；
///     默认值与范围由包内 IMVSQuadrangleFindModuAlgorithm.xml 逐项给出，运行期统一从 <c>Params</c> 读取，
///     代码里不再重复声明一套默认值（同已交付 Caliper/RectFind 口径）。
///   · 另有 1 项仅参数页存在的 <c>LineChoose</c>（Algorithm.xml:3-6 默认 0；AlgorithmTab.xml:1006-1248 为
///     <c>IsGenerate="False"</c> 的页签切换枚举，4 个取值只切换显示哪一组线参数）——它不参与计算，
///     本实现读入但不消费，属页签选择器。
///
/// 出厂默认值（IMVSQuadrangleFindModuAlgorithm.xml，逐线 4 组）：
///   RegionWidth=5(:7-10/51-54/95-98/139-142)、EdgePolarity=3(:11-14/55-58/99-102/143-146)、
///   RejectDist=5(:19-22/63-66/107-110/151-154)、FindMode=1(:23-26/67-70/111-114/155-158)、
///   FitFun=2(:27-30/71-74/115-118/159-162)、RejectNum=0(:31-34/75-78/119-122/163-166)、
///   EdgeThreshold=15(:35-38/79-82/123-126/167-170)、KernelSize=2(:39-42/83-86/127-130/171-174)、
///   InitType=2(:43-46/87-90/131-134/175-178)、CaliperNum=20(:47-50/91-94/135-138/179-182)；
///   判据默认全关：CentralPointXLimitEnable/CentralPointYLimitEnable=False(:183-198)、
///   AngleLimitFirst..FourthEnable=False(:207-246)，范围低/高 -99999/99999(:187-206) 与 -180/180(:211-254)。
///
/// ROI 默认值：原厂 QuadraBox 的出厂四框几何没有可取证来源（AlgorithmTab 的 Region0..Region3 只是
/// 订阅项，IMVSQuadrangleFindModuAlgorithmTab.xml:270-340；参数页选择 QuadraBox 时框架只写 [255,0] 默认标记，
/// framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/ROISelecter.cs:2159-2167），
/// 因此本实现不代填默认四框（不造假值）：未绘制/未继承时执行期显式报错，要求 4 个检测区。
/// </summary>
public class QuadrangleFindParam : CModuleParamBase
{
	/// <summary>检测区管理器（原厂 QuadrangleFindRoiManager，roiName="RoiType"）。</summary>
	public RoiManager RoiManager { get; }

	public QuadrangleFindParam(uint moduleId)
		: base(moduleId)
	{
		// 原厂 QuadrangleFindParam 构造函数（QuadrangleFindParam.cs:1307）：roiType="Full Box"。
		RoiManager = new RoiManager(this, "RoiType", "Full Box");
	}
}
