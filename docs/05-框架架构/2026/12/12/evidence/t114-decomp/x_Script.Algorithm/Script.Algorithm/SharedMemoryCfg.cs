using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using VM.Utility;

namespace Script.Algorithm;

public class SharedMemoryCfg
{
	private const int INVALID_HANDLE_VALUE = -1;

	private const int PAGE_READWRITE = 4;

	private const int FILE_MAP_ALL_ACCESS = 2;

	private string strGuid = "";

	private int nNodeNum = 1;

	private Dictionary<int, List<SharedMemoryMappingInfo>> shareMappingInfo = new Dictionary<int, List<SharedMemoryMappingInfo>>();

	private int ImageHeaderLen => Marshal.SizeOf(typeof(SHARED_MEM_HEADER));

	private int ProcessID
	{
		get
		{
			Process currentProcess = Process.GetCurrentProcess();
			return currentProcess.Id;
		}
	}

	public SharedMemoryCfg()
	{
		strGuid = Guid.NewGuid().ToString("B");
	}

	public void ReleaseMemory()
	{
		foreach (KeyValuePair<int, List<SharedMemoryMappingInfo>> item in shareMappingInfo)
		{
			List<SharedMemoryMappingInfo> value = item.Value;
			for (int i = 0; i < value.Count; i++)
			{
				SharedMemoryMappingInfo mapinfo = value[i];
				CloseMapping(ref mapinfo);
				value[i] = mapinfo;
			}
		}
		shareMappingInfo.Clear();
	}

	private int GetSetNodeNum()
	{
		int num = 0;
		if (ScriptNativeMethods.GetBufferNum(ref num) == 0)
		{
			LogHelper.Error($"GetSetNodeNum nNodeNum:[{num}],GetNodeNum:[{nNodeNum}]");
			return Math.Max(num, nNodeNum);
		}
		return nNodeNum;
	}

	public void SetNodeNum(string strNodeNum)
	{
		if (!string.IsNullOrEmpty(strNodeNum))
		{
			int result = 0;
			if (int.TryParse(strNodeNum, out result))
			{
				nNodeNum = ((result > nNodeNum) ? result : nNodeNum);
			}
		}
	}

	private string GeneralNewMapName(string strMapName)
	{
		if (string.IsNullOrEmpty(strMapName))
		{
			return null;
		}
		string[] array = strMapName.Split('{');
		string[] array2 = strMapName.Split('}');
		if (array.Length > 0 && array2.Length > 0)
		{
			return string.Format("{0}{1}{2}", array[0], Guid.NewGuid().ToString("B"), array2[1]);
		}
		return null;
	}

	public int AllocateSharedMemory(int nModuleId, uint nLen, ref IntPtr ptrMemory, ref string strSharedName, int nUsageType)
	{
		if (nLen < 1)
		{
			return -536870911;
		}
		try
		{
			if (!shareMappingInfo.ContainsKey(nUsageType))
			{
				shareMappingInfo.Add(nUsageType, new List<SharedMemoryMappingInfo>());
			}
			List<SharedMemoryMappingInfo> list = shareMappingInfo[nUsageType];
			int num = Enumerable.Count(list);
			SharedMemoryMappingInfo mapinfo;
			if (num > 0 && list[0].uiMappingSize == 0)
			{
				mapinfo = list.ElementAt(0);
				list.RemoveAt(0);
			}
			else if (num < GetSetNodeNum())
			{
				mapinfo = new SharedMemoryMappingInfo
				{
					uiMappingSize = 0u,
					strMappingName = $"{nModuleId}-{nUsageType}-{ProcessID}-{strGuid}-{num}"
				};
			}
			else
			{
				mapinfo = list.ElementAt(0);
				list.RemoveAt(0);
			}
			if (mapinfo.uiMappingSize < nLen + ImageHeaderLen)
			{
				if (mapinfo.uiMappingSize != 0)
				{
					CloseMapping(ref mapinfo);
					string text = GeneralNewMapName(mapinfo.strMappingName);
					if (string.IsNullOrEmpty(text))
					{
						text = string.Format("{0}-{1}-{2}-{3}-{4}", nModuleId, nUsageType, ProcessID, Guid.NewGuid().ToString("B"), num);
					}
					mapinfo.strMappingName = text;
				}
				mapinfo.uiMappingSize = nLen;
				if (CreateMapping(nModuleId, ref mapinfo) != 0)
				{
					LogHelper.Error("CreateMapping is error", nModuleId);
					return -536870910;
				}
			}
			SHARED_MEM_HEADER structure = new SHARED_MEM_HEADER
			{
				nHeaderLen = (ushort)ImageHeaderLen,
				nSize = nLen,
				nLightCopy = 0,
				szSharedMemName = UTF8GetFixLenBytes(mapinfo.strMappingName, 64)
			};
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
			Marshal.StructureToPtr(structure, intPtr, fDeleteOld: false);
			byte[] array = new byte[ImageHeaderLen];
			Marshal.Copy(intPtr, array, 0, ImageHeaderLen);
			Marshal.FreeHGlobal(intPtr);
			Marshal.Copy(array, 0, mapinfo.pMappingView, ImageHeaderLen);
			ptrMemory = mapinfo.pMappingView + ImageHeaderLen;
			strSharedName = mapinfo.strMappingName;
			list.Add(mapinfo);
			return 0;
		}
		catch (Exception ex)
		{
			LogHelper.Error("AllocateSharedMemory is error:" + ex.ToString(), nModuleId);
			return -536870911;
		}
	}

	private int CloseMapping(ref SharedMemoryMappingInfo mapinfo)
	{
		try
		{
			if (mapinfo.pMappingView != IntPtr.Zero)
			{
				MemoryHelper.UnmapViewOfFile(mapinfo.pMappingView);
				mapinfo.pMappingView = IntPtr.Zero;
			}
			if (mapinfo.hMapping != IntPtr.Zero)
			{
				MemoryHelper.CloseHandle(mapinfo.hMapping);
				mapinfo.hMapping = IntPtr.Zero;
			}
			mapinfo.uiMappingSize = 0u;
			return 0;
		}
		catch (Exception ex)
		{
			LogHelper.Error("CloseMapping is error:" + ex.ToString());
			return -536870911;
		}
	}

	private int CreateMapping(int nModuleID, ref SharedMemoryMappingInfo mapinfo)
	{
		IntPtr hFile = new IntPtr(-1);
		uint num = (uint)((double)mapinfo.uiMappingSize * 1.1 + (double)ImageHeaderLen);
		LogHelper.Error($"CreateMapping [{mapinfo.uiMappingSize}] [{num}] [{mapinfo.strMappingName}]", nModuleID);
		try
		{
			IntPtr intPtr = MemoryHelper.CreateFileMapping(hFile, IntPtr.Zero, 4, 0, num, mapinfo.strMappingName);
			if (intPtr == IntPtr.Zero)
			{
				LogHelper.Error("create filemap error " + Marshal.GetLastWin32Error(), nModuleID);
				return -536870891;
			}
			IntPtr intPtr2 = MemoryHelper.MapViewOfFile(intPtr, 2, 0, 0, new IntPtr(num));
			if (intPtr2 == IntPtr.Zero)
			{
				LogHelper.Error("create MapViewOfFile error " + Marshal.GetLastWin32Error(), nModuleID);
				MemoryHelper.CloseHandle(intPtr);
				return -536870891;
			}
			mapinfo.hMapping = intPtr;
			mapinfo.pMappingView = intPtr2;
			mapinfo.uiMappingSize = num;
		}
		catch (Exception ex)
		{
			LogHelper.Error("create MapViewOfFile error," + ex.ToString(), nModuleID);
			return -536870657;
		}
		LogHelper.Error("CreateMapping end");
		return 0;
	}

	private byte[] UTF8GetFixLenBytes(string str, int len)
	{
		byte[] array = new byte[len];
		byte[] bytes = Encoding.UTF8.GetBytes(str);
		Buffer.BlockCopy(bytes, 0, array, 0, Math.Min(bytes.Length, len));
		return array;
	}
}
