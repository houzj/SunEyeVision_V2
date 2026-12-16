using System;

namespace VisionDesigner.PositionFix.Native;

/// <summary>
/// 对应原厂 MVDPositionFixCpp.dll 抛出的 IMVDException：
/// 五个 wrapper 在 MVD_Algorithm_Process 返回非 0 时构造异常（local_1c=7），
/// 在形状创建失败时 local_1c=3，内存分配失败时 local_3c=4。
/// 这些「码」逐字保留为 RawCode，不重新解释、不改写成自造错误码。
/// </summary>
[Serializable]
public sealed class MvdPositionFixException : Exception
{
	public MvdModuleType ModuleType { get; }

	/// <summary>原厂 wrapper 内 local_1c / local_3c 记录的异常子码。</summary>
	public int RawCode { get; }

	public MvdPositionFixException(MvdModuleType moduleType, int rawCode, string message)
		: base(message)
	{
		ModuleType = moduleType;
		RawCode = rawCode;
	}
}
