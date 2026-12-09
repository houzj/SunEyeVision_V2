using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.EllipseFind;

/// <summary>
/// 椭圆查找参数对象（原厂 IMVSEllipseFindModuCs 的 <c>EllipseFindParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>new EllipseFindRoiManager(this, "RoiType", "Full Box")</c>（EllipseFindParam.cs:224；
/// 托管反编译证据根：artifacts/decompile/Location-EllipseFind/IMVSEllipseFindModuCs/），
/// 允许整幅图与矩形两种 ROI；本类同口径。
/// 其余 9 项运行参数由包内 IMVSEllipseFindModuAlgorithm.xml 提供默认值，运行期统一从 <c>Params</c> 读取。
/// 屏蔽区参数为 <c>ExternRoiType</c>（AlgorithmTab 的 ExternROITypeGroup，IMVSEllipseFindModuAlgorithmTab.xml:27-29），
/// 未绘制时写 2 字节空头，否则参数页屏蔽区控件读取失败。
/// </summary>
public class EllipseFindParam : CModuleParamBase
{
	/// <summary>各 ROI 参数的二进制格式：[ROIType(:byte)][条目数(:byte)] + 各条目数据。</summary>
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public EllipseFindParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box");
	}

	/// <summary>
	/// 写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>，其中 0 = <c>ROIType.Avoid</c>（无 ROI）。
	/// 不写这个 2 字节头，参数页屏蔽区控件会得到「参数不存在」并显示读取失败（同 LineFindParam 口径）。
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
