using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.HistTool;

/// <summary>
/// 直方图参数对象（原厂 IMVSHistToolModuCs 的 <c>HistToolParam : CModuleParamBase</c>）。
///
/// 原件构造（IMVSHistToolModuCs.dll:HistToolParam::.ctor(u4)，MVID ddb2baf9-a75c-4a6b-912c-caf3f51ab416）：
/// <c>inputImage = new InputItem(this, IMAGE, {"InImage","InImageWidth","InImageHeight","InImagePixelFormat"})</c>
/// 与 <c>new HistToolRoiManager(this, "RoiType", "Full Box SectorRing Polygon Sector")</c>；
/// 24 个判据 ParamItem 的值域为（数量 [0,999999999]、其余 [0,255]），默认值由包内
/// IMVSHistToolModuAlgorithm.xml 提供（Low=0、High=255、Count High=999999999、Enable=False）。
/// 参数页 ROI 形状为 Box/SectorRing/Polygon/Sector 且 FullScreenEnable=True
/// （IMVSHistToolModuAlgorithmTab.xml 的 ROISelecter Name="RoiType"），因此默认 ROI 写全屏头 [1][0]。
/// 本工具参数页没有屏蔽区条目（AlgorithmTab 无 ExternRoiType），不写屏蔽区默认值。
/// </summary>
public class HistToolParam : CModuleParamBase
{
	public RoiManager RoiManager { get; }

	public HistToolParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box SectorRing Polygon Sector");
	}

	/// <summary>
	/// 创建后钩子写入的默认 ROI：允许整幅图（含 "Full"）时写全屏头 <c>[1][0]</c>
	/// （RoiManager.WriteFullImageRoi），参数页显示为「全屏」选中。
	/// 不写这个 2 字节头，参数页形状控件会得到「参数不存在」并显示读取失败。
	/// </summary>
	public void EnsureDefaultRoi()
	{
		RoiManager.SetDefaultRoi();
	}
}
