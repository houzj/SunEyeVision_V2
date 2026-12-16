using System;
using System.Runtime.InteropServices;
using VisionDesigner.PositionFix.Native.Kernel;
using VisionDesigner.PositionFix.Native;

// ============================================================================
// 依赖类型：位置修正 native 交互结构 + 算法调用抽象
//
// 来源：docs/07-工具逆向/位置修正-原厂伪代码-20261215/MVDPositionFix.Net.decompiled.cs
// 结构字段按原厂调用点逐条赋值反推（原结构定义不在该反编译产物内）。
// 枚举数值原厂产物未给出，此处为占位值 —— 见 README「停手补证项」。
// ============================================================================

namespace VisionDesigner.PositionFix;

/// <summary>
/// FIX 算法过程类型（原厂调用点见 decompiled.cs:448/476/521/548/582）。
/// 枚举数值待 native 队员用原厂 SDK 常量校正。
/// </summary>
[Serializable]
public enum MVD_ALGORITHM_PROCESS_TYPES
{
	// 原厂真值（MVDPositionFixCpp wrapper 实证：0x1800020b0:96 MVD_Algorithm_Process(...,4,...) = BOX；
	// 0x180002870:cmd5 ARC；0x180002470:cmd6 ANNULUS；0x180003040:cmd7 POLYGON；0x180002c70:cmd10 POINT）。
	// 完整处理类型枚举对齐 P2 Native/Public/MvdProcessTypes.cs。
	MVD_ALG_ALIGN_PRC_IMAGE_FIX = 1,
	MVD_ALG_ALIGN_PRC_LINE = 2,
	MVD_ALG_ALIGN_PRC_RECT_FIX = 3,
	MVD_ALG_ALIGN_PRC_BOX_FIX = 4,
	MVD_ALG_ALIGN_PRC_ARC_FIX = 5,
	MVD_ALG_ALIGN_PRC_ANNULUS_FIX = 6,
	MVD_ALG_ALIGN_PRC_POLYGON_FIX = 7,
	MVD_ALG_ALIGN_PRC_POINTSET = 8,
	MVD_ALG_ALIGN_PRC_SINGLE_POINT = 9,
	MVD_ALG_ALIGN_PRC_POINT_FIX = 10
}

/// <summary>
/// FIX 算法工具类型（原厂调用点见 decompiled.cs:237）。
/// 枚举数值待 native 队员用原厂 SDK 常量校正。
/// </summary>
[Serializable]
public enum MVD_ALGORITHM_TOOL_TYPES
{
	MVD_ALG_ALIGN_TOOL_POSITION_FIX = 1
}

/// <summary>
/// MVD_Algorithm_Process_NET 调用点的注入接口。
/// 原厂 CPositionFixTool 持有具体类 MvdAlgorithm；为让 native 变换队员注入实现，
/// 字段 m_pPositionFixArith 以本接口承接（方法名/签名逐字照原厂）。
/// </summary>
public interface IMvdAlgorithm : IDisposable
{
	void MVD_Algorithm_Process_NET(uint nAlgorithmType, IntPtr pInput, IntPtr pOutput);

	double MVD_Algorithm_GetAlgorithmRunTime_NET();
}

/// <summary>
/// 原厂 MvdAlgorithm 占位实现。
/// 不实现任何变换（迁移任务明确禁止本工程自行实现变换/静态写死）；
/// native 队员通过 CPositionFixTool.PositionFixArith 注入实现后替换本占位。
/// </summary>
public class MvdAlgorithm : IMvdAlgorithm
{
	private readonly uint m_nAlgorithmType;
	private readonly IPositionFixKernel _kernel;

	public MvdAlgorithm(uint nAlgorithmType)
	{
		m_nAlgorithmType = nAlgorithmType;
		// 不接原厂 DLL：用 C# 实现的 PositionFixAlgorithmKernel（位姿→仿射，与 HALCON 后端同源）。
		// 用户铁律：不接原厂 DLL。改用纯 C# 内核（数学与 HALCON 后端 ImageFixture 同源）。
		_kernel = new PositionFixAlgorithmKernel();
	}

	public void MVD_Algorithm_Process_NET(uint nAlgorithmType, IntPtr pInput, IntPtr pOutput)
	{
		// 原厂 MVD_Algorithm_Process_NET(handle, processType, pInput, pOutput) → int。
		int ret = _kernel.Process(nAlgorithmType, pInput, pOutput);
		if (ret != 0)
		{
			throw new MvdPositionFixException(
				MvdModuleType.MvdModuleAlg, ret,
				"MVD_Algorithm_Process_NET failed, ret=" + ret);
		}
	}

	public double MVD_Algorithm_GetAlgorithmRunTime_NET()
	{
		return _kernel.GetAlgorithmRunTime();
	}

	public void Dispose()
	{
		// C# 内核无 native 句柄；若注入了 IDisposable 内核（如测试桩）则释放。
		if (_kernel is System.IDisposable disposable)
		{
			disposable.Dispose();
		}
	}
}

// 字段顺序按原厂调用点赋值顺序推断（basis_init → basis_run → run_img_size →
// fixture_mode → 形状）；native 内存布局需在接真库时以原厂头文件复核。

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MVDALIGN_POINT_FIX_INPUT
{

	public MVD_FIDUCIAL_POINT_F basis_init;

	public MVD_FIDUCIAL_POINT_F basis_run;

	public MVD_POINT_F point_init;

	public MVD_SIZE_I run_img_size;

	public int fixture_mode;

}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MVDALIGN_POINT_FIX_OUTPUT
{
	public MVD_POINT_F out_point;

	public int status;
}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MVDALIGN_BOX_FIX_INPUT
{

	public MVD_FIDUCIAL_POINT_F basis_init;

	public MVD_FIDUCIAL_POINT_F basis_run;

	public MVD_BOX_F box_init;

	public MVD_SIZE_I run_img_size;

	public int fixture_mode;

}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MVDALIGN_BOX_FIX_OUTPUT
{
	public MVD_BOX_F out_box;

	public int status;
}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MVDALIGN_ANNULUS_FIX_INPUT
{

	public MVD_FIDUCIAL_POINT_F basis_init;

	public MVD_FIDUCIAL_POINT_F basis_run;

	public MVD_ANNULUS_F annulus_init;

	public MVD_SIZE_I run_img_size;

	public int fixture_mode;

}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MVDALIGN_ANNULUS_FIX_OUTPUT
{
	public MVD_ANNULUS_F out_annulus;

	public int status;
}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MVDALIGN_ARC_FIX_INPUT
{

	public MVD_FIDUCIAL_POINT_F basis_init;

	public MVD_FIDUCIAL_POINT_F basis_run;

	public MVD_ARC_F arc_init;

	public MVD_SIZE_I run_img_size;

	public int fixture_mode;

}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MVDALIGN_ARC_FIX_OUTPUT
{
	public MVD_ARC_F out_arc;

	public int status;
}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MVDALIGN_POLYGON_FIX_INPUT
{

	public MVD_FIDUCIAL_POINT_F basis_init;

	public MVD_FIDUCIAL_POINT_F basis_run;

	public MVD_POLYGON_F polygon_init;

	public MVD_SIZE_I run_img_size;

	public int fixture_mode;

}

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct MVDALIGN_POLYGON_FIX_OUTPUT
{
	public MVD_POLYGON_F out_polygon;

	public int status;
}
