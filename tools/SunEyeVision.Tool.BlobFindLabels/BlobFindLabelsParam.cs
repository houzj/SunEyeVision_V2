using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.BlobFindLabels;

/// <summary>
/// 标签斑点查找参数对象（原厂 IMVSBlobFindLabelsModuCs 的 <c>BlobFindLabelsParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>BlobFindLabelsRoiManager(this, "RoiType", "Full Box SectorRing Polygon")</c>
/// 并注册 <c>InputItem(STRING, ClassName)</c> / <c>InputItem(INT, GrayValue)</c>
/// （artifacts/decompile/Location-BlobFindLabels/IMVSBlobFindLabelsModuCs.decompiled.cs:1690-1693），
/// 参数页 <c>ROISelecter RoiType</c> 为 Mul（IMVSBlobFindLabelsModuAlgorithmTab.xml RoiType 节点）。
/// 每类别动态参数 Gray_&lt;name&gt; / Min_&lt;name&gt; / Max_&lt;name&gt; / Inverse_&lt;name&gt;
/// （decompiled.cs:1664-1679）。
/// </summary>
public class BlobFindLabelsParam : CModuleParamBase
{
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public BlobFindLabelsParam(uint moduleId)
		: base(moduleId)
	{
		// 原厂 BlobFindLabelsParam 构造函数（decompiled.cs:1693）。
		RoiManager = new RoiManager(this, "RoiType", "Full Box SectorRing Polygon");
	}

	/// <summary>写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>（0 = 无 ROI）。</summary>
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
