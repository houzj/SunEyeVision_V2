using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop;

internal struct PIDL
{
	public static readonly PIDL Null = (PIDL)IntPtr.Zero;

	public IntPtr Value { get; private set; }

	public bool IsNull => Value == IntPtr.Zero;

	public PIDL(IntPtr pidl)
	{
		this = default;
		Value = pidl;
	}

	public static PIDL FromParsingName(string parsingName)
	{
		if (!HRESULT.Succeeded(ShellNativeMethods.SHParseDisplayName(parsingName, IntPtr.Zero, out var ppidl, 0u, out var _)))
		{
			return Null;
		}
		return new PIDL(ppidl);
	}

	internal static PIDL FromShellItem(IShellItem2 shellItem)
	{
		return FromUnknown(Marshal.GetIUnknownForObject(shellItem));
	}

	internal static PIDL FromUnknown(IntPtr unknown)
	{
		if (!HRESULT.Succeeded(ShellNativeMethods.SHGetIDListFromObject(unknown, out var ppidl)))
		{
			return Null;
		}
		return new PIDL(ppidl);
	}

	public static explicit operator PIDL(IntPtr pidl)
	{
		return new PIDL(pidl);
	}

	public static implicit operator IntPtr(PIDL pidl)
	{
		return pidl.Value;
	}

	public static bool operator ==(PIDL x, PIDL y)
	{
		return x.Value == y.Value;
	}

	public static bool operator !=(PIDL x, PIDL y)
	{
		return !(x == y);
	}

	public static bool operator ==(PIDL x, IntPtr y)
	{
		return x.Value == y;
	}

	public static bool operator !=(PIDL x, IntPtr y)
	{
		return !(x == y);
	}

	public static bool operator ==(IntPtr x, PIDL y)
	{
		return x == y.Value;
	}

	public static bool operator !=(IntPtr x, PIDL y)
	{
		return !(x == y);
	}

	public T MarshalAs<T>()
	{
		return (T)Marshal.PtrToStructure(Value, typeof(T));
	}

	public void Free()
	{
		ShellNativeMethods.ILFree(Value);
	}

	public override bool Equals(object obj)
	{
		if (obj != null)
		{
			if (obj is PIDL)
			{
				return Value == ((PIDL)obj).Value;
			}
			if (obj is IntPtr)
			{
				return Value == (IntPtr)obj;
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
		return $"{Value}";
	}
}
