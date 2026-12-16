using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 结果查询的原生缓冲构造：把托管结果记录写成一整块非托管内存，
/// 形状与客户端消费契约一致：
/// <c>IMVS_QUERY_MODULE_RES_INFO_LIST</c> → <c>IMVS_MODULE_RESULT_INFO_LIST_EX[]</c>
/// → <c>pInfo</c> → <c>IMVS_MODULE_RESULT_INFO_EX[]</c>。
///
/// 整块分配的理由：客户端只调一次 <c>IMVS_ReleaseDynamicMemory</c> 释放顶层指针，
/// 子结构若分散分配会全部泄漏。
///
/// 支持的值类型（与原厂原生结构字段一致）：int、float、string。
/// double 在原厂原生结构里没有字段、byte 的元素含不可嵌入的 <c>hexValue</c>，
/// 这两类不在此构造，保持空值，不伪造数据。
/// </summary>
internal static class SevResultBufferBuilder
{
	internal static IntPtr Build(IList<ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data> page, int totalNum)
	{
		int listCount = page.Count;
		int sizeHeader = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST));
		int sizeListItem = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX));
		int sizeInfoItem = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX));
		int sizeReserved = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_RESERVED_INFO));
		// 【对齐原厂 UTF8 契约】字符串槽位按 IMVS_MODULE_STRING_VALUE(byte[] strValue + UTF8)布局，
		// 与读取端(COriginalModuleResult/ModuleManager/ModuleResultManager 的 PtrToStructurs<IMVS_MODULE_STRING_VALUE>
		// + StringUtil.UTF8GetString)严格对称。此前误用 EX(ByValTStr/Ansi)写入:中文被 Ansi 编成 GBK 字节,
		// 读取端按 UTF8 解 -> 中文路径乱码 -> 缩略图完整路径匹配失败。两结构大小相同,仅编码语义不同。
		int sizeString = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_STRING_VALUE));
		int sizeByteItem = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX));
		int sizeChunkItem = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX));

		int infoCount = 0;
		for (int i = 0; i < listCount; i++)
		{
			infoCount += page[i].pInfo?.Length ?? 0;
		}

		int offsetList = Align(sizeHeader);
		int offsetInfo = Align(offsetList + sizeListItem * listCount);
		int offsetReserved = Align(offsetInfo + sizeInfoItem * infoCount);
		int offsetValues = Align(offsetReserved + sizeReserved * listCount);

		int cursor = offsetValues;
		int[][] intValues = new int[infoCount][];
		float[][] floatValues = new float[infoCount][];
		ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[][] stringValues =
			new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE_EX[infoCount][];
		int[] intOffsets = new int[infoCount];
		int[] floatOffsets = new int[infoCount];
		int[] stringOffsets = new int[infoCount];
		byte[][][] byteValues = new byte[infoCount][][];
		int[] byteArrayOffsets = new int[infoCount];
		int[] byteItemOffsets = new int[infoCount];
		ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[][] chunkValues =
			new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[infoCount][];
		int[] chunkOffsets = new int[infoCount];

		int scanIndex = 0;
		for (int i = 0; i < listCount; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data[] items = page[i].pInfo;
			int count = items?.Length ?? 0;
			for (int j = 0; j < count; j++, scanIndex++)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data item = items[j];
				if (item.nValueStatus == 0)
				{
					continue;
				}
				switch (item.nParamType)
				{
					case 1 when item.pIntValue != null && item.pIntValue.Length > 0:
						intValues[scanIndex] = item.pIntValue;
						intOffsets[scanIndex] = cursor;
						cursor = Align(cursor + 4 * item.pIntValue.Length);
						break;
					case 2 when item.pFloatValue != null && item.pFloatValue.Length > 0:
						floatValues[scanIndex] = item.pFloatValue;
						floatOffsets[scanIndex] = cursor;
						cursor = Align(cursor + 4 * item.pFloatValue.Length);
						break;
					case 3 when item.pStringValue != null && item.pStringValue.Length > 0:
						stringValues[scanIndex] = item.pStringValue;
						stringOffsets[scanIndex] = cursor;
						cursor = Align(cursor + sizeString * item.pStringValue.Length);
						break;
		case 4 when item.pImageValue != null && item.pImageValue.Length > 0:
		case 5 when item.pChunkValue != null && item.pChunkValue.Length > 0:
		// 图像(4)与点集(5)都走原厂 chunk 通道：项数组进本块，字节留在服务端共享内存，
		// 项内同时给共享内存名与映射指针（原厂 nUseRealData=2）。
		// 原生结果结构里二者共用 IMVS_MODULE_CHUNK_VALUE_EX 布局，只是读取端
		// NativeData2Data 分别落到 pImageValue / pChunkValue（见 case 4/5）。
		ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] chunksForBuild =
			item.nParamType == 5 ? item.pChunkValue : item.pImageValue;
		chunkValues[scanIndex] = chunksForBuild;
		chunkOffsets[scanIndex] = cursor;
		cursor = Align(cursor + sizeChunkItem * chunksForBuild.Length);
		break;
					case 6 when item.pByteValue != null && item.pByteValue.Length > 0:
						{
							byte[][] values = new byte[item.pByteValue.Length][];
							for (int b = 0; b < item.pByteValue.Length; b++)
							{
								values[b] = item.pByteValue[b].hexValue ?? Array.Empty<byte>();
							}
							byteValues[scanIndex] = values;
							byteItemOffsets[scanIndex] = cursor;
							cursor = Align(cursor + sizeByteItem * values.Length);
							int arrayStart = cursor;
							for (int b = 0; b < values.Length; b++)
							{
								cursor = Align(cursor + Math.Max(1, values[b].Length));
							}
							byteArrayOffsets[scanIndex] = arrayStart;
							break;
						}
					default:
						break;
				}
			}
		}

		IntPtr block = Marshal.AllocHGlobal(cursor);
		ZeroMemory(block, cursor);

		// 1) 头部（pPbResultList 是 internal 字段，先写结构再按偏移补指针）
		ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST header =
			new ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST
			{
				nNum = listCount,
				nTotalNum = totalNum,
				nReserved = new uint[4]
			};
		WriteStruct(block, 0, header, typeof(ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST));
		int offsetOfListPtr = Marshal.OffsetOf(
			typeof(ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST), "pPbResultList").ToInt32();
		Marshal.WriteIntPtr(block, offsetOfListPtr, new IntPtr(block.ToInt64() + offsetList));

		// 2) 结果列表项
		int infoIndex = 0;
		for (int i = 0; i < listCount; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX_Data record = page[i];
			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data[] items = record.pInfo;
			int count = items?.Length ?? 0;

			DateTime endTime = record.dtEndTime == default ? DateTime.Now : record.dtEndTime;
			long seconds = (long)(endTime.ToUniversalTime()
				- new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
			ImvsSdkDefine.IMVS_MODULE_RESULT_RESERVED_INFO reserved =
				new ImvsSdkDefine.IMVS_MODULE_RESULT_RESERVED_INFO
				{
					nRstTime = seconds,
					nMilliSec = endTime.Millisecond,
					nReserved = new uint[61]
				};
			WriteStruct(block, offsetReserved + i * sizeReserved, reserved,
				typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_RESERVED_INFO));

			ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX listItem =
				new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX
				{
					nStatus = record.nStatus,
					nErrorCode = record.nErrorCode,
					nCycleID = record.nCycleID,
					nModuleID = record.nModuleID,
					fModuleTime = record.fModuleTime,
					fAlgorithmTime = record.fAlgorithmTime,
					bInCycle = record.bInCycle,
					bIsSelfExecute = record.bIsSelfExecute,
					nExecuteCount = record.nExecuteCount,
					nResultNum = count,
					strPubAddress = record.strPubAddress ?? string.Empty,
					strReCommand = new byte[16],
					pReserved = new IntPtr[7],
					nReserved = new uint[1],
					nReservedEx = new uint[4],
					pInfo = count > 0
						? new IntPtr(block.ToInt64() + offsetInfo + infoIndex * sizeInfoItem)
						: IntPtr.Zero,
					pstResultReservedInfo = new IntPtr(block.ToInt64() + offsetReserved + i * sizeReserved)
				};
			WriteStruct(block, offsetList + i * sizeListItem, listItem,
				typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX));

			// 3) 结果项
			int localIndex = infoIndex;
			for (int j = 0; j < count; j++, localIndex++)
			{
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX_Data item = items[j];
				ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX info =
					new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX
					{
						nValueStatus = item.nValueStatus,
						nParamType = item.nParamType,
						nValueNum = item.nValueNum,
						strParamName = Fixed(item.strParamName, 128),
						nReserved = new uint[4]
					};
				if (item.nValueStatus != 0)
				{
					switch (item.nParamType)
					{
						case 1 when intValues[localIndex] != null:
							info.pIntValue = new IntPtr(block.ToInt64() + intOffsets[localIndex]);
							Marshal.Copy(intValues[localIndex], 0,
								info.pIntValue, intValues[localIndex].Length);
							break;
						case 2 when floatValues[localIndex] != null:
							info.pFloatValue = new IntPtr(block.ToInt64() + floatOffsets[localIndex]);
							Marshal.Copy(floatValues[localIndex], 0,
								info.pFloatValue, floatValues[localIndex].Length);
							break;
						case 6 when byteValues[localIndex] != null:
							{
								int arrayOffset = byteArrayOffsets[localIndex];
								int itemOffset = byteItemOffsets[localIndex];
								for (int k = 0; k < byteValues[localIndex].Length; k++)
								{
									byte[] bytes = byteValues[localIndex][k];
									ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX byteItem =
										new ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX
										{
											pData = bytes.Length > 0
												? new IntPtr(block.ToInt64() + arrayOffset)
												: IntPtr.Zero,
											nLen = (uint)bytes.Length,
											nReserved = new uint[4]
										};
									if (bytes.Length > 0)
									{
										Marshal.Copy(bytes, 0, byteItem.pData, bytes.Length);
									}
									WriteStruct(block, itemOffset + k * sizeByteItem, byteItem,
										typeof(ImvsSdkDefine.IMVS_MODULE_BYTEDATA_VALUE_EX));
									arrayOffset = Align(arrayOffset + Math.Max(1, bytes.Length));
								}
								info.pByteValue = new IntPtr(block.ToInt64() + itemOffset);
							}
							break;
						case 3 when stringValues[localIndex] != null:
							int baseOffset = stringOffsets[localIndex];
							info.pStringValue = new IntPtr(block.ToInt64() + baseOffset);
							for (int k = 0; k < stringValues[localIndex].Length; k++)
							{
								// UTF8 定长字节写入,与读取端 UTF8GetString 对称(原厂 byte[] 语义)。
								ImvsSdkDefine.IMVS_MODULE_STRING_VALUE utf8Value =
									new ImvsSdkDefine.IMVS_MODULE_STRING_VALUE
									{
										strValue = StringUtil.UTF8GetFixLenBytes(
											stringValues[localIndex][k].strValue ?? string.Empty, 4096),
										nReserved = new uint[4]
									};
								WriteStruct(block, baseOffset + k * sizeString,
									utf8Value,
									typeof(ImvsSdkDefine.IMVS_MODULE_STRING_VALUE));
							}
							break;
		case 4 when chunkValues[localIndex] != null:
		case 5 when chunkValues[localIndex] != null:
		{
		int chunkOffset = chunkOffsets[localIndex];
		ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data[] chunks = chunkValues[localIndex];
		for (int k = 0; k < chunks.Length; k++)
		{
		ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data chunk = chunks[k];
		ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX chunkItem =
		new ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX
		{
		pData = chunk.MemoryPtr,
		nLen = (uint)chunk.Size,
		strValue = chunk.MemoryAddress ?? string.Empty,
		nUseRealData = chunk.MemoryType,
		nReserved = new uint[3]
		};
		WriteStruct(block, chunkOffset + k * sizeChunkItem, chunkItem,
		typeof(ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX));
		}
		IntPtr chunkPtr = new IntPtr(block.ToInt64() + chunkOffset);
		if (item.nParamType == 5)
		{
		info.pChunkValue = chunkPtr;
		}
		else
		{
		info.pImageValue = chunkPtr;
		}
		}
		break;
						default:
							break;
					}
				}
				WriteStruct(block, offsetInfo + localIndex * sizeInfoItem, info,
					typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX));
			}
			infoIndex += count;
		}

		return block;
	}

	private static int Align(int size)
	{
		return (size + 7) & ~7;
	}

	private static byte[] Fixed(string value, int size)
	{
		byte[] buffer = new byte[size];
		if (string.IsNullOrEmpty(value))
		{
			return buffer;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(value);
		Array.Copy(bytes, buffer, Math.Min(bytes.Length, size - 1));
		return buffer;
	}

	private static void WriteStruct(IntPtr block, int offset, object value, Type type)
	{
		Marshal.StructureToPtr(value, new IntPtr(block.ToInt64() + offset), false);
	}

	private static void ZeroMemory(IntPtr block, int size)
	{
		byte[] zeros = new byte[size];
		Marshal.Copy(zeros, 0, block, size);
	}
}
