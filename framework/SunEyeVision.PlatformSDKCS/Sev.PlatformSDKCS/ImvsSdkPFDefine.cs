using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using SunEyeVision.ExternalCall.Common;

namespace SunEyeVision.PlatformSDKCS;

public class ImvsSdkPFDefine
{
	public enum IMVS_CTRLC_OUTPUT_PlATFORM_INFO_TYPE
	{
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_MODULE_RESULT,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_START_CONTINUOUSLY,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_STOP,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_WORK_STATE,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_HB_MODU,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_HB_SERVER,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_HB_CLIENT,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_DONGLE,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_SOLUTION_LOAD_INTERFACE_FILE,
		IMVS_ENUM_CTRLC_OUTPUT_PlATFORM_INFO_SOLUTION_SAVE_END,
		IMVS_ENUM_CTRLC_OUTPUT_PlATFORM_INFO_SOLUTION_LOAD_END,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_HB_SP_PROXY,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_GLOBALSCRIPT_CRASH,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_LOAD_MODULE_WARN,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_EXPORT_PROCESS_END,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_IMPORT_PROCESS_END,
		IMVS_ENUM_CTRLC_OUTPUT_PLATFORM_INFO_PROCEDURE_UNREGISTER
	}

	[Serializable]
	public struct IMVS_PF_OUTPUT_PLATFORM_INFO
	{
		public uint nInfoType;

		public uint nDataSize;

		public uint nDataLen;

		public IntPtr pData;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_MODULE_STRING_VALUE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
		private byte[] pValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;

		public string strValue
		{
			get
			{
				string result = null;
				if (pValue != null)
				{
					result = Encoding.UTF8.GetString(pValue).TrimEnd(default(char));
				}
				return result;
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_MODULE_IMAGE_VALUE
	{
		public IntPtr pData;

		public uint nLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
		private byte[] btReserved;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;

		public string strReserved
		{
			get
			{
				string result = null;
				if (btReserved != null)
				{
					result = Encoding.UTF8.GetString(btReserved).TrimEnd(default(char));
				}
				return result;
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_MODULE_CHUNK_VALUE
	{
		public IntPtr pData;

		public uint nLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
		private byte[] btReserved;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;

		public string strReserved
		{
			get
			{
				string result = null;
				if (btReserved != null)
				{
					result = Encoding.UTF8.GetString(btReserved).TrimEnd(default(char));
				}
				return result;
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_MODULE_BYTEDATA_VALUE
	{
		public IntPtr pData;

		public uint nLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_MODULE_RESULT_INFO
	{
		public int nValueStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		private byte[] pParamName;

		public int nParamType;

		public int nValueNum;

		private IntPtr pIntValuePtr;

		private IntPtr pFloatValuePtr;

		private IntPtr pstStringValuePtr;

		private IntPtr pstImageValuePtr;

		private IntPtr pstChunkValuePtr;

		private IntPtr pstByteValuePtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;

		public string strParamName
		{
			get
			{
				string result = null;
				if (pParamName != null)
				{
					result = Encoding.UTF8.GetString(pParamName).TrimEnd(default(char));
				}
				return result;
			}
		}

		public int[] pIntValue
		{
			get
			{
				int[] result = new int[nValueNum];
				if (1 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<int>(pIntValuePtr, nValueNum);
				}
				return result;
			}
		}

		public float[] pFloatValue
		{
			get
			{
				float[] result = new float[nValueNum];
				if (2 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<float>(pFloatValuePtr, nValueNum);
				}
				return result;
			}
		}

		public IMVS_PF_MODULE_STRING_VALUE[] pstStringValue
		{
			get
			{
				IMVS_PF_MODULE_STRING_VALUE[] result = new IMVS_PF_MODULE_STRING_VALUE[nValueNum];
				if (3 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODULE_STRING_VALUE>(pstStringValuePtr, nValueNum);
				}
				return result;
			}
		}

		public IMVS_PF_MODULE_IMAGE_VALUE[] pstImageValue
		{
			get
			{
				IMVS_PF_MODULE_IMAGE_VALUE[] result = new IMVS_PF_MODULE_IMAGE_VALUE[nValueNum];
				if (4 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODULE_IMAGE_VALUE>(pstImageValuePtr, nValueNum);
				}
				return result;
			}
		}

		public IMVS_PF_MODULE_CHUNK_VALUE[] pstChunkValue
		{
			get
			{
				IMVS_PF_MODULE_CHUNK_VALUE[] result = new IMVS_PF_MODULE_CHUNK_VALUE[nValueNum];
				if (5 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODULE_CHUNK_VALUE>(pstChunkValuePtr, nValueNum);
				}
				return result;
			}
		}

		public IMVS_PF_MODULE_BYTEDATA_VALUE[] pstByteValue
		{
			get
			{
				IMVS_PF_MODULE_BYTEDATA_VALUE[] result = new IMVS_PF_MODULE_BYTEDATA_VALUE[nValueNum];
				if (6 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODULE_BYTEDATA_VALUE>(pstByteValuePtr, nValueNum);
				}
				return result;
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_MODULE_RESULT_INFO_LIST
	{
		public uint nStatus;

		public uint nErrorCode;

		public uint nProcessID;

		public uint nModuleID;

		public float fModuleTime;

		public float fAlgorithmTime;

		public uint nInCycle;

		private IntPtr pModuleName;

		private IntPtr pDisplayName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public IntPtr[] pReserved;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 60)]
		private byte[] btReserved;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;

		public int nResultNum;

		private IntPtr pModuResInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReservedEx;

		public string pstrModuleName
		{
			get
			{
				string result = null;
				byte[] bytes = Encoding.Unicode.GetBytes(Marshal.PtrToStringUni(pModuleName));
				if (bytes != null)
				{
					result = Encoding.UTF8.GetString(bytes).TrimEnd(default(char));
				}
				return result;
			}
		}

		public string pstrDisplayName
		{
			get
			{
				string result = null;
				byte[] bytes = Encoding.Unicode.GetBytes(Marshal.PtrToStringUni(pDisplayName));
				if (bytes != null)
				{
					result = Encoding.UTF8.GetString(bytes).TrimEnd(default(char));
				}
				return result;
			}
		}

		public string strReserved
		{
			get
			{
				string result = null;
				if (btReserved != null)
				{
					result = Encoding.UTF8.GetString(btReserved).TrimEnd(default(char));
				}
				return result;
			}
		}

		public IMVS_PF_MODULE_RESULT_INFO[] pstModuResInfo
		{
			get
			{
				_ = new IMVS_PF_MODULE_RESULT_INFO[nResultNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODULE_RESULT_INFO>(pModuResInfo, nResultNum);
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_MODULE_IMAGE_VALUE_P
	{
		private IntPtr pInData;

		private uint nInLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
		private byte[] btReserved;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;

		public byte[] pData
		{
			get
			{
				new IntPtr(0);
				byte[] array = new byte[4];
				if (array == null)
				{
					return null;
				}
				if (ExternalCallHelper.ReadDataLenFromMemory(4u, null, btReserved, array) == null)
				{
					return null;
				}
				int num = BitConverter.ToInt32(array, 0);
				byte[] array2 = new byte[num];
				if (array2 == null)
				{
					return null;
				}
				if (ExternalCallHelper.ReadDataFromMemory((uint)num, null, btReserved, array2, 16) == null)
				{
					return null;
				}
				return array2;
			}
		}

		public uint nLen
		{
			get
			{
				uint result = 0u;
				byte[] array = new byte[4];
				if (ExternalCallHelper.ReadDataLenFromMemory(4u, null, btReserved, array) == null)
				{
					return result;
				}
				return (uint)BitConverter.ToInt32(array, 0);
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_MODULE_CHUNK_VALUE_P
	{
		private IntPtr pInData;

		private uint nInLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
		private byte[] btReserved;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;

		public byte[] pData
		{
			get
			{
				new IntPtr(0);
				byte[] array = new byte[4];
				if (array == null)
				{
					return null;
				}
				if (ExternalCallHelper.ReadDataLenFromMemory(4u, null, btReserved, array) == null)
				{
					return null;
				}
				int num = BitConverter.ToInt32(array, 0);
				byte[] array2 = new byte[num];
				if (array2 == null)
				{
					return null;
				}
				if (ExternalCallHelper.ReadDataFromMemory((uint)num, null, btReserved, array2, 16) == null)
				{
					return null;
				}
				return array2;
			}
		}

		public uint nLen
		{
			get
			{
				uint result = 0u;
				byte[] array = new byte[4];
				if (ExternalCallHelper.ReadDataLenFromMemory(4u, null, btReserved, array) == null)
				{
					return result;
				}
				return (uint)BitConverter.ToInt32(array, 0);
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_MODULE_BYTEDATA_VALUE_P
	{
		public IntPtr pData;

		public uint nLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_MODULE_RESULT_INFO_P
	{
		public int nValueStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		private byte[] pParamName;

		public int nParamType;

		public int nValueNum;

		private IntPtr pIntValuePtr;

		private IntPtr pFloatValuePtr;

		private IntPtr pstStringValuePtr;

		private IntPtr pstImageValuePtr;

		private IntPtr pstChunkValuePtr;

		private IntPtr pstByteValuePtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;

		public string strParamName
		{
			get
			{
				string result = null;
				if (pParamName != null)
				{
					result = Encoding.UTF8.GetString(pParamName).TrimEnd(default(char));
				}
				return result;
			}
		}

		public int[] pIntValue
		{
			get
			{
				int[] result = new int[nValueNum];
				if (1 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<int>(pIntValuePtr, nValueNum);
				}
				return result;
			}
		}

		public float[] pFloatValue
		{
			get
			{
				float[] result = new float[nValueNum];
				if (2 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<float>(pFloatValuePtr, nValueNum);
				}
				return result;
			}
		}

		public IMVS_PF_MODULE_STRING_VALUE[] pstStringValue
		{
			get
			{
				IMVS_PF_MODULE_STRING_VALUE[] result = new IMVS_PF_MODULE_STRING_VALUE[nValueNum];
				if (3 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODULE_STRING_VALUE>(pstStringValuePtr, nValueNum);
				}
				return result;
			}
		}

		public IMVS_PF_MODULE_IMAGE_VALUE_P[] pstImageValue
		{
			get
			{
				IMVS_PF_MODULE_IMAGE_VALUE_P[] result = new IMVS_PF_MODULE_IMAGE_VALUE_P[nValueNum];
				if (4 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODULE_IMAGE_VALUE_P>(pstImageValuePtr, nValueNum);
				}
				return result;
			}
		}

		public IMVS_PF_MODULE_CHUNK_VALUE_P[] pstChunkValue
		{
			get
			{
				IMVS_PF_MODULE_CHUNK_VALUE_P[] result = new IMVS_PF_MODULE_CHUNK_VALUE_P[nValueNum];
				if (5 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODULE_CHUNK_VALUE_P>(pstChunkValuePtr, nValueNum);
				}
				return result;
			}
		}

		public IMVS_PF_MODULE_BYTEDATA_VALUE_P[] pstByteValue
		{
			get
			{
				IMVS_PF_MODULE_BYTEDATA_VALUE_P[] result = new IMVS_PF_MODULE_BYTEDATA_VALUE_P[nValueNum];
				if (6 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODULE_BYTEDATA_VALUE_P>(pstByteValuePtr, nValueNum);
				}
				return result;
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_MODULE_RESULT_INFO_LIST_P
	{
		public uint nStatus;

		public uint nErrorCode;

		public uint nProcessID;

		public uint nModuleID;

		public float fModuleTime;

		public float fAlgorithmTime;

		public uint nInCycle;

		private IntPtr pModuleName;

		private IntPtr pDisplayName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		private IntPtr[] pReserved;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 60)]
		private byte[] btReserved;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;

		public int nResultNum;

		private IntPtr pModuResInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		private uint[] nReservedEx;

		public string pstrModuleName
		{
			get
			{
				string result = null;
				byte[] bytes = Encoding.Unicode.GetBytes(Marshal.PtrToStringUni(pModuleName));
				if (bytes != null)
				{
					result = Encoding.UTF8.GetString(bytes).TrimEnd(default(char));
				}
				return result;
			}
		}

		public string pstrDisplayName
		{
			get
			{
				string result = null;
				byte[] bytes = Encoding.Unicode.GetBytes(Marshal.PtrToStringUni(pDisplayName));
				if (bytes != null)
				{
					result = Encoding.UTF8.GetString(bytes).TrimEnd(default(char));
				}
				return result;
			}
		}

		public IMVS_PF_MODULE_RESULT_INFO_P[] pstModuResInfo
		{
			get
			{
				_ = new IMVS_PF_MODULE_RESULT_INFO_P[nResultNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODULE_RESULT_INFO_P>(pModuResInfo, nResultNum);
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_INT_MODULE_RESULT_INFO
	{
		public int nValueStatus;

		public int nValueNum;

		public int[] pIntValue;
	}

	[Serializable]
	public struct IMVS_PF_FLOAT_MODULE_RESULT_INFO
	{
		public int nValueStatus;

		public int nValueNum;

		public float[] pFloatValue;
	}

	[Serializable]
	public struct IMVS_PF_STRING_MODULE_RESULT_INFO
	{
		public int nValueStatus;

		public int nValueNum;

		public IMVS_PF_MODULE_STRING_VALUE[] pstStringValue;
	}

	[Serializable]
	public struct IMVS_PF_IMAGE_MODULE_RESULT_INFO
	{
		public int nValueStatus;

		public int nValueNum;

		public IMVS_PF_MODULE_IMAGE_VALUE[] pstImageValue;
	}

	[Serializable]
	public struct IMVS_PF_CHUNK_MODULE_RESULT_INFO
	{
		public int nValueStatus;

		public int nValueNum;

		public IMVS_PF_MODULE_CHUNK_VALUE[] pstChunkValue;
	}

	[Serializable]
	public struct IMVS_PF_IMAGE_MODULE_RESULT_INFO_P
	{
		public int nValueStatus;

		public int nValueNum;

		public IMVS_PF_MODULE_IMAGE_VALUE_P[] pstImageValue;
	}

	[Serializable]
	public struct IMVS_PF_CHUNK_MODULE_RESULT_INFO_P
	{
		public int nValueStatus;

		public int nValueNum;

		public IMVS_PF_MODULE_CHUNK_VALUE_P[] pstChunkValue;
	}

	[Serializable]
	public struct IMVS_PF_DONGLE_INFO
	{
		public uint nDongleStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_MODULE_WORK_STAUS
	{
		public uint nProcessID;

		public uint nWorkStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_SOLUTION_LOAD_INTERFACE_FILE_INFO
	{
		public IntPtr pData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_STATUS_START_CONTINUOUSLY_INFO
	{
		public uint nStatus;

		public uint nProcessID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_STATUS_STOP_INFO
	{
		public uint nStatus;

		public uint nProcessID;

		public uint nStopAction;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_EXCEPTION_HB_MODULE_INFO
	{
		public uint nModuleID;

		public uint nProcessID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		private byte[] pModuleName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		private byte[] pDisPlayName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;

		public string strModuleName
		{
			get
			{
				string result = null;
				if (pModuleName != null)
				{
					result = Encoding.UTF8.GetString(pModuleName).TrimEnd(default(char));
				}
				return result;
			}
		}

		public string strDisPlayName
		{
			get
			{
				string result = null;
				if (pDisPlayName != null)
				{
					result = Encoding.UTF8.GetString(pDisPlayName).TrimEnd(default(char));
				}
				return result;
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_EXCEPTION_HB_SERVER_INFO
	{
		public uint nServerStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_EXCEPTION_HB_CLIENT_INFO
	{
		public uint nClientStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_SOLUTION_SAVE_END_INFO
	{
		public uint nClientType;

		public uint nStatus;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string strSolPath;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_SOLUTION_LOAD_END_INFO
	{
		public uint nClientType;

		public uint nStatus;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string strSolPath;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_EXCEPTION_HB_SP_PROXY_INFO
	{
		public uint nSolStatu;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_GLOBALSCRIPT_CRASH_INFO
	{
		public uint nStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_MODULE_INFO
	{
		public uint nModuleID;

		public uint nProcessID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		private byte[] pDisplayName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		private byte[] pModuleName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public uint[] nReserved;

		public string strDisplayName
		{
			get
			{
				string result = null;
				if (pDisplayName != null)
				{
					result = Encoding.UTF8.GetString(pDisplayName).TrimEnd(default(char));
				}
				return result;
			}
		}

		public string strModuleName
		{
			get
			{
				string result = null;
				if (pModuleName != null)
				{
					result = Encoding.UTF8.GetString(pModuleName).TrimEnd(default(char));
				}
				return result;
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_MODULE_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2064)]
		public IMVS_PF_MODULE_INFO[] astModuleInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_MODULE_PARAM
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string strParamName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 512)]
		public string strParamValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_MODULE_PARAM_LIST
	{
		public uint nParamNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public IMVS_PF_MODULE_PARAM[] stModuleParamList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_MODULE_PARAM_U
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strParamName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] strParamValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_MODULE_PARAM_LIST_U
	{
		public uint nParamNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public IMVS_PF_MODULE_PARAM_U[] stModuleParamList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_FILTER_MODULE
	{
		public uint nModuleID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_FILTER_DATATYPE
	{
		public uint nDataType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_FILTER_CONDITION_LIST
	{
		public uint nModuNum;

		public uint nDataTypeNum;

		public uint nModuStatus;

		public uint nDataTypeStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2064)]
		public IMVS_PF_FILTER_MODULE[] stFilterModule;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public IMVS_PF_FILTER_DATATYPE[] stFilterDataType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_SAVE_SOLUTION_INPUT
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string strPath;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string strPassWord;

		public IntPtr pAdditionData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_SAVE_SOLUTION_INPUT_U
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
		public byte[] strPath;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public byte[] strPassWord;

		public IntPtr pAdditionData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_IMPORT_MODULE_DATA
	{
		public IntPtr pData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_IMPORT_MODULE_DATA_INPUT
	{
		public uint nModuleID;

		public uint nDataType;

		public uint nDataNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public IMVS_PF_IMPORT_MODULE_DATA[] stImportModuData;

		public uint nRecvTimeout;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_SOLUTION_VERSION_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		private byte[] pSolutionInfo;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string strReserved;

		public string strSolutionInfo
		{
			get
			{
				string result = null;
				if (pSolutionInfo != null)
				{
					result = Encoding.UTF8.GetString(pSolutionInfo).TrimEnd(default(char));
				}
				return result;
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_PROCESS_INFO
	{
		public uint nProcessID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		private byte[] pProcessName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;

		public string strProcessName
		{
			get
			{
				string result = null;
				if (pProcessName != null)
				{
					result = Encoding.UTF8.GetString(pProcessName).TrimEnd(default(char));
				}
				return result;
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_PROCESS_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
		public IMVS_PF_PROCESS_INFO[] astProcessInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_CAMERA_PIC_INFO
	{
		public int nCameraId;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string szLocalPicPath;
	}

	[Serializable]
	public struct IMVS_PF_CAMERA_PIC_INFO_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public IMVS_PF_CAMERA_PIC_INFO[] stCamPicInfoList;

		public int nTimeout;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_LOAD_MODULE_ERROR_INFO
	{
		public uint nModuleID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string strModuleName;

		public int nErrorCode;
	}

	[Serializable]
	public struct IMVS_PF_LOAD_MODULE_ERROR_INFO_LIST
	{
		public uint nClientType;

		public uint nModuleNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2064)]
		public IMVS_PF_LOAD_MODULE_ERROR_INFO[] astLoadModuErrInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_EXPORT_PROCESS_END_INFO
	{
		public uint nProcessId;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string strProcPath;

		public int nErrorCode;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_IMPORT_PROCESS_END_INFO
	{
		public uint nProcessId;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string strProcName;

		public int nErrorCode;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_PROCEDURE_UNREGISTER_INFO
	{
		public uint nClientType;

		public uint nProcessID;

		public int nErrorCode;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string strProcessName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_FRONTEDWND_HANDLE_INFO
	{
		public int nIndex;

		public IntPtr pFrontHandle;
	}

	[Serializable]
	public struct IMVS_PF_FRONTEDWND_HANDLE_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public IMVS_PF_FRONTEDWND_HANDLE_INFO[] stFrontHandleArray;

		public int nSleepTime;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_IMAGE_DATA_INFO
	{
		public IntPtr pImgData;

		public int iImgDataLen;

		public int iWidth;

		public int iHeight;

		public int iImgFormat;
	}

	[Serializable]
	public struct IMVS_PF_INPUT_IMAGE_INFO
	{
		public uint nModuleID;

		public int nDataType;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string strImagePath;

		public IMVS_PF_IMAGE_DATA_INFO stImageDataInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_COMM_BINARY_DATA_INFO
	{
		public int nDeviceId;

		public int nDataType;

		public int nAddressId;

		public IntPtr pData;

		public uint nDataLenth;
	}

	[Serializable]
	public struct IMVS_PF_NORMAL_BINARY_DATA_INFO
	{
		public uint nModuleID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string strParamName;

		public IntPtr pData;

		public uint nDataLenth;
	}

	[Serializable]
	public struct IMVS_PF_SET_BINARY_DATA_INFO
	{
		public uint nModuleType;

		public uint nRecvWaitTime;

		public IMVS_PF_COMM_BINARY_DATA_INFO stCommBinaryData;

		public IMVS_PF_NORMAL_BINARY_DATA_INFO stNormalBinaryData;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_GET_BINARY_DATA_LEN_INFO
	{
		public uint nModuleID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string strParamName;

		public uint nRecvWaitTime;

		public uint nDataLength;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_GET_BINARY_DATA_INFO
	{
		public uint nModuleID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string strParamName;

		public uint nRecvWaitTime;

		public uint nMallocSize;

		public IntPtr pBinaryData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_IMPORT_PROCESS_INFO
	{
		public uint nProcessID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string strProcName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public enum IMVS_MODU_GRAP_DATA_TYPE
	{
		IMVS_GRAP_TYPE_UNDEFINED,
		IMVS_GRAP_TYPE_POINT_F,
		IMVS_GRAP_TYPE_POINT_I,
		IMVS_GRAP_TYPE_LINE,
		IMVS_GRAP_TYPE_RECT,
		IMVS_GRAP_TYPE_RECT_F,
		IMVS_GRAP_TYPE_RECT_I,
		IMVS_GRAP_TYPE_CIRCLE,
		IMVS_GRAP_TYPE_ANNULUS,
		IMVS_GRAP_TYPE_REGION,
		IMVS_GRAP_TYPE_PROFILE
	}

	public interface IGrapData
	{
		IMVS_MODU_GRAP_DATA_TYPE GrapType { get; }
	}

	public class GrapData
	{
		public uint moduleID;

		public IGrapData grapData;

		public GrapData(uint moduleID, IGrapData grapData)
		{
			this.moduleID = moduleID;
			this.grapData = grapData;
		}

		public GrapData(GrapData instance)
		{
			moduleID = instance.moduleID;
			grapData = instance.grapData;
		}
	}

	public interface IModuData
	{
		int GetGrapData(ref List<IGrapData> dataList);
	}

	[Serializable]
	public struct IMVS_PF_IMAGE_INFO
	{
		public IntPtr pImgData;

		public int iImgDataLen;

		public int iWidth;

		public int iHeight;

		public int iImgFormat;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_IMAGESOURCEMODULE_INFO : IModuData
	{
		public int nFrameNum;

		public int nLostFrameCount;

		public int nLostPacketCount;

		public int nGetCamfailCount;

		public IMVS_PF_IMAGE_INFO stImgInfo;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strCurImagePath;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_SAVEIMAGE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strImgSavePath;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strImgName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_2DPOINT_F : IGrapData
	{
		public float fPtX;

		public float fPtY;

		public IMVS_MODU_GRAP_DATA_TYPE GrapType => IMVS_MODU_GRAP_DATA_TYPE.IMVS_GRAP_TYPE_POINT_F;
	}

	[Serializable]
	public struct IMVS_PF_2DPOINT_I : IGrapData
	{
		public int iPtX;

		public int iPtY;

		public IMVS_MODU_GRAP_DATA_TYPE GrapType => IMVS_MODU_GRAP_DATA_TYPE.IMVS_GRAP_TYPE_POINT_I;
	}

	[Serializable]
	public struct IMVS_PF_REGION : IGrapData
	{
		public float fWidth;

		public float fHeight;

		public float fAngle;

		public IMVS_PF_2DPOINT_F stCenterPt;

		public IMVS_MODU_GRAP_DATA_TYPE GrapType => IMVS_MODU_GRAP_DATA_TYPE.IMVS_GRAP_TYPE_REGION;
	}

	[Serializable]
	public struct IMVS_PATMATCH_POINT_INFO
	{
		public float fMatchOutlineX;

		public float fMatchOutlineY;

		public float fMatchOutlineScore;

		public int iMatchOutlineIndex;
	}

	[Serializable]
	public struct IMVS_PF_MATCH_INFO
	{
		public int iPtNum;

		internal IntPtr pstPatMatchPtr;

		public IMVS_PATMATCH_POINT_INFO[] pstPatMatchPt
		{
			get
			{
				IMVS_PATMATCH_POINT_INFO[] result = null;
				if (iPtNum > 0)
				{
					result = new IMVS_PATMATCH_POINT_INFO[iPtNum];
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PATMATCH_POINT_INFO>(pstPatMatchPtr, iPtNum);
				}
				return result;
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_MATCH_PT_INFO
	{
		public float fScore;

		public float fScale;

		public IMVS_PF_2DPOINT_F stMatchPt;
	}

	[Serializable]
	public struct IMVS_PF_MATCH_BASE_INFO
	{
		public int iMatchTempNum;

		public int iMatchStatu;

		public IMVS_PF_REGION stMatchBox;

		public IMVS_PF_MATCH_PT_INFO stMatchPt;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_FASTFEATUREMATCH_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_MATCH_INFO stMatchConInfo;

		public int iMatchNum;

		internal IntPtr pstMatchBaseInfoPtr;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_MATCH_BASE_INFO[] pstMatchBaseInfo
		{
			get
			{
				IMVS_PF_MATCH_BASE_INFO[] result = null;
				if (iMatchNum > 0)
				{
					result = new IMVS_PF_MATCH_BASE_INFO[iMatchNum];
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_MATCH_BASE_INFO>(pstMatchBaseInfoPtr, iMatchNum);
				}
				return result;
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (stMatchConInfo.pstPatMatchPt != null)
			{
				IMVS_PATMATCH_POINT_INFO[] pstPatMatchPt = stMatchConInfo.pstPatMatchPt;
				IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F = default;
				for (int i = 0; i < pstPatMatchPt.Length; i++)
				{
					IMVS_PATMATCH_POINT_INFO iMVS_PATMATCH_POINT_INFO = pstPatMatchPt[i];
					iMVS_PF_2DPOINT_F.fPtX = iMVS_PATMATCH_POINT_INFO.fMatchOutlineX;
					iMVS_PF_2DPOINT_F.fPtY = iMVS_PATMATCH_POINT_INFO.fMatchOutlineY;
					dataList.Add(iMVS_PF_2DPOINT_F);
				}
			}
			if (pstMatchBaseInfo != null)
			{
				IMVS_PF_MATCH_BASE_INFO[] array = pstMatchBaseInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_MATCH_BASE_INFO iMVS_PF_MATCH_BASE_INFO = array[i];
					dataList.Add(iMVS_PF_MATCH_BASE_INFO.stMatchBox);
					dataList.Add(iMVS_PF_MATCH_BASE_INFO.stMatchPt.stMatchPt);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_HPMATCH_PT_INFO
	{
		public float fScore;

		public float fScale;

		public float fScaleX;

		public float fScaleY;

		public IMVS_PF_2DPOINT_F stMatchPt;
	}

	[Serializable]
	public struct IMVS_PF_HPMATCH_BASE_INFO
	{
		public int iMatchTempNum;

		public int iMatchStatu;

		public IMVS_PF_REGION stMatchBox;

		public IMVS_PF_HPMATCH_PT_INFO stMatchPt;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_HPFEATUREMATCH_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_MATCH_INFO stMatchConInfo;

		public int iMatchNum;

		internal IntPtr pstMatchBaseInfoPtr;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_HPMATCH_BASE_INFO[] pstMatchBaseInfo
		{
			get
			{
				IMVS_PF_HPMATCH_BASE_INFO[] result = null;
				if (iMatchNum > 0)
				{
					result = new IMVS_PF_HPMATCH_BASE_INFO[iMatchNum];
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_HPMATCH_BASE_INFO>(pstMatchBaseInfoPtr, iMatchNum);
				}
				return result;
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (stMatchConInfo.pstPatMatchPt != null)
			{
				IMVS_PATMATCH_POINT_INFO[] pstPatMatchPt = stMatchConInfo.pstPatMatchPt;
				IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F = default;
				for (int i = 0; i < pstPatMatchPt.Length; i++)
				{
					IMVS_PATMATCH_POINT_INFO iMVS_PATMATCH_POINT_INFO = pstPatMatchPt[i];
					iMVS_PF_2DPOINT_F.fPtX = iMVS_PATMATCH_POINT_INFO.fMatchOutlineX;
					iMVS_PF_2DPOINT_F.fPtY = iMVS_PATMATCH_POINT_INFO.fMatchOutlineY;
					dataList.Add(iMVS_PF_2DPOINT_F);
				}
			}
			if (pstMatchBaseInfo != null)
			{
				IMVS_PF_HPMATCH_BASE_INFO[] array = pstMatchBaseInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_HPMATCH_BASE_INFO iMVS_PF_HPMATCH_BASE_INFO = array[i];
					dataList.Add(iMVS_PF_HPMATCH_BASE_INFO.stMatchBox);
					dataList.Add(iMVS_PF_HPMATCH_BASE_INFO.stMatchPt.stMatchPt);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CONTOUR_PT
	{
		public int iStatus;

		public IMVS_PF_2DPOINT_F stCirPt;
	}

	[Serializable]
	public struct IMVS_PF_OUTLINE_PT : IGrapData
	{
		public int iPtNum;

		internal IntPtr pstContourPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_CONTOUR_PT[] pstContourPt
		{
			get
			{
				_ = new IMVS_PF_CONTOUR_PT[iPtNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CONTOUR_PT>(pstContourPtr, iPtNum);
			}
		}

		public IMVS_MODU_GRAP_DATA_TYPE GrapType => IMVS_MODU_GRAP_DATA_TYPE.IMVS_GRAP_TYPE_PROFILE;
	}

	[Serializable]
	public struct IMVS_PF_ANNULUS_CIRCLE_INFO : IGrapData
	{
		public float fOutputAnnulusCenterX;

		public float fOutputAnnulusCenterY;

		public float fOutputAnnulusInnerRadius;

		public float fOutputAnnulusOuterRadius;

		public float fOutputAnnulusStartAngle;

		public float fOutputAnnulusAngleExtend;

		public IMVS_MODU_GRAP_DATA_TYPE GrapType => IMVS_MODU_GRAP_DATA_TYPE.IMVS_GRAP_TYPE_ANNULUS;
	}

	[Serializable]
	public struct IMVS_PF_CIRCLEFIND_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fRadius;

		public float fFitDiff;

		public IMVS_PF_2DPOINT_F stCirPt;

		public IMVS_PF_OUTLINE_PT stOutlinePts;

		public IMVS_PF_REGION stDetectRegion;

		public IMVS_PF_ANNULUS_CIRCLE_INFO stAnnulusCirInfo;

		public int iCaliperBoxNum;

		internal IntPtr pstCaliperBoxPtr;

		public int iCaliperDetectNum;

		internal IntPtr pstCaliperDetectRegionPtr;

		public IMVS_PF_ANNULUS_CIRCLE_INFO stRoiAnnulusCirInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_REGION[] pstCaliperBox
		{
			get
			{
				_ = new IMVS_PF_REGION[iCaliperBoxNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_REGION>(pstCaliperBoxPtr, iCaliperBoxNum);
			}
		}

		public IMVS_PF_REGION[] pstCaliperDetectRegion
		{
			get
			{
				_ = new IMVS_PF_REGION[iCaliperDetectNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_REGION>(pstCaliperDetectRegionPtr, iCaliperDetectNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstCaliperBox != null)
			{
				IMVS_PF_REGION[] array = pstCaliperBox;
				foreach (IMVS_PF_REGION iMVS_PF_REGION in array)
				{
					dataList.Add(iMVS_PF_REGION);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_LINEFIND_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fAngle;

		public float fFitDiff;

		public IMVS_PF_2DPOINT_F stStartPt;

		public IMVS_PF_2DPOINT_F stEndPt;

		public IMVS_PF_OUTLINE_PT stOutlinePts;

		public IMVS_PF_REGION stDetectRegion;

		public int iCaliperBoxNum;

		internal IntPtr pstCaliperBoxPtr;

		public int iCaliperDetectNum;

		internal IntPtr pstCaliperDetectRegionPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_REGION[] pstCaliperBox
		{
			get
			{
				_ = new IMVS_PF_REGION[iCaliperBoxNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_REGION>(pstCaliperBoxPtr, iCaliperBoxNum);
			}
		}

		public IMVS_PF_REGION[] pstCaliperDetectRegion
		{
			get
			{
				_ = new IMVS_PF_REGION[iCaliperDetectNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_REGION>(pstCaliperDetectRegionPtr, iCaliperDetectNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstCaliperBox != null)
			{
				IMVS_PF_REGION[] array = pstCaliperBox;
				foreach (IMVS_PF_REGION iMVS_PF_REGION in array)
				{
					dataList.Add(iMVS_PF_REGION);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CONNECT_DOMAINS_INFO
	{
		public float fBlobAngle;

		public float fPeriMeter;

		public float fLongAxis;

		public float fShortAxis;

		public float fAxisRatio;

		public float fCircularity;

		public float fSquareness;

		public float fScore;

		public float fWidth;

		public float fHeight;

		public float fAngle;

		public IMVS_PF_2DPOINT_F stCentroidPt;
	}

	[Serializable]
	public struct IMVS_PF_BLOBOUTLINE_PT
	{
		public int iPtNum;

		internal IntPtr pstBlobPtr;

		public IMVS_PATMATCH_POINT_INFO[] pstBlobPt
		{
			get
			{
				_ = new IMVS_PATMATCH_POINT_INFO[iPtNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PATMATCH_POINT_INFO>(pstBlobPtr, iPtNum);
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_SINGLEBLOB_INFO
	{
		public int iMonoStatu;

		public float fArea;

		public IMVS_PF_2DPOINT_F stCentroidPt;

		public IMVS_PF_CONNECT_DOMAINS_INFO stConnectDomain;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_BLOBFIND_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fTotalArea;

		public int iDetectNum;

		internal IntPtr pstDetectRegionPtr;

		public IMVS_PF_BLOBOUTLINE_PT stBlobOutlinePt;

		public IMVS_PF_IMAGE_INFO stBinaImage;

		public IMVS_PF_IMAGE_INFO stBlobImage;

		public int iBlobNum;

		internal IntPtr pstSingleBlobInfoPtr;

		public int iAnnulusNum;

		internal IntPtr pstAnnulusCirInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_REGION[] pstDetectRegion
		{
			get
			{
				_ = new IMVS_PF_REGION[iDetectNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_REGION>(pstDetectRegionPtr, iDetectNum);
			}
		}

		public IMVS_PF_SINGLEBLOB_INFO[] pstSingleBlobInfo
		{
			get
			{
				_ = new IMVS_PF_SINGLEBLOB_INFO[iBlobNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_SINGLEBLOB_INFO>(pstSingleBlobInfoPtr, iBlobNum);
			}
		}

		public IMVS_PF_ANNULUS_CIRCLE_INFO[] pstAnnulusCirInfo
		{
			get
			{
				_ = new IMVS_PF_ANNULUS_CIRCLE_INFO[iAnnulusNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_ANNULUS_CIRCLE_INFO>(pstAnnulusCirInfoPtr, iAnnulusNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (stBlobOutlinePt.pstBlobPt != null)
			{
				IMVS_PATMATCH_POINT_INFO[] pstBlobPt = stBlobOutlinePt.pstBlobPt;
				IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F = default;
				for (int i = 0; i < pstBlobPt.Length; i++)
				{
					IMVS_PATMATCH_POINT_INFO iMVS_PATMATCH_POINT_INFO = pstBlobPt[i];
					iMVS_PF_2DPOINT_F.fPtX = iMVS_PATMATCH_POINT_INFO.fMatchOutlineX;
					iMVS_PF_2DPOINT_F.fPtY = iMVS_PATMATCH_POINT_INFO.fMatchOutlineY;
					dataList.Add(iMVS_PF_2DPOINT_F);
				}
			}
			if (pstDetectRegion != null)
			{
				IMVS_PF_REGION[] array = pstDetectRegion;
				foreach (IMVS_PF_REGION iMVS_PF_REGION in array)
				{
					dataList.Add(iMVS_PF_REGION);
				}
			}
			if (pstSingleBlobInfo != null)
			{
				IMVS_PF_SINGLEBLOB_INFO[] array2 = pstSingleBlobInfo;
				IMVS_PF_RECT_INFO_F iMVS_PF_RECT_INFO_F = default;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_SINGLEBLOB_INFO iMVS_PF_SINGLEBLOB_INFO = array2[i];
					dataList.Add(iMVS_PF_SINGLEBLOB_INFO.stCentroidPt);
					iMVS_PF_RECT_INFO_F.fWidth = iMVS_PF_SINGLEBLOB_INFO.stConnectDomain.fWidth;
					iMVS_PF_RECT_INFO_F.fHeight = iMVS_PF_SINGLEBLOB_INFO.stConnectDomain.fHeight;
					iMVS_PF_RECT_INFO_F.fAngle = iMVS_PF_SINGLEBLOB_INFO.stConnectDomain.fAngle;
					iMVS_PF_RECT_INFO_F.stCentPt = iMVS_PF_SINGLEBLOB_INFO.stConnectDomain.stCentroidPt;
					dataList.Add(iMVS_PF_RECT_INFO_F);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_EDGE_INFO
	{
		public int iEdgePloraty;

		public float fEdgePos;

		public IMVS_PF_2DPOINT_F stEdgePt;
	}

	[Serializable]
	public struct IMVS_PF_LINE_INFO : IGrapData
	{
		public float fAngle;

		public IMVS_PF_2DPOINT_F stStartPt;

		public IMVS_PF_2DPOINT_F stEndPt;

		public IMVS_MODU_GRAP_DATA_TYPE GrapType => IMVS_MODU_GRAP_DATA_TYPE.IMVS_GRAP_TYPE_LINE;
	}

	[Serializable]
	public struct IMVS_PF_CALIPER_INFO
	{
		public int iEdgeStatu;

		public float fScore;

		public float fEdgePairWidth;

		public IMVS_PF_EDGE_INFO stEdgeInfo0;

		public IMVS_PF_EDGE_INFO stEdgeInfo1;

		public IMVS_PF_LINE_INFO stEdgeLine0;

		public IMVS_PF_LINE_INFO stEdgeLine1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_CALIPER_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_REGION stDetectRegion;

		public int iEdgeNum;

		internal IntPtr pstCalipInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_CALIPER_INFO[] pstCalipInfo
		{
			get
			{
				_ = new IMVS_PF_CALIPER_INFO[iEdgeNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CALIPER_INFO>(pstCalipInfoPtr, iEdgeNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstCalipInfo != null)
			{
				IMVS_PF_CALIPER_INFO[] array = pstCalipInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_CALIPER_INFO iMVS_PF_CALIPER_INFO = array[i];
					dataList.Add(iMVS_PF_CALIPER_INFO.stEdgeInfo0.stEdgePt);
					dataList.Add(iMVS_PF_CALIPER_INFO.stEdgeInfo1.stEdgePt);
					dataList.Add(iMVS_PF_CALIPER_INFO.stEdgeLine0);
					dataList.Add(iMVS_PF_CALIPER_INFO.stEdgeLine1);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CALIPER_EDGE_INFO
	{
		public int iEdgeStatu;

		public float fScore;

		public int iEdgePloraty;

		public float fEdgePos;

		public IMVS_PF_2DPOINT_F stEdgePt;

		public IMVS_PF_LINE_INFO stEdgeLine;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_CALIPEREDGE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_REGION stDetectRegion;

		public int iEdgeNum;

		internal IntPtr pstCalipEdgePtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_CALIPER_EDGE_INFO[] pstCalipEdge
		{
			get
			{
				_ = new IMVS_PF_CALIPER_EDGE_INFO[iEdgeNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CALIPER_EDGE_INFO>(pstCalipEdgePtr, iEdgeNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstCalipEdge != null)
			{
				IMVS_PF_CALIPER_EDGE_INFO[] array = pstCalipEdge;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_CALIPER_EDGE_INFO iMVS_PF_CALIPER_EDGE_INFO = array[i];
					dataList.Add(iMVS_PF_CALIPER_EDGE_INFO.stEdgePt);
					dataList.Add(iMVS_PF_CALIPER_EDGE_INFO.stEdgeLine);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_EDGE_WIDTH_RES_INFO
	{
		public int iEdgeStatu;

		public float fEdgeDis;

		public float fScore;

		public int iEdgePloraty0;

		public float fEdgePos0;

		public int iEdgePloraty1;

		public float fEdgePos1;

		public IMVS_PF_2DPOINT_F stEdgePt0;

		public IMVS_PF_2DPOINT_F stEdgePt1;

		public IMVS_PF_LINE_INFO stEdgeLine0;

		public IMVS_PF_LINE_INFO stEdgeLine1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_EDGEWIDTHFIND_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_REGION stDetectRegion;

		public int iEdgeNum;

		internal IntPtr pstEdgeWidthResInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_EDGE_WIDTH_RES_INFO[] pstEdgeWidthResInfo
		{
			get
			{
				_ = new IMVS_PF_EDGE_WIDTH_RES_INFO[iEdgeNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGE_WIDTH_RES_INFO>(pstEdgeWidthResInfoPtr, iEdgeNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstEdgeWidthResInfo != null)
			{
				IMVS_PF_EDGE_WIDTH_RES_INFO[] array = pstEdgeWidthResInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_EDGE_WIDTH_RES_INFO iMVS_PF_EDGE_WIDTH_RES_INFO = array[i];
					dataList.Add(iMVS_PF_EDGE_WIDTH_RES_INFO.stEdgePt0);
					dataList.Add(iMVS_PF_EDGE_WIDTH_RES_INFO.stEdgePt1);
					dataList.Add(iMVS_PF_EDGE_WIDTH_RES_INFO.stEdgeLine0);
					dataList.Add(iMVS_PF_EDGE_WIDTH_RES_INFO.stEdgeLine1);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_FIXTURE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fBaseAngle;

		public float fOperateAngle;

		public IMVS_PF_2DPOINT_F stBasePt;

		public IMVS_PF_2DPOINT_F stOperatePt;

		public float fBaseScaleX;

		public float fBaseScaleY;

		public float fRunScaleX;

		public float fRunScaleY;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_RECT_INFO : IGrapData
	{
		public float fWidth;

		public float fHeight;

		public float fAngle;

		public IMVS_PF_2DPOINT_F stCentPt;

		public IMVS_MODU_GRAP_DATA_TYPE GrapType => IMVS_MODU_GRAP_DATA_TYPE.IMVS_GRAP_TYPE_RECT;
	}

	[Serializable]
	public struct IMVS_PF_RECTFIND_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iDetectStatu;

		public IMVS_PF_RECT_INFO stRect;

		public IMVS_PF_OUTLINE_PT stOutlinePt;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_PEAK_INFO
	{
		public float fPeakScore;

		public int iPeakPloraty;

		public float fPeakDist;

		public int iPeakStatu;

		public IMVS_PF_2DPOINT_F stPeakPt;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_PEAKEDGE_INFO
	{
		public int iEdgeStatu;

		public float fEdgeScore;

		public int iEdgePloraty;

		public float fEdgePos;

		public IMVS_PF_2DPOINT_F stEdgePt;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_PEAKFIND_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_PEAK_INFO stPeakInfo;

		public IMVS_PF_REGION stDetectRegion;

		public int iEdgeNum;

		internal IntPtr pstEdgeInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_PEAKEDGE_INFO[] pstEdgeInfo
		{
			get
			{
				_ = new IMVS_PF_PEAKEDGE_INFO[iEdgeNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_PEAKEDGE_INFO>(pstEdgeInfoPtr, iEdgeNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			dataList.Add(stPeakInfo.stPeakPt);
			if (pstEdgeInfo != null)
			{
				IMVS_PF_PEAKEDGE_INFO[] array = pstEdgeInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_PEAKEDGE_INFO iMVS_PF_PEAKEDGE_INFO = array[i];
					dataList.Add(iMVS_PF_PEAKEDGE_INFO.stEdgePt);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CALIPERCORNER_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fCornerAngle;

		public IMVS_PF_2DPOINT_F stCornerPt;

		public IMVS_PF_LINE_INFO stCalipLine0;

		public IMVS_PF_LINE_INFO stCalipLine1;

		public IMVS_PF_OUTLINE_PT stOutLine0;

		public IMVS_PF_OUTLINE_PT stOutLine1;

		public IMVS_PF_REGION stDetectRegion1;

		public IMVS_PF_REGION stDetectRegion2;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_PAIRLINE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iDetectStatu;

		public float fLineWidth;

		public IMVS_PF_LINE_INFO stCalipLine0;

		public IMVS_PF_LINE_INFO stCalipLine1;

		public IMVS_PF_LINE_INFO stMidLine;

		public IMVS_PF_OUTLINE_PT stOutLine0;

		public IMVS_PF_OUTLINE_PT stOutLine1;

		public IMVS_PF_OUTLINE_PT stMidOutLine;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_L2CMEASURE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fAngle;

		public float fDist;

		public float fRadius;

		public IMVS_PF_2DPOINT_F stCentPt;

		public IMVS_PF_2DPOINT_F stMeasuStartPt;

		public IMVS_PF_2DPOINT_F stMeasuEndPt;

		public IMVS_PF_2DPOINT_F stIntersecPt1;

		public IMVS_PF_2DPOINT_F stIntersecPt2;

		public IMVS_PF_2DPOINT_F stFootPt;

		public int nCaliperBox1Num;

		internal IntPtr pstDetectRegion1Ptr;

		public int nCaliperBox2Num;

		internal IntPtr pstDetectRegion2Ptr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_REGION[] pstDetectRegion1
		{
			get
			{
				_ = new IMVS_PF_REGION[nCaliperBox1Num];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_REGION>(pstDetectRegion1Ptr, nCaliperBox1Num);
			}
		}

		public IMVS_PF_REGION[] pstDetectRegion2
		{
			get
			{
				_ = new IMVS_PF_REGION[nCaliperBox2Num];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_REGION>(pstDetectRegion2Ptr, nCaliperBox2Num);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_C2CMEASURE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fAngle;

		public float fDist;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strPosRela;

		public float fRadius1;

		public float fRadius2;

		public IMVS_PF_2DPOINT_F stCentPt1;

		public IMVS_PF_2DPOINT_F stCentPt2;

		public IMVS_PF_2DPOINT_F stIntersecPt1;

		public IMVS_PF_2DPOINT_F stIntersecPt2;

		public int nCaliperBox1Num;

		internal IntPtr pstDetectRegion1Ptr;

		public int nCaliperBox2Num;

		internal IntPtr pstDetectRegion2Ptr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_REGION[] pstDetectRegion1
		{
			get
			{
				_ = new IMVS_PF_REGION[nCaliperBox1Num];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_REGION>(pstDetectRegion1Ptr, nCaliperBox1Num);
			}
		}

		public IMVS_PF_REGION[] pstDetectRegion2
		{
			get
			{
				_ = new IMVS_PF_REGION[nCaliperBox2Num];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_REGION>(pstDetectRegion2Ptr, nCaliperBox2Num);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_P2CMEASURE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fAngle;

		public float fCenterDist;

		public float fNearestDist;

		public float fFarDist;

		public float fRadius;

		public IMVS_PF_2DPOINT_F stCentPt;

		public IMVS_PF_2DPOINT_F stMeasuPt;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_P2LMEASURE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fVertDist;

		public float fNearestDist;

		public float fFarDist;

		public float fAngle;

		public IMVS_PF_2DPOINT_F stBasePt;

		public IMVS_PF_2DPOINT_F stMeasuPt;

		public IMVS_PF_2DPOINT_F stStartPt;

		public IMVS_PF_2DPOINT_F stEndPt;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_L2LMEASURE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fDist;

		public float fAbsDist;

		public float fAngle;

		public IMVS_PF_2DPOINT_F stIntersecPt;

		public IMVS_PF_2DPOINT_F stStartPt1;

		public IMVS_PF_2DPOINT_F stEndPt1;

		public IMVS_PF_2DPOINT_F stStartPt2;

		public IMVS_PF_2DPOINT_F stEndPt2;

		public IMVS_PF_2DPOINT_F stShowAnglePt1;

		public IMVS_PF_2DPOINT_F stShowAnglePt2;

		public IMVS_PF_2DPOINT_F stShowAnglePt3;

		public IMVS_PF_2DPOINT_F stShowAnglePt4;

		public IMVS_PF_2DPOINT_F stShowAnglePt5;

		public int nCaliperBox1Num;

		internal IntPtr pstDetectRegion1Ptr;

		public int nCaliperBox2Num;

		internal IntPtr pstDetectRegion2Ptr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_REGION[] pstDetectRegion1
		{
			get
			{
				_ = new IMVS_PF_REGION[nCaliperBox1Num];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_REGION>(pstDetectRegion1Ptr, nCaliperBox1Num);
			}
		}

		public IMVS_PF_REGION[] pstDetectRegion2
		{
			get
			{
				_ = new IMVS_PF_REGION[nCaliperBox2Num];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_REGION>(pstDetectRegion2Ptr, nCaliperBox2Num);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_P2PMEASURE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fDist;

		public float fAngle;

		public IMVS_PF_2DPOINT_F stMidPt;

		public IMVS_PF_2DPOINT_F stMeasuPt1;

		public IMVS_PF_2DPOINT_F stMeasuPt2;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_FIT_RES_INFO
	{
		public int iMatchPt;

		public float fFitDist;

		public IMVS_PF_2DPOINT_F stFitPt;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_CIRCLEFIT_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iMatchNum;

		public int iFitStatus;

		public float fFitError;

		public float fRadius;

		public IMVS_PF_2DPOINT_F stCentPt;

		public int iFitPtNum;

		internal IntPtr pstCirfitResInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_FIT_RES_INFO[] pstCirfitResInfo
		{
			get
			{
				_ = new IMVS_PF_FIT_RES_INFO[iFitPtNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_FIT_RES_INFO>(pstCirfitResInfoPtr, iFitPtNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstCirfitResInfo != null)
			{
				IMVS_PF_FIT_RES_INFO[] array = pstCirfitResInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_FIT_RES_INFO iMVS_PF_FIT_RES_INFO = array[i];
					dataList.Add(iMVS_PF_FIT_RES_INFO.stFitPt);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_LINEFIT_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iMatchNum;

		public int iFitStatus;

		public float fFitError;

		public IMVS_PF_LINE_INFO stOutLine;

		public int iFitPtNum;

		internal IntPtr pstLinefitResInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_FIT_RES_INFO[] pstLinefitResInfo
		{
			get
			{
				_ = new IMVS_PF_FIT_RES_INFO[iFitPtNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_FIT_RES_INFO>(pstLinefitResInfoPtr, iFitPtNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstLinefitResInfo != null)
			{
				IMVS_PF_FIT_RES_INFO[] array = pstLinefitResInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_FIT_RES_INFO iMVS_PF_FIT_RES_INFO = array[i];
					dataList.Add(iMVS_PF_FIT_RES_INFO.stFitPt);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_INTENSITYMEASURE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iMinVal;

		public int iMaxVal;

		public float fAveVal;

		public float fStdDevia;

		public float fHistContrast;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public int[] iHist;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_PIXELCOUNT_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iPixelNum;

		public float fRatio;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_HIST_INFO
	{
		public int iPixelNum;

		public int iMinVal;

		public int iMaxVal;

		public int iMidVal;

		public int iPeakVal;

		public float fMeanVal;

		public float fStdDev;

		public float fHistContrast;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public int[] iHist;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public int[] iCumHist;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_HISTTOOL_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_HIST_INFO stHistInfo;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_GEOMETRYCREATE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_2DPOINT_F stOutPt;

		public IMVS_PF_LINE_INFO stOutLine;

		public float fRadius;

		public IMVS_PF_2DPOINT_F stCirPt;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strModuResult;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_2DCR_RES_INFO
	{
		public int iCodeStatu;

		public float fPPM;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strCodeInfo;

		public int iEstVersion;

		public int iCodeType;

		public int iColorFlag;

		public int iNerrors;

		public int iNumtemp;

		public float fCodePosAngle;

		public IMVS_PF_RECT_INFO stRect;

		public IMVS_PF_2DPOINT_I stCodePos0;

		public IMVS_PF_2DPOINT_I stCodePos1;

		public IMVS_PF_2DPOINT_I stCodePos2;

		public IMVS_PF_2DPOINT_I stCodePos3;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_2DBCR_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_REGION stDetectRegion;

		public int iCodeNum;

		internal IntPtr pst2DCRInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_2DCR_RES_INFO[] pst2DCRInfo
		{
			get
			{
				_ = new IMVS_PF_2DCR_RES_INFO[iCodeNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_2DCR_RES_INFO>(pst2DCRInfoPtr, iCodeNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pst2DCRInfo != null)
			{
				IMVS_PF_2DCR_RES_INFO[] array = pst2DCRInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_2DCR_RES_INFO iMVS_PF_2DCR_RES_INFO = array[i];
					dataList.Add(iMVS_PF_2DCR_RES_INFO.stRect);
					dataList.Add(iMVS_PF_2DCR_RES_INFO.stCodePos0);
					dataList.Add(iMVS_PF_2DCR_RES_INFO.stCodePos1);
					dataList.Add(iMVS_PF_2DCR_RES_INFO.stCodePos2);
					dataList.Add(iMVS_PF_2DCR_RES_INFO.stCodePos3);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_BCR_RES_INFO
	{
		public int iCodeStatu;

		public int iCodeType;

		public float fCodeAngle;

		public float fPPM;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strCodeInfo;

		public IMVS_PF_RECT_INFO stRectInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_BCR_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_REGION stDetectRegion;

		public int iCodeNum;

		internal IntPtr pstBCRInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_BCR_RES_INFO[] pstBCRInfo
		{
			get
			{
				_ = new IMVS_PF_BCR_RES_INFO[iCodeNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_BCR_RES_INFO>(pstBCRInfoPtr, iCodeNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstBCRInfo != null)
			{
				IMVS_PF_BCR_RES_INFO[] array = pstBCRInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_BCR_RES_INFO iMVS_PF_BCR_RES_INFO = array[i];
					dataList.Add(iMVS_PF_BCR_RES_INFO.stRectInfo);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_RECT_INFO_I : IGrapData
	{
		public int iWidth;

		public int iHeight;

		public float fAngle;

		public IMVS_PF_2DPOINT_I stCentPt;

		public IMVS_MODU_GRAP_DATA_TYPE GrapType => IMVS_MODU_GRAP_DATA_TYPE.IMVS_GRAP_TYPE_RECT_I;
	}

	[Serializable]
	public struct IMVS_PF_RECT_INFO_F : IGrapData
	{
		public float fWidth;

		public float fHeight;

		public float fAngle;

		public IMVS_PF_2DPOINT_F stCentPt;

		public IMVS_MODU_GRAP_DATA_TYPE GrapType => IMVS_MODU_GRAP_DATA_TYPE.IMVS_GRAP_TYPE_RECT_F;
	}

	[Serializable]
	public struct IMVS_PF_CHARRECON_RES_INFO
	{
		public float fCharScore;

		public float fConfidence;

		public float fCharBoxSkew;

		public float fChar0Score;

		public float fChar1Score;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2)]
		public string chChar0;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2)]
		public string chChar1;

		public IMVS_PF_RECT_INFO_F stCharRect;
	}

	[Serializable]
	public struct IMVS_PF_OCR_RES_INFO
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strTextInfo;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strSecondTextInfo;

		public IMVS_PF_REGION stDetectRegion;

		public int iCharNum;

		internal IntPtr pstCharResInfoPtr;

		public IMVS_PF_CHARRECON_RES_INFO[] pstCharResInfo
		{
			get
			{
				_ = new IMVS_PF_CHARRECON_RES_INFO[iCharNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CHARRECON_RES_INFO>(pstCharResInfoPtr, iCharNum);
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_OCR_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iRecogResultNum;

		internal IntPtr pstOCRResInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_OCR_RES_INFO[] pstOCRResInfo
		{
			get
			{
				_ = new IMVS_PF_OCR_RES_INFO[iRecogResultNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_OCR_RES_INFO>(pstOCRResInfoPtr, iRecogResultNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (pstOCRResInfo != null)
			{
				IMVS_PF_OCR_RES_INFO[] array = pstOCRResInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_OCR_RES_INFO iMVS_PF_OCR_RES_INFO = array[i];
					dataList.Add(iMVS_PF_OCR_RES_INFO.stDetectRegion);
					if (iMVS_PF_OCR_RES_INFO.pstCharResInfo != null)
					{
						IMVS_PF_CHARRECON_RES_INFO[] pstCharResInfo = iMVS_PF_OCR_RES_INFO.pstCharResInfo;
						for (int j = 0; j < pstCharResInfo.Length; j++)
						{
							IMVS_PF_CHARRECON_RES_INFO iMVS_PF_CHARRECON_RES_INFO = pstCharResInfo[j];
							dataList.Add(iMVS_PF_CHARRECON_RES_INFO.stCharRect);
						}
					}
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_VERICODE_RES_INFO
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strCodeInfo;

		public IMVS_PF_RECT_INFO_F stVeriCodeRect;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_VERICODE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_REGION stDetectRegion;

		public int iCodeNum;

		internal IntPtr pstVeriCodeResPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_VERICODE_RES_INFO[] pstVeriCodeRes
		{
			get
			{
				_ = new IMVS_PF_VERICODE_RES_INFO[iCodeNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_VERICODE_RES_INFO>(pstVeriCodeResPtr, iCodeNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstVeriCodeRes != null)
			{
				IMVS_PF_VERICODE_RES_INFO[] array = pstVeriCodeRes;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_VERICODE_RES_INFO iMVS_PF_VERICODE_RES_INFO = array[i];
					dataList.Add(iMVS_PF_VERICODE_RES_INFO.stVeriCodeRect);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CALIBBOARDCALIB_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iCalibStatus;

		public float fCalibErr;

		public float fPixAccuracy;

		public IMVS_PF_2DPOINT_F stCalibOriPt;

		public IMVS_PF_2DPOINT_F stCalibOriVecXPt;

		public IMVS_PF_2DPOINT_F stCalibOriVecYPt;

		public float fPanX;

		public float fPanY;

		public float fRota;

		public float fScale;

		public float fObliq;

		public float fWHRatio;

		public int iCalibPtNum;

		internal IntPtr pstCalibPtPtr;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_2DPOINT_F[] pstCalibPt
		{
			get
			{
				_ = new IMVS_PF_2DPOINT_F[iCalibPtNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_2DPOINT_F>(pstCalibPtPtr, iCalibPtNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstCalibPt != null)
			{
				IMVS_PF_2DPOINT_F[] array = pstCalibPt;
				foreach (IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F in array)
				{
					dataList.Add(iMVS_PF_2DPOINT_F);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_ALIGNCALIB_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iCalibStatus;

		public float fTransErr;

		public float fRotatErr;

		public float fPixAccuracy;

		public float fPanX;

		public float fPanY;

		public float fRota;

		public float fScale;

		public float fObliq;

		public float fWHRatio;

		public int iCalibIndex;

		public int iCalibTotalNum;

		internal IntPtr pstImagePtPtr;

		internal IntPtr pstWorldPtPtr;

		public IMVS_PF_2DPOINT_F stRotCenterImgPt;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_2DPOINT_F[] pstImagePt
		{
			get
			{
				_ = new IMVS_PF_2DPOINT_F[iCalibTotalNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_2DPOINT_F>(pstImagePtPtr, iCalibTotalNum);
			}
		}

		public IMVS_PF_2DPOINT_F[] pstWorldPt
		{
			get
			{
				_ = new IMVS_PF_2DPOINT_F[iCalibTotalNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_2DPOINT_F>(pstWorldPtPtr, iCalibTotalNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstImagePt != null)
			{
				IMVS_PF_2DPOINT_F[] array = pstImagePt;
				foreach (IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F in array)
				{
					dataList.Add(iMVS_PF_2DPOINT_F);
				}
			}
			if (pstWorldPt != null)
			{
				IMVS_PF_2DPOINT_F[] array = pstWorldPt;
				foreach (IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F2 in array)
				{
					dataList.Add(iMVS_PF_2DPOINT_F2);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CALIB_WORLD_INFO
	{
		public float fWorldAngle;

		public IMVS_PF_2DPOINT_F stOutWorldPt;
	}

	[Serializable]
	public struct IMVS_PF_CALIBTRANSFORM_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fSinPixAccuracy;

		public float fPanX;

		public float fPanY;

		public float fRota;

		public float fScale;

		public float fObliq;

		public float fWHRatio;

		public int iTransformNum;

		internal IntPtr pstOutWorldInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_CALIB_WORLD_INFO[] pstOutWorldInfo
		{
			get
			{
				_ = new IMVS_PF_CALIB_WORLD_INFO[iTransformNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CALIB_WORLD_INFO>(pstOutWorldInfoPtr, iTransformNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (pstOutWorldInfo != null)
			{
				IMVS_PF_CALIB_WORLD_INFO[] array = pstOutWorldInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_CALIB_WORLD_INFO iMVS_PF_CALIB_WORLD_INFO = array[i];
					dataList.Add(iMVS_PF_CALIB_WORLD_INFO.stOutWorldPt);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_SCALETRANSFORM_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fPixAccuracy;

		public float fTransformRes;

		public float fPixDist;

		public float fPanX;

		public float fPanY;

		public float fRota;

		public float fScale;

		public float fObliq;

		public float fWHRatio;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IMAGECORRECT_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stCorrectImg;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IMAGEMORPH_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stMorphOutImg;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_BINARY_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stBinOutImg;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IMAGEFILTER_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stFilterOutImg;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IMAGEENHANCE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stEnhanceOutImg;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IMAGEMATH_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stMathOutImg;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IMAGESHARPNESS_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fSharpness;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IMAGEFIXTURE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stFixOutImg;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_SHADECORRECT_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stShadeImg;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_AFFINETRANSFORM_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stAffineImg;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_POLARREGION : IGrapData
	{
		public float fInnerRadius;

		public float fOuterRadius;

		public float fAngleSpan;

		public float fStartAngle;

		public IMVS_PF_2DPOINT_F stCenterPt;

		public IMVS_MODU_GRAP_DATA_TYPE GrapType => IMVS_MODU_GRAP_DATA_TYPE.IMVS_GRAP_TYPE_CIRCLE;
	}

	[Serializable]
	public struct IMVS_PF_POLARUNWARP_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stPolarImg;

		public IMVS_PF_POLARREGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_COLOREXTRACT_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stExtractImg;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CHANNEL_INFO
	{
		public int iMin;

		public int iMax;

		public float fAve;

		public float fStdDev;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public int[] iHist;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_COLORMEASURE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_CHANNEL_INFO stChannel1;

		public IMVS_PF_CHANNEL_INFO stChannel2;

		public IMVS_PF_CHANNEL_INFO stChannel3;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_COLORTRANSFORM_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stColorTransOutImg;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IF_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iIfRes;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strIfRes;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_BRANCH_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iTransMark;

		public int iOutputForEnd;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strBranchMatch;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_AND_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iBoolAndRes;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strBoolAndRes;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_FORMAT_MODU_INFO : IModuData
	{
		public int iStatus;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strFormatOut;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CALCULATOR_MODU_INFO : IModuData
	{
		public int iStatus;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strCalculateOut;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_STRINGCOMPARE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iIndex;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strStringMatch;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_OUTPUT_STRING_VALUE
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PF_OUTPUT_RESULT_INFO
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string strParamName;

		public int nParamType;

		public int nValueNum;

		internal IntPtr pIntValuePtr;

		internal IntPtr pFloatValuePtr;

		internal IntPtr pstStringValuePtr;

		public int[] pIntValue
		{
			get
			{
				int[] result = new int[nValueNum];
				if (1 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<int>(pIntValuePtr, nValueNum);
				}
				return result;
			}
		}

		public float[] pFloatValue
		{
			get
			{
				float[] result = new float[nValueNum];
				if (2 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<float>(pFloatValuePtr, nValueNum);
				}
				return result;
			}
		}

		public IMVS_PF_OUTPUT_STRING_VALUE[] pstStringValue
		{
			get
			{
				IMVS_PF_OUTPUT_STRING_VALUE[] result = new IMVS_PF_OUTPUT_STRING_VALUE[nValueNum];
				if (3 == nParamType)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_OUTPUT_STRING_VALUE>(pstStringValuePtr, nValueNum);
				}
				return result;
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_SHELL_MODU_INFO : IModuData
	{
		public int iModuStatu;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strResInfo;

		public int nResultNum;

		internal IntPtr pstOutResInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_OUTPUT_RESULT_INFO[] pstOutResInfo
		{
			get
			{
				IMVS_PF_OUTPUT_RESULT_INFO[] result = new IMVS_PF_OUTPUT_RESULT_INFO[nResultNum];
				if (IntPtr.Zero != pstOutResInfoPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_OUTPUT_RESULT_INFO>(pstOutResInfoPtr, nResultNum);
				}
				return result;
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_POINTSET_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iPtNum;

		internal IntPtr pPointSetPt;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_2DPOINT_F[] pstPointSetPt
		{
			get
			{
				_ = new IMVS_PF_2DPOINT_F[iPtNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_2DPOINT_F>(pPointSetPt, iPtNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (pstPointSetPt != null)
			{
				IMVS_PF_2DPOINT_F[] array = pstPointSetPt;
				foreach (IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F in array)
				{
					dataList.Add(iMVS_PF_2DPOINT_F);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_BRANCHSTRINGCPM_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iOutputForEnd;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strBranchMatch;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strStringMatch;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_FRAMEMEAN_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iImgNum;

		public IMVS_PF_IMAGE_INFO stFrameMeanImg;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IMAGECOMBINEPROCESS_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stOutputImg;

		public IMVS_PF_IMAGE_INFO stMidImg;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_MARK_DEFECT_INFO
	{
		public int iMarkStatu;

		public IMVS_PF_REGION stMarkBox;
	}

	[Serializable]
	public struct IMVS_PF_MARKINSP_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iMatchStatus;

		public int iMarkBoxNum;

		internal IntPtr pstMarkDefectInfoPtr;

		public IMVS_PF_REGION stDetectRegion;

		public int iDefectNum;

		internal IntPtr pDefectBox;

		public IMVS_PF_IMAGE_INFO stDefBinaryImg;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_MARK_DEFECT_INFO[] pstMarkDefectInfo
		{
			get
			{
				_ = new IMVS_PF_MARK_DEFECT_INFO[iMarkBoxNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_MARK_DEFECT_INFO>(pstMarkDefectInfoPtr, iMarkBoxNum);
			}
		}

		public IMVS_PF_REGION[] pstDefectBox
		{
			get
			{
				_ = new IMVS_PF_REGION[iDefectNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_REGION>(pDefectBox, iDefectNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstMarkDefectInfo != null)
			{
				IMVS_PF_MARK_DEFECT_INFO[] array = pstMarkDefectInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_MARK_DEFECT_INFO iMVS_PF_MARK_DEFECT_INFO = array[i];
					dataList.Add(iMVS_PF_MARK_DEFECT_INFO.stMarkBox);
				}
			}
			if (pstDefectBox != null)
			{
				IMVS_PF_REGION[] array2 = pstDefectBox;
				foreach (IMVS_PF_REGION iMVS_PF_REGION in array2)
				{
					dataList.Add(iMVS_PF_REGION);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_REGIONCOPY_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stOutputImg;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IMAGECALIB_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iCalibStatu;

		public float fCalibError;

		public IMVS_PF_IMAGE_INFO stOutputImg;

		public int iCalibNum;

		internal IntPtr pCalibPoint;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_2DPOINT_F[] pstCalibPoint
		{
			get
			{
				_ = new IMVS_PF_2DPOINT_F[iCalibNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_2DPOINT_F>(pCalibPoint, iCalibNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (pstCalibPoint != null)
			{
				IMVS_PF_2DPOINT_F[] array = pstCalibPoint;
				foreach (IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F in array)
				{
					dataList.Add(iMVS_PF_2DPOINT_F);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IMAGENORMLIZE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stOutputImg;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_TIMESTATISTIC_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fTimeConsume;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_SAVETEXT_MODU_INFO : IModuData
	{
		public int iModuStatu;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strSavePath;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strFileName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_READDATAS_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int nResultNum;

		internal IntPtr pstOutResInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_OUTPUT_RESULT_INFO[] pstOutResInfo
		{
			get
			{
				IMVS_PF_OUTPUT_RESULT_INFO[] result = new IMVS_PF_OUTPUT_RESULT_INFO[nResultNum];
				if (IntPtr.Zero != pstOutResInfoPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_OUTPUT_RESULT_INFO>(pstOutResInfoPtr, nResultNum);
				}
				return result;
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_SENDDATAS_MODU_INFO : IModuData
	{
		public int iModuStatu;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strSendDatas;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CAMERAMAP_MODU_INFO : IModuData
	{
		public float fScaleX;

		public float fScaleY;

		public int iCalibStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_SINGLEPOINTALIGN_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fDeltaX;

		public float fDeltaY;

		public float fDeltaTheta;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_MULTIPOINTALIGN_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fDeltaX;

		public float fDeltaY;

		public float fDeltaTheta;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_LINEALIGN_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fDeltaX;

		public float fDeltaY;

		public float fDeltaTheta;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_OCRDLDETECT_REGION
	{
		public int iOptimalCharNum;

		public float fOptimalTextConf;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strOptimalText;

		public int iRegionStatus;

		public IMVS_PF_REGION stDetectRegion;
	}

	[Serializable]
	public struct IMVS_PF_OCRDL_RESULT_INFO
	{
		public int iCharNum;

		public float fTextConf;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strChConfidence;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strRoiSeq;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strFontInfo;
	}

	[Serializable]
	public struct IMVS_PF_OCRDL_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iOcrDLResNum;

		public int iDetectNum;

		internal IntPtr pstOcrDLResInfoPtr;

		internal IntPtr pstDetectRegionPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_OCRDL_RESULT_INFO[] pstOcrDLResInfo
		{
			get
			{
				_ = new IMVS_PF_OCRDL_RESULT_INFO[iOcrDLResNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_OCRDL_RESULT_INFO>(pstOcrDLResInfoPtr, iOcrDLResNum);
			}
		}

		public IMVS_PF_OCRDLDETECT_REGION[] pstDetectRegion
		{
			get
			{
				_ = new IMVS_PF_OCRDLDETECT_REGION[iDetectNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_OCRDLDETECT_REGION>(pstDetectRegionPtr, iDetectNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (pstDetectRegion != null)
			{
				IMVS_PF_OCRDLDETECT_REGION[] array = pstDetectRegion;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_OCRDLDETECT_REGION iMVS_PF_OCRDLDETECT_REGION = array[i];
					dataList.Add(iMVS_PF_OCRDLDETECT_REGION.stDetectRegion);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CNNFLAW_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iGrayValue;

		public int iMinScore;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public int[] iProbHist;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strClassName;

		public IMVS_PF_IMAGE_INFO stScoreImg;

		public IMVS_PF_IMAGE_INFO stClassImg;

		public int iFlawImgNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public IMVS_PF_IMAGE_INFO[] stFlawScoreImg;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CHARTARGET_INFO
	{
		public float fTarConfidence;

		public int iTarStatus;

		public IMVS_PF_RECT_INFO_F stTargetRect;
	}

	[Serializable]
	public struct IMVS_PF_CNNCHARDETECT_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iTargetNum;

		internal IntPtr pstTargetInfoPtr;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_CHARTARGET_INFO[] pstTargetInfo
		{
			get
			{
				_ = new IMVS_PF_CHARTARGET_INFO[iTargetNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CHARTARGET_INFO>(pstTargetInfoPtr, iTargetNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstTargetInfo != null)
			{
				IMVS_PF_CHARTARGET_INFO[] array = pstTargetInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_CHARTARGET_INFO iMVS_PF_CHARTARGET_INFO = array[i];
					dataList.Add(iMVS_PF_CHARTARGET_INFO.stTargetRect);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CLASS_INFO
	{
		public int iCateLabels;

		public float fProbability;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strClassName;
	}

	[Serializable]
	public struct IMVS_PF_CNNCLASSIFY_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iClassNum;

		public float fConfidence;

		internal IntPtr pstClassInfoPtr;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_CLASS_INFO[] pstClassInfo
		{
			get
			{
				_ = new IMVS_PF_CLASS_INFO[iClassNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CLASS_INFO>(pstClassInfoPtr, iClassNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_TARGET_INFO
	{
		public int iTarCategory;

		public float fTarConfidence;

		public int iTarStatus;

		public float fObjRadius;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strClassName;

		public IMVS_PF_RECT_INFO_F stTargetRect;
	}

	[Serializable]
	public struct IMVS_PF_CNNDETECT_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iTargetNum;

		internal IntPtr pstTargetInfoPtr;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_TARGET_INFO[] pstTargetInfo
		{
			get
			{
				_ = new IMVS_PF_TARGET_INFO[iTargetNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_TARGET_INFO>(pstTargetInfoPtr, iTargetNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstTargetInfo != null)
			{
				IMVS_PF_TARGET_INFO[] array = pstTargetInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_TARGET_INFO iMVS_PF_TARGET_INFO = array[i];
					dataList.Add(iMVS_PF_TARGET_INFO.stTargetRect);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_SINGLECHARTARGET_INFO
	{
		public float fTarConfidence;

		public int iTarStatus;

		public int iMarkStatus;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strSingleCharInfo;

		public IMVS_PF_RECT_INFO_F stTargetRect;

		public IMVS_PF_RECT_INFO_F stTextBox;
	}

	[Serializable]
	public struct IMVS_PF_CHARACTER_INFO
	{
		public int iCharNum;

		public float fTextConf;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strRoiSeq;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strText;
	}

	[Serializable]
	public struct IMVS_PF_CNNSINGLECHARDETECT_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iTargetNum;

		public int iCharInfoNum;

		internal IntPtr pstTargetInfoPtr;

		internal IntPtr pstCharInfoPtr;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_SINGLECHARTARGET_INFO[] pstTargetInfo
		{
			get
			{
				_ = new IMVS_PF_SINGLECHARTARGET_INFO[iTargetNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_SINGLECHARTARGET_INFO>(pstTargetInfoPtr, iTargetNum);
			}
		}

		public IMVS_PF_CHARACTER_INFO[] pstCharInfo
		{
			get
			{
				_ = new IMVS_PF_CHARACTER_INFO[iCharInfoNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CHARACTER_INFO>(pstCharInfoPtr, iCharInfoNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstTargetInfo != null)
			{
				IMVS_PF_SINGLECHARTARGET_INFO[] array = pstTargetInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_SINGLECHARTARGET_INFO iMVS_PF_SINGLECHARTARGET_INFO = array[i];
					dataList.Add(iMVS_PF_SINGLECHARTARGET_INFO.stTargetRect);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CNNTRAINTOOL_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iTrainProgress;

		public float fTrainErr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_FLAWRECT_INFO
	{
		public int iCaliperStart;

		public int iCaliperEnd;

		public int iDefectType;

		public float fDefectSize;

		public float fDefectArea;

		public IMVS_PF_RECT_INFO_F stFlawRect;
	}

	[Serializable]
	public struct IMVS_PF_EDGEPOINT_INFO
	{
		public int iEdgePtStatu;

		public IMVS_PF_2DPOINT_F stEdgePoint;
	}

	[Serializable]
	public struct IMVS_PF_CALIPPOINT_INFO
	{
		public int iCalipPtStatu;

		public IMVS_PF_2DPOINT_F stCalipPoint;
	}

	[Serializable]
	public struct IMVS_PF_DEFECT_COMPRE_INFO
	{
		public float fMinWidth;

		public float fMaxWidth;

		public float fAverageWidth;

		public float fApproximateArea;
	}

	[Serializable]
	public struct IMVS_PF_CIRCLEEDGEINSP_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iFlawNum;

		public int iEdgePointNum;

		public int iCalipIdeaPointNum;

		public float fStandardRadius;

		public IMVS_PF_2DPOINT_F stStandardCirPt;

		internal IntPtr pFlawRectInfo;

		internal IntPtr pEdgePtInfo;

		internal IntPtr pCalipPtInfo;

		public IMVS_PF_ANNULUS_CIRCLE_INFO stAnnulusCirInfo;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_FLAWRECT_INFO[] pstFlawRectInfo
		{
			get
			{
				_ = new IMVS_PF_FLAWRECT_INFO[iFlawNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_FLAWRECT_INFO>(pFlawRectInfo, iFlawNum);
			}
		}

		public IMVS_PF_EDGEPOINT_INFO[] pstEdgePtInfo
		{
			get
			{
				_ = new IMVS_PF_EDGEPOINT_INFO[iEdgePointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEPOINT_INFO>(pEdgePtInfo, iEdgePointNum);
			}
		}

		public IMVS_PF_CALIPPOINT_INFO[] pstCalipPtInfo
		{
			get
			{
				_ = new IMVS_PF_CALIPPOINT_INFO[iCalipIdeaPointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CALIPPOINT_INFO>(pCalipPtInfo, iCalipIdeaPointNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstFlawRectInfo != null)
			{
				IMVS_PF_FLAWRECT_INFO[] array = pstFlawRectInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_FLAWRECT_INFO iMVS_PF_FLAWRECT_INFO = array[i];
					dataList.Add(iMVS_PF_FLAWRECT_INFO.stFlawRect);
				}
			}
			if (pstEdgePtInfo != null)
			{
				IMVS_PF_EDGEPOINT_INFO[] array2 = pstEdgePtInfo;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_EDGEPOINT_INFO iMVS_PF_EDGEPOINT_INFO = array2[i];
					dataList.Add(iMVS_PF_EDGEPOINT_INFO.stEdgePoint);
				}
			}
			if (pstCalipPtInfo != null)
			{
				IMVS_PF_CALIPPOINT_INFO[] array3 = pstCalipPtInfo;
				for (int i = 0; i < array3.Length; i++)
				{
					IMVS_PF_CALIPPOINT_INFO iMVS_PF_CALIPPOINT_INFO = array3[i];
					dataList.Add(iMVS_PF_CALIPPOINT_INFO.stCalipPoint);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_LINEEDGEINSP_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iFlawNum;

		public int iEdgePointNum;

		public int iCalipIdeaPointNum;

		internal IntPtr pFlawRectInfo;

		internal IntPtr pEdgePtInfo;

		internal IntPtr pCalipPtInfo;

		public IMVS_PF_LINE_INFO stStandardLine;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_FLAWRECT_INFO[] pstFlawRectInfo
		{
			get
			{
				_ = new IMVS_PF_FLAWRECT_INFO[iFlawNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_FLAWRECT_INFO>(pFlawRectInfo, iFlawNum);
			}
		}

		public IMVS_PF_EDGEPOINT_INFO[] pstEdgePtInfo
		{
			get
			{
				_ = new IMVS_PF_EDGEPOINT_INFO[iEdgePointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEPOINT_INFO>(pEdgePtInfo, iEdgePointNum);
			}
		}

		public IMVS_PF_CALIPPOINT_INFO[] pstCalipPtInfo
		{
			get
			{
				_ = new IMVS_PF_CALIPPOINT_INFO[iCalipIdeaPointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CALIPPOINT_INFO>(pCalipPtInfo, iCalipIdeaPointNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstFlawRectInfo != null)
			{
				IMVS_PF_FLAWRECT_INFO[] array = pstFlawRectInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_FLAWRECT_INFO iMVS_PF_FLAWRECT_INFO = array[i];
					dataList.Add(iMVS_PF_FLAWRECT_INFO.stFlawRect);
				}
			}
			if (pstEdgePtInfo != null)
			{
				IMVS_PF_EDGEPOINT_INFO[] array2 = pstEdgePtInfo;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_EDGEPOINT_INFO iMVS_PF_EDGEPOINT_INFO = array2[i];
					dataList.Add(iMVS_PF_EDGEPOINT_INFO.stEdgePoint);
				}
			}
			if (pstCalipPtInfo != null)
			{
				IMVS_PF_CALIPPOINT_INFO[] array3 = pstCalipPtInfo;
				for (int i = 0; i < array3.Length; i++)
				{
					IMVS_PF_CALIPPOINT_INFO iMVS_PF_CALIPPOINT_INFO = array3[i];
					dataList.Add(iMVS_PF_CALIPPOINT_INFO.stCalipPoint);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CIRCLEEDGEPAIRINSP_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iFlawNum;

		public int iEdge0PointNum;

		public int iEdge1PointNum;

		public int iCalipIdeaPointNum;

		public float fStandardRadius0;

		public float fStandardRadius1;

		public IMVS_PF_2DPOINT_F stStandardCirPt0;

		public IMVS_PF_2DPOINT_F stStandardCirPt1;

		internal IntPtr pFlawRectInfo;

		internal IntPtr pEdgePt0Info;

		internal IntPtr pEdgePt1Info;

		internal IntPtr pCalipPtInfo;

		public IMVS_PF_ANNULUS_CIRCLE_INFO stAnnulusCirInfo;

		public IMVS_PF_REGION stDetectRegion;

		public IMVS_PF_DEFECT_COMPRE_INFO stDefectCompreInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_FLAWRECT_INFO[] pstFlawRectInfo
		{
			get
			{
				_ = new IMVS_PF_FLAWRECT_INFO[iFlawNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_FLAWRECT_INFO>(pFlawRectInfo, iFlawNum);
			}
		}

		public IMVS_PF_EDGEPOINT_INFO[] pstEdgePt0Info
		{
			get
			{
				_ = new IMVS_PF_EDGEPOINT_INFO[iEdge0PointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEPOINT_INFO>(pEdgePt0Info, iEdge0PointNum);
			}
		}

		public IMVS_PF_EDGEPOINT_INFO[] pstEdgePt1Info
		{
			get
			{
				_ = new IMVS_PF_EDGEPOINT_INFO[iEdge1PointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEPOINT_INFO>(pEdgePt1Info, iEdge1PointNum);
			}
		}

		public IMVS_PF_CALIPPOINT_INFO[] pstCalipPtInfo
		{
			get
			{
				_ = new IMVS_PF_CALIPPOINT_INFO[iCalipIdeaPointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CALIPPOINT_INFO>(pCalipPtInfo, iCalipIdeaPointNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstFlawRectInfo != null)
			{
				IMVS_PF_FLAWRECT_INFO[] array = pstFlawRectInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_FLAWRECT_INFO iMVS_PF_FLAWRECT_INFO = array[i];
					dataList.Add(iMVS_PF_FLAWRECT_INFO.stFlawRect);
				}
			}
			if (pstEdgePt0Info != null)
			{
				IMVS_PF_EDGEPOINT_INFO[] array2 = pstEdgePt0Info;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_EDGEPOINT_INFO iMVS_PF_EDGEPOINT_INFO = array2[i];
					dataList.Add(iMVS_PF_EDGEPOINT_INFO.stEdgePoint);
				}
			}
			if (pstEdgePt1Info != null)
			{
				IMVS_PF_EDGEPOINT_INFO[] array2 = pstEdgePt1Info;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_EDGEPOINT_INFO iMVS_PF_EDGEPOINT_INFO2 = array2[i];
					dataList.Add(iMVS_PF_EDGEPOINT_INFO2.stEdgePoint);
				}
			}
			if (pstCalipPtInfo != null)
			{
				IMVS_PF_CALIPPOINT_INFO[] array3 = pstCalipPtInfo;
				for (int i = 0; i < array3.Length; i++)
				{
					IMVS_PF_CALIPPOINT_INFO iMVS_PF_CALIPPOINT_INFO = array3[i];
					dataList.Add(iMVS_PF_CALIPPOINT_INFO.stCalipPoint);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_LINEEDGEPAIRINSP_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iFlawNum;

		public int iEdge0PointNum;

		public int iEdge1PointNum;

		public int iCalipIdeaPointNum;

		internal IntPtr pFlawRectInfo;

		internal IntPtr pEdgePt0Info;

		internal IntPtr pEdgePt1Info;

		internal IntPtr pCalipPtInfo;

		public IMVS_PF_LINE_INFO stStandardLine0;

		public IMVS_PF_LINE_INFO stStandardLine1;

		public IMVS_PF_REGION stDetectRegion;

		public IMVS_PF_DEFECT_COMPRE_INFO stDefectCompreInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_FLAWRECT_INFO[] pstFlawRectInfo
		{
			get
			{
				_ = new IMVS_PF_FLAWRECT_INFO[iFlawNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_FLAWRECT_INFO>(pFlawRectInfo, iFlawNum);
			}
		}

		public IMVS_PF_EDGEPOINT_INFO[] pstEdgePt0Info
		{
			get
			{
				_ = new IMVS_PF_EDGEPOINT_INFO[iEdge0PointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEPOINT_INFO>(pEdgePt0Info, iEdge0PointNum);
			}
		}

		public IMVS_PF_EDGEPOINT_INFO[] pstEdgePt1Info
		{
			get
			{
				_ = new IMVS_PF_EDGEPOINT_INFO[iEdge1PointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEPOINT_INFO>(pEdgePt1Info, iEdge1PointNum);
			}
		}

		public IMVS_PF_CALIPPOINT_INFO[] pstCalipPtInfo
		{
			get
			{
				_ = new IMVS_PF_CALIPPOINT_INFO[iCalipIdeaPointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CALIPPOINT_INFO>(pCalipPtInfo, iCalipIdeaPointNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstFlawRectInfo != null)
			{
				IMVS_PF_FLAWRECT_INFO[] array = pstFlawRectInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_FLAWRECT_INFO iMVS_PF_FLAWRECT_INFO = array[i];
					dataList.Add(iMVS_PF_FLAWRECT_INFO.stFlawRect);
				}
			}
			if (pstEdgePt0Info != null)
			{
				IMVS_PF_EDGEPOINT_INFO[] array2 = pstEdgePt0Info;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_EDGEPOINT_INFO iMVS_PF_EDGEPOINT_INFO = array2[i];
					dataList.Add(iMVS_PF_EDGEPOINT_INFO.stEdgePoint);
				}
			}
			if (pstEdgePt1Info != null)
			{
				IMVS_PF_EDGEPOINT_INFO[] array2 = pstEdgePt1Info;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_EDGEPOINT_INFO iMVS_PF_EDGEPOINT_INFO2 = array2[i];
					dataList.Add(iMVS_PF_EDGEPOINT_INFO2.stEdgePoint);
				}
			}
			if (pstCalipPtInfo != null)
			{
				IMVS_PF_CALIPPOINT_INFO[] array3 = pstCalipPtInfo;
				for (int i = 0; i < array3.Length; i++)
				{
					IMVS_PF_CALIPPOINT_INFO iMVS_PF_CALIPPOINT_INFO = array3[i];
					dataList.Add(iMVS_PF_CALIPPOINT_INFO.stCalipPoint);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_STANDARD_LINEANDCIR_INFO
	{
		public int iCircleNum;

		public int iLineNum;

		internal IntPtr pfStandardCirRadiusInfo;

		internal IntPtr pStandardCirPtInfo;

		internal IntPtr pStandardLineInfo;

		public float[] pfStandardCirRadius
		{
			get
			{
				_ = new float[iCircleNum];
				return ExternalCallHelper.IntPtr2Structures<float>(pfStandardCirRadiusInfo, iCircleNum);
			}
		}

		public IMVS_PF_2DPOINT_F[] pstStandardCirPt
		{
			get
			{
				_ = new IMVS_PF_2DPOINT_F[iCircleNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_2DPOINT_F>(pStandardCirPtInfo, iCircleNum);
			}
		}

		public IMVS_PF_LINE_INFO[] pstStandardLine
		{
			get
			{
				_ = new IMVS_PF_LINE_INFO[iLineNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_LINE_INFO>(pStandardLineInfo, iLineNum);
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_EDGEINSPGROUP_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iFlawNum;

		public int iEdgePointNum;

		public int iCalipIdeaPointNum;

		internal IntPtr pFlawRectInfo;

		internal IntPtr pEdgePtInfo;

		internal IntPtr pCalipPtInfo;

		public IMVS_PF_STANDARD_LINEANDCIR_INFO stStandardLineAndCirInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_FLAWRECT_INFO[] pstFlawRectInfo
		{
			get
			{
				_ = new IMVS_PF_FLAWRECT_INFO[iFlawNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_FLAWRECT_INFO>(pFlawRectInfo, iFlawNum);
			}
		}

		public IMVS_PF_EDGEPOINT_INFO[] pstEdgePtInfo
		{
			get
			{
				_ = new IMVS_PF_EDGEPOINT_INFO[iEdgePointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEPOINT_INFO>(pEdgePtInfo, iEdgePointNum);
			}
		}

		public IMVS_PF_CALIPPOINT_INFO[] pstCalipPtInfo
		{
			get
			{
				_ = new IMVS_PF_CALIPPOINT_INFO[iCalipIdeaPointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CALIPPOINT_INFO>(pCalipPtInfo, iCalipIdeaPointNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (stStandardLineAndCirInfo.pstStandardCirPt != null)
			{
				IMVS_PF_2DPOINT_F[] pstStandardCirPt = stStandardLineAndCirInfo.pstStandardCirPt;
				foreach (IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F in pstStandardCirPt)
				{
					dataList.Add(iMVS_PF_2DPOINT_F);
				}
			}
			if (stStandardLineAndCirInfo.pstStandardLine != null)
			{
				IMVS_PF_LINE_INFO[] pstStandardLine = stStandardLineAndCirInfo.pstStandardLine;
				foreach (IMVS_PF_LINE_INFO iMVS_PF_LINE_INFO in pstStandardLine)
				{
					dataList.Add(iMVS_PF_LINE_INFO);
				}
			}
			if (pstFlawRectInfo != null)
			{
				IMVS_PF_FLAWRECT_INFO[] array = pstFlawRectInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_FLAWRECT_INFO iMVS_PF_FLAWRECT_INFO = array[i];
					dataList.Add(iMVS_PF_FLAWRECT_INFO.stFlawRect);
				}
			}
			if (pstEdgePtInfo != null)
			{
				IMVS_PF_EDGEPOINT_INFO[] array2 = pstEdgePtInfo;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_EDGEPOINT_INFO iMVS_PF_EDGEPOINT_INFO = array2[i];
					dataList.Add(iMVS_PF_EDGEPOINT_INFO.stEdgePoint);
				}
			}
			if (pstCalipPtInfo != null)
			{
				IMVS_PF_CALIPPOINT_INFO[] array3 = pstCalipPtInfo;
				for (int i = 0; i < array3.Length; i++)
				{
					IMVS_PF_CALIPPOINT_INFO iMVS_PF_CALIPPOINT_INFO = array3[i];
					dataList.Add(iMVS_PF_CALIPPOINT_INFO.stCalipPoint);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_EDGEPAIRINSPGROUP_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iFlawNum;

		public int iEdge0PointNum;

		public int iEdge1PointNum;

		public int iCalipIdeaPointNum;

		internal IntPtr pFlawRectInfo;

		internal IntPtr pEdgePt0Info;

		internal IntPtr pEdgePt1Info;

		internal IntPtr pCalipPtInfo;

		public IMVS_PF_STANDARD_LINEANDCIR_INFO stStandardLineAndCirInfo;

		public IMVS_PF_DEFECT_COMPRE_INFO stDefectCompreInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_FLAWRECT_INFO[] pstFlawRectInfo
		{
			get
			{
				_ = new IMVS_PF_FLAWRECT_INFO[iFlawNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_FLAWRECT_INFO>(pFlawRectInfo, iFlawNum);
			}
		}

		public IMVS_PF_EDGEPOINT_INFO[] pstEdgePt0Info
		{
			get
			{
				_ = new IMVS_PF_EDGEPOINT_INFO[iEdge0PointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEPOINT_INFO>(pEdgePt0Info, iEdge0PointNum);
			}
		}

		public IMVS_PF_EDGEPOINT_INFO[] pstEdgePt1Info
		{
			get
			{
				_ = new IMVS_PF_EDGEPOINT_INFO[iEdge1PointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEPOINT_INFO>(pEdgePt1Info, iEdge1PointNum);
			}
		}

		public IMVS_PF_CALIPPOINT_INFO[] pstCalipPtInfo
		{
			get
			{
				_ = new IMVS_PF_CALIPPOINT_INFO[iCalipIdeaPointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_CALIPPOINT_INFO>(pCalipPtInfo, iCalipIdeaPointNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (stStandardLineAndCirInfo.pstStandardCirPt != null)
			{
				IMVS_PF_2DPOINT_F[] pstStandardCirPt = stStandardLineAndCirInfo.pstStandardCirPt;
				foreach (IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F in pstStandardCirPt)
				{
					dataList.Add(iMVS_PF_2DPOINT_F);
				}
			}
			if (stStandardLineAndCirInfo.pstStandardLine != null)
			{
				IMVS_PF_LINE_INFO[] pstStandardLine = stStandardLineAndCirInfo.pstStandardLine;
				foreach (IMVS_PF_LINE_INFO iMVS_PF_LINE_INFO in pstStandardLine)
				{
					dataList.Add(iMVS_PF_LINE_INFO);
				}
			}
			if (pstFlawRectInfo != null)
			{
				IMVS_PF_FLAWRECT_INFO[] array = pstFlawRectInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_FLAWRECT_INFO iMVS_PF_FLAWRECT_INFO = array[i];
					dataList.Add(iMVS_PF_FLAWRECT_INFO.stFlawRect);
				}
			}
			if (pstEdgePt0Info != null)
			{
				IMVS_PF_EDGEPOINT_INFO[] array2 = pstEdgePt0Info;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_EDGEPOINT_INFO iMVS_PF_EDGEPOINT_INFO = array2[i];
					dataList.Add(iMVS_PF_EDGEPOINT_INFO.stEdgePoint);
				}
			}
			if (pstEdgePt1Info != null)
			{
				IMVS_PF_EDGEPOINT_INFO[] array2 = pstEdgePt1Info;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_EDGEPOINT_INFO iMVS_PF_EDGEPOINT_INFO2 = array2[i];
					dataList.Add(iMVS_PF_EDGEPOINT_INFO2.stEdgePoint);
				}
			}
			if (pstCalipPtInfo != null)
			{
				IMVS_PF_CALIPPOINT_INFO[] array3 = pstCalipPtInfo;
				for (int i = 0; i < array3.Length; i++)
				{
					IMVS_PF_CALIPPOINT_INFO iMVS_PF_CALIPPOINT_INFO = array3[i];
					dataList.Add(iMVS_PF_CALIPPOINT_INFO.stCalipPoint);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_MODEL_FLAWRECT_INFO
	{
		public int iCaliperStart;

		public int iCaliperEnd;

		public int iDefectType;

		public float fDefectSize;

		public float fDefectArea;

		public float fFlawLen;

		public IMVS_PF_RECT_INFO_F stFlawRect;
	}

	[Serializable]
	public struct IMVS_PF_EDGEFLAW_CALIPER_INFO
	{
		public IMVS_PF_2DPOINT_F stCalipPoint;

		public IMVS_PF_RECT_INFO_F stCaliperRect;
	}

	[Serializable]
	public struct IMVS_PF_EDGEFLAWINSP_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iFlawNum;

		public int iEdgePointNum;

		public int iCalipIdeaPointNum;

		internal IntPtr pFlawRectInfo;

		internal IntPtr pEdgePtInfo;

		internal IntPtr pCaliperInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_MODEL_FLAWRECT_INFO[] pstFlawRectInfo
		{
			get
			{
				_ = new IMVS_PF_MODEL_FLAWRECT_INFO[iFlawNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODEL_FLAWRECT_INFO>(pFlawRectInfo, iFlawNum);
			}
		}

		public IMVS_PF_EDGEPOINT_INFO[] pstEdgePtInfo
		{
			get
			{
				_ = new IMVS_PF_EDGEPOINT_INFO[iEdgePointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEPOINT_INFO>(pEdgePtInfo, iEdgePointNum);
			}
		}

		public IMVS_PF_EDGEFLAW_CALIPER_INFO[] pstCaliperInfo
		{
			get
			{
				_ = new IMVS_PF_EDGEFLAW_CALIPER_INFO[iCalipIdeaPointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEFLAW_CALIPER_INFO>(pCaliperInfo, iCalipIdeaPointNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (pstFlawRectInfo != null)
			{
				IMVS_PF_MODEL_FLAWRECT_INFO[] array = pstFlawRectInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_MODEL_FLAWRECT_INFO iMVS_PF_MODEL_FLAWRECT_INFO = array[i];
					dataList.Add(iMVS_PF_MODEL_FLAWRECT_INFO.stFlawRect);
				}
			}
			if (pstEdgePtInfo != null)
			{
				IMVS_PF_EDGEPOINT_INFO[] array2 = pstEdgePtInfo;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_EDGEPOINT_INFO iMVS_PF_EDGEPOINT_INFO = array2[i];
					dataList.Add(iMVS_PF_EDGEPOINT_INFO.stEdgePoint);
				}
			}
			if (pstCaliperInfo != null)
			{
				IMVS_PF_EDGEFLAW_CALIPER_INFO[] array3 = pstCaliperInfo;
				for (int i = 0; i < array3.Length; i++)
				{
					IMVS_PF_EDGEFLAW_CALIPER_INFO iMVS_PF_EDGEFLAW_CALIPER_INFO = array3[i];
					dataList.Add(iMVS_PF_EDGEFLAW_CALIPER_INFO.stCalipPoint);
					dataList.Add(iMVS_PF_EDGEFLAW_CALIPER_INFO.stCaliperRect);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_EDGEFLAW_PAIR_CALIPER_INFO
	{
		public IMVS_PF_2DPOINT_F stIdeaEdgePoint0;

		public IMVS_PF_2DPOINT_F stIdeaEdgePoint1;

		public IMVS_PF_RECT_INFO_F stCaliperRect;
	}

	[Serializable]
	public struct IMVS_PF_TRAJECTORY_INFO
	{
		public int iCalTrajFlag;

		public IMVS_PF_2DPOINT_F stIdeaTrajPoint;

		public IMVS_PF_2DPOINT_F stCalTrajPoint;

		public IMVS_PF_RECT_INFO_F stIdeaTrajCaliper;
	}

	[Serializable]
	public struct IMVS_PF_EDGEPAIRFLAWINSP_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fMaxWidth;

		public float fMinWidth;

		public float fAvgWidth;

		public int iPairNum;

		public int iFlawNum;

		public int iEdgePointNum;

		public int iCalipIdeaPointNum;

		public int iTrajectNum;

		internal IntPtr pEdgePairWidth;

		internal IntPtr pFlawRectInfo;

		internal IntPtr pEdgePt0Info;

		internal IntPtr pEdgePt1Info;

		internal IntPtr pCaliperInfo;

		internal IntPtr pTrajectInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public float[] pfEdgePairWidth
		{
			get
			{
				_ = new float[iPairNum];
				return ExternalCallHelper.IntPtr2Structures<float>(pEdgePairWidth, iPairNum);
			}
		}

		public IMVS_PF_MODEL_FLAWRECT_INFO[] pstFlawRectInfo
		{
			get
			{
				_ = new IMVS_PF_MODEL_FLAWRECT_INFO[iFlawNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODEL_FLAWRECT_INFO>(pFlawRectInfo, iFlawNum);
			}
		}

		public IMVS_PF_EDGEPOINT_INFO[] pstEdgePt0Info
		{
			get
			{
				_ = new IMVS_PF_EDGEPOINT_INFO[iEdgePointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEPOINT_INFO>(pEdgePt0Info, iEdgePointNum);
			}
		}

		public IMVS_PF_EDGEPOINT_INFO[] pstEdgePt1Info
		{
			get
			{
				_ = new IMVS_PF_EDGEPOINT_INFO[iEdgePointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEPOINT_INFO>(pEdgePt1Info, iEdgePointNum);
			}
		}

		public IMVS_PF_EDGEFLAW_PAIR_CALIPER_INFO[] pstCaliperInfo
		{
			get
			{
				_ = new IMVS_PF_EDGEFLAW_PAIR_CALIPER_INFO[iCalipIdeaPointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_EDGEFLAW_PAIR_CALIPER_INFO>(pCaliperInfo, iCalipIdeaPointNum);
			}
		}

		public IMVS_PF_TRAJECTORY_INFO[] pstTrajectInfo
		{
			get
			{
				_ = new IMVS_PF_TRAJECTORY_INFO[iTrajectNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_TRAJECTORY_INFO>(pTrajectInfo, iTrajectNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (pstFlawRectInfo != null)
			{
				IMVS_PF_MODEL_FLAWRECT_INFO[] array = pstFlawRectInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_MODEL_FLAWRECT_INFO iMVS_PF_MODEL_FLAWRECT_INFO = array[i];
					dataList.Add(iMVS_PF_MODEL_FLAWRECT_INFO.stFlawRect);
				}
			}
			if (pstEdgePt0Info != null)
			{
				IMVS_PF_EDGEPOINT_INFO[] array2 = pstEdgePt0Info;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_EDGEPOINT_INFO iMVS_PF_EDGEPOINT_INFO = array2[i];
					dataList.Add(iMVS_PF_EDGEPOINT_INFO.stEdgePoint);
				}
			}
			if (pstEdgePt1Info != null)
			{
				IMVS_PF_EDGEPOINT_INFO[] array2 = pstEdgePt1Info;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_EDGEPOINT_INFO iMVS_PF_EDGEPOINT_INFO2 = array2[i];
					dataList.Add(iMVS_PF_EDGEPOINT_INFO2.stEdgePoint);
				}
			}
			if (pstCaliperInfo != null)
			{
				IMVS_PF_EDGEFLAW_PAIR_CALIPER_INFO[] array3 = pstCaliperInfo;
				for (int i = 0; i < array3.Length; i++)
				{
					IMVS_PF_EDGEFLAW_PAIR_CALIPER_INFO iMVS_PF_EDGEFLAW_PAIR_CALIPER_INFO = array3[i];
					dataList.Add(iMVS_PF_EDGEFLAW_PAIR_CALIPER_INFO.stIdeaEdgePoint0);
					dataList.Add(iMVS_PF_EDGEFLAW_PAIR_CALIPER_INFO.stIdeaEdgePoint1);
					dataList.Add(iMVS_PF_EDGEFLAW_PAIR_CALIPER_INFO.stCaliperRect);
				}
			}
			if (pstTrajectInfo != null)
			{
				IMVS_PF_TRAJECTORY_INFO[] array4 = pstTrajectInfo;
				for (int i = 0; i < array4.Length; i++)
				{
					IMVS_PF_TRAJECTORY_INFO iMVS_PF_TRAJECTORY_INFO = array4[i];
					dataList.Add(iMVS_PF_TRAJECTORY_INFO.stIdeaTrajPoint);
					dataList.Add(iMVS_PF_TRAJECTORY_INFO.stCalTrajPoint);
					dataList.Add(iMVS_PF_TRAJECTORY_INFO.stIdeaTrajCaliper);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IMAGEBUFFERMODULE_INFO : IModuData
	{
		public int iModuStatu;

		public int nImgNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
		public IMVS_PF_IMAGE_INFO[] stOutImgInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_GMATCH_BASE_INFO
	{
		public int iMatchTempNum;

		public int iMatchStatu;

		public IMVS_PF_REGION stMatchBox;

		public IMVS_PF_MATCH_PT_INFO stMatchPt;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_GRAYMATCH_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iMatchNum;

		internal IntPtr pstMatchBaseInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_GMATCH_BASE_INFO[] pstMatchBaseInfo
		{
			get
			{
				_ = new IMVS_PF_GMATCH_BASE_INFO[iMatchNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_GMATCH_BASE_INFO>(pstMatchBaseInfoPtr, iMatchNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (pstMatchBaseInfo != null)
			{
				IMVS_PF_GMATCH_BASE_INFO[] array = pstMatchBaseInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_GMATCH_BASE_INFO iMVS_PF_GMATCH_BASE_INFO = array[i];
					dataList.Add(iMVS_PF_GMATCH_BASE_INFO.stMatchBox);
					dataList.Add(iMVS_PF_GMATCH_BASE_INFO.stMatchPt.stMatchPt);
					dataList.Add(iMVS_PF_GMATCH_BASE_INFO.stDetectRegion);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_COLORMODELSAMPLE_DATA_INFO
	{
		public int nNum;

		internal IntPtr pData;

		public float[] fData
		{
			get
			{
				_ = new float[nNum];
				return ExternalCallHelper.IntPtr2Structures<float>(pData, nNum);
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_COLORDISTINGUISH_RES_INFO
	{
		public float fColorScore;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strColorTypeName;
	}

	[Serializable]
	public struct IMVS_PF_COLORDISTINGUISH_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fConfidence;

		public float fTopScore;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strTopTypeName;

		public IMVS_PF_COLORMODELSAMPLE_DATA_INFO stModelHData;

		public IMVS_PF_COLORMODELSAMPLE_DATA_INFO stModelSData;

		public IMVS_PF_COLORMODELSAMPLE_DATA_INFO stModelIData;

		public IMVS_PF_COLORMODELSAMPLE_DATA_INFO stSampleHData;

		public IMVS_PF_COLORMODELSAMPLE_DATA_INFO stSampleSData;

		public IMVS_PF_COLORMODELSAMPLE_DATA_INFO stSampleIData;

		public int nColorDistResNum;

		internal IntPtr pstColorDistResInfoPtr;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_COLORDISTINGUISH_RES_INFO[] pstColorDistResInfo
		{
			get
			{
				_ = new IMVS_PF_COLORDISTINGUISH_RES_INFO[nColorDistResNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_COLORDISTINGUISH_RES_INFO>(pstColorDistResInfoPtr, nColorDistResNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IMAGEUNDODISTORT_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stCorrectImg;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CAMERAIOMODULE_INFO : IModuData
	{
		public int iModuStatu;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strResult;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_LIGHTCHANNEL_INFO
	{
		public int iEnable;

		public int iBrightness;

		public int iLightState;

		public int iEdgeType;

		public int iDurationTime;
	}

	[Serializable]
	public struct IMVS_PF_LIGHTMODULE_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_LIGHTCHANNEL_INFO stLightChannel1Info;

		public IMVS_PF_LIGHTCHANNEL_INFO stLightChannel2Info;

		public IMVS_PF_LIGHTCHANNEL_INFO stLightChannel3Info;

		public IMVS_PF_LIGHTCHANNEL_INFO stLightChannel4Info;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_QUADRANGEFIND_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fFitDiff0;

		public float fFitDiff1;

		public float fFitDiff2;

		public float fFitDiff3;

		public float fAngle0;

		public float fAngle1;

		public float fAngle2;

		public float fAngle3;

		public IMVS_PF_LINE_INFO stEdgeLine0;

		public IMVS_PF_LINE_INFO stEdgeLine1;

		public IMVS_PF_LINE_INFO stEdgeLine2;

		public IMVS_PF_LINE_INFO stEdgeLine3;

		public IMVS_PF_OUTLINE_PT stOutlinePts0;

		public IMVS_PF_OUTLINE_PT stOutlinePts1;

		public IMVS_PF_OUTLINE_PT stOutlinePts2;

		public IMVS_PF_OUTLINE_PT stOutlinePts3;

		public IMVS_PF_LINE_INFO stDiagonalLine0;

		public IMVS_PF_LINE_INFO stDiagonalLine1;

		public IMVS_PF_LINE_INFO stMedianLine0;

		public IMVS_PF_LINE_INFO stMedianLine1;

		public IMVS_PF_LINE_INFO stAngleBisector0;

		public IMVS_PF_LINE_INFO stAngleBisector1;

		public IMVS_PF_2DPOINT_F stVertexPoint0;

		public IMVS_PF_2DPOINT_F stVertexPoint1;

		public IMVS_PF_2DPOINT_F stVertexPoint2;

		public IMVS_PF_2DPOINT_F stVertexPoint3;

		public IMVS_PF_2DPOINT_F stDiagIntersectionPt;

		public IMVS_PF_2DPOINT_F stMedianIntersectionPt;

		public IMVS_PF_2DPOINT_F stCentralPoint;

		public IMVS_PF_2DPOINT_F stAngleBisectorIntersPoint;

		public IMVS_PF_REGION stDetectRegion0;

		public IMVS_PF_REGION stDetectRegion1;

		public IMVS_PF_REGION stDetectRegion2;

		public IMVS_PF_REGION stDetectRegion3;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_LINEFINDGROUP_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iFitStatus;

		public float fFitScore;

		public IMVS_PF_LINE_INFO stOutLine;

		public int iMatchNum;

		public int iFitPtNum;

		internal IntPtr pstLinefitResInfoPtr;

		public int iMinCirNum;

		internal IntPtr pstMinCirRectPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_FIT_RES_INFO[] pstLinefitResInfo
		{
			get
			{
				_ = new IMVS_PF_FIT_RES_INFO[iFitPtNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_FIT_RES_INFO>(pstLinefitResInfoPtr, iFitPtNum);
			}
		}

		public IMVS_PF_RECT_INFO[] pstMinCirRect
		{
			get
			{
				_ = new IMVS_PF_RECT_INFO[iMinCirNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_RECT_INFO>(pstMinCirRectPtr, iMinCirNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstLinefitResInfo != null)
			{
				IMVS_PF_FIT_RES_INFO[] array = pstLinefitResInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_FIT_RES_INFO iMVS_PF_FIT_RES_INFO = array[i];
					dataList.Add(iMVS_PF_FIT_RES_INFO.stFitPt);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_MULTILINE_INFO
	{
		public float fLineFitError;

		public float fLineIntensity;

		public float fCoverageScore;

		public int iInliersNum;

		public int iLineIndex;

		public IMVS_PF_LINE_INFO stOutputLine;
	}

	[Serializable]
	public struct IMVS_PF_MULTILINEEDGE_INFO
	{
		public int iEdgePolarity;

		public float fEdgeMagnitude;

		public float fEdgeOrientation;

		public float fEdgeDist;

		public int iEdgeStatus;

		public int iEdgeCaliperIndex;

		public int iEdgeLineIndex;

		public IMVS_PF_2DPOINT_F stContourPt;
	}

	[Serializable]
	public struct IMVS_PF_MULTILINEFIND_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iLineNum;

		internal IntPtr pstOutLineInfoPtr;

		public int iEdgePointNum;

		internal IntPtr pstEdgeInfoPtr;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_MULTILINE_INFO[] pstOutLineInfo
		{
			get
			{
				_ = new IMVS_PF_MULTILINE_INFO[iLineNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_MULTILINE_INFO>(pstOutLineInfoPtr, iLineNum);
			}
		}

		public IMVS_PF_MULTILINEEDGE_INFO[] pstEdgeInfo
		{
			get
			{
				_ = new IMVS_PF_MULTILINEEDGE_INFO[iEdgePointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_MULTILINEEDGE_INFO>(pstEdgeInfoPtr, iEdgePointNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstOutLineInfo != null)
			{
				IMVS_PF_MULTILINE_INFO[] array = pstOutLineInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_MULTILINE_INFO iMVS_PF_MULTILINE_INFO = array[i];
					dataList.Add(iMVS_PF_MULTILINE_INFO.stOutputLine);
				}
			}
			if (pstEdgeInfo != null)
			{
				IMVS_PF_MULTILINEEDGE_INFO[] array2 = pstEdgeInfo;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_MULTILINEEDGE_INFO iMVS_PF_MULTILINEEDGE_INFO = array2[i];
					dataList.Add(iMVS_PF_MULTILINEEDGE_INFO.stContourPt);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_TWOIMGCALIB_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fKx;

		public float fKy;

		public float fMapError;

		public int iImgCalibStatus1;

		public int iImgCalibStatus2;

		public float fPixelScale1;

		public float fPixelScale2;

		public int iCurCornersPointNum;

		public int iObjCornersPointNum;

		public int iProCornersPointNum;

		internal IntPtr pstCornersCurPointsPtr;

		internal IntPtr pstCornersObjPointsPtr;

		internal IntPtr pstCornersProPointsPtr;

		public IMVS_PF_REGION stDetectRegion1;

		public IMVS_PF_REGION stDetectRegion2;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_2DPOINT_F[] pstCornersCurPoints
		{
			get
			{
				_ = new IMVS_PF_2DPOINT_F[iCurCornersPointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_2DPOINT_F>(pstCornersCurPointsPtr, iCurCornersPointNum);
			}
		}

		public IMVS_PF_2DPOINT_F[] pstCornersObjPoints
		{
			get
			{
				_ = new IMVS_PF_2DPOINT_F[iObjCornersPointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_2DPOINT_F>(pstCornersObjPointsPtr, iObjCornersPointNum);
			}
		}

		public IMVS_PF_2DPOINT_F[] pstCornersProPoints
		{
			get
			{
				_ = new IMVS_PF_2DPOINT_F[iProCornersPointNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_2DPOINT_F>(pstCornersProPointsPtr, iProCornersPointNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstCornersCurPoints != null)
			{
				IMVS_PF_2DPOINT_F[] array = pstCornersCurPoints;
				foreach (IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F in array)
				{
					dataList.Add(iMVS_PF_2DPOINT_F);
				}
			}
			if (pstCornersObjPoints != null)
			{
				IMVS_PF_2DPOINT_F[] array = pstCornersObjPoints;
				foreach (IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F2 in array)
				{
					dataList.Add(iMVS_PF_2DPOINT_F2);
				}
			}
			if (pstCornersProPoints != null)
			{
				IMVS_PF_2DPOINT_F[] array = pstCornersProPoints;
				foreach (IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F3 in array)
				{
					dataList.Add(iMVS_PF_2DPOINT_F3);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_NIMAGECALIB_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iCalibStatus;

		public int iCurNum;

		public int iTotalNum;

		public float fTransError;

		public float fTransWorldError;

		public float fRotError;

		public float fRotWorldError;

		public float fRotateAngleError;

		public IMVS_PF_2DPOINT_F stRotateCenterPoint;

		public IMVS_PF_2DPOINT_F stTransDirectError;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_IMGSTITCH_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iCurNum;

		public int iTotalNum;

		internal IntPtr pstMinCirRectPtr;

		public IMVS_PF_IMAGE_INFO stBinaryImgInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_RECT_INFO[] pstMinCirRect
		{
			get
			{
				_ = new IMVS_PF_RECT_INFO[iTotalNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PF_RECT_INFO>(pstMinCirRectPtr, iTotalNum);
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (pstMinCirRect != null)
			{
				IMVS_PF_RECT_INFO[] array = pstMinCirRect;
				foreach (IMVS_PF_RECT_INFO iMVS_PF_RECT_INFO in array)
				{
					dataList.Add(iMVS_PF_RECT_INFO);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_GEOMETRICTRANSFORM_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_IMAGE_INFO stOutputImgInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_DATASET_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int nResultNum;

		internal IntPtr pstOutResInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_OUTPUT_RESULT_INFO[] pstOutResInfo
		{
			get
			{
				IMVS_PF_OUTPUT_RESULT_INFO[] result = new IMVS_PF_OUTPUT_RESULT_INFO[nResultNum];
				if (IntPtr.Zero != pstOutResInfoPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_OUTPUT_RESULT_INFO>(pstOutResInfoPtr, nResultNum);
				}
				return result;
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_PROTOCOL_ASSEMBLE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strAssembleResult;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strBinaryResult;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_PROTOCOL_ANALYSIS_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int nResultNum;

		internal IntPtr pstOutResInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_OUTPUT_RESULT_INFO[] pstOutResInfo
		{
			get
			{
				IMVS_PF_OUTPUT_RESULT_INFO[] result = new IMVS_PF_OUTPUT_RESULT_INFO[nResultNum];
				if (IntPtr.Zero != pstOutResInfoPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_OUTPUT_RESULT_INFO>(pstOutResInfoPtr, nResultNum);
				}
				return result;
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_GROUP_RESULT_INFO
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string strParamName;

		public int nParamType;

		public int nValueNum;

		internal IntPtr pIntValuePtr;

		internal IntPtr pFloatValuePtr;

		internal IntPtr pstStringValuePtr;

		internal IntPtr pstImageValuePtr;

		internal IntPtr pstChunkValuePtr;

		public int[] pIntValue
		{
			get
			{
				int[] result = null;
				if (1 == nParamType)
				{
					result = new int[nValueNum];
					result = ExternalCallHelper.IntPtr2Structures<int>(pIntValuePtr, nValueNum);
				}
				return result;
			}
		}

		public float[] pFloatValue
		{
			get
			{
				float[] result = null;
				if (2 == nParamType)
				{
					result = new float[nValueNum];
					result = ExternalCallHelper.IntPtr2Structures<float>(pFloatValuePtr, nValueNum);
				}
				return result;
			}
		}

		public IMVS_PF_OUTPUT_STRING_VALUE[] pstStringValue
		{
			get
			{
				IMVS_PF_OUTPUT_STRING_VALUE[] result = null;
				if (3 == nParamType)
				{
					result = new IMVS_PF_OUTPUT_STRING_VALUE[nValueNum];
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_OUTPUT_STRING_VALUE>(pstStringValuePtr, nValueNum);
				}
				return result;
			}
		}

		public IMVS_PF_MODULE_IMAGE_VALUE[] pstImageValue
		{
			get
			{
				IMVS_PF_MODULE_IMAGE_VALUE[] result = null;
				if (4 == nParamType)
				{
					result = new IMVS_PF_MODULE_IMAGE_VALUE[nValueNum];
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODULE_IMAGE_VALUE>(pstImageValuePtr, nValueNum);
				}
				return result;
			}
		}

		public IMVS_PF_MODULE_CHUNK_VALUE[] pstChunkValue
		{
			get
			{
				IMVS_PF_MODULE_CHUNK_VALUE[] result = null;
				if (5 == nParamType)
				{
					result = new IMVS_PF_MODULE_CHUNK_VALUE[nValueNum];
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_MODULE_CHUNK_VALUE>(pstChunkValuePtr, nValueNum);
				}
				return result;
			}
		}
	}

	[Serializable]
	public struct IMVS_PF_GROUP_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int nResultNum;

		internal IntPtr pstGroupResInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_GROUP_RESULT_INFO[] pstGroupResInfo
		{
			get
			{
				IMVS_PF_GROUP_RESULT_INFO[] result = new IMVS_PF_GROUP_RESULT_INFO[nResultNum];
				if (IntPtr.Zero != pstGroupResInfoPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_GROUP_RESULT_INFO>(pstGroupResInfoPtr, nResultNum);
				}
				return result;
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_MARKMATCH_PT_INFO
	{
		public float fScore;

		public float fScaleX;

		public float fScaleY;

		public IMVS_PF_2DPOINT_F stMatchPt;
	}

	[Serializable]
	public struct IMVS_PF_MARKMATCH_BASE_INFO
	{
		public int iMatchStatu;

		public IMVS_PF_REGION stMatchBox;

		public IMVS_PF_MARKMATCH_PT_INFO stMatchPt;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_MARKFIND_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_MATCH_INFO stMatchConInfo;

		public int iMatchNum;

		internal IntPtr pstMatchBaseInfoPtr;

		public IMVS_PF_LINE_INFO stFindLine0;

		public IMVS_PF_LINE_INFO stFindLine1;

		public IMVS_PF_LINE_INFO stFindLine2;

		public IMVS_PF_LINE_INFO stFindLine3;

		public IMVS_PF_REGION stDetectRegion;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_MARKMATCH_BASE_INFO[] pstMatchBaseInfo
		{
			get
			{
				IMVS_PF_MARKMATCH_BASE_INFO[] result = new IMVS_PF_MARKMATCH_BASE_INFO[iMatchNum];
				if (IntPtr.Zero != pstMatchBaseInfoPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_MARKMATCH_BASE_INFO>(pstMatchBaseInfoPtr, iMatchNum);
				}
				return result;
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (stMatchConInfo.pstPatMatchPt != null)
			{
				IMVS_PATMATCH_POINT_INFO[] pstPatMatchPt = stMatchConInfo.pstPatMatchPt;
				IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F = default;
				for (int i = 0; i < pstPatMatchPt.Length; i++)
				{
					IMVS_PATMATCH_POINT_INFO iMVS_PATMATCH_POINT_INFO = pstPatMatchPt[i];
					iMVS_PF_2DPOINT_F.fPtX = iMVS_PATMATCH_POINT_INFO.fMatchOutlineX;
					iMVS_PF_2DPOINT_F.fPtY = iMVS_PATMATCH_POINT_INFO.fMatchOutlineY;
					dataList.Add(iMVS_PF_2DPOINT_F);
				}
			}
			if (pstMatchBaseInfo != null)
			{
				IMVS_PF_MARKMATCH_BASE_INFO[] array = pstMatchBaseInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_MARKMATCH_BASE_INFO iMVS_PF_MARKMATCH_BASE_INFO = array[i];
					dataList.Add(iMVS_PF_MARKMATCH_BASE_INFO.stMatchBox);
					dataList.Add(iMVS_PF_MARKMATCH_BASE_INFO.stMatchPt.stMatchPt);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_SINGLEBLOBLABEL_INFO
	{
		public int iMonoStatu;

		public float fArea;

		public IMVS_PF_2DPOINT_F stCentroidPt;

		public IMVS_PF_CONNECT_DOMAINS_INFO stConnectDomain;

		public int iLabelValue;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strCateLabel;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_BLOBFINDLABELS_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public float fTotalArea;

		public int iDetectNum;

		internal IntPtr pstDetectRegionPtr;

		public IMVS_PF_BLOBOUTLINE_PT stBlobOutlinePt;

		public IMVS_PF_IMAGE_INFO stBinaImage;

		public IMVS_PF_IMAGE_INFO stBlobImage;

		public int iBlobNum;

		internal IntPtr pstSingleBlobInfoPtr;

		public int iAnnulusNum;

		internal IntPtr pstAnnulusCirInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_REGION[] pstDetectRegion
		{
			get
			{
				IMVS_PF_REGION[] result = new IMVS_PF_REGION[iDetectNum];
				if (IntPtr.Zero != pstDetectRegionPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_REGION>(pstDetectRegionPtr, iDetectNum);
				}
				return result;
			}
		}

		public IMVS_PF_SINGLEBLOBLABEL_INFO[] pstSingleBlobInfo
		{
			get
			{
				IMVS_PF_SINGLEBLOBLABEL_INFO[] result = new IMVS_PF_SINGLEBLOBLABEL_INFO[iBlobNum];
				if (IntPtr.Zero != pstSingleBlobInfoPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_SINGLEBLOBLABEL_INFO>(pstSingleBlobInfoPtr, iBlobNum);
				}
				return result;
			}
		}

		public IMVS_PF_ANNULUS_CIRCLE_INFO[] pstAnnulusCirInfo
		{
			get
			{
				IMVS_PF_ANNULUS_CIRCLE_INFO[] result = new IMVS_PF_ANNULUS_CIRCLE_INFO[iAnnulusNum];
				if (IntPtr.Zero != pstAnnulusCirInfoPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_ANNULUS_CIRCLE_INFO>(pstAnnulusCirInfoPtr, iAnnulusNum);
				}
				return result;
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (stBlobOutlinePt.pstBlobPt != null)
			{
				IMVS_PATMATCH_POINT_INFO[] pstBlobPt = stBlobOutlinePt.pstBlobPt;
				IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F = default;
				for (int i = 0; i < pstBlobPt.Length; i++)
				{
					IMVS_PATMATCH_POINT_INFO iMVS_PATMATCH_POINT_INFO = pstBlobPt[i];
					iMVS_PF_2DPOINT_F.fPtX = iMVS_PATMATCH_POINT_INFO.fMatchOutlineX;
					iMVS_PF_2DPOINT_F.fPtY = iMVS_PATMATCH_POINT_INFO.fMatchOutlineY;
					dataList.Add(iMVS_PF_2DPOINT_F);
				}
			}
			if (pstDetectRegion != null)
			{
				IMVS_PF_REGION[] array = pstDetectRegion;
				foreach (IMVS_PF_REGION iMVS_PF_REGION in array)
				{
					dataList.Add(iMVS_PF_REGION);
				}
			}
			if (pstSingleBlobInfo != null)
			{
				IMVS_PF_SINGLEBLOBLABEL_INFO[] array2 = pstSingleBlobInfo;
				IMVS_PF_RECT_INFO_F iMVS_PF_RECT_INFO_F = default;
				for (int i = 0; i < array2.Length; i++)
				{
					IMVS_PF_SINGLEBLOBLABEL_INFO iMVS_PF_SINGLEBLOBLABEL_INFO = array2[i];
					dataList.Add(iMVS_PF_SINGLEBLOBLABEL_INFO.stCentroidPt);
					iMVS_PF_RECT_INFO_F.fWidth = iMVS_PF_SINGLEBLOBLABEL_INFO.stConnectDomain.fWidth;
					iMVS_PF_RECT_INFO_F.fHeight = iMVS_PF_SINGLEBLOBLABEL_INFO.stConnectDomain.fHeight;
					iMVS_PF_RECT_INFO_F.fAngle = iMVS_PF_SINGLEBLOBLABEL_INFO.stConnectDomain.fAngle;
					iMVS_PF_RECT_INFO_F.stCentPt = iMVS_PF_SINGLEBLOBLABEL_INFO.stConnectDomain.stCentroidPt;
					dataList.Add(iMVS_PF_RECT_INFO_F);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_GLUEPATHCONDUCT_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iGluePointNum;

		internal IntPtr pstDotsPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_2DPOINT_F[] pstDots
		{
			get
			{
				IMVS_PF_2DPOINT_F[] result = new IMVS_PF_2DPOINT_F[iGluePointNum];
				if (IntPtr.Zero != pstDotsPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_2DPOINT_F>(pstDotsPtr, iGluePointNum);
				}
				return result;
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			if (pstDots != null)
			{
				IMVS_PF_2DPOINT_F[] array = pstDots;
				foreach (IMVS_PF_2DPOINT_F iMVS_PF_2DPOINT_F in array)
				{
					dataList.Add(iMVS_PF_2DPOINT_F);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CNNCODERECG_RES_INFO
	{
		public int iCodeStatu;

		public float fPPM;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strCodeInfo;

		public int iEstVersion;

		public int iCodeType;

		public float fCodePosAngle;

		public IMVS_PF_RECT_INFO stRect;

		public IMVS_PF_2DPOINT_I stCodePos0;

		public IMVS_PF_2DPOINT_I stCodePos1;

		public IMVS_PF_2DPOINT_I stCodePos2;

		public IMVS_PF_2DPOINT_I stCodePos3;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;
	}

	[Serializable]
	public struct IMVS_PF_CNNCODEGRADE_RES_INFO
	{
		public int iSymbolContrast;

		public int iAxial;

		public int iGrid;

		public int iModulation;

		public int iFixedPatternDamage;

		public int iUnusedErrorCorrection;

		public int iPrintGrowthHor;

		public int iPrintGrowthVer;

		public int iRmGrade;

		public int iDecode;

		public int iOverQuality;

		public float fScScore;

		public float fAnScore;

		public float fGnScore;

		public float fModScore;

		public float fFpdScore;

		public float fUecScore;

		public float fPghScore;

		public float fPgvScore;

		public float fRmScore;
	}

	[Serializable]
	public struct IMVS_PF_CNNCODERECG_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_REGION stDetectRegion;

		public int iCodeNum;

		internal IntPtr pstCNNCRInfoPtr;

		public int iGradeNum;

		internal IntPtr pstCNNGradeResInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_CNNCODERECG_RES_INFO[] pstCNNCRInfo
		{
			get
			{
				IMVS_PF_CNNCODERECG_RES_INFO[] result = new IMVS_PF_CNNCODERECG_RES_INFO[iCodeNum];
				if (IntPtr.Zero != pstCNNCRInfoPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_CNNCODERECG_RES_INFO>(pstCNNCRInfoPtr, iCodeNum);
				}
				return result;
			}
		}

		public IMVS_PF_CNNCODEGRADE_RES_INFO[] pstCNNGradeResInfo
		{
			get
			{
				IMVS_PF_CNNCODEGRADE_RES_INFO[] result = new IMVS_PF_CNNCODEGRADE_RES_INFO[iGradeNum];
				if (IntPtr.Zero != pstCNNGradeResInfoPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_CNNCODEGRADE_RES_INFO>(pstCNNGradeResInfoPtr, iGradeNum);
				}
				return result;
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			if (pstCNNCRInfo != null)
			{
				IMVS_PF_CNNCODERECG_RES_INFO[] array = pstCNNCRInfo;
				for (int i = 0; i < array.Length; i++)
				{
					IMVS_PF_CNNCODERECG_RES_INFO iMVS_PF_CNNCODERECG_RES_INFO = array[i];
					dataList.Add(iMVS_PF_CNNCODERECG_RES_INFO.stRect);
					dataList.Add(iMVS_PF_CNNCODERECG_RES_INFO.stCodePos0);
					dataList.Add(iMVS_PF_CNNCODERECG_RES_INFO.stCodePos1);
					dataList.Add(iMVS_PF_CNNCODERECG_RES_INFO.stCodePos2);
					dataList.Add(iMVS_PF_CNNCODERECG_RES_INFO.stCodePos3);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_CNNRETRIEVAL_RES_INFO
	{
		public int iImageIndex;

		public float fSimilarity;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strClassLabel;
	}

	[Serializable]
	public struct IMVS_PF_CNNRETRIEVAL_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public IMVS_PF_REGION stDetectRegion;

		public int iTopNum;

		internal IntPtr pstCNNRetrievalInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_CNNRETRIEVAL_RES_INFO[] pstCNNRetrievalInfo
		{
			get
			{
				IMVS_PF_CNNRETRIEVAL_RES_INFO[] result = new IMVS_PF_CNNRETRIEVAL_RES_INFO[iTopNum];
				if (IntPtr.Zero != pstCNNRetrievalInfoPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_CNNRETRIEVAL_RES_INFO>(pstCNNRetrievalInfoPtr, iTopNum);
				}
				return result;
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			FieldInfo[] fields = GetType().GetFields();
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(this);
				if (value is IGrapData)
				{
					dataList.Add((IGrapData)value);
				}
			}
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_2DGRADE_RES_INFO
	{
		public int iSymbolContrast;

		public int iAxial;

		public int iGrid;

		public int iModulation;

		public int iFixedPatternDamage;

		public int iUnusedErrorCorrection;

		public int iPrintGrowthHor;

		public int iPrintGrowthVer;

		public int iRmGrade;

		public int iDecode;

		public int iOverQuality;

		public float fScScore;

		public float fAnScore;

		public float fGnScore;

		public float fModScore;

		public float fFpdScore;

		public float fUecScore;

		public float fPghScore;

		public float fPgvScore;

		public float fRmScore;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strCodeInfo;

		public IMVS_PF_REGION stDetectRegion;
	}

	[Serializable]
	public struct IMVS_PF_2DGRADE_MODU_INFO : IModuData
	{
		public int iModuStatu;

		public int iCodeNum;

		internal IntPtr pst2DGradeResultPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] iReserved;

		public IMVS_PF_2DGRADE_RES_INFO[] pst2DGradeResult
		{
			get
			{
				IMVS_PF_2DGRADE_RES_INFO[] result = new IMVS_PF_2DGRADE_RES_INFO[iCodeNum];
				if (IntPtr.Zero != pst2DGradeResultPtr)
				{
					result = ExternalCallHelper.IntPtr2Structures<IMVS_PF_2DGRADE_RES_INFO>(pst2DGradeResultPtr, iCodeNum);
				}
				return result;
			}
		}

		public int GetGrapData(ref List<IGrapData> dataList)
		{
			return 0;
		}
	}

	[Serializable]
	public struct IMVS_PF_MODU_RES_INFO
	{
		public uint nStatus;

		public uint nErrorCode;

		public uint nProcessID;

		public uint nModuleID;

		public float fModuleTime;

		public float fAlgorithmTime;

		public uint nInCycle;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		private byte[] pDisplayName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		private byte[] pModuleName;

		public IntPtr pData;

		public uint nLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public IntPtr[] pReserved;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 31)]
		public uint[] nReserved;

		public string strDisplayName
		{
			get
			{
				string result = null;
				if (pDisplayName != null)
				{
					result = Encoding.UTF8.GetString(pDisplayName).TrimEnd(default(char));
				}
				return result;
			}
		}

		public string strModuleName
		{
			get
			{
				string result = null;
				if (pModuleName != null)
				{
					result = Encoding.UTF8.GetString(pModuleName).TrimEnd(default(char));
				}
				return result;
			}
		}
	}

	public const int IMVS_EC_OK = 0;

	public const int IMVS_EC_VERSION = -536870912;

	public const int IMVS_EC_PARAM = -536870911;

	public const int IMVS_EC_RESOURCE_CREATE = -536870910;

	public const int IMVS_EC_OUTOFMEMORY = -536870909;

	public const int IMVS_EC_POINTER_CAST = -536870908;

	public const int IMVS_EC_MEMORY_BEYOND_THRESHOLD = -536870907;

	public const int IMVS_EC_INVALID_HANDLE = -536870906;

	public const int IMVS_EC_NOT_SUPPORT = -536870905;

	public const int IMVS_EC_NOT_READY = -536870904;

	public const int IMVS_EC_WAIT_TIMEOUT = -536870903;

	public const int IMVS_EC_NULL_PTR = -536870902;

	public const int IMVS_EC_PROCESS_START_FAIL = -536870901;

	public const int IMVS_EC_PROCESS_ALREADY_START = -536870900;

	public const int IMVS_EC_SOLUTION_LOADING = -536870899;

	public const int IMVS_EC_SOLUTION_SAVING = -536870898;

	public const int IMVS_EC_CALL_ORDER = -536870897;

	public const int IMVS_EC_LOAD_LIBRARY = -536870896;

	public const int IMVS_EC_GET_FUN_ADDRESS = -536870895;

	public const int IMVS_EC_PARAM_BUF_LEN = -536870894;

	public const int IMVS_EC_GETTING_PLAT_INFO = -536870893;

	public const int IMVS_EC_INDEX_OUT_OF_BOUNDARY = -536870892;

	public const int IMVS_EC_OPEN_FILEMAPPING = -536870891;

	public const int IMVS_EC_THREAD_START_FAIL = -536870890;

	public const int IMVS_EC_PROTOCOL = -536870889;

	public const int IMVS_EC_DATA_ERROR = -536870888;

	public const int IMVS_EC_NOT_IMPLEMENTED = -536870887;

	public const int IMVS_EC_DATA_OVER_SIZE = -536870886;

	public const int IMVS_EC_PRECONDITION = -536870885;

	public const int IMVS_EC_RUNTIME = -536870884;

	public const int IMVS_EC_SOLUTION_CLOSING = -536870883;

	public const int IMVS_EC_UNKNOWN = -536870657;

	public const int IMVS_EC_COMMU_SOCKET_CREAT = -536870656;

	public const int IMVS_EC_COMMU_SOCKET_INVALID = -536870655;

	public const int IMVS_EC_COMMU_SERIAL_OPEN = -536870654;

	public const int IMVS_EC_COMMU_INVALID_ADDRESS = -536870653;

	public const int IMVS_EC_COMMU_ADDRESS_INUSE = -536870652;

	public const int IMVS_EC_COMMU_CONNECT = -536870651;

	public const int IMVS_EC_COMMU_DISCONNECT = -536870650;

	public const int IMVS_EC_COMMU_SEND_FAIL = -536870649;

	public const int IMVS_EC_COMMU_RECV_TIMEOUT = -536870648;

	public const int IMVS_EC_COMMU_MESSAGE_FORMAT = -536870647;

	public const int IMVS_EC_COMMU_MSG_TOO_LONG = -536870646;

	public const int IMVS_EC_COMMU_HEARTBEAT = -536870645;

	public const int IMVS_EC_FILE_MKDIR = -536870400;

	public const int IMVS_EC_FILE_OPEN = -536870399;

	public const int IMVS_EC_FILE_SAVE = -536870398;

	public const int IMVS_EC_FILE_NOT_FOUND = -536870397;

	public const int IMVS_EC_FILE_FORMAT = -536870396;

	public const int IMVS_EC_FILE_COMPRESS = -536870395;

	public const int IMVS_EC_FILE_DECOMPRESS = -536870394;

	public const int IMVS_EC_FILE_XML_ELEMENT = -536870393;

	public const int IMVS_EC_FILE_XML_ATTRIBUTE = -536870392;

	public const int IMVS_EC_FILE_PATH_TOO_LONG = -536870391;

	public const int IMVS_EC_FILE_BE_OCCUPIED = -536870390;

	public const int IMVS_EC_FILE_PATH_EMPTY = -536870389;

	public const int IMVS_EC_FILE_INSUFFICIENT_DISK_SPACE = -536870388;

	public const int IMVS_EC_FILE_UI_NOT_FOUND = -536870387;

	public const int IMVS_EC_MODULE_BUSY = -536870144;

	public const int IMVS_EC_MODULE_COUNT_BEYOND = -536870143;

	public const int IMVS_EC_MODULE_NOT_FOUND = -536870142;

	public const int IMVS_EC_MODULE_ALREADY_EXIST = -536870141;

	public const int IMVS_EC_MODULE_EMPTY = -536870140;

	public const int IMVS_EC_MODULE_NOT_REGISTER = -536870139;

	public const int IMVS_EC_MODULE_SUBSCRIBE_FAIL = -536870138;

	public const int IMVS_EC_MODULE_PROC_CTRL_EXCEPT = -536870137;

	public const int IMVS_EC_MODULE_INPUT_CFG_UNDONE = -536870136;

	public const int IMVS_EC_MODULE_INPUT_NOT_FOUND = -536870135;

	public const int IMVS_EC_MODULE_INPUT_STATUS = -536870134;

	public const int IMVS_EC_MODULE_INPUT_COUNT = -536870133;

	public const int IMVS_EC_MODULE_INPUT_BUF_LEN = -536870132;

	public const int IMVS_EC_MODULE_PARAM_NOT_SUPPORT = -536870131;

	public const int IMVS_EC_MODULE_PARAM_VALUE_ILLEGAL = -536870130;

	public const int IMVS_EC_MODULE_PARAM_TYPE = -536870129;

	public const int IMVS_EC_MODULE_IMPORT_DATA = -536870128;

	public const int IMVS_EC_MODULE_CONTINUE_EXECUTE = -536870127;

	public const int IMVS_EC_MODULE_PROCEDURE_EMPTY = -536870126;

	public const int IMVS_EC_MODULE_HEARTBEAT_EXCEPTION = -536870125;

	public const int IMVS_EC_MODULE_SUB_RST_NOT_FOUND = -536870124;

	public const int IMVS_EC_MODULE_OUT_NOT_FOUND = -536870123;

	public const int IMVS_EC_MODULE_PROCEDURE_NOT_FOUND = -536870122;

	public const int IMVS_EC_MODULE_PROCEDURE_ALREADY_EXIST = -536870121;

	public const int IMVS_EC_MODULE_CREATE_ALG_MODULE_FAILED = -536870120;

	public const int IMVS_EC_MODULE_LOOP_ALREADY_EXIST = -536870119;

	public const int IMVS_EC_MODULE_LOOP_NOT_FOUND = -536870118;

	public const int IMVS_EC_MODULE_SUB_RECORD_NOT_FOUND = -536870117;

	public const int IMVS_EC_MODULE_SUB_PARAM_ERROR = -536870116;

	public const int IMVS_EC_MODULE_PROCEDURE_DISABLED = -536870115;

	public const int IMVS_EC_MODULE_TRIGGERSTRING_NOT_MATCH = -536870114;

	public const int IMVS_EC_MODULE_GLOBALSCRIPT_PROCESSING = -536870113;

	public const int IMVS_EC_MODULE_GLOBALSCRIPT_COMPILE_FAIL = -536870112;

	public const int IMVS_EC_MODULE_GROUP_ALREADY_EXIST = -536870111;

	public const int IMVS_EC_MODULE_GROUP_NOT_FOUND = -536870110;

	public const int IMVS_EC_MODULE_GROUP_EXPORTING = -536870109;

	public const int IMVS_EC_MODULE_GROUP_IMPORTING = -536870108;

	public const int IMVS_EC_MODULE_BEYOND_NESTED_LAYER = -536870107;

	public const int IMVS_EC_PROCESS_COUNT_BEYOND = -536870106;

	public const int IMVS_EC_MODULE_NAME_DUPLICATED = -536870105;

	public const int IMVS_EC_PROCESS_IN_VMFILE_SOL = -536870104;

	public const int IMVS_EC_MODULE_PROCEDURE_EXPORTING = -536870103;

	public const int IMVS_EC_MODULE_PROCEDURE_IMPORTING = -536870102;

	public const int IMVS_EC_MODULE_ROUGH_MATCH_FAIL = -536870101;

	public const int IMVS_EC_MODULE_COARSE_OVER_SCORE = -536870100;

	public const int IMVS_EC_CAMERA_RUNTIME = -536869888;

	public const int IMVS_EC_CAMERA_NOT_IMPLEMENTED = -536869887;

	public const int IMVS_EC_CAMERA_ACCESS_DENIED = -536869886;

	public const int IMVS_EC_CAMERA_BUSY = -536869885;

	public const int IMVS_EC_CAMERA_PACKET = -536869884;

	public const int IMVS_EC_CAMERA_USB_READ = -536869883;

	public const int IMVS_EC_CAMERA_USB_WRITE = -536869882;

	public const int IMVS_EC_CAMERA_USB_DEVICE = -536869881;

	public const int IMVS_EC_CAMERA_USB_BANDWIDTH = -536869880;

	public const int IMVS_EC_CAMERA_NODATA = -536869879;

	public const int IMVS_EC_CAMERA_EMPTY = -536869872;

	public const int IMVS_EC_CAMERA_TYPE_NOT_MATCH = -536869871;

	public const int IMVS_EC_ALGORITHM_IMG_DATA_NULL = -536869632;

	public const int IMVS_EC_ALGORITHM_IMG_STEP = -536869631;

	public const int IMVS_EC_ALGORITHM_IMG_SIZE = -536869630;

	public const int IMVS_EC_ALGORITHM_IMG_FORMAT = -536869629;

	public const int IMVS_EC_ALGORITHM_MEM_SIZE_ALIGN = -536869628;

	public const int IMVS_EC_ALGORITHM_MEM_LACK = -536869627;

	public const int IMVS_EC_ALGORITHM_MEM_ALIGN = -536869626;

	public const int IMVS_EC_ALGORITHM_ABILITY_ARG = -536869625;

	public const int IMVS_EC_ALGORITHM_CPUID = -536869624;

	public const int IMVS_EC_ALGORITHM_DATA_SIZE = -536869623;

	public const int IMVS_EC_ALGORITHM_CALL_BACK = -536869622;

	public const int IMVS_EC_ALGORITHM_OVER_MAX_MEM = -536869621;

	public const int IMVS_EC_ALGORITHM_STEP_ERR = -536869620;

	public const int IMVS_EC_ALGORITHM_PARAM_INDEX = -536869619;

	public const int IMVS_EC_ALGORITHM_PARAM_NUM = -536869618;

	public const int IMVS_EC_ALGORITHM_NOT_INIT = -536869617;

	public const int IMVS_EC_ALGORITHM_INPUT_IMAGE_ERROR = -536869616;

	public const int IMVS_EC_ALGORITHM_INPUT_ROI_ERROR = -536869615;

	public const int IMVS_EC_ALGORITHM_INPUT_FIXTUREINFO_ERROR = -536869614;

	public const int IMVS_EC_ALGORITHM_MODEL_EMPTY = -536869613;

	public const int IMVS_EC_ALGORITHM_ROITYPE_UNKNOWN = -536869612;

	public const int IMVS_EC_ALGORITHM_IMG_PATH = -536869611;

	public const int IMVS_EC_SERVICE_CREATE = -536869376;

	public const int IMVS_EC_SERVICE_DELETE = -536869375;

	public const int IMVS_EC_SERVICE_OPEN = -536869374;

	public const int IMVS_EC_SERVICE_START = -536869373;

	public const int IMVS_EC_SERVICE_STOP = -536869372;

	public const int IMVS_EC_ENCRYPT_DONGLE_OUTDATE = -536869120;

	public const int IMVS_EC_ENCRYPT_DONGLE_OLD_EXPIRE = -536869119;

	public const int IMVS_EC_ENCRYPT_ALGORITHM_CHECK_FAIL = -536869118;

	public const int IMVS_EC_ENCRYPT_ALGORITHM_EXPIRE = -536869117;

	public const int IMVS_EC_ENCRYPT_SOFT_OUTDATE = -536869116;

	public const int IMVS_EC_ENCRYPT_SOFT_NOT_ACTIVATED = -536869115;

	public const int IMVS_EC_ENCRYPT_SOFT_NOT_SUPPORT = -536869114;

	public const int IMVS_EC_ENCRYPT_SOFT_FEATURE_EXPIRE = -536869113;

	public const int IMVS_EC_ENCRYPT_SOFT_ACCESS_DENIED = -536869112;

	public const int IMVS_EC_ENCRYPT_SOFT_NO_TIME = -536869111;

	public const int IMVS_EC_ENCRYPT_SOFT_NO_DRIVER = -536869110;

	public const int IMVS_EC_ENCRYPT_SOFT_TS_DETECTED = -536869109;

	public const int IMVS_EC_ENCRYPT_SOFT_RDP_DETECTED = -536869108;

	public const int IMVS_EC_ENCRYPT_SOFT_VM_DETECTED = -536869107;

	public const int IMVS_EC_ENCRYPT_SOFT_FEATURE_NOT_FOUND = -536869106;

	public const int IMVS_EC_ENCRYPT_SOFT_INNERIMPL_ERROR = -536869105;

	public const int IMVS_EC_ENCRYPT_SOFT_PRODUCT_NOT_FOUND = -536869104;

	public const int IMVS_EC_ENCRYPT_SOFT_RESULTS_EMPTY = -536869103;

	public const int IMVS_EC_ENCRYPT_SOFT_ABILITY_OR_RESOURCE = -536869102;

	public const int IMVS_EC_ENCRYPT_SOFT_FEATURE_FORBIDDEN = -536869101;

	public const int IMVS_EC_ENCRYPT_SOFT_HASP_NOT_FOUND = -536869100;

	public const int IMVS_EC_ENCRYPT_SOFT_BROKEN_SESSION = -536869099;

	public const int IMVS_EC_ENCRYPT_SOFT_COMM_ERR = -536869098;

	public const int IMVS_EC_AUTH_SOLU_PASSWORD = -536868864;

	public const int IMVS_EC_AUTH_USER_PASSWORD = -536868863;

	public const int IMVS_EC_WARN_MODULE_INPUT_SUB = -536868608;

	public const int IMVS_EC_WARN_ALGORITHM = -536868607;

	public const int IMVS_EC_MODULE_ALGORITHM_INIT = -536866816;

	public const int IMVS_EC_MODEL_OPEN = -536866560;

	public const int IMVS_EC_MODEL_NOT_FOUND = -536866559;

	public const int IMVS_EC_MODEL_FORMAT = -536866558;

	public const int IMVS_EC_MODEL_BE_OCCUPIED = -536866557;

	public const int IMVS_EC_MODEL_DATA = -536866556;

	public const int IMVS_EC_MODEL_DATA_LENGTH = -536866555;

	public const string MODU_NAME_LOCALIMAGEVIEW = "LocalImageView";

	public const string MODU_NAME_CAMERAMODULE = "CameraModule";

	public const string MODU_NAME_SAVEIMAGE = "SaveImage";

	public const string MODU_NAME_HPFEATUREMATCHMODU = "IMVSHPFeatureMatchModu";

	public const string MODU_NAME_FASTFEATUREMATCHMODU = "IMVSFastFeatureMatchModu";

	public const string MODU_NAME_CIRCLEFINDMODU = "IMVSCircleFindModu";

	public const string MODU_NAME_LINEFINDMODU = "IMVSLineFindModu";

	public const string MODU_NAME_BLOBFINDMODU = "IMVSBlobFindModu";

	public const string MODU_NAME_CALIPERMODU = "IMVSCaliperModu";

	public const string MODU_NAME_CALIPEREDGEMODU = "IMVSCaliperEdgeModu";

	public const string MODU_NAME_EDGEWIDTHFINDMODU = "IMVSEdgeWidthFindModu";

	public const string MODU_NAME_FIXTUREMODU = "IMVSFixtureModu";

	public const string MODU_NAME_RECTFINDMODU = "IMVSRectFindModu";

	public const string MODU_NAME_PEAKFINDMODU = "IMVSPeakFindModu";

	public const string MODU_NAME_CALIPERCORNERMODU = "IMVSCaliperCornerModu";

	public const string MODU_NAME_PAIRLINEMODU = "IMVSPairLineModu";

	public const string MODU_NAME_L2CMEASUREMODU = "IMVSL2CMeasureModu";

	public const string MODU_NAME_C2CMEASUREMODU = "IMVSC2CMeasureModu";

	public const string MODU_NAME_P2CMEASUREMODU = "IMVSP2CMeasureModu";

	public const string MODU_NAME_P2LMEASUREMODU = "IMVSP2LMeasureModu";

	public const string MODU_NAME_L2LMEASUREMODU = "IMVSL2LMeasureModu";

	public const string MODU_NAME_P2PMEASUREMODU = "IMVSP2PMeasureModu";

	public const string MODU_NAME_CIRCLEFITMODU = "IMVSCircleFitModu";

	public const string MODU_NAME_LINEFITMODU = "IMVSLineFitModu";

	public const string MODU_NAME_INTENSITYMEASUREMODU = "IMVSIntensityMeasureModu";

	public const string MODU_NAME_PIXELCOUNTMODU = "IMVSPixelCountModu";

	public const string MODU_NAME_HISTTOOLMODU = "IMVSHistToolModu";

	public const string MODU_NAME_GEOMETRYCREATE = "GeometryCreate";

	public const string MODU_NAME_2DBCRMODU = "IMVS2dBcrModu";

	public const string MODU_NAME_BCRMODU = "IMVSBcrModu";

	public const string MODU_NAME_OCRMODU = "IMVSOcrModu";

	public const string MODU_NAME_VERICODEMODU = "IMVSVericodeModu";

	public const string MODU_NAME_CALIBBOARDCALIBMODU = "IMVSCalibBoardCalibModu";

	public const string MODU_NAME_NPOINTCALIBMODU = "IMVSNPointCalibModu";

	public const string MODU_NAME_CALIBTRANSFORMMODU = "IMVSCalibTransformModu";

	public const string MODU_NAME_SCALETRANSFORMMODU = "IMVSScaleTransformModu";

	public const string MODU_NAME_IMAGECORRECTCALIBMODU = "IMVSImageCorrectCalibModu";

	public const string MODU_NAME_IMAGEMORPHMODU = "IMVSImageMorphModu";

	public const string MODU_NAME_BINARYMODU = "IMVSBinaryModu";

	public const string MODU_NAME_IMAGEFILTERMODU = "IMVSImageFilterModu";

	public const string MODU_NAME_IMAGEENHANCEMODU = "IMVSImageEnhanceModu";

	public const string MODU_NAME_IMAGEMATHMODU = "IMVSImageMathModu";

	public const string MODU_NAME_IMAGESHARPNESSMODU = "IMVSImageSharpnessModu";

	public const string MODU_NAME_IMAGEFIXTUREMODU = "IMVSImageFixtureModu";

	public const string MODU_NAME_SHADECORRECTMODU = "IMVSShadeCorrectModu";

	public const string MODU_NAME_AFFINETRANSFORMMODU = "IMVSAffineTransformModu";

	public const string MODU_NAME_POLARUNWARPMODU = "IMVSPolarUnwarpModu";

	public const string MODU_NAME_COLOREXTRACTMODU = "IMVSColorExtractModu";

	public const string MODU_NAME_COLORMEASUREMODU = "IMVSColorMeasureModu";

	public const string MODU_NAME_COLORTRANSFORMMODU = "IMVSColorTransformModu";

	public const string MODU_NAME_IFMODULE = "IfModule";

	public const string MODU_NAME_BRANCHMODULE = "BranchModule_STD";

	public const string MODU_NAME_ANDMODULE = "AndModule";

	public const string MODU_NAME_FORMATMODULE = "FormatModule";

	public const string MODU_NAME_CALCULATORMODULE = "CalculatorModule";

	public const string MODU_NAME_STRINGCOMPAREMODULE = "StringCompareModule";

	public const string MODU_NAME_SHELLMODULE = "ShellModule";

	public const string MODU_NAME_POINTSETMODU = "PointSetMODU_STD";

	public const string MODU_NAME_OCRDLMODU = "IMVSOcrDlModu";

	public const string MODU_NAME_CNNFLAWMODU = "IMVSCnnFlawModu";

	public const string MODU_NAME_CNNCHARDETECTMODU = "IMVSCnnCharDetectModu";

	public const string MODU_NAME_CNNCLASSIFYMODU = "IMVSCnnClassifyModu";

	public const string MODU_NAME_CNNDETECTMODU = "IMVSCnnDetectModu";

	public const string MODU_NAME_CNNTRAINTOOLMODU = "IMVSCnnTrainToolModu";

	public const string MODU_NAME_CNNCHARDETECTMODUC = "IMVSCnnCharDetectModuC";

	public const string MODU_NAME_CNNCLASSIFYMODUC = "IMVSCnnClassifyModuC";

	public const string MODU_NAME_CNNDETECTMODUC = "IMVSCnnDetectModuC";

	public const string MODU_NAME_BRANCHSTRINGCPMOLD = "BranchStringCpm";

	public const string MODU_NAME_FRAMEMEANMODU = "IMVSFrameMeanModu";

	public const string MODU_NAME_IMAGECALIBMODU = "IMVSImageCalibModu";

	public const string MODU_NAME_IMAGECOMBINEPROCESSMODU = "IMVSImageCombineProcessModu";

	public const string MODU_NAME_IMAGENORMLIZEMODU = "IMVSImageNormlizeModu";

	public const string MODU_NAME_MARKINSPMODU = "IMVSMarkInspModu";

	public const string MODU_NAME_REGIONCOPYMODU = "IMVSRegionCopyModu";

	public const string MODU_NAME_READDATASMODULE = "ReadDatasModule";

	public const string MODU_NAME_SAVETEXTMODULE = "SaveTextModule";

	public const string MODU_NAME_SENDDATASMODULE = "SendDatasModule";

	public const string MODU_NAME_TIMESTATISTICMODULE = "TimeStatisticModule";

	public const string MODU_NAME_CAMERAMAPMODU = "IMVSCameraMapModu";

	public const string MODU_NAME_SINGLEPOINTALIGNMODU = "IMVSSinglePointAlignModu";

	public const string MODU_NAME_MULTIPOINTALIGNMODU = "IMVSMultiPointAlignModu";

	public const string MODU_NAME_LINEALIGNMODU = "IMVSLineAlignModu";

	public const string MODU_NAME_CIRCLEEDGEINSPMODU = "IMVSCircleEdgeInspModu";

	public const string MODU_NAME_LINEEDGEINSPMODU = "IMVSLineEdgeInspModu";

	public const string MODU_NAME_CIRCLEEDGEPAIRINSPMODU = "IMVSCircleEdgePairInspModu";

	public const string MODU_NAME_LINEEDGEPAIRINSPMODU = "IMVSLineEdgePairInspModu";

	public const string MODU_NAME_EDGEINSPGROUPMODU = "IMVSEdgeInspGroupModu";

	public const string MODU_NAME_EDGEPAIRINSPGROUPMODU = "IMVSEdgePairInspGroupModu";

	public const string MODU_NAME_EDGEFLAWINSPMODU = "IMVSEdgeFlawInspModu";

	public const string MODU_NAME_EDGEPAIRFLAWINSPMODU = "IMVSEdgePairFlawInspModu";

	public const string MODU_NAME_BRANCHSTRINGCPML = "BranchStringCpmL";

	public const string MODU_NAME_IMAGEBUFFERMODULE = "ImageBufferModule";

	public const string MODU_NAME_GRAYMATCHMODU = "IMVSGrayMatchModu";

	public const string MODU_NAME_COLORDISTINGUISHMODU = "IMVSColorDistinguishModu";

	public const string MODU_NAME_IMAGECORRECTMANUALMODU = "IMVSImageCorrectManualModu";

	public const string MODU_NAME_CAMERAIOMODULE = "CameraIOModule";

	public const string MODU_NAME_IMAGESOURCEMODULE = "ImageSourceModule";

	public const string MODU_NAME_LIGHTMODULE = "LightModule";

	public const string MODU_NAME_QUADRANGEFINDMODULE = "IMVSQuadrangleFindModu";

	public const string MODU_NAME_LINEFINDGROUPMODULE = "IMVSLineFindGroupModu";

	public const string MODU_NAME_MULTILINEFINDMODULE = "IMVSMultiLineFindModu";

	public const string MODU_NAME_MAPCALIBMODULE = "IMVSMapCalibModu";

	public const string MODU_NAME_NIMGCALIBMODULE = "IMVSNImgCalibModu";

	public const string MODU_NAME_IMGSTITCHMODULE = "IMVSImgStitchCalibModu";

	public const string MODU_NAME_GEOMETRICTRANSFORMMODULE = "IMVSGeometricTransformModu";

	public const string MODU_NAME_DATASETMODULE = "DataSetModule";

	public const string MODU_NAME_DATAASSEMBLEMODULE = "DataAssembleModule";

	public const string MODU_NAME_DATAANALYSISMODULE = "DataAnalysisModule";

	public const string MODU_NAME_CNNSINGLECHARDETECTMODU = "IMVSCnnSingleCharDetectModu";

	public const string MODU_NAME_CNNSINGLECHARDETECTMODUC = "IMVSCnnSingleCharDetectModuC";

	public const string MODU_NAME_GROUPMODULE = "IMVSGroup";

	public const string MODU_NAME_MARKFINDMODULE = "IMVSMarkFindModu";

	public const string MODU_NAME_BLOBFINDLABELSMODU = "IMVSBlobFindLabelsModu";

	public const string MODU_NAME_2DGRADEMODU = "IMVS2dGradeModu";

	public const string MODU_NAME_GLUEPATHCONDUCTMODU = "IMVSGluePathConductModu";

	public const string MODU_NAME_BRANCHENDMODU = "BranchEndModule";

	public const string MODU_NAME_COMMTRIGGERMODU = "CommTriggerModule";

	public const string MODU_NAME_OCRDLMODUC = "IMVSOcrDlModuC";

	public const string MODU_NAME_CNNCODERECGMODU = "IMVSCnnCodeRecgModu";

	public const string MODU_NAME_CNNCODERECGMODUC = "IMVSCnnCodeRecgModuC";

	public const string MODU_NAME_CNNRETRIEVALMODU = "IMVSCnnRetrievalModu";

	public const string MODU_NAME_CNNRETRIEVALMODUC = "IMVSCnnRetrievalModuC";

	public const int IMVS_PF_MAX_MODULE_NAME_LENGTH = 64;

	public const int IMVS_PF_MAX_MODULE_DISPLAY_NAME_LENGTH = 256;

	public const int IMVS_PF_MAX_MODULE_NUM = 2064;

	public const int IMVS_PF_MAX_MODULE_PARAM_NUM = 128;

	public const uint IMVS_PF_STATUS_FILTER_RECEIVE = 1u;

	public const uint IMVS_PF_STATUS_FILTER_NOT_RECEIVE = 0u;

	public const int IMVS_PF_MAX_DATATYPE_NUM = 32;

	public const int IMVS_PF_MAX_MODULE_PARAMNAME_LENGTH = 128;

	public const int IMVS_PF_MAX_MODULE_RESVALUE_LENGTH = 4096;

	public const int IMVS_PF_MAX_MODULE_PARAMVALUE_LENGTH = 512;

	public const string IMVS_PF_INPUT_NO_PASSWORD = "";

	public const uint IMVS_PF_DEFAULT_WAITTIME = 10000u;

	public const int IMVS_PF_MAX_IMPORT_NUM = 16;

	public const uint IMVS_PF_STATUS_HAS_PASSWORD = 1u;

	public const uint IMVS_PF_STATUS_HAS_NO_PASSWORD = 0u;

	public const uint IMVS_PF_STATUS_PLATFORM_SHOW = 1u;

	public const uint IMVS_PF_STATUS_PLATFORM_HIDE = 0u;

	public const int IMVS_PF_MAX_PATH_LENGTH = 260;

	public const int IMVS_PF_PASSWORD_LENGTH = 32;

	public const int IMVS_PF_VERSION_LENGTH = 32;

	public const int IMVS_PF_MAX_PROCESS_NAME_LENGTH = 64;

	public const int IMVS_PF_MAX_PROCESS_NUM = 1000;

	public const int IMVS_PF_CHAR_RES_SIZE = 2;

	public const int IMVS_PF_IMG_FORMAT_MONO8 = 17301505;

	public const int IMVS_PF_IMG_FORMAT_RGB24 = 35127316;

	public const int IMVS_PF_STATUS_PROCESS_SHIELD = 1;

	public const int IMVS_PF_STATUS_PROCESS_ENABLE = 0;

	public const uint IMVS_PF_ALL_MODULE_CTRL_CALLBACK = 30000u;

	public const int IMVS_PF_IMAGE_BUFFER_NUM = 5;

	public const uint IMVS_PF_STOP_CALLBACK_BYDICTIONARY = 1u;

	public const int IMVS_PF_CAMPICINFO_LIST_NUM = 256;

	public const int IMVS_PF_MAX_ATTACH_FRONTWND_NUM = 16;

	public const uint IMVS_PF_MODULE_GLOBAL_VAR = 13000u;

	public const uint IMVS_PF_STATUS_CALLBACK_START = 1u;

	public const uint IMVS_PF_STATUS_CALLBACK_STOP = 0u;

	public const int IMVS_PF_MAX_FLAW_SCORE_IMAGE_NUM = 8;

	public const int IMVS_PF_MAX_PARAM_NAME_LENGTH = 128;

	public const int IMVS_PF_MODURES_TYPE_INT = 1;

	public const int IMVS_PF_MODURES_TYPE_FLOAT = 2;

	public const int IMVS_PF_MODURES_TYPE_STRING = 3;

	public const int IMVS_PF_MODURES_TYPE_IMAGE = 4;

	public const int IMVS_PF_MODURES_TYPE_CHUNK = 5;

	public const int IMVS_PF_MODURES_TYPE_BYTEDATA = 6;

	public const uint IMVS_PF_IMPORT_TYPE_TEMP = 1u;

	public const uint IMVS_PF_IMPORT_TYPE_FONT = 2u;

	public const uint IMVS_PF_IMPORT_TYPE_CALIB = 3u;

	public const uint IMVS_PF_IMPORT_TYPE_DLN = 4u;

	public const uint IMVS_PF_IMPORT_TYPE_IMAGE = 5u;

	public const uint IMVS_PF_IMPORT_TYPE_MARKINSP = 6u;

	public const uint IMVS_PF_IMPORT_TYPE_EDGEFLAW = 7u;

	public const uint IMVS_PF_IMPORT_TYPE_COLORDISTINGUISH = 8u;

	public static Dictionary<string, object> m_dicModuResultInfo = new Dictionary<string, object>();
}
