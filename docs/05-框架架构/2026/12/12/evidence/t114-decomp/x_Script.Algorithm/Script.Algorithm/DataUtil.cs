using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Script.Algorithm;

public class DataUtil
{
	public static byte[] UTF8GetBytesPadZero(string str)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(str);
		byte[] array = new byte[bytes.Length + 1];
		Buffer.BlockCopy(bytes, 0, array, 0, bytes.Length);
		array[array.Length - 1] = 0;
		return array;
	}

	public static string UTF8GetString(byte[] bt)
	{
		string text = Encoding.UTF8.GetString(bt);
		char[] trimChars = new char[1];
		return text.TrimEnd(trimChars);
	}

	public static byte[] Structure2Bytes(object structObj)
	{
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			int num = Marshal.SizeOf(structObj);
			byte[] array = new byte[num];
			intPtr = Marshal.AllocHGlobal(num);
			if (intPtr == IntPtr.Zero)
			{
				throw new Exception("AllocHGlobal memory is Error in Structure2Bytes!");
			}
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

	public static byte[] UIntToByte(uint val)
	{
		return BitConverter.GetBytes(val);
	}

	public static byte[] FloatToByte(float val)
	{
		return BitConverter.GetBytes(val);
	}

	public static T[] IntPtr2Structures<T>(IntPtr pt, int lenth)
	{
		try
		{
			T[] array = new T[lenth];
			int num = Marshal.SizeOf(typeof(T));
			for (int i = 0; i < lenth; i++)
			{
				IntPtr zero = IntPtr.Zero;
				zero = ((8 != IntPtr.Size) ? ((IntPtr)((uint)(int)pt + i * num)) : IntPtr.Add(pt, i * num));
				array[i] = (T)Marshal.PtrToStructure(zero, typeof(T));
			}
			return array;
		}
		catch (Exception ex)
		{
			throw new Exception("Error in IntPtr2Structures: " + ex.Message);
		}
	}

	public static T[] IntPtr2Ts<T>(IntPtr ptr, int size)
	{
		if (size == 0 || ptr == IntPtr.Zero)
		{
			return null;
		}
		T[] array = new T[size];
		try
		{
			if (array is int[])
			{
				int[] destination = array as int[];
				Marshal.Copy(ptr, destination, 0, size);
			}
			else if (array is byte[])
			{
				byte[] destination2 = array as byte[];
				Marshal.Copy(ptr, destination2, 0, size);
			}
			else
			{
				if (!(array is float[]))
				{
					return null;
				}
				float[] destination3 = array as float[];
				Marshal.Copy(ptr, destination3, 0, size);
			}
			return array;
		}
		catch
		{
			return array;
		}
	}

	public static string RepairName(string paraName)
	{
		if (string.IsNullOrEmpty(paraName))
		{
			return paraName;
		}
		if (paraName.Length > 0 && paraName[0] != '%' && paraName[paraName.Length - 1] != '%')
		{
			paraName = "%" + paraName + "%";
		}
		return paraName;
	}
}
