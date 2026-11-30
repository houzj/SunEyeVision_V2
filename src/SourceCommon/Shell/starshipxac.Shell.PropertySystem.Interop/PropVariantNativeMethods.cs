using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.PropertySystem.Interop;

internal static class PropVariantNativeMethods
{
	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern void ClearPropVariantArray([In] ref PropVariant rgPropVar, uint vVars);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT FreePropVariantArray(uint cVariants, [In][Out] ref PropVariant rgvars);

	internal static HRESULT InitPropVariantFromBoolean(bool fVal, out PropVariant ppropvar)
	{
		ppropvar = default;
		ppropvar.boolVal = (short)(fVal ? (-1) : 0);
		ppropvar.varType = 11;
		return COMErrorCodes.S_OK;
	}

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromBooleanVector([In] bool[] prgf, uint cElems, out PropVariant ppropvar);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromBuffer([In] byte[] pv, uint cb, out PropVariant ppropvar);

	internal static HRESULT InitPropVariantFromDouble(double dblVal, out PropVariant ppropvar)
	{
		ppropvar = default;
		ppropvar.dblVal = dblVal;
		ppropvar.varType = 5;
		return COMErrorCodes.S_OK;
	}

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromDoubleVector([In] double[] prgn, uint cElems, out PropVariant ppropvar);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromFileTime([In] ref System.Runtime.InteropServices.ComTypes.FILETIME pftIn, out PropVariant ppropvar);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromFileTimeVector([In] System.Runtime.InteropServices.ComTypes.FILETIME[] prgft, uint cElems, out PropVariant ppropvar);

	internal static HRESULT InitPropVariantFromInt16(short nVal, out PropVariant ppropvar)
	{
		ppropvar = default;
		ppropvar.iVal = nVal;
		ppropvar.varType = 2;
		return COMErrorCodes.S_OK;
	}

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromInt16Vector([In] short[] prgn, uint cElems, out PropVariant ppropvar);

	internal static HRESULT InitPropVariantFromInt32(int lVal, out PropVariant ppropvar)
	{
		ppropvar = default;
		ppropvar.intVal = lVal;
		ppropvar.varType = 3;
		return COMErrorCodes.S_OK;
	}

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromInt32Vector([In] int[] prgn, uint cElems, out PropVariant ppropvar);

	internal static HRESULT InitPropVariantFromInt64(long llVal, out PropVariant ppropvar)
	{
		ppropvar = default;
		ppropvar.lVal = llVal;
		ppropvar.varType = 20;
		return COMErrorCodes.S_OK;
	}

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromInt64Vector([In] long[] prgn, uint cElems, out PropVariant ppropvar);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromPropVariantVectorElem([In] ref PropVariant propvarIn, uint iElem, out PropVariant ppropvar);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromResource([In] IntPtr hinst, uint id, out PropVariant ppropvar);

	internal static HRESULT InitPropVariantFromString(string psz, out PropVariant ppropvar)
	{
		ppropvar = default;
		ppropvar.pszVal = Marshal.StringToCoTaskMemUni(psz);
		ppropvar.varType = 31;
		return COMErrorCodes.S_OK;
	}

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromStringAsVector([In] string psz, out PropVariant ppropvar);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromStringVector([In] string[] prgsz, uint cElems, out PropVariant ppropvar);

	internal static HRESULT InitPropVariantFromUInt16(ushort uiVal, out PropVariant ppropvar)
	{
		ppropvar = default;
		ppropvar.uiVal = uiVal;
		ppropvar.varType = 18;
		return COMErrorCodes.S_OK;
	}

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromUInt16Vector([In] ushort[] prgn, uint cElems, out PropVariant ppropvar);

	internal static HRESULT InitPropVariantFromUInt32(uint ulVal, out PropVariant ppropvar)
	{
		ppropvar = default;
		ppropvar.uintVal = ulVal;
		ppropvar.varType = 19;
		return COMErrorCodes.S_OK;
	}

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromUInt32Vector([In] uint[] prgn, uint cElems, out PropVariant ppropvar);

	internal static HRESULT InitPropVariantFromUInt64(ulong ullVal, out PropVariant ppropvar)
	{
		ppropvar = default;
		ppropvar.ulVal = ullVal;
		ppropvar.varType = 21;
		return COMErrorCodes.S_OK;
	}

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantFromUInt64Vector([In] ulong[] prgn, uint cElems, out PropVariant ppropvar);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT InitPropVariantVectorFromPropVariant([In] ref PropVariant propvarSingle, out PropVariant[] propvarVector);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT PropVariantChangeType(out PropVariant ppropvarDest, [In] ref PropVariant propvarSrc, [In] int flags, [In] ushort vt);

	[DllImport("Ole32.dll")]
	internal static extern HRESULT PropVariantClear([In] ref PropVariant pvar);

	[DllImport("Ole32.dll")]
	internal static extern HRESULT PropVariantCopy(out PropVariant pDst, [In] ref PropVariant pSrc);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT PropVariantGetBooleanElem([In] PropVariant propVar, [In] uint iElem, [MarshalAs(UnmanagedType.Bool)] out bool pfVal);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT PropVariantGetDoubleElem([In] PropVariant propVar, [In] uint iElem, out double pnVal);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.I4)]
	internal static extern int PropVariantGetElementCount([In] PropVariant propVar);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT PropVariantGetFileTimeElem([In] PropVariant propVar, [In] uint iElem, [MarshalAs(UnmanagedType.Struct)] out System.Runtime.InteropServices.ComTypes.FILETIME pftVal);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT PropVariantGetInt16Elem([In] PropVariant propVar, [In] uint iElem, out short pnVal);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT PropVariantGetInt32Elem([In] PropVariant propVar, [In] uint iElem, out int pnVal);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT PropVariantGetInt64Elem([In] PropVariant propVar, [In] uint iElem, out long pnVal);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT PropVariantGetStringElem([In] ref PropVariant propVar, [In] uint iElem, [MarshalAs(UnmanagedType.LPWStr)] out string ppszVal);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT PropVariantGetUInt16Elem([In] PropVariant propVar, [In] uint iElem, out ushort pnVal);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT PropVariantGetUInt32Elem([In] PropVariant propVar, [In] uint iElem, out uint pnVal);

	[DllImport("Propsys.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern HRESULT PropVariantGetUInt64Elem([In] PropVariant propVar, [In] uint iElem, out ulong pnVal);
}
