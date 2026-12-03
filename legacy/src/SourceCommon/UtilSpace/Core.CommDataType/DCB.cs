using System;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Text;

namespace SunEyeVision.SourceCommon.UtilSpace.CommDataType;

[StructLayout(LayoutKind.Sequential)]
public class DCB
{
	public enum DtrControlFlags
	{
		Disable,
		Enable,
		Handshake
	}

	public enum RtsControlFlags
	{
		Disable,
		Enable,
		Handshake,
		Toggle
	}

	[Flags]
	private enum ctrlBit
	{
		fBinaryMask = 1,
		fParityMask = 2,
		fOutxCtsFlowMask = 4,
		fOutxDsrFlowMask = 8,
		fDtrControlMask = 0x30,
		fDsrSensitivityMask = 0x40,
		fTXContinueOnXoffMask = 0x80,
		fOutXMask = 0x100,
		fInXMask = 0x200,
		fErrorCharMask = 0x400,
		fNullMask = 0x800,
		fRtsControlMask = 0x3000,
		fAbortOnErrorMask = 0x4000
	}

	private uint DCBlength;

	public uint BaudRate;

	private BitVector32 Control;

	internal ushort wReserved;

	public ushort XonLim;

	public ushort XoffLim;

	public byte ByteSize;

	public byte Parity;

	public byte StopBits;

	public sbyte XonChar;

	public sbyte XoffChar;

	public sbyte ErrorChar;

	public sbyte EofChar;

	public sbyte EvtChar;

	internal ushort wReserved1;

	private readonly BitVector32.Section sect1;

	private readonly BitVector32.Section DTRsect;

	private readonly BitVector32.Section sect2;

	private readonly BitVector32.Section RTSsect;

	public bool fBinary
	{
		get
		{
			return Control[1];
		}
		set
		{
			Control[1] = value;
		}
	}

	public bool fParity
	{
		get
		{
			return Control[2];
		}
		set
		{
			Control[2] = value;
		}
	}

	public bool fOutxCtsFlow
	{
		get
		{
			return Control[4];
		}
		set
		{
			Control[4] = value;
		}
	}

	public bool fOutxDsrFlow
	{
		get
		{
			return Control[8];
		}
		set
		{
			Control[8] = value;
		}
	}

	public DtrControlFlags fDtrControl
	{
		get
		{
			return (DtrControlFlags)Control[DTRsect];
		}
		set
		{
			Control[DTRsect] = (int)value;
		}
	}

	public bool fDsrSensitivity
	{
		get
		{
			return Control[64];
		}
		set
		{
			Control[64] = value;
		}
	}

	public bool fTXContinueOnXoff
	{
		get
		{
			return Control[128];
		}
		set
		{
			Control[128] = value;
		}
	}

	public bool fOutX
	{
		get
		{
			return Control[256];
		}
		set
		{
			Control[256] = value;
		}
	}

	public bool fInX
	{
		get
		{
			return Control[512];
		}
		set
		{
			Control[512] = value;
		}
	}

	public bool fErrorChar
	{
		get
		{
			return Control[1024];
		}
		set
		{
			Control[1024] = value;
		}
	}

	public bool fNull
	{
		get
		{
			return Control[2048];
		}
		set
		{
			Control[2048] = value;
		}
	}

	public RtsControlFlags fRtsControl
	{
		get
		{
			return (RtsControlFlags)Control[RTSsect];
		}
		set
		{
			Control[RTSsect] = (int)value;
		}
	}

	public bool fAbortOnError
	{
		get
		{
			return Control[16384];
		}
		set
		{
			Control[16384] = value;
		}
	}

	public DCB()
	{
		DCBlength = (uint)Marshal.SizeOf((object)this);
		Control = new BitVector32(0);
		sect1 = BitVector32.CreateSection(15);
		DTRsect = BitVector32.CreateSection(3, sect1);
		sect2 = BitVector32.CreateSection(63, DTRsect);
		RTSsect = BitVector32.CreateSection(3, sect2);
	}

	internal void _SuppressCompilerWarnings()
	{
		wReserved = wReserved;
		wReserved1 = wReserved1;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("DCB:\r\n");
		stringBuilder.AppendFormat(null, " BaudRate: {0}\r\n", new object[1] { BaudRate });
		stringBuilder.AppendFormat(null, " Control: 0x{0:x}\r\n", new object[1] { Control.Data });
		stringBuilder.AppendFormat(null, " fBinary: {0}\r\n", new object[1] { fBinary });
		stringBuilder.AppendFormat(null, " fParity: {0}\r\n", new object[1] { fParity });
		stringBuilder.AppendFormat(null, " fOutxCtsFlow: {0}\r\n", new object[1] { fOutxCtsFlow });
		stringBuilder.AppendFormat(null, " fOutxDsrFlow: {0}\r\n", new object[1] { fOutxDsrFlow });
		stringBuilder.AppendFormat(null, " fDtrControl: {0}\r\n", new object[1] { fDtrControl });
		stringBuilder.AppendFormat(null, " fDsrSensitivity: {0}\r\n", new object[1] { fDsrSensitivity });
		stringBuilder.AppendFormat(null, " fTXContinueOnXoff: {0}\r\n", new object[1] { fTXContinueOnXoff });
		stringBuilder.AppendFormat(null, " fOutX: {0}\r\n", new object[1] { fOutX });
		stringBuilder.AppendFormat(null, " fInX: {0}\r\n", new object[1] { fInX });
		stringBuilder.AppendFormat(null, " fNull: {0}\r\n", new object[1] { fNull });
		stringBuilder.AppendFormat(null, " fRtsControl: {0}\r\n", new object[1] { fRtsControl });
		stringBuilder.AppendFormat(null, " fAbortOnError: {0}\r\n", new object[1] { fAbortOnError });
		stringBuilder.AppendFormat(null, " XonLim: {0}\r\n", new object[1] { XonLim });
		stringBuilder.AppendFormat(null, " XoffLim: {0}\r\n", new object[1] { XoffLim });
		stringBuilder.AppendFormat(null, " ByteSize: {0}\r\n", new object[1] { ByteSize });
		stringBuilder.AppendFormat(null, " Parity: {0}\r\n", new object[1] { Parity });
		stringBuilder.AppendFormat(null, " StopBits: {0}\r\n", new object[1] { StopBits });
		stringBuilder.AppendFormat(null, " XonChar: {0}\r\n", new object[1] { XonChar });
		stringBuilder.AppendFormat(null, " XoffChar: {0}\r\n", new object[1] { XoffChar });
		stringBuilder.AppendFormat(null, " ErrorChar: {0}\r\n", new object[1] { ErrorChar });
		stringBuilder.AppendFormat(null, " EofChar: {0}\r\n", new object[1] { EofChar });
		stringBuilder.AppendFormat(null, " EvtChar: {0}\r\n", new object[1] { EvtChar });
		return stringBuilder.ToString();
	}
}
