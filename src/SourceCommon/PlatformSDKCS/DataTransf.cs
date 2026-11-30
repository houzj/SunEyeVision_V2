using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class DataTransf
{
	/// <summary>
	/// 结构体转byte数组
	/// </summary>
	/// <param name="structObj">要转换的结构体</param>
	/// <returns>转换后的byte数组</returns>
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

	/// <summary>
	/// int转byte数组
	/// </summary>
	/// <param name="val">要转换的整型数据</param>
	/// <returns>转换后的byte数组</returns>
	public static byte[] IntToByte(int val)
	{
		return BitConverter.GetBytes(val);
	}

	/// <summary>
	/// uint转byte数组
	/// </summary>
	/// <param name="val">要转换的整型数据</param>
	/// <returns>转换后的byte数组</returns>
	public static byte[] UIntToByte(uint val)
	{
		return BitConverter.GetBytes(val);
	}

	/// <summary>
	/// float转byte数组
	/// </summary>
	/// <param name="val">要转换的浮点型数据</param>
	/// <returns>转换后的byte数组</returns>
	public static byte[] FloatToByte(float val)
	{
		return BitConverter.GetBytes(val);
	}
}
