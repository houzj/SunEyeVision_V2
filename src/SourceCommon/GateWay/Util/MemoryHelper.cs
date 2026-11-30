using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.GateWay.Util;

public static class MemoryHelper
{
	public enum MapAccess
	{
		FileMapCopy = 1,
		FileMapWrite = 2,
		FileMapRead = 4,
		FileMapAllAccess = 31
	}

	public static uint imageBufferOffset = 152u;

	public static IntPtr CreateFile(string lpFileName, int dwDesiredAccess, int dwShareMode, IntPtr lpSecurityAttributes, int dwCreationDisposition, int dwFlagsAndAttributes, IntPtr hTemplateFile)
	{
		return NativeMethods.CreateFile(lpFileName, dwDesiredAccess, dwShareMode, lpSecurityAttributes, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile);
	}

	public static IntPtr CreateFileMapping(IntPtr hFile, IntPtr lpAttributes, int flProtect, int dwMaximumSizeLow, int dwMaximumSizeHigh, string lpName)
	{
		return CreateFileMapping(hFile, lpAttributes, flProtect, dwMaximumSizeLow, dwMaximumSizeHigh, lpName);
	}

	public static bool FlushViewOfFile(IntPtr lpBaseAddress, IntPtr dwNumBytesToFlush)
	{
		return NativeMethods.FlushViewOfFile(lpBaseAddress, dwNumBytesToFlush);
	}

	public static IntPtr MapViewOfFile(IntPtr hFileMappingObject, int dwDesiredAccess, int dwFileOffsetHigh, int dwFileOffsetLow, IntPtr dwNumBytesToMap)
	{
		return NativeMethods.MapViewOfFile(hFileMappingObject, dwDesiredAccess, dwFileOffsetHigh, dwFileOffsetLow, dwNumBytesToMap);
	}

	public static IntPtr OpenFileMapping(int dwDesiredAccess, bool bInheritHandle, string lpName)
	{
		return NativeMethods.OpenFileMapping(dwDesiredAccess, bInheritHandle, lpName);
	}

	public static bool UnmapViewOfFile(IntPtr lpBaseAddress)
	{
		return NativeMethods.UnmapViewOfFile(lpBaseAddress);
	}

	public static bool CloseHandle(IntPtr handle)
	{
		return NativeMethods.CloseHandle(handle);
	}

	public static object ReadFromMemory(uint imageDataSize, string fileName, byte[] pBuffer, int startOffset)
	{
		long value = imageDataSize + imageBufferOffset - startOffset;
		IntPtr intPtr = OpenFileMapping(4, bInheritHandle: false, fileName);
		if (intPtr == IntPtr.Zero)
		{
			return null;
		}
		IntPtr intPtr2 = MapViewOfFile(intPtr, 4, 0, 0, new IntPtr(value));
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

	public static object ReadFromMemory(uint imageDataSize, string fileName, byte[] pBuffer)
	{
		return ReadFromMemory(imageDataSize, fileName, pBuffer, 0);
	}

	public static byte[] VMReadFromMemory(string fileName, int startOffset)
	{
		byte[] array = new byte[4];
		uint num = (uint)array.Length;
		IntPtr intPtr = OpenFileMapping(4, bInheritHandle: false, fileName);
		if (intPtr == IntPtr.Zero)
		{
			return null;
		}
		IntPtr intPtr2 = MapViewOfFile(intPtr, 4, 0, 0, new IntPtr(num));
		if (intPtr2 == IntPtr.Zero)
		{
			return null;
		}
		Marshal.Copy(intPtr2, array, 0, array.Length);
		if (intPtr2 != IntPtr.Zero)
		{
			UnmapViewOfFile(intPtr2);
		}
		int num2 = BitConverter.ToInt32(array, 0);
		if (num2 < 0)
		{
			return null;
		}
		byte[] array2 = new byte[num2];
		num = (uint)(num2 + startOffset);
		intPtr2 = MapViewOfFile(intPtr, 4, 0, 0, new IntPtr(num));
		if (intPtr2 == IntPtr.Zero)
		{
			return null;
		}
		Marshal.Copy(intPtr2 + startOffset, array2, 0, num2);
		if (intPtr2 != IntPtr.Zero)
		{
			UnmapViewOfFile(intPtr2);
		}
		if (intPtr != IntPtr.Zero)
		{
			CloseHandle(intPtr);
		}
		return array2;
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
