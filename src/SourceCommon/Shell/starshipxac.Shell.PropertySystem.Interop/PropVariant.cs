using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

[StructLayout(LayoutKind.Explicit, Pack = 1)]
internal struct PropVariant
{
	[FieldOffset(0)]
	internal ushort varType;

	[FieldOffset(2)]
	internal ushort wReserved1;

	[FieldOffset(4)]
	internal ushort wReserved2;

	[FieldOffset(6)]
	internal ushort wReserved3;

	[FieldOffset(8)]
	internal sbyte cVal;

	[FieldOffset(8)]
	internal byte bVal;

	[FieldOffset(8)]
	internal short iVal;

	[FieldOffset(8)]
	internal ushort uiVal;

	[FieldOffset(8)]
	internal int intVal;

	[FieldOffset(8)]
	internal uint uintVal;

	[FieldOffset(8)]
	internal long lVal;

	[FieldOffset(8)]
	internal ulong ulVal;

	[FieldOffset(8)]
	internal float fltVal;

	[FieldOffset(8)]
	internal double dblVal;

	[FieldOffset(8)]
	internal short boolVal;

	[FieldOffset(8)]
	internal IntPtr pclsidVal;

	[FieldOffset(8)]
	internal IntPtr pszVal;

	[FieldOffset(8)]
	internal IntPtr pwszVal;

	[FieldOffset(8)]
	internal IntPtr punkVal;

	[FieldOffset(8)]
	internal PROPARRAY ca;

	[FieldOffset(8)]
	internal System.Runtime.InteropServices.ComTypes.FILETIME filetime;

	public bool IsNullOrEmpty
	{
		get
		{
			if (varType != 0)
			{
				return varType == 1;
			}
			return true;
		}
	}

	public static PropVariant FromString(string value)
	{
		PropVariantNativeMethods.InitPropVariantFromString(value, out var ppropvar);
		return ppropvar;
	}

	public static PropVariant FromStringArray(string[] values)
	{
		HRESULT hRESULT = PropVariantNativeMethods.InitPropVariantFromStringVector(values, (uint)values.Length, out var ppropvar);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppropvar;
	}

	public static PropVariant FromStringAs(string value)
	{
		HRESULT hRESULT = PropVariantNativeMethods.InitPropVariantFromStringAsVector(value, out var ppropvar);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppropvar;
	}

	public static PropVariant FromInt8(sbyte value)
	{
		return new PropVariant
		{
			cVal = value,
			varType = 16
		};
	}

	public static PropVariant FromUInt8(byte value)
	{
		return new PropVariant
		{
			bVal = value,
			varType = 17
		};
	}

	public static PropVariant FromInt16(short value)
	{
		PropVariantNativeMethods.InitPropVariantFromInt16(value, out var ppropvar);
		return ppropvar;
	}

	public static PropVariant FromInt16Array(short[] values)
	{
		HRESULT hRESULT = PropVariantNativeMethods.InitPropVariantFromInt16Vector(values, (uint)values.Length, out var ppropvar);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppropvar;
	}

	public static PropVariant FromUInt16(ushort value)
	{
		PropVariantNativeMethods.InitPropVariantFromUInt16(value, out var ppropvar);
		return ppropvar;
	}

	public static PropVariant FromUInt16Array(ushort[] values)
	{
		HRESULT hRESULT = PropVariantNativeMethods.InitPropVariantFromUInt16Vector(values, (uint)values.Length, out var ppropvar);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppropvar;
	}

	public static PropVariant FromInt32(int value)
	{
		PropVariantNativeMethods.InitPropVariantFromInt32(value, out var ppropvar);
		return ppropvar;
	}

	public static PropVariant FromInt32Array(int[] values)
	{
		HRESULT hRESULT = PropVariantNativeMethods.InitPropVariantFromInt32Vector(values, (uint)values.Length, out var ppropvar);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppropvar;
	}

	public static PropVariant FromUInt32(uint value)
	{
		PropVariantNativeMethods.InitPropVariantFromUInt32(value, out var ppropvar);
		return ppropvar;
	}

	public static PropVariant FromUInt32Array(uint[] values)
	{
		HRESULT hRESULT = PropVariantNativeMethods.InitPropVariantFromUInt32Vector(values, (uint)values.Length, out var ppropvar);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppropvar;
	}

	public static PropVariant FromInt64(long value)
	{
		PropVariantNativeMethods.InitPropVariantFromInt64(value, out var ppropvar);
		return ppropvar;
	}

	public static PropVariant FromInt64Array(long[] values)
	{
		HRESULT hRESULT = PropVariantNativeMethods.InitPropVariantFromInt64Vector(values, (uint)values.Length, out var ppropvar);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppropvar;
	}

	public static PropVariant FromUInt64(ulong value)
	{
		PropVariantNativeMethods.InitPropVariantFromUInt64(value, out var ppropvar);
		return ppropvar;
	}

	public static PropVariant FromUInt64Array(ulong[] value)
	{
		HRESULT hRESULT = PropVariantNativeMethods.InitPropVariantFromUInt64Vector(value, (uint)value.Length, out var ppropvar);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppropvar;
	}

	public static PropVariant FromSingle(float value)
	{
		return new PropVariant
		{
			fltVal = value,
			varType = 4
		};
	}

	public static PropVariant FromDouble(double value)
	{
		PropVariantNativeMethods.InitPropVariantFromDouble(value, out var ppropvar);
		return ppropvar;
	}

	public static PropVariant FromDoubleArray(double[] values)
	{
		HRESULT hRESULT = PropVariantNativeMethods.InitPropVariantFromDoubleVector(values, (uint)values.Length, out var ppropvar);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppropvar;
	}

	public static PropVariant FromBoolean(bool value)
	{
		PropVariantNativeMethods.InitPropVariantFromBoolean(value, out var ppropvar);
		return ppropvar;
	}

	public static PropVariant FromBooleanArray(bool[] values)
	{
		HRESULT hRESULT = PropVariantNativeMethods.InitPropVariantFromBooleanVector(values, (uint)values.Length, out var ppropvar);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppropvar;
	}

	public static PropVariant FromDateTime(DateTime value)
	{
		DateTimeToFileTime(value, out var pftIn);
		HRESULT hRESULT = PropVariantNativeMethods.InitPropVariantFromFileTime(ref pftIn, out var ppropvar);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppropvar;
	}

	public static PropVariant FromDateTimeArray(DateTime[] value)
	{
		System.Runtime.InteropServices.ComTypes.FILETIME[] array = new System.Runtime.InteropServices.ComTypes.FILETIME[value.Length];
		for (int i = 0; i < value.Length; i++)
		{
			DateTimeToFileTime(value[i], out array[i]);
		}
		HRESULT hRESULT = PropVariantNativeMethods.InitPropVariantFromFileTimeVector(array, (uint)array.Length, out var ppropvar);
		if (HRESULT.Failed(hRESULT))
		{
			throw ShellException.FromHRESULT(hRESULT);
		}
		return ppropvar;
	}

	public static PropVariant FromGuid(Guid value)
	{
		PropVariant result = default;
		byte[] array = value.ToByteArray();
		result.pclsidVal = Marshal.AllocCoTaskMem(array.Length);
		Marshal.Copy(array, 0, result.pclsidVal, array.Length);
		result.varType = 72;
		return result;
	}

	public static PropVariant FromObject(object value)
	{
		if (value == null)
		{
			return new PropVariant
			{
				varType = 0
			};
		}
		if (value is string)
		{
			return FromString((string)value);
		}
		if (value is string[])
		{
			return FromStringArray((string[])value);
		}
		if (value is sbyte)
		{
			return FromInt8((sbyte)value);
		}
		if (value is byte)
		{
			return FromUInt8((byte)value);
		}
		if (value is short)
		{
			return FromInt16((short)value);
		}
		if (value is ushort)
		{
			return FromUInt16((ushort)value);
		}
		if (value is int)
		{
			return FromInt32((int)value);
		}
		if (value is uint)
		{
			return FromUInt32((uint)value);
		}
		if (value is long)
		{
			return FromInt64((long)value);
		}
		if (value is ulong)
		{
			return FromUInt64((ulong)value);
		}
		if (value is float)
		{
			return FromSingle((float)value);
		}
		if (value is double)
		{
			return FromDouble((double)value);
		}
		if (value is bool)
		{
			return FromBoolean((bool)value);
		}
		if (value is Guid)
		{
			return FromGuid((Guid)value);
		}
		throw new InvalidOperationException();
	}

	public object GetValue()
	{
		switch (varType)
		{
		case 0:
			return null;
		case 16:
			return GetInt8Value();
		case 17:
			return GetUInt8Value();
		case 2:
			return GetInt16Value();
		case 18:
			return GetUInt16Value();
		case 3:
		case 22:
			return GetInt32Value();
		case 19:
		case 23:
			return GetUInt32Value();
		case 20:
			return GetInt64Value();
		case 21:
			return GetUInt64Value();
		case 4:
			return GetSingleValue();
		case 5:
			return GetDoubleValue();
		case 11:
			return GetBooleanValue();
		case 72:
			return GetGuidValue();
		case 7:
			return DateTime.FromOADate(dblVal);
		case 64:
			return GetDateTimeValue();
		case 65:
			return GetBlobValue();
		case 30:
		case 31:
			return GetStringValue();
		case 13:
			return Marshal.GetObjectForIUnknown(punkVal);
		case 4112:
			return GetInt8ArrayValue();
		case 4113:
			return GetUInt8ArrayValue();
		case 4098:
			return GetInt16ArrayValue();
		case 4114:
			return GetUInt16ArrayValue();
		case 4099:
			return GetInt32ArrayValue();
		case 4115:
			return GetUInt32ArrayValue();
		case 4116:
			return GetInt64ArrayValue();
		case 4117:
			return GetUInt64ArrayValue();
		case 4100:
			return GetSingleArrayValue();
		case 4101:
			return GetDoubleArrayValue();
		case 4107:
			return GetBooleanArrayValue();
		case 4160:
			return GetDateTimeArrayValue();
		case 4126:
		case 4127:
			return GetStringArrayValue();
		default:
			return null;
		}
	}

	public T GetValue<T>()
	{
		object value = GetValue();
		if (value == null)
		{
			return default;
		}
		T val = (T)value;
		if (val == null)
		{
			return default;
		}
		return val;
	}

	public string GetStringValue()
	{
		string result = null;
		if (varType == 30)
		{
			result = Marshal.PtrToStringAnsi(pszVal);
		}
		else if (varType == 31)
		{
			result = Marshal.PtrToStringUni(pwszVal);
		}
		return result;
	}

	public string[] GetStringArrayValue()
	{
		string[] array = new string[ca.cElems];
		if (varType == 4126)
		{
			for (int i = 0; i < array.Length; i++)
			{
				IntPtr ptr = Marshal.ReadIntPtr(ca.pElems, i * IntPtr.Size);
				array[i] = Marshal.PtrToStringAnsi(ptr);
			}
		}
		else if (varType == 4127)
		{
			for (int j = 0; j < array.Length; j++)
			{
				IntPtr ptr2 = Marshal.ReadIntPtr(ca.pElems, j * IntPtr.Size);
				array[j] = Marshal.PtrToStringUni(ptr2);
			}
		}
		return array;
	}

	public sbyte GetInt8Value()
	{
		return cVal;
	}

	public sbyte[] GetInt8ArrayValue()
	{
		sbyte[] array = new sbyte[ca.cElems];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (sbyte)Marshal.ReadByte(ca.pElems, i);
		}
		return array;
	}

	public byte GetUInt8Value()
	{
		return bVal;
	}

	public byte[] GetUInt8ArrayValue()
	{
		byte[] array = new byte[ca.cElems];
		Marshal.Copy(ca.pElems, array, 0, array.Length);
		return array;
	}

	public short GetInt16Value()
	{
		return iVal;
	}

	public short[] GetInt16ArrayValue()
	{
		short[] array = new short[ca.cElems];
		for (uint num = 0u; num < array.Length; num++)
		{
			PropVariantNativeMethods.PropVariantGetInt16Elem(this, num, out array[num]);
		}
		return array;
	}

	public ushort GetUInt16Value()
	{
		return uiVal;
	}

	public ushort[] GetUInt16ArrayValue()
	{
		ushort[] array = new ushort[ca.cElems];
		for (uint num = 0u; num < array.Length; num++)
		{
			PropVariantNativeMethods.PropVariantGetUInt16Elem(this, num, out array[num]);
		}
		return array;
	}

	public int GetInt32Value()
	{
		return intVal;
	}

	public int[] GetInt32ArrayValue()
	{
		int[] array = new int[ca.cElems];
		for (uint num = 0u; num < ca.cElems; num++)
		{
			PropVariantNativeMethods.PropVariantGetInt32Elem(this, num, out array[num]);
		}
		return array;
	}

	public uint GetUInt32Value()
	{
		return uintVal;
	}

	public uint[] GetUInt32ArrayValue()
	{
		uint[] array = new uint[ca.cElems];
		for (uint num = 0u; num < array.Length; num++)
		{
			PropVariantNativeMethods.PropVariantGetUInt32Elem(this, num, out array[num]);
		}
		return array;
	}

	public long GetInt64Value()
	{
		return lVal;
	}

	public long[] GetInt64ArrayValue()
	{
		long[] array = new long[ca.cElems];
		for (uint num = 0u; num < array.Length; num++)
		{
			PropVariantNativeMethods.PropVariantGetInt64Elem(this, num, out array[num]);
		}
		return array;
	}

	public ulong GetUInt64Value()
	{
		return ulVal;
	}

	public ulong[] GetUInt64ArrayValue()
	{
		ulong[] array = new ulong[ca.cElems];
		for (uint num = 0u; num < array.Length; num++)
		{
			PropVariantNativeMethods.PropVariantGetUInt64Elem(this, num, out array[num]);
		}
		return array;
	}

	public float GetSingleValue()
	{
		return fltVal;
	}

	public float[] GetSingleArrayValue()
	{
		float[] array = new float[ca.cElems];
		Marshal.Copy(ca.pElems, array, 0, array.Length);
		return array;
	}

	public double GetDoubleValue()
	{
		return dblVal;
	}

	public double[] GetDoubleArrayValue()
	{
		double[] array = new double[ca.cElems];
		for (uint num = 0u; num < array.Length; num++)
		{
			PropVariantNativeMethods.PropVariantGetDoubleElem(this, num, out array[num]);
		}
		return array;
	}

	public bool GetBooleanValue()
	{
		return boolVal != 0;
	}

	public bool[] GetBooleanArrayValue()
	{
		bool[] array = new bool[ca.cElems];
		for (uint num = 0u; num < array.Length; num++)
		{
			PropVariantNativeMethods.PropVariantGetBooleanElem(this, num, out array[num]);
		}
		return array;
	}

	public DateTime GetDateTimeValue()
	{
		FileTimeToDateTime(ref filetime, out var dateTime);
		return dateTime;
	}

	public DateTime[] GetDateTimeArrayValue()
	{
		DateTime[] array = new DateTime[ca.cElems];
		for (uint num = 0u; num < array.Length; num++)
		{
			PropVariantNativeMethods.PropVariantGetFileTimeElem(this, num, out var pftVal);
			FileTimeToDateTime(ref pftVal, out array[num]);
		}
		return array;
	}

	public byte[] GetBlobValue()
	{
		byte[] array = new byte[ca.cElems];
		Marshal.Copy(ca.pElems, array, 0, (int)ca.cElems);
		return array;
	}

	public Guid GetGuidValue()
	{
		byte[] array = new byte[16];
		Marshal.Copy(pclsidVal, array, 0, 16);
		return new Guid(array);
	}

	public Guid[] GetGuidArrayValue()
	{
		Guid[] array = new Guid[ca.cElems];
		for (int i = 0; i < ca.cElems; i++)
		{
			byte[] array2 = new byte[16];
			Marshal.Copy(ca.pElems, array2, i * 16, 16);
			array[i] = new Guid(array2);
		}
		return array;
	}

	public void Clear()
	{
		if (!IsNullOrEmpty)
		{
			PropVariant pvar = this;
			PropVariantNativeMethods.PropVariantClear(ref pvar);
			varType = 0;
		}
	}

	private static void DateTimeToFileTime(DateTime value, out System.Runtime.InteropServices.ComTypes.FILETIME filetime)
	{
		long num = value.ToFileTime();
		filetime.dwLowDateTime = (int)(num & 0xFFFFFFFFu);
		filetime.dwHighDateTime = (int)(num >> 32);
	}

	private static void FileTimeToDateTime(ref System.Runtime.InteropServices.ComTypes.FILETIME value, out DateTime dateTime)
	{
		long fileTime = ((long)value.dwHighDateTime << 32) | (uint)value.dwLowDateTime;
		dateTime = DateTime.FromFileTime(fileTime);
	}

	public override string ToString()
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		object[] array = new object[2]
		{
			GetValue(),
			null
		};
		VarEnum varEnum = (VarEnum)varType;
		array[1] = varEnum.ToString();
		return string.Format(invariantCulture, "{0}: {1}", array);
	}
}
