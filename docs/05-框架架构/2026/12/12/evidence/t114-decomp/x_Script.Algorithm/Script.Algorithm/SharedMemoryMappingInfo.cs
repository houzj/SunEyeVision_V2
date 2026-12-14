using System;

namespace Script.Algorithm;

public struct SharedMemoryMappingInfo
{
	public IntPtr pMappingView;

	public IntPtr hMapping;

	public uint uiMappingSize;

	public string strMappingName;
}
