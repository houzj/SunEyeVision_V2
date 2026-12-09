using System;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.BlobFind;

/// <summary>
/// 斑点查找参数对象（原厂 IMVSBlobFindModuCs 的 <c>BlobFindParam : CModuleParamBase</c>）。
///
/// 原件构造时建立 <c>new BlobFindRoiManager(this, "RoiType", "Full Box SectorRing Polygon Sector")</c>
/// （artifacts/decompile/Location-BlobFind/IMVSBlobFindModuCs.decompiled.cs:2125），
/// 参数页 <c>ROISelecter RoiType</c> 的 SelectType=Mul、RoiMaxNum=16
/// （modules/Location/IMVSBlobFindModu/IMVSBlobFindModuAlgorithmTab.xml:99-110）。
/// 其余算法参数由包内 IMVSBlobFindModuAlgorithm.xml 提供默认值，运行期统一从 <c>Params</c> 读取。
/// </summary>
public class BlobFindParam : CModuleParamBase
{
	private const int RoiHeaderLength = 2;

	public RoiManager RoiManager { get; }

	public BlobFindParam(uint moduleId)
		: base(moduleId)
	{
		// 原厂 BlobFindParam 构造函数（decompiled.cs:2125）。
		RoiManager = new RoiManager(this, "RoiType", "Full Box SectorRing Polygon Sector");
	}

	/// <summary>
	/// 写「外部屏蔽区为空」的默认值：头部 <c>[0][0]</c>（0 = 无 ROI）。
	/// 原厂参数页声明了 ExternROITypeGroup（IMVSBlobFindModuAlgorithmTab.xml:114-116），
	/// 与同族定位工具一致；不写该头，参数页屏蔽区控件读取失败。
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
