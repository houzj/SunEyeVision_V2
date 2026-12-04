using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public class CModuleParamBase
{
	private const uint NORMAL_MIN_ID_GROUP = 21000u;

	private const uint NORMAL_MAX_ID_GROUP = 21999u;

	private const uint INDEPENDENT_MIN_ID_GROUP = 101000u;

	private const uint INDEPENDENT_MAX_ID_GROUP = 105999u;

	public uint ModuleID { get; set; }

	public CModuleParamBase()
	{
	}

	public CModuleParamBase(uint moduleID)
	{
		ModuleID = moduleID;
	}

	public int GetParamValue(string strName, ref string strValue)
	{
		return ServerSDKAPI.IMVS_GetParamValue(CVmObjectBase.mhandle, ModuleID, strName, ref strValue);
	}

	public int SetParamValue(string strName, string strValue)
	{
		return ServerSDKAPI.IMVS_SetParamValue(CVmObjectBase.mhandle, ModuleID, strName, strValue);
	}

	public int GetBinaryData(string strName, IntPtr pBinData, uint nMemSize, ref uint nDataLen)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO strValue = default;
		ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue2 = default;
		strValue.strName = StringUtil.UTF8GetFixLenBytes(strName, 256);
		num = ServerSDKAPI.IMVS_GetBinaryLength(CVmObjectBase.mhandle, ModuleID, ref strValue, 3000u);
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
		num = ServerSDKAPI.IMVS_GetBinaryData(CVmObjectBase.mhandle, ModuleID, ref strValue2, 3000u);
		nDataLen = strValue2.nBinaryLength;
		return num;
	}

	public int SetBinaryData(string strName, IntPtr pBinData, uint nDataLen)
	{
		ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO strValue = new ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(strName, 256),
			pBinaryData = pBinData,
			nBinaryLenth = nDataLen
		};
		return ServerSDKAPI.IMVS_SetBinaryData(CVmObjectBase.mhandle, ModuleID, ref strValue, 3000u);
	}

	public void SetInputInt(string strName, int[] anIntVal)
	{
		if (anIntVal == null || anIntVal.Length == 0)
		{
			throw new VmException(-536870911);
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
		ImvsSdkDefine.IMVS_INPUT_INT_INFO iMVS_INPUT_INT_INFO = new ImvsSdkDefine.IMVS_INPUT_INT_INFO
		{
			strParamName = StringUtil.UTF8GetFixLenBytes(str, 128)
		};
		if (anIntVal.Length != 0)
		{
			iMVS_INPUT_INT_INFO.nValueNum = anIntVal.Length;
			iMVS_INPUT_INT_INFO.pIntValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * anIntVal.Length);
			List<byte> list = new List<byte>();
			foreach (int val in anIntVal)
			{
				list.AddRange(DataTransf.IntToByte(val));
			}
			Marshal.Copy(list.ToArray(), 0, iMVS_INPUT_INT_INFO.pIntValue, list.Count);
			pstIntListInfo.pstIntValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_INT_INFO)) * pstIntListInfo.nNum);
			Marshal.StructureToPtr((object)iMVS_INPUT_INT_INFO, pstIntListInfo.pstIntValueList, true);
		}
		int num = ServerSDKAPI.IMVS_SetInputInt(CVmObjectBase.mhandle, ModuleID, ref pstIntListInfo);
		if (IntPtr.Zero != iMVS_INPUT_INT_INFO.pIntValue)
		{
			Marshal.FreeHGlobal(iMVS_INPUT_INT_INFO.pIntValue);
			iMVS_INPUT_INT_INFO.pIntValue = IntPtr.Zero;
		}
		if (IntPtr.Zero != pstIntListInfo.pstIntValueList)
		{
			Marshal.FreeHGlobal(pstIntListInfo.pstIntValueList);
			pstIntListInfo.pstIntValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetInputFloat(string strName, float[] anFloatVal)
	{
		if (anFloatVal == null || anFloatVal.Length == 0)
		{
			throw new VmException(-536870911);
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
		ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO iMVS_INPUT_FLOAT_INFO = new ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO
		{
			strParamName = StringUtil.UTF8GetFixLenBytes(str, 128)
		};
		if (anFloatVal.Length != 0)
		{
			iMVS_INPUT_FLOAT_INFO.nValueNum = anFloatVal.Length;
			iMVS_INPUT_FLOAT_INFO.pFloatValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(float)) * anFloatVal.Length);
			List<byte> list = new List<byte>();
			foreach (float val in anFloatVal)
			{
				list.AddRange(DataTransf.FloatToByte(val));
			}
			Marshal.Copy(list.ToArray(), 0, iMVS_INPUT_FLOAT_INFO.pFloatValue, list.Count);
			pstFloatListInfo.pstFloatValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO)) * pstFloatListInfo.nNum);
			Marshal.StructureToPtr((object)iMVS_INPUT_FLOAT_INFO, pstFloatListInfo.pstFloatValueList, true);
		}
		int num = ServerSDKAPI.IMVS_SetInputFloat(CVmObjectBase.mhandle, ModuleID, ref pstFloatListInfo);
		if (IntPtr.Zero != iMVS_INPUT_FLOAT_INFO.pFloatValue)
		{
			Marshal.FreeHGlobal(iMVS_INPUT_FLOAT_INFO.pFloatValue);
			iMVS_INPUT_FLOAT_INFO.pFloatValue = IntPtr.Zero;
		}
		if (IntPtr.Zero != pstFloatListInfo.pstFloatValueList)
		{
			Marshal.FreeHGlobal(pstFloatListInfo.pstFloatValueList);
			pstFloatListInfo.pstFloatValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetInputString(string strName, InputStringData[] astStrData)
	{
		if (astStrData == null || astStrData.Length == 0)
		{
			throw new VmException(-536870911);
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
		ImvsSdkDefine.IMVS_INPUT_STRING_INFO iMVS_INPUT_STRING_INFO = new ImvsSdkDefine.IMVS_INPUT_STRING_INFO
		{
			strParamName = StringUtil.UTF8GetFixLenBytes(str, 128)
		};
		if (astStrData.Length != 0)
		{
			iMVS_INPUT_STRING_INFO.nValueNum = astStrData.Length;
			ImvsSdkDefine.IMVS_STRING_DATA_INFO[] array = new ImvsSdkDefine.IMVS_STRING_DATA_INFO[iMVS_INPUT_STRING_INFO.nValueNum];
			for (int i = 0; i < astStrData.Length; i++)
			{
				array[i].strValue = StringUtil.UTF8GetFixLenBytes(astStrData[i].strValue, 4096);
			}
			Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_STRING_DATA_INFO));
			_ = astStrData.Length;
			iMVS_INPUT_STRING_INFO.pstStringValue = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_STRING_DATA_INFO)) * astStrData.Length);
			List<byte> list = new List<byte>();
			ImvsSdkDefine.IMVS_STRING_DATA_INFO[] array2 = array;
			foreach (ImvsSdkDefine.IMVS_STRING_DATA_INFO iMVS_STRING_DATA_INFO in array2)
			{
				list.AddRange(DataTransf.Structure2Bytes(iMVS_STRING_DATA_INFO));
			}
			_ = list.Count;
			Marshal.Copy(list.ToArray(), 0, iMVS_INPUT_STRING_INFO.pstStringValue, list.Count);
			pstStringListInfo.pstStringValueList = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_INPUT_STRING_INFO)) * pstStringListInfo.nNum);
			Marshal.StructureToPtr((object)iMVS_INPUT_STRING_INFO, pstStringListInfo.pstStringValueList, true);
		}
		int num = ServerSDKAPI.IMVS_SetInputString(CVmObjectBase.mhandle, ModuleID, ref pstStringListInfo);
		if (IntPtr.Zero != iMVS_INPUT_STRING_INFO.pstStringValue)
		{
			Marshal.FreeHGlobal(iMVS_INPUT_STRING_INFO.pstStringValue);
			iMVS_INPUT_STRING_INFO.pstStringValue = IntPtr.Zero;
		}
		if (IntPtr.Zero != pstStringListInfo.pstStringValueList)
		{
			Marshal.FreeHGlobal(pstStringListInfo.pstStringValueList);
			pstStringListInfo.pstStringValueList = IntPtr.Zero;
		}
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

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
		int num = ServerSDKAPI.IMVS_SetInputBytes(CVmObjectBase.mhandle, ModuleID, ref pstBytesInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public virtual void SetInputImage(InputImageData stImageData)
	{
		if (stImageData == null)
		{
			throw new VmException(-536870911);
		}
		if (stImageData.Width != 0 && stImageData.Height != 0 && stImageData.DataLen != 0)
		{
			_ = stImageData.Data;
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
			else
			{
				if (stImageData.Pixelformat != ImagePixelFormat.IMAGE_PIXEL_FORMAT_RGB24)
				{
					throw new VmException(-536870911);
				}
				num = 35127316;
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
			int num2 = ServerSDKAPI.IMVS_SetInputInt(CVmObjectBase.mhandle, ModuleID, ref pstIntListInfo);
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
				throw new VmException(num2);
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
			num2 = ServerSDKAPI.IMVS_SetInputImage(CVmObjectBase.mhandle, ModuleID, ref pstImageInfo);
			if (num2 != 0)
			{
				throw new VmException(num2);
			}
			return;
		}
		throw new VmException(-536870911);
	}

	public string ReName(uint ModuID, string strName)
	{
		if ((ModuID >= 21000 && ModuID <= 21999) || (ModuID >= 101000 && ModuID <= 105999) || (ModuID >= 10000 && ModuID <= 10999))
		{
			strName = "%" + strName + "%";
			return strName;
		}
		return strName;
	}
}
