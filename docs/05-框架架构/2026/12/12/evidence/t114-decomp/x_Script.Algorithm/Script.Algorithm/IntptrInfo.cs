using System;

namespace Script.Algorithm;

public class IntptrInfo
{
	public IntPtr dataInptr { get; set; }

	public int nSize { get; set; }

	public IntptrInfo()
	{
		dataInptr = IntPtr.Zero;
		nSize = 0;
	}
}
