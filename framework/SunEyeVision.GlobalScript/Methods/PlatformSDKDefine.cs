using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.GlobalScript.Methods;

public class PlatformSDKDefine
{
	public struct IMVS_PLATFORM_BASIC_INFO
	{
		public uint nIp;

		public ushort nPort;

		public uint nPubIp;

		public ushort nPubPort;

		public uint nNetAdapterIp;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] strUserName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public byte[] strPassWord;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] strVendorName;

		public uint nMacLow;

		public ushort nMacHigh;

		public uint nClientType;

		public uint nServerType;

		public uint nHandleType;

		public uint nServerRepIp;

		public ushort nServerRepPort;

		public int nServerProcID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public uint[] nReserved;
	}

	public struct IMVS_CAMERA_PIC_INFO
	{
		public int nCameraId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 780)]
		public byte[] szLocalPicPath;
	}

	public struct IMVS_CAMERA_PIC_INFO_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256, ArraySubType = UnmanagedType.Struct)]
		public IMVS_CAMERA_PIC_INFO[] stCamPicInfoList;

		public int nTimeout;

		public int nIsAllModuRun;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public enum E_REPORT_RESULT_TYPE
	{
		REPORT_RESULT_TYPE_INVALID,
		REPORT_RESULT_TYPE_NONE,
		REPORT_RESULT_TYPE_ALL,
		REPORT_RESULT_TYPE_PART
	}

	public struct IMVS_SET_BINARY_DATA_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strName;

		public IntPtr pBinaryData;

		public uint nBinaryLenth;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_GET_BINARY_DATA_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strName;

		public uint nBinaryDataMallocSize;

		public IntPtr pBinaryData;

		public uint nBinaryLength;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_GET_BINARY_LENGTH_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strName;

		public uint nBinaryLength;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public const int IMVS_MAX_USERNAME_LENGTH = 16;

	public const int IMVS_MAX_PASSWORD_LENGTH = 32;

	public const int IMVS_MAX_VENDORNAME_LENGTH = 16;

	public const int IMVS_BINARY_DATA_PARAM_LENGTH = 256;

	public const int IMVS_CAMPICINFO_LIST_NUM = 256;

	public const int IMVS_MAX_PATH_UTF8_LENGTH = 780;
}
