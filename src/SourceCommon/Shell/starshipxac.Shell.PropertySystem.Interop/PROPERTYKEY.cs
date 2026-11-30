using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct PROPERTYKEY : IEquatable<PROPERTYKEY>
{
	public Guid fmtid { get; private set; }

	public uint pid { get; private set; }

	public PROPERTYKEY(Guid formatId, uint propId)
	{
		this = default;
		fmtid = formatId;
		pid = propId;
	}

	public bool Equals(PROPERTYKEY other)
	{
		if (fmtid.Equals(other.fmtid))
		{
			return pid == other.pid;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj is PROPERTYKEY other)
		{
			result = Equals(other);
		}
		return result;
	}

	public static bool operator ==(PROPERTYKEY left, PROPERTYKEY right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(PROPERTYKEY left, PROPERTYKEY right)
	{
		return !(left == right);
	}

	public override int GetHashCode()
	{
		return fmtid.GetHashCode() ^ pid.GetHashCode();
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "PROPERTYKEY: {{fmtid={0}, pid={1}}}", new object[2]
		{
			fmtid.ToString("B"),
			pid
		});
	}
}
