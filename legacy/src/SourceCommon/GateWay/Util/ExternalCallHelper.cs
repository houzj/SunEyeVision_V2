using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.GateWay.Util;

public static class ExternalCallHelper
{
	public static IntPtr Bytes2IntPtr(byte[] bytes, out GCHandle hObject)
	{
		hObject = GCHandle.Alloc(bytes, GCHandleType.Pinned);
		return hObject.AddrOfPinnedObject();
	}

	public static void FreeGCHandle(GCHandle hObject)
	{
		if (hObject.IsAllocated)
		{
			hObject.Free();
		}
	}

	public static IntPtr ArrayToIntptr(byte[] source)
	{
		if (source == null)
		{
			return IntPtr.Zero;
		}
		IntPtr intPtr = Marshal.AllocHGlobal(source.Length);
		Marshal.Copy(source, 0, intPtr, source.Length);
		return intPtr;
	}

	public static IntPtr Object2IntPtr(object obj)
	{
		GCHandle gCHandle = GCHandle.Alloc(obj, GCHandleType.Pinned);
		IntPtr result = gCHandle.AddrOfPinnedObject();
		if (gCHandle.IsAllocated)
		{
			gCHandle.Free();
		}
		return result;
	}

	public static byte[] IntPtr2Bytes(IntPtr ptr, int size)
	{
		byte[] array = new byte[size];
		Marshal.Copy(ptr, array, 0, size);
		return array;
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

	public static void PtrToStructure<T>(IntPtr ptr, ref T structure)
	{
		structure = (T)Marshal.PtrToStructure(ptr, typeof(T));
		Marshal.FreeHGlobal(ptr);
	}

	public static void StructureToPtr(object structure, ref IntPtr ptr)
	{
		ptr = Marshal.AllocCoTaskMem(Marshal.SizeOf(structure));
		Marshal.StructureToPtr(structure, ptr, fDeleteOld: true);
	}

	public static IntPtr StructureToPtr(object structure)
	{
		IntPtr intPtr = Marshal.AllocCoTaskMem(Marshal.SizeOf(structure));
		Marshal.StructureToPtr(structure, intPtr, fDeleteOld: true);
		return intPtr;
	}

	public static byte[] StructToBytes(object structObj, int size)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.StructureToPtr(structObj, intPtr, fDeleteOld: false);
			byte[] array = new byte[size];
			Marshal.Copy(intPtr, array, 0, size);
			return array;
		}
		catch (Exception ex)
		{
			throw new Exception("Error in StructToBytes ! " + ex.Message);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public static T BytesToStruct<T>(byte[] bytes, int startIndex, int length)
	{
		if (bytes == null)
		{
			return default;
		}
		if (bytes.Length == 0)
		{
			return default;
		}
		IntPtr intPtr = Marshal.AllocHGlobal(length);
		try
		{
			Marshal.Copy(bytes, startIndex, intPtr, length);
			return (T)Marshal.PtrToStructure(intPtr, typeof(T));
		}
		catch (Exception ex)
		{
			throw new Exception("Error in BytesToStruct ! " + ex.Message);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public static T[] PtrToStructurs<T>(IntPtr pt, int lenth)
	{
		T[] array = new T[lenth];
		for (int i = 0; i < lenth; i++)
		{
			IntPtr ptr = pt + i * Marshal.SizeOf(typeof(T));
			array[i] = (T)Marshal.PtrToStructure(ptr, typeof(T));
		}
		return array;
	}

	public static IntPtr StringToPtr(string str)
	{
		return Marshal.StringToHGlobalAnsi(str);
	}
}
