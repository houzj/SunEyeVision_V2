using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.Tool.ImageCombineProcess;

// 组合处理段结构，三份定义逐字取自原厂反编译
// legacy/docs/07-工具逆向/decompiled/ModuleControls/IMVSImageCombineProcessModuControl/
// （IMAGEPROCESS_COMBINATION_INFO.cs / IMAGEPROCESS_SINGLE_INFO.cs / IMAGEPROCESS_PARAM_INFO.cs），
// 保留原 Marshal 布局（无 Pack 特性），保证与原厂 Control.dll 写入的二进制一致。

/// <summary>单段参数键值：算法索引 + 字符串值。</summary>
[StructLayout(LayoutKind.Sequential)]
public struct ImageProcessParamInfo
{
	public int nAlgorithmIndex;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
	public string chszValue;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.I4)]
	public int[] nReserved;
}

/// <summary>单段：类型索引 + 参数表 + 启用位。</summary>
[StructLayout(LayoutKind.Sequential)]
public struct ImageProcessSingleInfo
{
	public int nParamCount;

	public int nTypeIndex;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.Struct)]
	public ImageProcessParamInfo[] stParamInfo;

	[MarshalAs(UnmanagedType.I1)]
	public bool bEnabled;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.I4)]
	public int[] nReserved;
}

/// <summary>组合整体：段数 + 段列表（最多 32 段）。</summary>
[StructLayout(LayoutKind.Sequential)]
public struct ImageProcessCombinationInfo
{
	public int nProcessCount;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.Struct)]
	public ImageProcessSingleInfo[] stProcessInfo;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.I4)]
	public int[] nReserved;
}
