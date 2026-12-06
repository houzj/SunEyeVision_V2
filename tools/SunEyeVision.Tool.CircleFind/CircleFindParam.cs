using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.CircleFind;

/// <summary>
/// 圆查找参数对象（原厂 IMVSCircleFindModuCs 的 <c>CircleFindParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>new CircleFindRoiManager(this, "RoiType", "Full Box CircleCaliper SectorCaliper")</c>
/// （CircleFindParam.cs:615）与图像输入项；其余参数由包内 CircleFindAlgorithm.xml 提供默认值，
/// 代码统一从 <c>Params</c> 读取，不再重复声明一套默认值。
/// 允许 "Full"：创建时由 <c>RoiManager.SetDefaultRoi()</c> 写全屏头 <c>[1][0]</c>，
/// 参数页「形状」区显示全屏选中（参数页 XML <c>FullScreenEnable=True</c>、
/// <c>ROISelection=Box CircleCaliper SectorCaliper</c>，IMVSCircleFindModuAlgorithmTab.xml:14-21）。
/// 原厂 Algorithm.xml 将 MinRadius/MaxRadius 两条注释掉（未声明默认值），
/// 即原厂默认链不消费这两项；仅当用户在运行参数页写入后才参与初定位判据。
/// </summary>
public class CircleFindParam : CModuleParamBase
{
	/// <summary>各 ROI 参数的二进制格式：[ROIType(:byte)][条目数(:byte)] + 各条目数据。</summary>
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public CircleFindParam(uint moduleId)
		: base(moduleId)
	{
		RoiManager = new RoiManager(this, "RoiType", "Full Box CircleCaliper SectorCaliper");
	}

	/// <summary>
	/// 写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>，其中 0 = <c>ROIType.Avoid</c>（无 ROI）。
	/// 不写这个 2 字节头，参数页屏蔽区控件会得到「参数不存在」并显示读取失败。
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
