using System;
using System.Collections.Specialized;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.UtilSpace.CommDataType;

[StructLayout(LayoutKind.Sequential)]
public class CommStat
{
	[Flags]
	private enum commFlags
	{
		fCtsHoldMask = 1,
		fDsrHoldMask = 2,
		fRlsdHoldMask = 4,
		fXoffHoldMask = 8,
		fXoffSentMask = 0x10,
		fEofMask = 0x20,
		fTximMask = 0x40
	}

	private BitVector32 bitfield = new BitVector32(0);

	public uint cbInQue = 0u;

	public uint cbOutQue = 0u;

	public bool fCtsHold
	{
		get
		{
			return bitfield[1];
		}
		set
		{
			bitfield[1] = value;
		}
	}

	public bool fDsrHold
	{
		get
		{
			return bitfield[2];
		}
		set
		{
			bitfield[2] = value;
		}
	}

	public bool fRlsdHold
	{
		get
		{
			return bitfield[4];
		}
		set
		{
			bitfield[4] = value;
		}
	}

	public bool fXoffHold
	{
		get
		{
			return bitfield[8];
		}
		set
		{
			bitfield[8] = value;
		}
	}

	public bool fXoffSent
	{
		get
		{
			return bitfield[16];
		}
		set
		{
			bitfield[16] = value;
		}
	}

	public bool fEof
	{
		get
		{
			return bitfield[32];
		}
		set
		{
			bitfield[32] = value;
		}
	}

	public bool fTxim
	{
		get
		{
			return bitfield[64];
		}
		set
		{
			bitfield[64] = value;
		}
	}
}
