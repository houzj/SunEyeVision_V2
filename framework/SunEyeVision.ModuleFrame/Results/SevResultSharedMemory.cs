using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.ModuleFrame;

/// <summary>
/// 结果大对象（图像）的命名共享内存写方。
///
/// 原厂对应：服务端 <c>ModuleFrame.dll</c> 的 <c>CShmFileMapping::CreateMapFile</c> /
/// <c>WriteMapView</c>，把大块数据写成命名共享内存，结果项只携带名字与长度。
/// 客户端按名读取见 <c>MemoryHelper.SevReadFromMemory</c> 与 <c>MemoryHelper.SevGetMemDataPtr</c>。
///
/// 缓冲数量按原厂配置 <c>ModuleProxyConfiguration.ini: BufferNodeNum = 2</c> 轮转：
/// 同一模块同一输出图固定两个槽位（执行号取模），历史结果条目只记槽名与执行号，
/// 不随历史条数复制图像字节。客户端按执行号校验拿到的是不是自己那一轮。
/// 注意原厂同一语义下「历史条目不带独立图像」：槽被后一轮覆盖后，旧条目读到的执行号不匹配。
///
/// 头部 128 字节布局（客户端读取协议，取证见
/// docs/collaboration/acceptance/结果缓存子系统原厂取证-20261203.html §11.2）：
/// <list type="bullet">
/// <item><c>[0..7]</c> 数据长度 int64</item>
/// <item><c>[8]</c> 状态字节，0 表示可读</item>
/// <item><c>[14..15]</c> 数据起始偏移 int16（本实现固定 128）</item>
/// <item><c>[80..83]</c> 执行号 uint32</item>
/// </list>
/// </summary>
internal static class SevResultSharedMemory
{
	/// <summary>头部长度，与原厂 <c>WriteExecuteCountInSharedMemory</c> 的 0x80 一致。</summary>
	internal const int HeaderLength = 128;

	/// <summary>每个输出图默认保留的缓冲槽数（原厂 BufferNodeNum 配置默认 2）。</summary>
	internal const int BufferNodeCount = 2;

	/// <summary>按模块覆盖的缓冲槽数（原厂 <c>IMVS_PF_SetImageBufferNodeNum</c>）。</summary>
	private static readonly Dictionary<uint, int> ModuleNodeCounts = new Dictionary<uint, int>();

	private const long PageReadWrite = 0x04L;

	private const long FileMapAllAccess = 0xF001FL;

	private sealed class Block
	{
		internal string Name;
		internal IntPtr MapHandle;
		internal IntPtr View;
		internal long Length;
	}

	private static readonly object SyncRoot = new object();

	private static readonly Dictionary<string, Block> Blocks = new Dictionary<string, Block>(StringComparer.Ordinal);

	/// <summary>生成图像缓冲的共享内存名（模块 + 结果项 + chunk 序号 + 槽位）。</summary>
	internal static string BuildName(uint moduleId, int itemIndex, int chunkIndex, int slot)
	{
		return string.Format("SevResultImg_{0}_{1}_{2}_{3}", moduleId, itemIndex, chunkIndex, slot);
	}

	/// <summary>设置某模块的缓冲槽数（原厂 <c>IMVS_PF_SetImageBufferNodeNum</c>；0 由调用方拒绝）。</summary>
	internal static void SetBufferNodeCount(uint moduleId, int count)
	{
		lock (SyncRoot)
		{
			ModuleNodeCounts[moduleId] = count;
		}
	}

	/// <summary>按执行号取槽位；槽数取该模块的设置值，未设置时用默认值（原厂 BufferNodeNum）。</summary>
	internal static int SlotOf(uint moduleId, uint executeCount)
	{
		int count;
		lock (SyncRoot)
		{
			count = ModuleNodeCounts.TryGetValue(moduleId, out int value) && value > 0 ? value : BufferNodeCount;
		}
		return (int)(executeCount % (uint)count);
	}

	/// <summary>
	/// 写入一块结果数据并返回共享内存映射地址。
	/// 同名块已存在且容量足够时按原厂 <c>WriteMapView</c> 语义复用映射直接覆盖写——
	/// 先释放再重建会在重写窗口里让客户端按名打开失败（表现为该轮结果偶发丢失）；
	/// 只有容量不够时才释放重建（长度可能随图像尺寸变化）。
	/// </summary>
	internal static bool TryWrite(string name, byte[] data, uint executeCount, out IntPtr dataPtr, out int dataLength)
	{
		dataPtr = IntPtr.Zero;
		dataLength = 0;
		if (string.IsNullOrEmpty(name) || data == null)
		{
			return false;
		}

		lock (SyncRoot)
		{
			if (Blocks.TryGetValue(name, out Block existing) && existing.Length >= HeaderLength + (long)data.Length)
			{
				WriteToView(existing.View, data, executeCount);
				dataPtr = new IntPtr(existing.View.ToInt64() + HeaderLength);
				dataLength = data.Length;
				return true;
			}

			ReleaseLocked(name);

			long total = HeaderLength + (long)data.Length;
			// Win32 CreateFileMappingW 第 4/5 参数是 dwMaximumSizeHigh / dwMaximumSizeLow；
			// MemoryHelper 的形参名写作 (dwMaximumSizeLow, dwMaximumSizeHigh) 但按位置直通，
			// 因此这里高位传 0、低位传 total。
			IntPtr mapHandle = MemoryHelper.CreateFileMapping(new IntPtr(-1), IntPtr.Zero, PageReadWrite, 0, total, name);
			if (mapHandle == IntPtr.Zero)
			{
				return false;
			}
			IntPtr view = MemoryHelper.MapViewOfFile(mapHandle, FileMapAllAccess, 0, 0, new IntPtr(total));
			if (view == IntPtr.Zero)
			{
				MemoryHelper.CloseHandle(mapHandle);
				return false;
			}

			WriteToView(view, data, executeCount);

			Blocks[name] = new Block
			{
				Name = name,
				MapHandle = mapHandle,
				View = view,
				Length = total
			};

			dataPtr = new IntPtr(view.ToInt64() + HeaderLength);
			dataLength = data.Length;
			return true;
		}
	}

	/// <summary>按客户端读取协议写头部（长度/状态/偏移/执行号）与数据体。</summary>
	private static void WriteToView(IntPtr view, byte[] data, uint executeCount)
	{
		byte[] header = new byte[HeaderLength];
		BitConverter.GetBytes((long)data.Length).CopyTo(header, 0);
		header[8] = 0;
		BitConverter.GetBytes((short)HeaderLength).CopyTo(header, 14);
		BitConverter.GetBytes(executeCount).CopyTo(header, 80);
		Marshal.Copy(header, 0, view, HeaderLength);
		Marshal.Copy(data, 0, new IntPtr(view.ToInt64() + HeaderLength), data.Length);
	}

	/// <summary>释放一块共享内存；不存在时忽略。</summary>
	internal static void Release(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return;
		}
		lock (SyncRoot)
		{
			ReleaseLocked(name);
		}
	}

	/// <summary>释放某个模块的全部图像缓冲（模块被删除、结果被清空时调用）。</summary>
	internal static void ReleaseModule(uint moduleId)
	{
		string prefix = string.Format("SevResultImg_{0}_", moduleId);
		List<string> names = new List<string>();
		lock (SyncRoot)
		{
			foreach (string name in Blocks.Keys)
			{
				if (name.StartsWith(prefix, StringComparison.Ordinal))
				{
					names.Add(name);
				}
			}
			foreach (string name in names)
			{
				ReleaseLocked(name);
			}
			ModuleNodeCounts.Remove(moduleId);
		}
	}

	/// <summary>释放全部共享内存（方案切换、结果缓存清空时调用）。</summary>
	internal static void Clear()
	{
		lock (SyncRoot)
		{
			foreach (Block block in Blocks.Values)
			{
				MemoryHelper.UnmapViewOfFile(block.View);
				MemoryHelper.CloseHandle(block.MapHandle);
			}
			Blocks.Clear();
			ModuleNodeCounts.Clear();
		}
	}

	private static void ReleaseLocked(string name)
	{
		if (!Blocks.TryGetValue(name, out Block block))
		{
			return;
		}
		MemoryHelper.UnmapViewOfFile(block.View);
		MemoryHelper.CloseHandle(block.MapHandle);
		Blocks.Remove(name);
	}
}
