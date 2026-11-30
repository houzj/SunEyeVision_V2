using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop;

public struct HRESULT
{
	public enum Severity
	{
		SEVERITY_SUCCESS,
		SEVERITY_ERROR
	}

	public enum Facility
	{
		FACILITY_WIN32 = 7,
		FACILITY_WINDOWS
	}

	public int Value { get; private set; }

	public HRESULT(int hr)
	{
		this = default;
		Value = hr;
	}

	public HRESULT(uint hr)
	{
		this = default;
		Value = (int)hr;
	}

	public HRESULT(int severity, int facility, int code)
	{
		this = default;
		Value = (severity << 31) | (facility << 16) | code;
	}

	public static HRESULT MakeHRESULT(int severity, int facility, int code)
	{
		return new HRESULT(severity, facility, code);
	}

	public static HRESULT MakeHRESULT(Severity severity, Facility facility, int code)
	{
		return new HRESULT((int)severity, (int)facility, code);
	}

	public static int Code(HRESULT hresult)
	{
		return (int)hresult & 0xFFFF;
	}

	public static bool Succeeded(HRESULT hresult)
	{
		return (int)hresult >= 0;
	}

	public static bool Succeeded(int hresult)
	{
		return hresult >= 0;
	}

	public static bool Failed(HRESULT hresult)
	{
		return (int)hresult < 0;
	}

	public static bool Failed(int hresult)
	{
		return hresult < 0;
	}

	public static void ThrowIfFailed(HRESULT hresult)
	{
		if (Failed(hresult))
		{
			Marshal.ThrowExceptionForHR(hresult);
		}
	}

	public static Exception GetException(HRESULT hresult)
	{
		return Marshal.GetExceptionForHR(hresult);
	}

	public static explicit operator HRESULT(int hr)
	{
		return new HRESULT(hr);
	}

	public static explicit operator HRESULT(uint hr)
	{
		return new HRESULT(hr);
	}

	public static implicit operator int(HRESULT hr)
	{
		return hr.Value;
	}

	public static implicit operator uint(HRESULT hr)
	{
		return (uint)hr.Value;
	}

	public static bool operator ==(HRESULT x, HRESULT y)
	{
		return x.Value == y.Value;
	}

	public static bool operator !=(HRESULT x, HRESULT y)
	{
		return !(x == y);
	}

	public static bool operator ==(HRESULT x, uint y)
	{
		return x.Value == (int)y;
	}

	public static bool operator !=(HRESULT x, uint y)
	{
		return !(x == y);
	}

	public override bool Equals(object obj)
	{
		if (obj != null)
		{
			if (obj is HRESULT)
			{
				return Value == ((HRESULT)obj).Value;
			}
			if (obj is int)
			{
				return Value == (int)obj;
			}
			if (obj is uint)
			{
				return Value == (uint)obj;
			}
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public override string ToString()
	{
		return $"0x{Value:x}";
	}
}
