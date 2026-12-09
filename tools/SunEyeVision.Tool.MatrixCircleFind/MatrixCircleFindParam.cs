using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.MatrixCircleFind;

/// <summary>
/// 阵列圆查找参数对象（原厂 IMVSMatrixCircleFindModuCs 的 <c>MatrixCircleFindParam : CModuleParamBase</c>）。
///
/// 原件构造时的 ROI 管理器只有全屏一种允许类型：
/// <c>ModuRoiManager = new MatrixCircleFindRoiManager(this, "RoiType", "Full")</c>
/// （IMVSMatrixCircleFindModuCs 反编译 :653；<see cref="RoiManager"/> 按关键字映射类型，
/// "Full" → 仅 <c>ROI_TYPE_IMAGE</c>，RoiManager.cs:46-49）。
/// 参数页的「形状」区由声明包直接给出阵列圆选择器
/// （IMVSMatrixCircleFindModuAlgorithmTab.xml:14-21，<c>ROISelecter RoiType / ROISelection=MatrixCircle</c>），
/// 不经过 RoiManager 的类型表，因此这里照抄 "Full" 即可，不必扩展允许类型。
///
/// 其余参数由包内 IMVSMatrixCircleFindModuAlgorithm.xml 提供默认值，代码统一从 <c>Params</c> 读取。
/// </summary>
public class MatrixCircleFindParam : CModuleParamBase
{
	/// <summary>各 ROI 参数的二进制格式：[ROIType(:byte)][条目数(:byte)] + 各条目数据。</summary>
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public MatrixCircleFindParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full");
	}

	/// <summary>
	/// 写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>，其中 0 = <c>ROIType.Avoid</c>（无 ROI）。
	/// 屏蔽区选择器来自公共分组 ExternROITypeGroup（modules/Group.xml:2489、:2560），
	/// 不写这个 2 字节头，参数页屏蔽区控件会得到「参数不存在」并显示读取失败（同 CircleFindParam）。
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
