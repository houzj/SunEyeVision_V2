using System;
using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public class DataTransf
{
	public static byte[] Structure2Bytes(object structObj)
	{
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			int num = Marshal.SizeOf(structObj);
			byte[] array = new byte[num];
			intPtr = Marshal.AllocHGlobal(num);
			Marshal.StructureToPtr(structObj, intPtr, fDeleteOld: false);
			Marshal.Copy(intPtr, array, 0, num);
			Marshal.FreeHGlobal(intPtr);
			return array;
		}
		catch (Exception ex)
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
			throw new Exception("Error in Structure2Bytes! " + ex.Message);
		}
	}

	public static byte[] IntToByte(int val)
	{
		return BitConverter.GetBytes(val);
	}

	public static byte[] FloatToByte(float val)
	{
		return BitConverter.GetBytes(val);
	}
}
