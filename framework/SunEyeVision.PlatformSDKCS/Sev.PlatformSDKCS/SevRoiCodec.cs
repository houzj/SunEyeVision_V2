using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// RoiType / ExternRoiType 参数二进制的多条流式编解码。
/// 原件为 ModuleFrame.dll 的 ROI 消息解析族（01649_18008c540 / 01650_18008cec0 / 01648_18008c490）；
/// 编解码与本程序集 ROI 结构体族（RoiBox/RoiAnnulus/RoiPolygon/RoiLineCaliper）同层消费，故落位于此。
///
/// 二进制布局证据（docs/07-工具逆向/native/ModuleFrame/）：
/// - 01649_18008c540:141-147  条目流循环：每条至少 2 字节（1B bRoiType + 1B bVersion）
/// - 01649:151-157            未知类型（含 0x00）走 switch default → 0xE0000514
/// - 01649:159-171            image(1)：流内 2 字节无载荷，解析值取默认组 (0.5,0.5,1,1,0)
/// - 01649:172-186            box(2)：载荷 0x14（5×float），条目全长 0x16
/// - 01649:187-202            annulus(3)：载荷 0x18，条目全长 0x1a
/// - 01649:203-224            polygon(4)：1B type + 1B ver + 4B count(≤0x20) + count×8B
/// - 01649:225-244            linecaliper(5)：载荷 0x20，条目全长 0x22
/// - 01649:245-279            circlecaliper(6)：载荷 0x20，条目全长 0x22
/// - 01649:282-358            sectorcaliper(10)：载荷 0x28，条目全长 0x2a
/// - 01649:359-379            matrixcircle(11)：载荷 0x24，条目全长 0x26
/// - 01649:380-386            0xff：终止符，产出默认全图 box（01648_18008c490:19-33）后结束解析
/// - 01649:387-391            条目计数上限 0x3f，超出截断结束
/// - 01649:393-399            无任何条目 → 0xE0000018
/// - 01649:401-403            条目数 &gt;1 时结果类型置 0x80(multiple)（输出结构语义，流内无 0x80 条目）
/// - 01650_18008cec0:42-62    屏蔽区（ExternRoiType）：同一流式布局、每项恒为 polygon(0x04)，
///                            项数上限 7（01650:61 第 8 项截断），首字节非 0x04 → 0xE0000018
/// </summary>
public static class SevRoiCodec
{
	/// <summary>条目数上限（01649:390）。</summary>
	public const int MaxRoiCount = 0x3f;

	/// <summary>多边形顶点数上限（01649:211 / 01650:52）。</summary>
	public const int MaxPolygonVertexCount = 0x20;

	/// <summary>屏蔽区条目数上限（01650:61）。</summary>
	public const int MaxBlindAreaCount = 7;

	/// <summary>0xff 终止符：默认全图（01649:380-386 / 01648:19-33）。</summary>
	public const byte DefaultFullScreenMarker = 0xff;

	/// <summary>未知 ROI 类型错误码（01649:152）。</summary>
	public const int ErrorUnsupportedRoiType = unchecked((int)0xE0000514);

	/// <summary>条目流为空 / 屏蔽区首字节非法错误码（01649:396 / 01650:44）。</summary>
	public const int ErrorEmptyRoiList = unchecked((int)0xE0000018);

	/// <summary>固定载荷长度表（字节），按 01649 各 case 分支。</summary>
	private static readonly Dictionary<byte, int> PayloadSizes = new()
	{
		[(byte)RoiType.ROI_TYPE_BOX] = 0x14,
		[(byte)RoiType.ROI_TYPE_ANNULUS] = 0x18,
		[(byte)RoiType.ROI_TYPE_LINECALIPER] = 0x20,
		[(byte)RoiType.ROI_TYPE_CIRCLECALIPER] = 0x20,
		[(byte)RoiType.ROI_TYPE_SECTORCALIPER] = 0x28,
		[(byte)RoiType.ROI_TYPE_MATRIXCIRCLE] = 0x24,
	};

	/// <summary>
	/// 解析多条 ROI 条目流，返回每条的完整条目字节（bRoiType + bVersion + 载荷）。
	/// 语义按 01649:141-412：长度不足截断结束、未知类型报错、空流报错。
	/// 调用方按条目首字节分发强类型：<see cref="ToStructure{T}"/>。
	/// </summary>
	public static List<byte[]> ParseEntries(byte[] binary)
	{
		if (binary == null || binary.Length == 0)
		{
			throw new SevCoreException(ErrorEmptyRoiList);
		}
		List<byte[]> entries = new();
		bool terminatedByDefaultMarker = false;
		int offset = 0;
		while (offset + 2 <= binary.Length)
		{
			byte type = binary[offset];
			if (type == DefaultFullScreenMarker)
			{
				terminatedByDefaultMarker = true;
				break;
			}
			int payloadLength;
			if (type == (byte)RoiType.ROI_TYPE_IMAGE)
			{
				payloadLength = 0;
			}
			else if (type == (byte)RoiType.ROI_TYPE_POLYGON)
			{
				if (offset + 6 > binary.Length)
				{
					break;
				}
				uint vertexCount = BitConverter.ToUInt32(binary, offset + 2);
				if (vertexCount > MaxPolygonVertexCount)
				{
					break;
				}
				payloadLength = 4 + (int)vertexCount * 8;
			}
			else if (PayloadSizes.TryGetValue(type, out int fixedLength))
			{
				payloadLength = fixedLength;
			}
			else
			{
				throw new SevCoreException(ErrorUnsupportedRoiType);
			}
			int entryLength = 2 + payloadLength;
			if (offset + entryLength > binary.Length)
			{
				break;
			}
			byte[] entry = new byte[entryLength];
			Buffer.BlockCopy(binary, offset, entry, 0, entryLength);
			entries.Add(entry);
			offset += entryLength;
			if (entries.Count >= MaxRoiCount)
			{
				break;
			}
		}
		if (entries.Count == 0 && !terminatedByDefaultMarker)
		{
			throw new SevCoreException(ErrorEmptyRoiList);
		}
		return entries;
	}

	/// <summary>把多条条目串联为参数二进制（ParseEntries 的逆操作，写侧复用结构体序列化字节）。</summary>
	public static byte[] JoinEntries(IEnumerable<byte[]> entries)
	{
		if (entries == null)
		{
			throw new ArgumentNullException(nameof(entries));
		}
		List<byte> buffer = new();
		foreach (byte[] entry in entries)
		{
			if (entry == null || entry.Length < 2)
			{
				throw new ArgumentException("ROI 条目至少含 bRoiType + bVersion 两个字节。", nameof(entries));
			}
			buffer.AddRange(entry);
		}
		return buffer.ToArray();
	}

	/// <summary>序列化一个 ROI 结构体为完整条目字节（bRoiType + bVersion + 载荷）。</summary>
	public static byte[] BuildEntry<T>(T structure) where T : struct
	{
		int size = Marshal.SizeOf(structure);
		byte[] data = new byte[size];
		GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			Marshal.StructureToPtr(structure, handle.AddrOfPinnedObject(), fDeleteOld: false);
		}
		finally
		{
			handle.Free();
		}
		return data;
	}

	/// <summary>条目字节（或完整参数二进制的单条形态）转强类型结构体。统一入口，替代各消费方私有副本。</summary>
	public static T ToStructure<T>(byte[] data) where T : struct
	{
		GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			return Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());
		}
		finally
		{
			handle.Free();
		}
	}

	/// <summary>
	/// 解析屏蔽区二进制为多边形序列。语义按 01650_18008cec0:42-62：
	/// 每项 6 字节头（0x04 + 1B + 4B count≤0x20）+ count×8B 坐标，项数上限 7。
	/// 顶点按裁剪长度手工读出（RoiPolygon 定长 262 字节，条目为按点数裁剪形态，不整块 Marshal）。
	/// </summary>
	public static List<RoiPolygon> ParseBlindAreas(byte[] binary)
	{
		if (binary == null || binary.Length == 0)
		{
			throw new SevCoreException(ErrorEmptyRoiList);
		}
		List<RoiPolygon> areas = new();
		int offset = 0;
		while (offset + 6 <= binary.Length)
		{
			if (binary[offset] != (byte)RoiType.ROI_TYPE_POLYGON)
			{
				throw new SevCoreException(ErrorEmptyRoiList);
			}
			uint vertexCount = BitConverter.ToUInt32(binary, offset + 2);
			if (vertexCount > MaxPolygonVertexCount)
			{
				break;
			}
			int entryLength = 6 + (int)vertexCount * 8;
			if (offset + entryLength > binary.Length)
			{
				break;
			}
			var polygon = new RoiPolygon
			{
				bRoiType = binary[offset],
				bVersion = binary[offset + 1],
				nVertexNum = vertexCount,
				stVertexPoints = new RoiPoint[32],
			};
			for (uint i = 0; i < vertexCount; i++)
			{
				polygon.stVertexPoints[i] = new RoiPoint
				{
					fX = BitConverter.ToSingle(binary, offset + 6 + (int)i * 8),
					fY = BitConverter.ToSingle(binary, offset + 10 + (int)i * 8),
				};
			}
			areas.Add(polygon);
			offset += entryLength;
			if (areas.Count >= MaxBlindAreaCount)
			{
				break;
			}
		}
		return areas;
	}

	/// <summary>把屏蔽区多边形序列化为 ExternRoiType 二进制（01650 布局，按点数裁剪写法）。</summary>
	public static byte[] JoinBlindAreas(IEnumerable<RoiPolygon> areas)
	{
		if (areas == null)
		{
			throw new ArgumentNullException(nameof(areas));
		}
		List<byte> buffer = new();
		int count = 0;
		foreach (RoiPolygon area in areas)
		{
			if (count >= MaxBlindAreaCount)
			{
				break;
			}
			if (area.stVertexPoints == null || area.nVertexNum > MaxPolygonVertexCount)
			{
				throw new ArgumentException("屏蔽区多边形顶点数非法。", nameof(areas));
			}
			buffer.Add(area.bRoiType);
			buffer.Add(area.bVersion);
			buffer.AddRange(BitConverter.GetBytes(area.nVertexNum));
			for (uint i = 0; i < area.nVertexNum; i++)
			{
				buffer.AddRange(BitConverter.GetBytes(area.stVertexPoints[i].fX));
				buffer.AddRange(BitConverter.GetBytes(area.stVertexPoints[i].fY));
			}
			count++;
		}
		return buffer.ToArray();
	}
}
