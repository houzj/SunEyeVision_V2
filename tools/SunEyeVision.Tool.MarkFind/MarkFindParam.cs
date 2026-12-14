using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.MarkFind;

/// <summary>
/// 图形定位参数对象（原厂 Location/IMVSMarkFindModu 的 <c>MarkFindParams : CModuParamsBase</c>，
/// IVmMarkFind.h:104-446）。
///
/// 原件另有 <c>MarkFindRoiManager</c>（IVmMarkFind.h:87-100：SetRoiRectangle / SetBlindPolygonString / SetMaskImage），
/// 对应原厂 AlgorithmTab.xml 的 <c>ROISelecter Name="RoiType" ... ROISelection=Box Polygon</c>。
/// 本类承载 ROI 管理器；其余运行参数由包内 IMVSMarkFindModuAlgorithm.xml（47 项）提供默认值，
/// Module 运行期从 <c>Params</c> 按键读取（键名逐字照搬，不改）。
/// </summary>
public class MarkFindParam : CModuleParamBase
{
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public MarkFindParam(uint moduleId)
		: base(moduleId)
	{
		// 原厂 RoiType 支持 Box + Polygon（AlgorithmTab.xml ROISelection="Box Polygon"）。
		RoiManager = new RoiManager(this, "RoiType", "Box Polygon");
	}

	/// <summary>写「外部屏蔽区为空」默认头 [0][0]（无屏蔽区），与同族匹配工具口径一致。</summary>
	public void EnsureEmptyExternRoi()
	{
		IntPtr buffer = Marshal.AllocHGlobal(RoiHeaderLength);
		try
		{
			Marshal.WriteByte(buffer, 0, 0);
			Marshal.WriteByte(buffer, 1, 0);
			SetBinaryData("ExternRoiType", buffer, RoiHeaderLength);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}
}
