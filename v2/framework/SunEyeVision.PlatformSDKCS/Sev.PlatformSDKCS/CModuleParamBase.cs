using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 模块参数基类 | Module param base class
/// </summary>
public class CModuleParamBase
{
	private const uint NORMAL_MIN_ID_GROUP = 21000u;

	private const uint NORMAL_MAX_ID_GROUP = 21999u;

	private const uint INDEPENDENT_MIN_ID_GROUP = 101000u;

	private const uint INDEPENDENT_MAX_ID_GROUP = 105999u;

	/// <summary>
	/// 当前模块ID
	/// </summary>
	public uint ModuleID { get; set; }

	/// <summary>
	/// 构造函数
	/// </summary>
	public CModuleParamBase()
	{
	}

	/// <summary>
	/// 构造函数
	/// </summary>
	public CModuleParamBase(uint moduleID)
	{
		ModuleID = moduleID;
	}

	/// <summary>
	/// 获取参数值
	/// </summary>
	public int GetParamValue(string strName, ref string strValue)
	{
		int num = -536870657;
		return ServerSDKAPI.IMVS_GetParamValue(CSevObjectBase.mhandle, ModuleID, strName, ref strValue);
	}

	/// <summary>
	/// 设置参数值
	/// </summary>
	public int SetParamValue(string strName, string strValue)
	{
		int num = -536870657;
		return ServerSDKAPI.IMVS_SetParamValue(CSevObjectBase.mhandle, ModuleID, strName, strValue);
	}

	/// <summary>
	/// 获取二进制数据
	/// </summary>
	public int GetBinaryData(string strName, IntPtr pBinData, uint nMemSize, ref uint nDataLen)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO strValue = default;
		ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue2 = default;
		strValue.strName = StringUtil.UTF8GetFixLenBytes(strName, 256);
		num = ServerSDKAPI.IMVS_GetBinaryLength(CSevObjectBase.mhandle, ModuleID, ref strValue, 3000u);
		if (num != 0)
		{
			return num;
		}
		nDataLen = strValue.nBinaryLength;
		if (nMemSize < nDataLen)
		{
			return -536870894;
		}
		strValue2.strName = StringUtil.UTF8GetFixLenBytes(strName, 256);
		strValue2.pBinaryData = pBinData;
		strValue2.nBinaryDataMallocSize = nMemSize;
		num = ServerSDKAPI.IMVS_GetBinaryData(CSevObjectBase.mhandle, ModuleID, ref strValue2, 3000u);
		nDataLen = strValue2.nBinaryLength;
		return num;
	}

	/// <summary>
	/// 设置二进制数据
	/// </summary>
	public int SetBinaryData(string strName, IntPtr pBinData, uint nDataLen)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO strValue = new ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(strName, 256),
			pBinaryData = pBinData,
			nBinaryLenth = nDataLen
		};
		return ServerSDKAPI.IMVS_SetBinaryData(CSevObjectBase.mhandle, ModuleID, ref strValue, 3000u);
	}

	/// <summary>
	/// 设置整型输入
	/// </summary>
	public void SetInputInt(string strName, int[] anIntVal)
	{
		if (anIntVal == null || anIntVal.Length == 0)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo = new ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO
		{
			nNum = 1
		};
		string str = strName;
		if ((ModuleID >= 21000 && ModuleID <= 21999) || (ModuleID >= 101000 && ModuleID <= 105999) || (ModuleID >= 10000 && ModuleID <= 10999))
		{
			str = "%" + strName + "%";
		}
		ImvsSdkDefine.IMVS_INPUT_INT_INFO structure = new ImvsSdkDefine.IMVS_INPUT_INT_INFO
		{
			strParamName = StringUtil.UTF8GetFixLenBytes(str, 128)
		};
		if (anIntVal.Length != 0)
		{
			structure.nValueNum = anIntVal.Length;
			structure.pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * anIntVal.Length);
			List<byte> list = new List<byte>();
			foreach (int val in anIntVal)
			{
				list.AddRange(DataTransf.IntToByte(val));
			}
			Marshal.Copy(list.ToArray(), 0, structure.pIntValue, list.Count);
			pstIntListInfo.pstIntValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_INT_INFO)) * pstIntListInfo.nNum);
			Marshal.StructureToPtr(structure, pstIntListInfo.pstIntValueList, fDeleteOld: true);
		}
		int num = ServerSDKAPI.IMVS_SetInputInt(CSevObjectBase.mhandle, ModuleID, ref pstIntListInfo);
		if (IntPtr.Zero != structure.pIntValue)
		{
			Marshal.FreeHGlobal(structure.pIntValue);
			structure.pIntValue = IntPtr.Zero;
		}
		if (IntPtr.Zero != pstIntListInfo.pstIntValueList)
		{
			Marshal.FreeHGlobal(pstIntListInfo.pstIntValueList);
			pstIntListInfo.pstIntValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
	}

	/// <summary>
	/// 设置浮点型输入
	/// </summary>
	public void SetInputFloat(string strName, float[] anFloatVal)
	{
		if (anFloatVal == null || anFloatVal.Length == 0)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO pstFloatListInfo = new ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO
		{
			nNum = 1
		};
		string str = strName;
		if ((ModuleID >= 21000 && ModuleID <= 21999) || (ModuleID >= 101000 && ModuleID <= 105999) || (ModuleID >= 10000 && ModuleID <= 10999))
		{
			str = "%" + strName + "%";
		}
		ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO structure = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO
		{
			strParamName = StringUtil.UTF8GetFixLenBytes(str, 128)
		};
		if (anFloatVal.Length != 0)
		{
			structure.nValueNum = anFloatVal.Length;
			structure.pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * anFloatVal.Length);
			List<byte> list = new List<byte>();
			foreach (float val in anFloatVal)
			{
				list.AddRange(DataTransf.FloatToByte(val));
			}
			Marshal.Copy(list.ToArray(), 0, structure.pFloatValue, list.Count);
			pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)) * pstFloatListInfo.nNum);
			Marshal.StructureToPtr(structure, pstFloatListInfo.pstFloatValueList, fDeleteOld: true);
		}
		int num = ServerSDKAPI.IMVS_SetInputFloat(CSevObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
		if (IntPtr.Zero != structure.pFloatValue)
		{
			Marshal.FreeHGlobal(structure.pFloatValue);
			structure.pFloatValue = IntPtr.Zero;
		}
		if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
		{
			Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
			pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			SevCoreException ex2 = new SevCoreException(num);
			throw ex2;
		}
	}

	/// <summary>
	/// 设置字符串型输入
	/// </summary>
	public void SetInputString(string strName, InputStringData[] astStrData)
	{
		if (astStrData == null || astStrData.Length == 0)
		{
			SevCoreException ex = new SevCoreException(-536870911);
			throw ex;
		}
		ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO pstStringListInfo = new ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO
		{
			nNum = 1
		};
		string str = strName;
		if ((ModuleID >= 21000 && ModuleID <= 21999) || (ModuleID >= 101000 && ModuleID <= 105999) || (ModuleID >= 10000 && ModuleID <= 10999))
		{
			str = "%" + strName + "%";
		}
		ImvsSdkDefine.IMVS_INPUT_STRING_INFO structure = new ImvsSdkDefine.IMVS_INPUT_STRING_INFO
		{
			strParamName = StringUtil.UTF8GetFixLenBytes(str, 128)
		};
		if (astStrData.Length != 0)
		{
			structure.nValueNum = astStrData.Length;
			ImvsSdkDefine.IMVS_STRING_DATA_INFO[] array = new ImvsSdkDefine.IMVS_STRING_DATA_INFO[structure.nValueNum];
			for (int i = 0; i < astStrData.Length; i++)
			{
				array[i].strValue = StringUtil.UTF8GetFixLenBytes(astStrData[i].strValue, 4096);
			}
			int num = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_STRING_DATA_INFO)) * astStrData.Length;
			structure.pstStringValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_STRING_DATA_INFO)) * astStrData.Length);
			List<byte> list = new List<byte>();
			ImvsSdkDefine.IMVS_STRING_DATA_INFO[] array2 = array;
			foreach (ImvsSdkDefine.IMVS_STRING_DATA_INFO iMVS_STRING_DATA_INFO in array2)
			{
				list.AddRange(DataTransf.Structure2Bytes(iMVS_STRING_DATA_INFO));
			}
			int count = list.Count;
			Marshal.Copy(list.ToArray(), 0, structure.pstStringValue, list.Count);
			pstStringListInfo.pstStringValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_STRING_INFO)) * pstStringListInfo.nNum);
			Marshal.StructureToPtr(structure, pstStringListInfo.pstStringValueList, fDeleteOld: true);
		}
		int num2 = ServerSDKAPI.IMVS_SetInputString(CSevObjectBase.mhandle, ModuleID, ref pstStringListInfo);
		if (IntPtr.Zero != structure.pstStringValue)
		{
			Marshal.FreeHGlobal(structure.pstStringValue);
			structure.pstStringValue = IntPtr.Zero;
		}
		if (IntPtr.Zero != pstStringListInfo.pstStringValueList)
		{
			Marshal.FreeHGlobal(pstStringListInfo.pstStringValueList);
			pstStringListInfo.pstStringValueList = IntPtr.Zero;
		}
		if (num2 != 0)
		{
			SevCoreException ex2 = new SevCoreException(num2);
			throw ex2;
		}
	}

	/// <summary>
	/// 设置二进制数据型输入
	/// </summary>
	public void SetInputBytes(string strName, BytesData stBytesData)
	{
		ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstBytesInfo = default;
		string str = strName;
		if ((ModuleID >= 21000 && ModuleID <= 21999) || (ModuleID >= 101000 && ModuleID <= 105999) || (ModuleID >= 10000 && ModuleID <= 10999))
		{
			str = "%" + strName + "%";
		}
		pstBytesInfo.strParamName = StringUtil.UTF8GetFixLenBytes(str, 128);
		pstBytesInfo.nDataLen = stBytesData.nDataLen;
		pstBytesInfo.pData = stBytesData.pData;
		int num = ServerSDKAPI.IMVS_SetInputBytes(CSevObjectBase.mhandle, ModuleID, ref pstBytesInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	/// <summary>
	/// 设置图像型输入
	/// </summary>
	public virtual void SetInputImage(InputImageData stImageData)
	{
		if (stImageData == null)
		{
			throw new SevCoreException(-536870911);
		}
		if (stImageData.Width != 0 && stImageData.Height != 0 && stImageData.DataLen != 0)
		{
			_ = stImageData.Data;
			if (0 == 0)
			{
				ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO pstIntListInfo = new ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO
				{
					nNum = 3
				};
				ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array = new ImvsSdkDefine.IMVS_INPUT_INT_INFO[3];
				string str = stImageData.Names.WidthName;
				if ((ModuleID >= 21000 && ModuleID <= 21999) || (ModuleID >= 101000 && ModuleID <= 105999) || (ModuleID >= 10000 && ModuleID <= 10999))
				{
					str = "%" + stImageData.Names.WidthName + "%";
				}
				array[0].strParamName = StringUtil.UTF8GetFixLenBytes(str, 128);
				array[0].nValueNum = 1;
				array[0].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array[0].nValueNum);
				List<byte> list = new List<byte>();
				list.AddRange(DataTransf.IntToByte(stImageData.Width));
				Marshal.Copy(list.ToArray(), 0, array[0].pIntValue, list.Count);
				string str2 = stImageData.Names.HeightName;
				if ((ModuleID >= 21000 && ModuleID <= 21999) || (ModuleID >= 101000 && ModuleID <= 105999) || (ModuleID >= 10000 && ModuleID <= 10999))
				{
					str2 = "%" + stImageData.Names.HeightName + "%";
				}
				array[1].strParamName = StringUtil.UTF8GetFixLenBytes(str2, 128);
				array[1].nValueNum = 1;
				array[1].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array[1].nValueNum);
				list = new List<byte>();
				list.AddRange(DataTransf.IntToByte(stImageData.Height));
				Marshal.Copy(list.ToArray(), 0, array[1].pIntValue, list.Count);
				string str3 = stImageData.Names.PixelFormatName;
				if ((ModuleID >= 21000 && ModuleID <= 21999) || (ModuleID >= 101000 && ModuleID <= 105999) || (ModuleID >= 10000 && ModuleID <= 10999))
				{
					str3 = "%" + stImageData.Names.PixelFormatName + "%";
				}
				array[2].strParamName = StringUtil.UTF8GetFixLenBytes(str3, 128);
				array[2].nValueNum = 1;
				int num = 0;
				if (stImageData.Pixelformat == ImagePixelFormat.IMAGE_PIXEL_FORMAT_MONO8)
				{
					num = 17301505;
					array[2].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array[2].nValueNum);
					list = new List<byte>();
					list.AddRange(DataTransf.IntToByte(num));
					Marshal.Copy(list.ToArray(), 0, array[2].pIntValue, list.Count);
				}
				else if (stImageData.Pixelformat == ImagePixelFormat.IMAGE_PIXEL_FORMAT_RGB24)
				{
					num = 35127316;
					array[2].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array[2].nValueNum);
					list = new List<byte>();
					list.AddRange(DataTransf.IntToByte(num));
					Marshal.Copy(list.ToArray(), 0, array[2].pIntValue, list.Count);
				}
				else
				{
					if (stImageData.Pixelformat != ImagePixelFormat.IMAGE_PIXEL_FORMAT_RGB24_P3)
					{
						SevCoreException ex = new SevCoreException(-536870911);
						throw ex;
					}
					num = 35127329;
					array[2].pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * array[2].nValueNum);
					list = new List<byte>();
					list.AddRange(DataTransf.IntToByte(num));
					Marshal.Copy(list.ToArray(), 0, array[2].pIntValue, list.Count);
				}
				pstIntListInfo.pstIntValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_INT_INFO)) * pstIntListInfo.nNum);
				list = new List<byte>();
				ImvsSdkDefine.IMVS_INPUT_INT_INFO[] array2 = array;
				foreach (ImvsSdkDefine.IMVS_INPUT_INT_INFO iMVS_INPUT_INT_INFO in array2)
				{
					list.AddRange(DataTransf.Structure2Bytes(iMVS_INPUT_INT_INFO));
				}
				Marshal.Copy(list.ToArray(), 0, pstIntListInfo.pstIntValueList, list.Count);
				int num2 = ServerSDKAPI.IMVS_SetInputInt(CSevObjectBase.mhandle, ModuleID, ref pstIntListInfo);
				for (int j = 0; j < pstIntListInfo.nNum; j++)
				{
					if (IntPtr.Zero != array[j].pIntValue)
					{
						Marshal.FreeHGlobal(array[j].pIntValue);
						array[j].pIntValue = IntPtr.Zero;
					}
				}
				if (IntPtr.Zero != pstIntListInfo.pstIntValueList)
				{
					Marshal.FreeHGlobal(pstIntListInfo.pstIntValueList);
					pstIntListInfo.pstIntValueList = IntPtr.Zero;
				}
				if (num2 != 0)
				{
					SevCoreException ex2 = new SevCoreException(num2);
					throw ex2;
				}
				ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO pstImageInfo = default;
				string str4 = stImageData.Names.DataName;
				if ((ModuleID >= 21000 && ModuleID <= 21999) || (ModuleID >= 101000 && ModuleID <= 105999) || (ModuleID >= 10000 && ModuleID <= 10999))
				{
					str4 = "%" + stImageData.Names.DataName + "%";
				}
				pstImageInfo.strParamName = StringUtil.UTF8GetFixLenBytes(str4, 128);
				pstImageInfo.nDataLen = stImageData.DataLen;
				pstImageInfo.pData = stImageData.Data;
				num2 = ServerSDKAPI.IMVS_SetInputImage(CSevObjectBase.mhandle, ModuleID, ref pstImageInfo);
				if (num2 != 0)
				{
					SevCoreException ex3 = new SevCoreException(num2);
					throw ex3;
				}
				return;
			}
		}
		throw new SevCoreException(-536870911);
	}
}
