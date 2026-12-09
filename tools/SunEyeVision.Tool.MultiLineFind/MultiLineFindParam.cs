using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.MultiLineFind;

/// <summary>
/// 多直线查找参数对象（原厂 IMVSMultiLineFindModuCs 的 <c>MultiLineFindParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>new MultiLineFindRoiManager(this, "RoiType", "Full Box")</c>
/// （artifacts/decompile/Location-MultiLineFind/IMVSMultiLineFindModuCs.decompiled.cs:539），
/// 允许整幅图与矩形两种 ROI；参数页 FullScreenEnable=True
/// （modules/Location/IMVSMultiLineFindModu/IMVSMultiLineFindModuAlgorithmTab.xml:14-22）。
/// 其余 18 项算法参数由包内 IMVSMultiLineFindModuAlgorithm.xml 提供默认值，运行期统一从 <c>Params</c> 读取。
/// </summary>
public class MultiLineFindParam : CModuleParamBase
{
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public MultiLineFindParam(uint moduleId)
		: base(moduleId)
	{
		// 原厂 MultiLineFindParam 构造函数（decompiled.cs:539）。
		RoiManager = new RoiManager(this, "RoiType", "Full Box");
	}

	/// <summary>
	/// 写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>，其中 0 = <c>ROIType.Avoid</c>（无 ROI）。
	/// 原厂 AlgorithmTab 声明了 ExternROITypeGroup（IMVSMultiLineFindModuAlgorithmTab.xml:26-28）。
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
