using System.Runtime.InteropServices;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>原厂 Analy_BYTES_RULE（反编译同目录，20 行）。逐行照搬。</summary>
public struct Analy_BYTES_RULE
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
	public byte[] chName;

	public PARAM_VALUE_TYPE eParamType;

	public int nStartIndex;

	public int nEndIndex;

	public GW_ORDER_TYPE eOrderType;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
	public byte[] byReserve;
}
