using System.Runtime.InteropServices;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// 用户自定义流程运行策略信息结构
/// </summary>
public struct ProcedureRunPolicy
{
	/// <param name="nThreadNum">指定流程其执行线程数目</param>
	public int nThreadNum;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
	public byte[] chCpuCore;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
