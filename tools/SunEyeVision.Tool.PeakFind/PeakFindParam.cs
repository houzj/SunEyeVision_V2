using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.PeakFind;

/// <summary>
/// 峰值查找参数对象（原厂 IMVSPeakFindModuCs 的 <c>PeakFindParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>new PeakFindRoiManager(this, "RoiType", "Full Box")</c>
/// （artifacts/decompile/Location-PeakFind/IMVSPeakFindModuCs.decompiled.cs:403），
/// 允许整幅图与矩形两种 ROI；参数页 FullScreenEnable=True
/// （modules/Location/IMVSPeakFindModu/IMVSPeakFindModuAlgorithmTab.xml:20-28）。
/// 其余 14 项算法参数由包内 IMVSPeakFindModuAlgorithm.xml 提供默认值，运行期统一从 <c>Params</c> 读取。
/// </summary>
public class PeakFindParam : CModuleParamBase
{
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public PeakFindParam(uint moduleId)
		: base(moduleId)
	{
		// 原厂 PeakFindParam 构造函数（decompiled.cs:403）。
		RoiManager = new RoiManager(this, "RoiType", "Full Box");
	}

	/// <summary>
	/// 写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>，其中 0 = <c>ROIType.Avoid</c>（无 ROI）。
	/// 原厂 AlgorithmTab 声明了 ExternROITypeGroup（IMVSPeakFindModuAlgorithmTab.xml:32-34），
	/// 与同族平行线查找的默认口径一致（PairLineParam.EnsureEmptyExternRoi）。
	/// </summary>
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
