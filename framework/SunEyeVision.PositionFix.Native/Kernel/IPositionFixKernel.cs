using System;

namespace VisionDesigner.PositionFix.Native.Kernel;

/// <summary>
/// 变换内核接缝：对应原厂 MVD_Algorithm.dll 的 MVD_Algorithm_Process(handle, type, in, out)
/// 及 GetAlgorithmRunTime(handle)。
///
/// 【停手补证 / EVIDENCE GAP — 最高优先级约束】
/// 原厂五个 wrapper（0x1800020b0/0x180002470/0x180002870/0x180002c70/0x180003040）
/// 只装配 INPUT → 调本函数 → 造 OUTPUT 形状；函数体内【没有】任何 atan2/cos/sin/
/// 仿射/缩放运算，也没有对 fixture_mode 的分支判断（mode 只是被透传进 INPUT 结构的
/// fixture_mode 字段，见各 wrapper 的 local_14c/144 赋值）。
/// 真正的位姿变换数学位于 MVD_Algorithm.dll::MVD_Algorithm_Process 内，
/// 本次证据包（54 个 native 伪代码 + managed 反编译）中该函数【只有 P/Invoke 声明】
/// （MVD_Algorithm.Net.decompiled.cs:701），没有可照搬的函数体。
///
/// 因此：本接口把内核抽象出来，交给注入方（真实原厂 DLL 或经授权取证的后续实现），
/// 本工程【不自行设计任何变换公式】，绝不把 HVA/HVAS 仿射（结论.md:47 的本仓
/// ImageFixtureAlgorithm 口径）当作原厂位置修正公式写死——那属于「自己造公式」，
/// 是铁律禁止的。逐段 C# 化的对象是【五个 wrapper 函数体】本身。
/// </summary>
public interface IPositionFixKernel
{
	/// <summary>
	/// 原厂 MVD_Algorithm_Process(handle, processType, pInput, pOutput) → int。
	/// 返回 0 = MVD_OK；非 0 = 原厂 MVD_ERROR_CODE 值。
	/// </summary>
	int Process(uint processType, IntPtr pInput, IntPtr pOutput);

	/// <summary>原厂 MVD_Algorithm_GetAlgorithmRunTime(handle) → double。</summary>
	double GetAlgorithmRunTime();
}
