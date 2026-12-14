using System;

namespace Script.Algorithm;

public class MemoryInfo
{
	public int index = 0;

	public int dataLen = 0;

	public string memoryFileName = "";

	public IntPtr hShareMemoryHandle = IntPtr.Zero;

	public IntPtr hBufferView = IntPtr.Zero;
}
