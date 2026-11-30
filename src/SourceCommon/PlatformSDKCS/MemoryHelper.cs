using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public static class MemoryHelper
{
	public enum MapAccess
	{
		FileMapCopy = 1,
		FileMapWrite = 2,
		FileMapRead = 4,
		FileMapAllAccess = 31
	}

	public static long imageBufferOffset;

	private static IntPtr largeMemoryIntPtr;

	private const int MaxMemoryLenth = 268435455;

	private static int offset;

	public static IntPtr CreateFile(string lpFileName, int dwDesiredAccess, int dwShareMode, IntPtr lpSecurityAttributes, int dwCreationDisposition, int dwFlagsAndAttributes, IntPtr hTemplateFile)
	{
		return MemoryNativeMethods.CreateFile(lpFileName, dwDesiredAccess, dwShareMode, lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile);
	}

	public static IntPtr CreateFileMapping(IntPtr hFile, IntPtr lpAttributes, long flProtect, long dwMaximumSizeLow, long dwMaximumSizeHigh, string lpName)
	{
		return MemoryNativeMethods.CreateFileMapping(hFile, lpAttributes, flProtect, dwMaximumSizeLow, dwMaximumSizeHigh, lpName);
	}

	public static bool FlushViewOfFile(IntPtr lpBaseAddress, IntPtr dwNumBytesToFlush)
	{
		return MemoryNativeMethods.FlushViewOfFile(lpBaseAddress, dwNumBytesToFlush);
	}

	public static IntPtr MapViewOfFile(IntPtr hFileMappingObject, long dwDesiredAccess, long dwFileOffsetHigh, long dwFileOffsetLow, IntPtr dwNumBytesToMap)
	{
		return MemoryNativeMethods.MapViewOfFile(hFileMappingObject, dwDesiredAccess, dwFileOffsetHigh, dwFileOffsetLow, dwNumBytesToMap);
	}

	public static IntPtr OpenFileMapping(long dwDesiredAccess, bool bInheritHandle, string lpName)
	{
		return MemoryNativeMethods.OpenFileMapping(dwDesiredAccess, bInheritHandle, lpName);
	}

	public static bool UnmapViewOfFile(IntPtr lpBaseAddress)
	{
		return MemoryNativeMethods.UnmapViewOfFile(lpBaseAddress);
	}

	public static bool CloseHandle(IntPtr handle)
	{
		return MemoryNativeMethods.CloseHandle(handle);
	}

	public static object ReadFromMemory(long imageDataSize, string fileName, byte[] pBuffer, int startOffset)
	{
		long value = imageDataSize + imageBufferOffset - startOffset;
		IntPtr intPtr = OpenFileMapping(4L, bInheritHandle: false, fileName);
		if (intPtr == IntPtr.Zero)
		{
			return null;
		}
		IntPtr intPtr2 = MapViewOfFile(intPtr, 4L, 0L, 0L, new IntPtr(value));
		if (intPtr2 == IntPtr.Zero)
		{
			return null;
		}
		Marshal.Copy(intPtr2 + startOffset, pBuffer, 0, (int)imageDataSize);
		if (intPtr2 != IntPtr.Zero)
		{
			UnmapViewOfFile(intPtr2);
		}
		if (intPtr != IntPtr.Zero)
		{
			CloseHandle(intPtr);
		}
		return pBuffer;
	}

	public static object ReadFromMemory(long imageDataSize, string fileName, byte[] pBuffer)
	{
		return ReadFromMemory(imageDataSize, fileName, pBuffer, 0);
	}

	static MemoryHelper()
	{
		imageBufferOffset = 152L;
		largeMemoryIntPtr = Marshal.AllocHGlobal(268435455);
	}

	private static IntPtr GetBytes(int lenth, out int oriOffset)
	{
		if (offset + lenth > 268435455)
		{
			offset = 0;
		}
		if (lenth > 268435455)
		{
			Marshal.FreeHGlobal(largeMemoryIntPtr);
			largeMemoryIntPtr = Marshal.AllocHGlobal(lenth);
		}
		oriOffset = offset;
		IntPtr result = largeMemoryIntPtr + offset;
		offset += lenth;
		return result;
	}

	[DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "memcpy")]
	public static extern void MemCopy(IntPtr dest, IntPtr src, int count);

	internal static IntPtr VMReadFromMemoryPtr(IntPtr memoryPtr, int dataLenth)
	{
		IntPtr bytes = GetBytes(dataLenth, out var _);
		MemCopy(bytes, memoryPtr, dataLenth);
		return bytes;
	}

	public static IntPtr VMReadFromMemory(string fileName, int startOffset, out int lenth)
	{
		byte[] array = new byte[9];
		long value = array.Length;
		IntPtr intPtr = OpenFileMapping(4L, bInheritHandle: false, fileName);
		lenth = 0;
		if (intPtr == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		IntPtr intPtr2 = MapViewOfFile(intPtr, 4L, 0L, 0L, new IntPtr(value));
		if (intPtr2 == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		Marshal.Copy(intPtr2, array, 0, array.Length);
		UnmapViewOfFile(intPtr2);
		if (array[8] != 0)
		{
			return IntPtr.Zero;
		}
		int num = BitConverter.ToInt32(array, 0);
		if (num < 0)
		{
			return IntPtr.Zero;
		}
		lenth = num;
		IntPtr bytes = GetBytes(num, out var _);
		value = (long)num + (long)startOffset;
		intPtr2 = MapViewOfFile(intPtr, 4L, 0L, 0L, new IntPtr(value));
		if (intPtr2 == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		MemCopy(bytes, intPtr2 + startOffset, num);
		if (intPtr2 != IntPtr.Zero)
		{
			UnmapViewOfFile(intPtr2);
		}
		if (intPtr != IntPtr.Zero)
		{
			CloseHandle(intPtr);
		}
		return bytes;
	}

	public static object DeepCopyObject(object obj)
	{
		if (obj != null)
		{
			object obj2 = Activator.CreateInstance(obj.GetType());
			FieldInfo[] fields = obj.GetType().GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.FieldType.GetInterface("IList", ignoreCase: false) == null)
				{
					fieldInfo.SetValue(obj2, fieldInfo.GetValue(obj));
					continue;
				}
				IList list = (IList)fieldInfo.GetValue(obj2);
				if (list == null)
				{
					continue;
				}
				foreach (object item in (IList)fieldInfo.GetValue(obj))
				{
					list.Add(DeepCopyObject(item));
				}
			}
			return obj2;
		}
		return null;
	}
}
