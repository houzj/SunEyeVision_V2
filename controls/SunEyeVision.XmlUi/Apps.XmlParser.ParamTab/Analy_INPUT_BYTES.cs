using System.Runtime.InteropServices;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>原厂 Analy_INPUT_BYTES（反编译同目录，16 行）。逐行照搬。</summary>
public struct Analy_INPUT_BYTES
{
	public int nNum;

	public int nAsciiToHex;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
	public Analy_BYTES_RULE[] stInputBytesRuleList;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
	public byte[] byReserve;
}
