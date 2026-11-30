using System;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// VM格式的共享内存封装类
/// </summary>
internal class SharedMemoryItemVM
{
	/// <summary>
	/// 共享内存地址
	/// </summary>
	private string MemAddress = "";

	/// <summary>
	/// 共享内存OpenFileMapping句柄
	/// </summary>
	private IntPtr OpenHandle = IntPtr.Zero;

	/// <summary>
	/// 共享内存MapViewOfFile句柄
	/// </summary>
	private IntPtr MapHandle = IntPtr.Zero;

	/// <summary>
	/// 共享内存期望执行次数
	/// </summary>
	public uint ExecuteCountExpected = 0u;

	/// <summary>
	/// 共享内存实际执行次数
	/// </summary>
	public uint ExecuteCountCurrent = 0u;

	/// <summary>
	/// 内存数据指针
	/// </summary>
	public IntPtr DataPtr = IntPtr.Zero;

	/// <summary>
	/// 内存数据长度
	/// </summary>
	public long DataLen = 0L;

	public SharedMemoryItemVM(string memAddress, uint executeCount)
	{
		MemAddress = memAddress;
		ExecuteCountExpected = executeCount;
	}

	/// <summary>
	/// 解析获取共享内存内数据指针
	/// </summary>
	public IntPtr GetDataPtr()
	{
		DisposeRes();
		DataPtr = MemoryHelper.VMGetMemDataPtr(MemAddress, ref OpenHandle, ref MapHandle, ref DataLen, ref ExecuteCountCurrent);
		return DataPtr;
	}

	/// <summary>
	/// 重置句柄 释放资源
	/// </summary>
	public bool DisposeRes()
	{
		bool result = false;
		ExecuteCountCurrent = 0u;
		DataPtr = IntPtr.Zero;
		DataLen = 0L;
		if (IntPtr.Zero != MapHandle)
		{
			result = MemoryHelper.UnmapViewOfFile(MapHandle);
			MapHandle = IntPtr.Zero;
		}
		if (IntPtr.Zero != OpenHandle)
		{
			result = MemoryHelper.CloseHandle(OpenHandle);
			OpenHandle = IntPtr.Zero;
		}
		return result;
	}

	~SharedMemoryItemVM()
	{
		DisposeRes();
	}
}
