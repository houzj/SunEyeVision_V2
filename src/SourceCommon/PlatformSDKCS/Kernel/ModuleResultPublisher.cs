using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

/// <summary>
/// 按原厂 <see cref="ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX"/> 布局组装一次执行结果。
/// </summary>
/// <remarks>
/// 原厂结果由服务端模块写入结果表，客户端 <c>ModuleResultManager.SetModuleResult</c> 按
/// “值名 + 类型码”取值：1=int、2=float、3=string、4=image（见
/// <c>ModuleResultManager.cs:189/220/252-470</c>）。图像值另外需要
/// <c>&lt;名&gt;Width/&lt;名&gt;Height/&lt;名&gt;PixelFormat</c> 三个 int 值（同文件 :260-271）。
/// 载荷内所有指针按“相对载荷起点的偏移”保存，内核在查询时重定位成绝对地址。
/// </remarks>
public sealed class ModuleResultPublisher
{
	/// <summary>结果类型码：整型。</summary>
	public const int TypeInt = 1;

	/// <summary>结果类型码：浮点。</summary>
	public const int TypeFloat = 2;

	/// <summary>结果类型码：字符串。</summary>
	public const int TypeString = 3;

	/// <summary>结果类型码：图像（chunk）。</summary>
	public const int TypeImage = 4;

	private sealed class Item
	{
		public string Name;

		public int ParamType;

		public int ValueNum;

		public byte[] Payload;

		public int ValueOffset;

		public int ChunkOffset;

		public int DataOffset;
	}

	private readonly List<Item> items = new List<Item>();

	/// <summary>追加一组整型结果。</summary>
	public void AddInt(string name, params int[] values)
	{
		if (string.IsNullOrEmpty(name) || values == null || values.Length == 0)
		{
			throw new ArgumentException("结果名与值不能为空。", nameof(name));
		}
		byte[] data = new byte[values.Length * sizeof(int)];
		Buffer.BlockCopy(values, 0, data, 0, data.Length);
		items.Add(new Item { Name = name, ParamType = TypeInt, ValueNum = values.Length, Payload = data });
	}

	/// <summary>追加一组浮点结果。</summary>
	public void AddFloat(string name, params float[] values)
	{
		if (string.IsNullOrEmpty(name) || values == null || values.Length == 0)
		{
			throw new ArgumentException("结果名与值不能为空。", nameof(name));
		}
		byte[] data = new byte[values.Length * sizeof(float)];
		Buffer.BlockCopy(values, 0, data, 0, data.Length);
		items.Add(new Item { Name = name, ParamType = TypeFloat, ValueNum = values.Length, Payload = data });
	}

	/// <summary>追加一组字符串结果（数组间以垂直制表符分隔，同原厂多值约定）。</summary>
	public void AddString(string name, params string[] values)
	{
		if (string.IsNullOrEmpty(name) || values == null || values.Length == 0)
		{
			throw new ArgumentException("结果名与值不能为空。", nameof(name));
		}
		int elementSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_STRING_VALUE));
		byte[] data = new byte[elementSize * values.Length];
		IntPtr block = Marshal.AllocHGlobal(data.Length);
		try
		{
			for (int i = 0; i < values.Length; i++)
			{
				var element = new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE
				{
					strValue = StringUtil.UTF8GetFixLenBytes(values[i] ?? string.Empty, 4096),
					nReserved = new uint[4]
				};
				Marshal.StructureToPtr(element, (IntPtr)((long)block + (long)i * elementSize), false);
			}
			Marshal.Copy(block, data, 0, data.Length);
		}
		finally
		{
			Marshal.FreeHGlobal(block);
		}
		items.Add(new Item { Name = name, ParamType = TypeString, ValueNum = values.Length, Payload = data });
	}

	/// <summary>追加一张图像结果（像素按原厂 chunk 布局承载）。</summary>
	public void AddImage(string name, byte[] pixels)
	{
		if (string.IsNullOrEmpty(name) || pixels == null || pixels.Length == 0)
		{
			throw new ArgumentException("结果名与像素不能为空。", nameof(name));
		}
		items.Add(new Item { Name = name, ParamType = TypeImage, ValueNum = 1, Payload = pixels });
	}

	/// <summary>
	/// 生成结果载荷，并给出结果条数（对应 <c>IMVS_MODULE_RESULT_INFO_LIST_EX.nResultNum</c>）。
	/// </summary>
	public byte[] Build(out int resultCount)
	{
		resultCount = items.Count;
		if (items.Count == 0)
		{
			return Array.Empty<byte>();
		}
		int entrySize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX));
		int chunkSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX));
		int offset = entrySize * items.Count;
		foreach (Item item in items)
		{
			if (item.ParamType == TypeImage)
			{
				item.ChunkOffset = offset;
				offset += chunkSize;
				item.DataOffset = offset;
				offset += item.Payload.Length;
			}
			else
			{
				item.ValueOffset = offset;
				offset += item.Payload.Length;
			}
		}
		byte[] payload = new byte[offset];
		GCHandle pinned = GCHandle.Alloc(payload, GCHandleType.Pinned);
		try
		{
			long baseAddress = pinned.AddrOfPinnedObject().ToInt64();
			for (int i = 0; i < items.Count; i++)
			{
				Item item = items[i];
				var entry = new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX
				{
					nValueStatus = 0,
					strParamName = StringUtil.UTF8GetFixLenBytes(item.Name, 128),
					nParamType = item.ParamType,
					nValueNum = item.ValueNum,
					nReserved = new uint[4]
				};
				switch (item.ParamType)
				{
					case TypeInt:
						entry.pIntValue = (IntPtr)item.ValueOffset;
						break;
					case TypeFloat:
						entry.pFloatValue = (IntPtr)item.ValueOffset;
						break;
					case TypeString:
						entry.pStringValue = (IntPtr)item.ValueOffset;
						break;
					case TypeImage:
						// 原厂 nUseRealData=1 表示 pData 指向真实数据（ModuleManager.LargeObject :594-599）。
						entry.pImageValue = (IntPtr)item.ChunkOffset;
						var chunk = new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX
						{
							pData = (IntPtr)item.DataOffset,
							nLen = (uint)item.Payload.Length,
							strValue = string.Empty,
							nUseRealData = 1u,
							nReserved = new uint[3]
						};
						Marshal.StructureToPtr(chunk, (IntPtr)(baseAddress + item.ChunkOffset), false);
						break;
				}
				Marshal.StructureToPtr(entry, (IntPtr)(baseAddress + (long)i * entrySize), false);
				Buffer.BlockCopy(item.Payload, 0, payload, item.ParamType == TypeImage ? item.DataOffset : item.ValueOffset, item.Payload.Length);
			}
			return payload;
		}
		finally
		{
			pinned.Free();
		}
	}
}
