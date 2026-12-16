using System;
using System.Runtime.InteropServices;
using VisionDesigner.PositionFix.Native.Kernel;

namespace VisionDesigner.PositionFix.Native.Algorithms;

/// <summary>
/// 五个 wrapper 的公共骨架（照原厂函数体的共同形态迁移）。
///
/// 原厂每个 wrapper 的骨架（以 0x1800020b0 为例）：
///   :56-64  INPUT 局部变量清零 + memset；
///   :65-91  GetBasePoint(+0x18)/GetRunPoint(+0x28) 逐字段读 basis_init/basis_run；
///   :92-103 GetMode(+0x38) → fixture_mode，GetRunImageSize(+8) → run_img_size，
///           GetShape(+0x48) 后逐 getter(+0x90..+0xd0) 读 shape_init；
///   :96/104 调 MVD_Algorithm_Process(handle, CMD, &INPUT, &OUTPUT)；
///   :97-104 返回非 0 → 构造 IMVDException（local_1c=7）并 _CxxThrowException；
///   :113-134 new CPositionFixResultImpl → Create*Instance(OUTPUT 字段) →
///           Destroy*Instance → 写 status → return。
///
/// 本基类只承载【公共收尾】两个常量与 Process 调用编排；各派生类保留自己
/// 完整的 INPUT 装配段与 OUTPUT 造形状段（不抽象掉字段语义，不压改设计）。
/// 变换数学本身不在此处——见 IPositionFixKernel 的停手补证说明。
/// </summary>
public abstract class PositionFixWrapperBase : IMvdPositionFixAlgorithm
{
	/// <summary>原厂 wrapper 里 MVD_Algorithm_Process 失败时 local_1c = 7。</summary>
	internal const int AlgorithmFailureCode = 7;

	/// <summary>原厂 wrapper 里 Create*Instance 失败时 local_1c = 3。</summary>
	internal const int ShapeCreationFailureCode = 3;

	/// <summary>原厂 wrapper 里内存分配失败时 local_3c = 4（0x180003040）。</summary>
	internal const int MemoryFailureCode = 4;

	private readonly IPositionFixKernel _kernel;

	/// <summary>本 wrapper 对应的原厂命令号（真实值 4/5/6/7/10）。</summary>
	public abstract uint CommandType { get; }

	/// <summary>本 wrapper 在原厂 DLL 中的函数地址（注释用，逐字标注）。</summary>
	public abstract string NativeAddress { get; }

	protected PositionFixWrapperBase(IPositionFixKernel kernel)
	{
		_kernel = kernel ?? throw new MvdPositionFixException(
			MvdModuleType.MvdModuleTool, AlgorithmFailureCode,
			"position-fix kernel is required (停手补证：变换内核须由注入方提供)。");
	}

	/// <summary>
	/// 照 MvdAlgorithm.MVD_Algorithm_Process_NET 的编排：调内核，非 MVD_OK 抛异常。
	/// 原厂 managed 侧抛 MvdException(MVD_MODULE_ALGOR, (MVD_ERROR_CODE)ret)。
	/// 此处用本工程自包含异常保留 ret 原值与模块类型，不重新解释。
	/// </summary>
	protected void InvokeKernel(uint commandType, IntPtr pInput, IntPtr pOutput)
	{
		int ret = _kernel.Process(commandType, pInput, pOutput);
		if (ret != (int)MvdErrorCode.MvdOk)
		{
			throw new MvdPositionFixException(
				MvdModuleType.MvdModuleAlg, ret,
				"MVD_Algorithm_Process failed, ret=" + ret + " (" + NativeAddress + ")");
		}
	}

	public virtual double MVD_Algorithm_GetAlgorithmRunTime_NET()
	{
		return _kernel.GetAlgorithmRunTime();
	}

	public abstract void MVD_Algorithm_Process_NET(uint processType, IntPtr pInput, IntPtr pOutput);

	public virtual void Dispose()
	{
	}
}
