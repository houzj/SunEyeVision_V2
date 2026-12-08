using System.Runtime.InteropServices;

namespace SunEyeVision.XmlUi.ParamTab;

/// <summary>
/// 图像合成工具二进制参数 <c>ImageProcessInfo</c> 的封送布局。
///
/// 原厂：<c>IMVSImageCombineProcessModuControl</c> 的 <c>IMAGEPROCESS_COMBINATION_INFO</c> /
/// <c>IMAGEPROCESS_SINGLE_INFO</c> / <c>IMAGEPROCESS_PARAM_INFO</c> 三个结构体声明
/// （artifacts/decomp/combine/ctrl/IMVSImageCombineProcessModuControl/IMAGEPROCESS_*.cs）。
///
/// 实测（反射读取原厂控件程序集的 <c>Marshal.SizeOf</c> / <c>Marshal.OffsetOf</c>）：
/// <list type="bullet">
/// <item>PARAM_INFO 36 字节（0x24）：nAlgorithmIndex@0、chszValue@4、nReserved@0x14</item>
/// <item>SINGLE_INFO 1180 字节（0x49C）：nParamCount@0、nTypeIndex@4、stParamInfo@8、bEnabled@0x488、nReserved@0x48C</item>
/// <item>COMBINATION_INFO 37780 字节（0x9394）：nProcessCount@0、stProcessInfo@4、nReserved@0x9384</item>
/// </list>
/// 原生 <c>CMyAlgorithmManager::Process</c>（IMVSImageCombineProcessModu.dll @0x180022550）
/// 按 <c>this+0x15e44</c> 读步骤数、<c>this+0x15e48</c> 取步骤基址，同样相差 4，与此处一致。
/// </summary>
internal static class ImageProcessLayout
{
	/// <summary>单个步骤的参数项上限（原厂 <c>stParamInfo[32]</c>）。</summary>
	public const int MaxParamsPerStep = 32;

	/// <summary>处理步骤上限（原厂 <c>stProcessInfo[32]</c>）；「添加」按钮在 <c>Items.Count == 32</c> 时禁用。</summary>
	public const int MaxSteps = 32;
}

/// <summary>原厂 <c>IMAGEPROCESS_PARAM_INFO</c>：一个算法参数的索引与取值串。</summary>
[StructLayout(LayoutKind.Sequential)]
public struct IMAGEPROCESS_PARAM_INFO
{
	public int nAlgorithmIndex;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
	public string chszValue;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.I4)]
	public int[] nReserved;
}

/// <summary>原厂 <c>IMAGEPROCESS_SINGLE_INFO</c>：处理链中的一个算法步骤。</summary>
[StructLayout(LayoutKind.Sequential)]
public struct IMAGEPROCESS_SINGLE_INFO
{
	public int nParamCount;

	public int nTypeIndex;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.Struct)]
	public IMAGEPROCESS_PARAM_INFO[] stParamInfo;

	[MarshalAs(UnmanagedType.I1)]
	public bool bEnabled;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.I4)]
	public int[] nReserved;
}

/// <summary>原厂 <c>IMAGEPROCESS_COMBINATION_INFO</c>：整条处理链（<c>ImageProcessInfo</c> 的完整字节）。</summary>
[StructLayout(LayoutKind.Sequential)]
public struct IMAGEPROCESS_COMBINATION_INFO
{
	public int nProcessCount;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.Struct)]
	public IMAGEPROCESS_SINGLE_INFO[] stProcessInfo;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.I4)]
	public int[] nReserved;
}
