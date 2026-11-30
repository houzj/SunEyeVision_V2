using System.Runtime.InteropServices;

namespace SunEyeVision.SourceModel.Model;

/// <summary>
/// CH: 模块运行错误信息 | EN: Module Run Error Info
/// </summary>
public struct ModuRunErrorInfo
{
	public uint nModuleID;

	public int nErrorCode;

	public string strModuleName;

	public string strDisplayName;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
	public byte[] bReserve;
}
