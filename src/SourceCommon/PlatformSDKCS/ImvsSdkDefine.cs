using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.ExternalCall.Common;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class ImvsSdkDefine
{
	public enum IMVS_MODULE_TYPE
	{
		IMVS_ENUM_MODULE_TYPE_NORMAL = 0,
		IMVS_ENUM_MODULE_TYPE_PROCESS_CONTROL = 1,
		IMVS_ENUM_MODULE_TYPE_LOOP_CONTROL = 2,
		IMVS_ENUM_MODULE_TYPE_GLOBAL_COMMUNICATION = 3,
		IMVS_ENUM_MODULE_TYPE_GLOBAL_QUEUE = 4,
		IMVS_ENUM_MODULE_TYPE_GLOBAL_VARIABLE = 5,
		IMVS_ENUM_MODULE_TYPE_GLOBAL_CAMERA = 6,
		IMVS_ENUM_MODULE_TYPE_GLOBAL_LIGHT = 7,
		IMVS_ENUM_MODULE_TYPE_GROUP = 20
	}

	public enum IMVS_IMPORT_MODULE_DATA_TYPE
	{
		IMVS_PF_IMPORT_TYPE_TEMP = 1,
		IMVS_PF_IMPORT_TYPE_FONT,
		IMVS_PF_IMPORT_TYPE_CALIB,
		IMVS_PF_IMPORT_TYPE_DLN,
		IMVS_PF_IMPORT_TYPE_IMAGE,
		IMVS_PF_IMPORT_TYPE_MARKINSP,
		IMVS_PF_IMPORT_TYPE_EDGEFLAW,
		IMVS_PF_IMPORT_TYPE_COLORRECOGNITION,
		IMVS_PF_IMPORT_TYPE_MARKFIND,
		IMVS_PF_IMPORT_TYPE_GLUEPATHCONDUCT,
		IMVS_PF_IMPORT_TYPE_IMGSTITCHCALIB,
		IMVS_PF_IMPORT_TYPE_INSPECT
	}

	public enum IMVS_PIXEL_FORMAT
	{
		IMVS_UNDEFINE,
		IMVS_MONO8,
		IMVS_RGB24
	}

	[Serializable]
	public struct IMVS_INPUT_INFO
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string strInput;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_INPUT_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public IMVS_INPUT_INFO[] astInputInfoList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_OUTPUT_INFO
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string strOutput;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_OUTPUT_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public IMVS_OUTPUT_INFO[] astOutputInfoList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_PROCESS_INFO
	{
		public uint nProcID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strProcName;

		public uint nModuleType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strProcGUID;

		public int nInitErrorCode;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_MODULE_INFO
	{
		public uint nNodeID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strDisplayName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strModuleName;

		public uint nIsFatherLoop;

		public uint nAlgorithmInitResult;

		public uint nProcessID;

		public uint nModuleType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strModuleGUID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_DONGLE_INFO
	{
		public int nDongleStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] strDongleType;

		public int nCameraNum;

		public int nRemainTime;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_SERVER_INFO
	{
		public uint nServerStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
		public IMVS_MODULE_INFO[] astModuleInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_PROCESS_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
		public IMVS_PROCESS_INFO[] astProcessInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_SUBSCRIBE_INFO
	{
		public uint nSubModuleID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strSubInput;

		public uint nPubModuleID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strPubOutput;

		public uint nIsPubConstant;

		public uint nIndexModuleID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string strIndex;

		public uint nIsIndexConstant;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_SUBSCRIBE_BASIC_INFO
	{
		public uint nSubModuleID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string strParamName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_PUBLISH_BASIC_INFO
	{
		public uint nPubModuleID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string strParamName;

		public uint nIsPubConstant;

		public uint nIndexModuleID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string strIndexContent;

		public uint nIsIndexConstant;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_SUBSCRIBE_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
		public IMVS_SUBSCRIBE_INFO[] astSubscribeInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_PLATFORM_DETAILED_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 780)]
		public byte[] strSolutionPath;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public byte[] strPassWord;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_AUTO_LOAD_SOLUTION_INFO
	{
		public uint nIfAutoLoad;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 780)]
		public byte[] strSolutionPath;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public byte[] strPassWord;

		public uint nExecuteStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_PLATFORM_BASIC_INFO
	{
		public uint nIp;

		public ushort nPort;

		public uint nSdkIp;

		public ushort nSdkPort;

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

		public uint nServerProcID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public uint[] nReserved;
	}

	public struct IMVS_PLATFORM_BASIC_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public IMVS_PLATFORM_BASIC_INFO[] astPlatformBasicInfo;
	}

	public enum IMVS_OUTPUT_PlATFORM_INFO_TYPE
	{
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_ERROR = 0,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_MODULE = 1,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_SUBSCRIBE = 2,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_UNSUBSCRIBE = 3,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_UNREGISTER = 4,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_MODULE_RESULT = 5,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_MODULE_UPDATE = 6,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_MODULE_RESTART_BEGIN = 7,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_MODULE_RESTART_END = 8,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_DONGLE = 9,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_SERVER = 10,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_MODULE_RESULT_FLAG = 11,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_HEART = 12,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_MODULE_RESULT_EXTRA_INFO = 13,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_MODULE_WORK_STATUS = 14,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_MODULE_XML_INFO = 15,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_SOLUTION_SAVE_BEGIN = 16,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_SOLUTION_SAVE_END = 17,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_SOLUTION_SAVE_PROCESS = 18,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_SOLUTION_LOAD_BEGIN = 19,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_SOLUTION_LOAD_END = 20,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_SOLUTION_LOAD_PROCESS = 21,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_SOLUTION_LOAD_INTERFACE_FILE = 22,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_MODULE_RESULT_EX = 23,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_CAMERA_COLLECT = 24,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_COMMUNICATION_CONNECT = 25,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_HB_CLIENT = 256,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_HB_MODU = 257,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_START_CONTINUOUSLY = 258,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_STOP_EXECUTE = 259,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_START_RUN = 260,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_SOLUTION_SAVE_THIRD = 261,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_SOLUTION_LOAD_DEVELOPER_DATA = 262,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_PROCEDURE_REGISTER_INFO = 769,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_ALGORITHM_INIT_RESULT = 770,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_PROCESS_START_CONTINUOUSLY = 771,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_PROCESS_STOP_EXECUTE = 772,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_DETAIL_PLATFORM_BEGIN_INFO = 773,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_PLATFORM_PROCESS_INFO = 774,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_DETAIL_PLATFORM_END_INFO = 775,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_RESOURCE_USAGE_INFO = 776,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_SP_PROXY_CRASH = 777,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_GLOBALSCRIPT_CRASH = 784,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_GLOBALSCRIPT_REPORT_DATA = 785,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_LOAD_MODULE_WARN_INFO = 786,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_EXECUTE_STATE_AFTER_LOAD_INFO = 787,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_PROCEDURE_UNREGISTER_INFO = 788,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_EXPORT_GROUP_BEGIN = 789,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_EXPORT_GROUP_END = 790,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_EXPORT_GROUP_PROGRESS = 791,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_IMPORT_GROUP_BEGIN = 792,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_IMPORT_GROUP_END = 793,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_IMPORT_GROUP_PROGRESS = 800,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_IMPORT_GROUP_NAME_NEWID = 801,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_IMPORT_GROUP_INTERFACE_FILE = 802,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_UPDATE_PROCESS_NAME = 803,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_UPDATE_MODULE_NAME = 804,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_EXPORT_PROCESS_BEGIN = 805,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_EXPORT_PROCESS_END = 806,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_EXPORT_PROCESS_PROGRESS = 807,
		IMVS_ENUM_OUTPUT_PLATFORM_INFO_IMPORT_PROCESS_BEGIN = 808,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_IMPORT_PROCESS_END = 809,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_IMPORT_PROCESS_PROGRESS = 816,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_IMPORT_PROCESS_INTERFACE_FILE = 817,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_IMPORT_PROCESS_NEW_NAME_ID = 818,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_TAKEOVER_PRC_INTERFACE_FILE = 819,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_TAKEOVER_SOL_INTERFACE_FILE = 820,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_IMPORT_PROCESS_IGNOREGLOBALVAR = 821,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_UI_GLOBAL_PROCESS_OBJECT_ID = 822,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_IMPORT_PROCESS_GET_UIDATA = 823,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_IMPORT_GROUP_GET_UIDATA = 824,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_REPORT_MODULE_STATUS_INFO = 825,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_REPORT_CLOSE_SOLUTION_INFO = 832,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_REPORT_FRAME_LOSS_INFO = 1280,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_REPORT_COMMU_RECV_DATA_INFO = 1024,
		IMVS_ENUM_OUTPUT_PlATFORM_INFO_REPORT_COMMU_DEVICE_STATUS_INFO = 1025
	}

	public enum IMVS_REPORT_RESULT_TYPE
	{
		REPORT_RESULT_TYPE_INVALID,
		REPORT_RESULT_TYPE_NONE,
		REPORT_RESULT_TYPE_ALL,
		REPORT_RESULT_TYPE_PART
	}

	public struct IMVS_OUTPUT_PLATFORM_INFO
	{
		public uint nInfoType;

		public IntPtr pData;

		public uint nDataSize;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_RESULT_FLAG_INFO
	{
		public uint nFlagType;

		public uint nResultNum;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string strPubAddress;

		public uint nIsSelfExecute;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_UNREGISTER_INFO
	{
		public uint nPubIp;

		public ushort nPubPort;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_EXCEPTION_HB_MODULE_INFO
	{
		public uint nClientStatus;

		public uint nModuleID;

		public uint nProcessID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		private byte[] strModuleName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		private byte[] strDisPlayName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_RESULT_PARAM_VALUE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamValue;
	}

	public struct IMVS_PROC_CONTIEXECUTE_INFO
	{
		public uint nProcessID;

		public uint nProcRunStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_PROC_CONTIEXECUTE_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
		public IMVS_PROC_CONTIEXECUTE_INFO[] stProcExecuteInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_STATUS_START_CONTINUOUSLY_INFO
	{
		private uint nStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_STATUS_STOP_INFO
	{
		private uint nStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_STATUS_PROCESS_STOP_INFO
	{
		private uint nStatus;

		public uint nProcessID;

		public uint nStopAction;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
		public uint[] nReserved;
	}

	public struct IMVS_STATUS_START_RUN_INFO
	{
		private uint nStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_STATUS_PROCESS_START_CONTINUOUSLY_INFO
	{
		public uint nStatus;

		public uint nProcessID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_RESULT_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
		public string strCycleID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string strParamType;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
		public string strValueNum;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
		public string strValueStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 200)]
		public IMVS_RESULT_PARAM_VALUE[] stResultParamValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_RESULT_EXTRA_INFO
	{
		public uint nStatus;

		public uint nCycleID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string strPubAddress;

		public float fModuleTime;

		public float fAlgorithmTime;

		public float fCallBackTime;

		public float fCallBackGetTime;

		public float fCallBackSetTime;

		public float fTotalCycleTime;

		public float fTimeTestA;

		public float fTimeTestB;

		public float fTimeTestC;

		public float fTimeTestD;

		public float fTimeTestE;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_WORK_STAUS
	{
		public uint nWorkStatus;

		public uint nProcessID;

		public uint nIsTimeValid;

		public float fProcessTime;

		public uint nExecuteCount;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] strReCommand;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
		public uint[] nReserved;
	}

	public struct IMVS_IO_PARAM
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string strName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string strStructName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
		public string strValueType;

		public uint nIsForce;

		public uint nIsShow;
	}

	public struct IMVS_IO_PARAM_LIST
	{
		public uint nParamNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public IMVS_IO_PARAM[] astModuleParam;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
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

	public struct IMVS_GET_BINARY_LENGTH_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strName;

		public uint nBinaryLength;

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

	public struct IMVS_XML_INFO
	{
		public uint nModuleID;

		public IMVS_IO_PARAM_LIST stInputParamList;

		public IMVS_IO_PARAM_LIST stOutputParamList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public enum CLIENT_TYPE
	{
		CLIENT_TYPE_VISIONMASTER,
		CLIENT_TYPE_THIRD,
		CLIENT_TYPE_GLOBALSCRIPT
	}

	public struct IMVS_SOLUTION_SAVE_BEGEIN_INFO
	{
		public uint nClientType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 780)]
		public byte[] strSolPath;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_SOLUTION_SAVE_END_INFO
	{
		public uint nClientType;

		public uint nStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 780)]
		public byte[] strSolPath;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_SOLUTION_SAVE_PROCESS_INFO
	{
		public uint nProcess;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_SOLUTION_LOAD_BEGEIN_INFO
	{
		public uint nClientType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 780)]
		public byte[] strSolPath;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_SOLUTION_LOAD_END_INFO
	{
		public uint nClientType;

		public uint nStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 780)]
		public byte[] strSolPath;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_SOLUTION_LOAD_PROCESS_INFO
	{
		public uint nProcess;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_STATUS_TAKEOVER_INFO
	{
		public uint nTakeoverStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_DETAIL_PLATFORM_BEGIN_INFO
	{
		public uint nClientType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_DETAIL_PLATFORM_END_INFO
	{
		public uint nClientType;

		public uint nStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_SOLUTION_LOAD_INTERFACE_FILE_INFO
	{
		public IntPtr pData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_STRING_VALUE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
		public byte[] strValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_STRING_VALUE_EX
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_CHUNK_VALUE_EX
	{
		public IntPtr pData;

		public uint nLen;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string strValue;

		public uint nUseRealData;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_BYTEDATA_VALUE_EX
	{
		public IntPtr pData;

		public uint nLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_BYTEDATA_VALUE_EX_Data
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4096)]
		public string strValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public class IMVS_MODULE_CHUNK_VALUE_EX_Data
	{
		public bool IsMemory;

		internal int Size;

		public string MemoryAddress;

		internal IntPtr MemoryPtr;

		private bool _failed;

		private object _lock = new object();

		private IntPtr pData;

		private bool FillFailed => _failed;

		public void FillData()
		{
			lock (_lock)
			{
				if (FillFailed || pData != IntPtr.Zero)
				{
					return;
				}
				try
				{
					if (IsMemory)
					{
						pData = GetByteFromMemoryAddress(MemoryAddress, out var lenth);
						Size = lenth;
						IsMemory = false;
					}
					else if (MemoryPtr == IntPtr.Zero)
					{
						_failed = true;
					}
					else
					{
						pData = GetByteFromMemoryIntptr(MemoryPtr, Size);
					}
				}
				catch (Exception)
				{
					_failed = true;
				}
			}
		}

		public IntPtr GetData(out int lenth)
		{
			lock (_lock)
			{
				FillData();
				lenth = Size;
				return FillFailed ? IntPtr.Zero : pData;
			}
		}

		public byte[] GetData()
		{
			IntPtr data = GetData(out var lenth);
			if (data != IntPtr.Zero)
			{
				byte[] array = new byte[lenth];
				Marshal.Copy(data, array, 0, lenth);
				return array;
			}
			return null;
		}
	}

	public struct IMVS_MODULE_RESULT_INFO_EX
	{
		public int nValueStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		public int nParamType;

		public int nValueNum;

		public IntPtr pIntValue;

		public IntPtr pFloatValue;

		public IntPtr pStringValue;

		public IntPtr pImageValue;

		public IntPtr pChunkValue;

		public IntPtr pByteValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_RESULT_INFO_EX_Data
	{
		public int nValueStatus;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string strParamName;

		public int nParamType;

		public int nValueNum;

		public int[] pIntValue;

		public float[] pFloatValue;

		public IMVS_MODULE_STRING_VALUE_EX[] pStringValue;

		public IMVS_MODULE_CHUNK_VALUE_EX_Data[] pImageValue;

		public IMVS_MODULE_CHUNK_VALUE_EX_Data[] pChunkValue;

		public IMVS_MODULE_BYTEDATA_VALUE_EX_Data[] pByteValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_RESULT_RESERVED_INFO
	{
		public int nArrivalTimeStampLow;

		public int nArrivalTimeStampHigh;

		public int nLeaveTimeStampLow;

		public int nLeaveTimeStampHigh;

		public long nRstTime;

		public int nMilliSec;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 61)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_RESULT_INFO_LIST_EX
	{
		public uint nStatus;

		public uint nErrorCode;

		public uint nCycleID;

		public uint nModuleID;

		public float fModuleTime;

		public float fAlgorithmTime;

		public uint bInCycle;

		public IntPtr pstrModuleName;

		public IntPtr pstrDisplayName;

		public IntPtr pstResultReservedInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 7)]
		public IntPtr[] pReserved;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string strPubAddress;

		public uint bIsSelfExecute;

		public uint nExecuteCount;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
		public uint[] nReserved;

		public int nResultNum;

		public IntPtr pInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] strReCommand;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReservedEx;
	}

	public struct IMVS_CAMERA_COLLECT_INFO
	{
		public uint nCameraID;

		public uint nFrameNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strCameraSN;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_CAMERA_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strCameraName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strCameraSN;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_CAMERA_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public IMVS_CAMERA_INFO[] astCameraInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_COMMUNICATION_CONNECT_INFO
	{
		public uint nDeviceStatus;

		public uint nDeviceID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_CUSTOM_SUBSCRIBE_INFO
	{
		public int nIfDelete;

		public int nOutputType;

		public int nSubProcessID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strInputParamName;

		public int nPubModuleID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strOutputParamName;

		public int nIsPubConstant;

		public int nIndexModuleID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strIndexContent;

		public int nIsIndexConstant;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_VARIABLE_PARAM_VALUE
	{
		public int nModuleId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] chParamName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] nReserved;
	}

	public struct IMVS_CUSTOM_SUBSCRIBE_VALUE
	{
		public int nOutputType;

		public int nVarType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] chOutputName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] chConstantValue;

		public IMVS_VARIABLE_PARAM_VALUE stVariableValue;
	}

	public struct IMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST
	{
		public int nOutputNum;

		public int nTotalNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
		public IMVS_CUSTOM_SUBSCRIBE_VALUE[] stCustomSubInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public int[] nReservedEx;
	}

	public struct IMVS_MODULE_RESULT_INFO_LIST_EX_Data
	{
		public uint nStatus;

		public uint nErrorCode;

		public uint nCycleID;

		public uint nModuleID;

		public float fModuleTime;

		public float fAlgorithmTime;

		public uint bInCycle;

		public uint bIsSelfExecute;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string strPubAddress;

		public uint nExecuteCount;

		public DateTime dtEndTime;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
		public uint[] nReserved;

		public int nResultNum;

		public IMVS_MODULE_RESULT_INFO_EX_Data[] pInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] strReCommand;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReservedEx;
	}

	public struct IMVS_SOLUTION_VERSION_INFO
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string strTargetSolutionInfo;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string strCurrentSolutionInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_FILE_VERSION_INFO
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string strCurrentVesionInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_BASIC_INFO
	{
		public uint nModuleID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strDisplayName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strModuleName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_BASIC_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024, ArraySubType = UnmanagedType.Struct)]
		public IMVS_MODULE_BASIC_INFO[] astModuleInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_RESOURCE_USAGE_INFO
	{
		public int nMemUsage;

		public int nCPUUsage;

		public int nHardSpace;

		public int nNetWorkUsage;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_ADD_MODULE_INFO_LIST
	{
		public int nAddNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1020, ArraySubType = UnmanagedType.Struct)]
		public int[] nAddModuleID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_DEL_MODULE_INFO_LIST
	{
		public int nDelNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1020, ArraySubType = UnmanagedType.Struct)]
		public int[] nDelModuleID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_ALGORITHM_INIT_RESULT_INFO
	{
		public uint nModuleID;

		public uint nType;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 1024)]
		public string strTransData;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_COMMU_REPORT_DATA_INFO
	{
		public int nType;

		public IntPtr pData;

		public int nLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_PROXY_CRASH_SP_INFO
	{
		public int nHasSolStatu;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_GLOBALSCRIPT_CRASH_INFO
	{
		public uint nStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_GLOBALSCRIPT_REPORTDATA_INFO
	{
		public IntPtr pData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_LOAD_MODULE_ERROR_INFO_LIST
	{
		public uint nClientType;

		public uint nModuleNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024, ArraySubType = UnmanagedType.Struct)]
		public IMVS_LOAD_MODULE_ERROR_INFO[] astLoadModuErrInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_LOAD_MODULE_ERROR_INFO
	{
		public uint nModuleID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strModuleName;

		public int nErrorCode;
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

	public struct IMVS_PROCEDURE_CUSTOM_RUN_POLICY
	{
		public int nProcessID;

		public int nThreadNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] chCpuCore;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_PROCEDURE_CUSTOM_RUN_POLICY_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32, ArraySubType = UnmanagedType.Struct)]
		public IMVS_PROCEDURE_CUSTOM_RUN_POLICY[] stPolicyList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public enum IMVS_PROCEDURE_RUN_POLICY_TYPE
	{
		PROCEDURE_RUN_POLICY_INVALID,
		PROCEDURE_RUN_POLICY_HIGH_SPEED,
		PROCEDURE_RUN_POLICY_CUSTOM,
		PROCEDURE_RUN_POLICY_TIME_STABILITY
	}

	public struct IMVS_PROCEDURE_RUN_POLICY
	{
		public int nRunPolicy;

		public int nCustomIndex;

		public IMVS_PROCEDURE_CUSTOM_RUN_POLICY_LIST stCustomRunPolicy;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_PROCESSOR_INFO
	{
		public int nLogicProcessorNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] strReserved;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_EXECUTE_STATE_AFTER_LOAD_INFO
	{
		public int nStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_GROUP_MODULE_INFO
	{
		public uint nGroupId;

		public int nSonModuNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024, ArraySubType = UnmanagedType.U4)]
		public uint[] anModuleId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_EXPORT_GROUP_BEGIN_INFO
	{
		public uint nClientType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_EXPORT_GROUP_END_INFO
	{
		public uint nGroupId;

		public uint nClientType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 780)]
		public byte[] strGroupPath;

		public int nErrorCode;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_EXPORT_GROUP_PROGRESS_INFO
	{
		public uint nProgress;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_IMPORT_GROUP_BEGIN_INFO
	{
		public uint nClientType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_IMPORT_GROUP_END_INFO
	{
		public uint nProcessId;

		public uint nClientType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 780)]
		public byte[] strGroupPath;

		public int nErrorCode;

		public uint nGroupNewId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strGroupNewName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_IMPORT_GROUP_PROGRESS_INFO
	{
		public uint nProgress;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_GROUP_NEW_MODULEID_NAME_INFO
	{
		public uint nNewModuID;

		public uint nOldModuID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strModuNewName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_GROUP_NEW_MODULEID_NAME_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024, ArraySubType = UnmanagedType.Struct)]
		public IMVS_GROUP_NEW_MODULEID_NAME_INFO[] astModuIdGUID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_GROUP_IMPORT_INTERFACE_FILE_INFO
	{
		public IntPtr pData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	public struct IMVS_GROUP_IO_INFO
	{
		public uint nValueType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;
	}

	public struct IMVS_GROUP_IO_INFO_LIST
	{
		public uint nGroupId;

		public uint nInputNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024, ArraySubType = UnmanagedType.Struct)]
		public IMVS_GROUP_IO_INFO[] stGroupInput;

		public uint nOutputNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024, ArraySubType = UnmanagedType.Struct)]
		public IMVS_GROUP_IO_INFO[] stGroupOutput;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_PROCEDURE_IO_INFO
	{
		public uint nValueType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;
	}

	public struct IMVS_PROCEDURE_IO_INFO_LIST
	{
		public uint nProcedureId;

		public uint nInputNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024, ArraySubType = UnmanagedType.Struct)]
		public IMVS_PROCEDURE_IO_INFO[] stProcInput;

		public uint nOutputNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024, ArraySubType = UnmanagedType.Struct)]
		public IMVS_PROCEDURE_IO_INFO[] stProcOutput;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public enum IMVS_ENUM_SUBSCRIBE_INDEX_TYPE
	{
		SUBSCRIBE_INDEX_INVALID,
		SUBSCRIBE_INDEX_ALL,
		SUBSCRIBE_INDEX_CONSTANT,
		SUBSCRIBE_INDEX_VARIABLE
	}

	public struct IMVS_SUBSCRIBE_MODULE_PARAM_INFO
	{
		public int nModuleId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byParamName;
	}

	public struct IMVS_VARIABLE_VALUE_INFO
	{
		public IMVS_ENUM_SUBSCRIBE_INDEX_TYPE eIndexType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strIndexConstant;

		public IMVS_SUBSCRIBE_MODULE_PARAM_INFO stIndexVariable;

		public IMVS_SUBSCRIBE_MODULE_PARAM_INFO stModuleParam;
	}

	public enum IMVS_ENUM_SUBSCRIBE_VAR_TYPE
	{
		SUBSCRIBE_VAR_INVAlID,
		SUBSCRIBE_VAR_CONSTANT,
		SUBSCRIBE_VAR_GLOBAL,
		SUBSCRIBE_VAR_VARIABLE
	}

	public struct IMVS_SUBSCRIBE_MODU_PARAM_INFO
	{
		public IMVS_ENUM_SUBSCRIBE_VAR_TYPE eVarType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strConstantValue;

		public IMVS_VARIABLE_VALUE_INFO stVariableValue;
	}

	public enum IMVS_ENUM_MODULE_RESULT_TYPE : uint
	{
		IMVS_MODURES_TYPE_INVALID,
		IMVS_MODURES_TYPE_INT,
		IMVS_MODURES_TYPE_FLOAT,
		IMVS_MODURES_TYPE_STRING,
		IMVS_MODURES_TYPE_IMAGE,
		IMVS_MODURES_TYPE_CHUNK
	}

	public struct IMVS_BIND_GLOBALVAR_PARAM_INFO
	{
		public uint nModuleId;

		public IMVS_ENUM_MODULE_RESULT_TYPE eGlobalVarType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		public IMVS_SUBSCRIBE_MODU_PARAM_INFO stBindValue;
	}

	public struct IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128, ArraySubType = UnmanagedType.Struct)]
		public IMVS_BIND_GLOBALVAR_PARAM_INFO[] astBindGlobalVarList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_UNBIND_GLOBALVAR_PARAM_INFO
	{
		public uint nModuleId;

		public IMVS_ENUM_MODULE_RESULT_TYPE eGlobalVarType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;
	}

	public struct IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128, ArraySubType = UnmanagedType.Struct)]
		public IMVS_UNBIND_GLOBALVAR_PARAM_INFO[] astBindGlobalVarList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST
	{
		public uint nTotalNum;

		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128, ArraySubType = UnmanagedType.Struct)]
		public IMVS_BIND_GLOBALVAR_PARAM_INFO[] astBindGlobalVarList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_BIND_MODULE_PARAM_INFO
	{
		public uint nModuleId;

		public IMVS_ENUM_MODULE_RESULT_TYPE eVarType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		public IMVS_SUBSCRIBE_MODU_PARAM_INFO stBindValue;
	}

	public struct IMVS_BIND_MODULE_PARAM_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128, ArraySubType = UnmanagedType.Struct)]
		public IMVS_BIND_MODULE_PARAM_INFO[] astBindModuVarList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_GET_BIND_MODULE_PARAM_INFO_LIST
	{
		public uint nTotalNum;

		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128, ArraySubType = UnmanagedType.Struct)]
		public IMVS_BIND_MODULE_PARAM_INFO[] astBindModuVarList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_UNBIND_MODULE_PARAM_INFO
	{
		public uint nModuleId;

		public IMVS_ENUM_MODULE_RESULT_TYPE eVarType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;
	}

	public struct IMVS_UNBIND_MODULE_PARAM_INFO_LIST
	{
		public uint nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128, ArraySubType = UnmanagedType.Struct)]
		public IMVS_UNBIND_MODULE_PARAM_INFO[] astBindModuVarList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_EXPORT_PROCESS_BEGIN_INFO
	{
		public uint nProcessId;

		public uint nClientType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_EXPORT_PROCESS_END_INFO
	{
		public uint nProcessId;

		public uint nClientType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 780)]
		public byte[] strProcPath;

		public int nErrorCode;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_EXPORT_PROCESS_PROGRESS_INFO
	{
		public uint nProgress;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_IMPORT_PROCESS_BEGIN_INFO
	{
		public uint nClientType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_IMPORT_PROCESS_END_INFO
	{
		public uint nIgnoreGlobalModu;

		public uint nProcessId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strProcessName;

		public uint nClientType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 780)]
		public byte[] strProcPath;

		public int nErrorCode;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_IMPORT_PROCESS_PROGRESS_INFO
	{
		public uint nProgress;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_PROCESS_IMPORT_INTERFACE_FILE_INFO
	{
		public IntPtr pData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_IMPORT_PROCESS_MODULE_ID_INFO
	{
		public uint nOldId;

		public uint nNewId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strNewName;
	}

	public struct IMVS_IMPORT_PROCESS_MODULE_ID_INFO_LIST
	{
		public int nProcessNum;

		public int nModuleNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000, ArraySubType = UnmanagedType.Struct)]
		public IMVS_IMPORT_PROCESS_MODULE_ID_INFO[] astProcessIdInfoList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024, ArraySubType = UnmanagedType.Struct)]
		public IMVS_IMPORT_PROCESS_MODULE_ID_INFO[] astModuleIdInfoList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_TAKEOVER_PRC_INTERFACE_DATA_INFO
	{
		public IntPtr pData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_TAKEOVER_SOL_INTERFACE_DATA_INFO
	{
		public IntPtr pData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_PROCEDURE_UNREGISTER_INFO
	{
		public uint nClientType;

		public uint nProcessID;

		public int nErrorCode;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strProcessName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_CLOSE_SOLUTION_STATUS_INFO
	{
		public int nClientType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_REPORT_DATAQUEUE_INFO
	{
		public int nModuleId;

		public IntPtr pData;

		public uint nLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_UPDATE_PROCESS_NAME_INFO
	{
		public uint nProcessID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strProcessName;
	}

	public struct IMVS_UPDATE_PROCESS_NAME_INFO_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000, ArraySubType = UnmanagedType.Struct)]
		public IMVS_UPDATE_PROCESS_NAME_INFO[] astProcNameInfoList;
	}

	public struct IMVS_UPDATE_MODULE_NAME_INFO
	{
		public uint nModuleID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strModuleName;
	}

	public struct IMVS_UPDATE_MODULE_NAME_INFO_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024, ArraySubType = UnmanagedType.Struct)]
		public IMVS_UPDATE_MODULE_NAME_INFO[] astModuleNameInfoList;
	}

	public struct IMVS_IMPORT_PROCESS_IGNOREGLOBALVAR_INFO
	{
		public uint nStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_UI_OBJECT_PARAM_INFO_Ex
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		public IntPtr pData;

		public uint nDataLen;
	}

	public class IMVS_UI_OBJECT_PARAM_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		private IntPtr pDataPtr;

		public uint nDataLen;

		private byte[] pBytes;

		public byte[] pData => pBytes;

		public IMVS_UI_OBJECT_PARAM_INFO()
		{
			strParamName = null;
			pDataPtr = IntPtr.Zero;
			nDataLen = 0u;
			pBytes = null;
		}

		public IMVS_UI_OBJECT_PARAM_INFO(IMVS_UI_OBJECT_PARAM_INFO_Ex stObjParam)
		{
			strParamName = stObjParam.strParamName;
			pDataPtr = stObjParam.pData;
			nDataLen = stObjParam.nDataLen;
			_ = pDataPtr;
			pBytes = new byte[stObjParam.nDataLen];
			pBytes = ExternalCallHelper.IntPtr2Bytes(pDataPtr, (int)nDataLen);
		}
	}

	public struct IMVS_UI_OBJECT_PARAM_INFO_LIST_Ex
	{
		public int nParamNum;

		internal IntPtr pUIObjParamInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;

		public IMVS_UI_OBJECT_PARAM_INFO[] pstUIObjParamInfo
		{
			get
			{
				_ = new IMVS_UI_OBJECT_PARAM_INFO[nParamNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_UI_OBJECT_PARAM_INFO>(pUIObjParamInfo, nParamNum);
			}
		}
	}

	[StructLayout(LayoutKind.Sequential)]
	public class IMVS_UI_OBJECT_PARAM_INFO_LIST : ICloneable
	{
		public int nParamNum;

		private IntPtr pUIObjParamInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;

		private bool bIsClone;

		private IMVS_UI_OBJECT_PARAM_INFO[] parrUiObjParamInfo;

		public IMVS_UI_OBJECT_PARAM_INFO[] pUIObjParamInfo
		{
			get
			{
				if (!bIsClone)
				{
					IMVS_UI_OBJECT_PARAM_INFO[] array = new IMVS_UI_OBJECT_PARAM_INFO[nParamNum];
					IMVS_UI_OBJECT_PARAM_INFO_Ex[] array2 = new IMVS_UI_OBJECT_PARAM_INFO_Ex[nParamNum];
					if (IntPtr.Zero != pUIObjParamInfoPtr)
					{
						array2 = ExternalCallHelper.IntPtr2Structures<IMVS_UI_OBJECT_PARAM_INFO_Ex>(pUIObjParamInfoPtr, nParamNum);
						for (int i = 0; i < nParamNum; i++)
						{
							array[i] = new IMVS_UI_OBJECT_PARAM_INFO(array2[i]);
						}
					}
					return array;
				}
				return parrUiObjParamInfo;
			}
		}

		public IMVS_UI_OBJECT_PARAM_INFO_LIST()
		{
			nParamNum = 0;
			pUIObjParamInfoPtr = IntPtr.Zero;
			bIsClone = false;
			parrUiObjParamInfo = null;
		}

		public IMVS_UI_OBJECT_PARAM_INFO_LIST(IMVS_UI_OBJECT_PARAM_INFO_LIST_Ex stUiObjParamInfo)
		{
			nParamNum = stUiObjParamInfo.nParamNum;
			pUIObjParamInfoPtr = stUiObjParamInfo.pUIObjParamInfo;
			nReserved = stUiObjParamInfo.nReserved;
			parrUiObjParamInfo = null;
			bIsClone = false;
		}

		public object Clone()
		{
			bIsClone = true;
			parrUiObjParamInfo = new IMVS_UI_OBJECT_PARAM_INFO[nParamNum];
			IMVS_UI_OBJECT_PARAM_INFO_Ex[] array = new IMVS_UI_OBJECT_PARAM_INFO_Ex[nParamNum];
			if (IntPtr.Zero != pUIObjParamInfoPtr)
			{
				array = ExternalCallHelper.IntPtr2Structures<IMVS_UI_OBJECT_PARAM_INFO_Ex>(pUIObjParamInfoPtr, nParamNum);
				for (int i = 0; i < nParamNum; i++)
				{
					parrUiObjParamInfo[i] = new IMVS_UI_OBJECT_PARAM_INFO(array[i]);
				}
			}
			return this;
		}
	}

	public struct IMVS_PROC_UI_OBJECT_PARAM_INFO
	{
		public int nObjectId;

		public IMVS_UI_OBJECT_PARAM_INFO_LIST_Ex stUIObjParamInfoList;
	}

	public struct IMVS_PROC_UI_OBJECT_PARAM_INFO_LIST
	{
		public int nObjectNum;

		private IntPtr pProcUIObjParamInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;

		public IMVS_PROC_UI_OBJECT_PARAM_INFO[] pstProcUIObjParamInfo
		{
			get
			{
				_ = new IMVS_PROC_UI_OBJECT_PARAM_INFO[nObjectNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_PROC_UI_OBJECT_PARAM_INFO>(pProcUIObjParamInfo, nObjectNum);
			}
		}
	}

	public struct IMVS_NODE_TREE_INFO
	{
		public int nChildNodeNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
		public IMVS_MODULE_INFO[] astChildNodeInfo;
	}

	[Serializable]
	public struct IMVS_MODULE_CONNECT_INFO
	{
		public int nModuleId;

		public int nNextModuNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
		public uint[] anNextModuleId;

		public int nPreModuNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
		public uint[] anPreModuleId;
	}

	[Serializable]
	public struct IMVS_MODULE_CONNECT_INFO_LIST
	{
		public int nNum;

		private IntPtr pModuleConnectInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;

		public IMVS_MODULE_CONNECT_INFO[] pstModuleConnectInfo
		{
			get
			{
				_ = new IMVS_MODULE_CONNECT_INFO[nNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_MODULE_CONNECT_INFO>(pModuleConnectInfo, nNum);
			}
		}
	}

	[Serializable]
	public struct IMVS_MODULE_SUBSCRIBE_INFO_LIST_Ex
	{
		public int nNum;

		internal IntPtr pSubscribeInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;

		public IMVS_SUBSCRIBE_INFO[] pstSubscribeInfo
		{
			get
			{
				_ = new IMVS_SUBSCRIBE_INFO[nNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_SUBSCRIBE_INFO>(pSubscribeInfo, nNum);
			}
		}
	}

	[StructLayout(LayoutKind.Sequential)]
	public class IMVS_MODULE_SUBSCRIBE_INFO_LIST : ICloneable
	{
		public int nNum;

		private IntPtr pSubscribeInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;

		private bool bIsClone;

		private IMVS_SUBSCRIBE_INFO[] parrSubscribeInfo;

		public IMVS_SUBSCRIBE_INFO[] pstSubscribeInfo
		{
			get
			{
				if (!bIsClone)
				{
					IMVS_SUBSCRIBE_INFO[] result = new IMVS_SUBSCRIBE_INFO[nNum];
					if (IntPtr.Zero != pSubscribeInfo)
					{
						result = ExternalCallHelper.IntPtr2Structures<IMVS_SUBSCRIBE_INFO>(pSubscribeInfo, nNum);
					}
					return result;
				}
				return parrSubscribeInfo;
			}
		}

		public IMVS_MODULE_SUBSCRIBE_INFO_LIST()
		{
			nNum = 0;
			pSubscribeInfo = IntPtr.Zero;
			bIsClone = false;
			parrSubscribeInfo = null;
		}

		public IMVS_MODULE_SUBSCRIBE_INFO_LIST(IMVS_MODULE_SUBSCRIBE_INFO_LIST_Ex stSubscribeInfo)
		{
			nNum = stSubscribeInfo.nNum;
			pSubscribeInfo = stSubscribeInfo.pSubscribeInfo;
			nReserved = stSubscribeInfo.nReserved;
			parrSubscribeInfo = null;
			bIsClone = false;
		}

		public object Clone()
		{
			bIsClone = true;
			parrSubscribeInfo = new IMVS_SUBSCRIBE_INFO[nNum];
			if (IntPtr.Zero != pSubscribeInfo)
			{
				parrSubscribeInfo = ExternalCallHelper.IntPtr2Structures<IMVS_SUBSCRIBE_INFO>(pSubscribeInfo, nNum);
			}
			return this;
		}
	}

	public struct IMVS_REPORT_MODULE_RES_INFO_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
		public uint[] anReportModuIds;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_QUERY_MODULE_RES_INFO_LIST
	{
		public int nNum;

		private IntPtr pPbResultList;

		public int nTotalNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;

		public IMVS_MODULE_RESULT_INFO_LIST_EX[] pastModuResultList
		{
			get
			{
				_ = new IMVS_MODULE_RESULT_INFO_LIST_EX[nNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_MODULE_RESULT_INFO_LIST_EX>(pPbResultList, nNum);
			}
		}
	}

	public struct IMVS_EXPORT_MODULE_DATA_INFO
	{
		public IntPtr pData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_PF_IMPORT_MODULE_DATA
	{
		public IntPtr pData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_IMPORT_MODULE_DATA_INPUT
	{
		public uint nModuleID;

		public uint nDataType;

		public uint nDataNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16, ArraySubType = UnmanagedType.Struct)]
		public IMVS_PF_IMPORT_MODULE_DATA[] stImportModuData;

		public uint nRecvTimeout;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_IMPORT_MODULE_DATA_INFO
	{
		public uint nParentNodeID;

		public uint nModuleID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strModuDisplayName;

		public uint nWaitTime;

		public IntPtr pData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_SYNC_ADD_ONE_MODULE_INFO
	{
		public uint nParentNodeType;

		public uint nParentNodeID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strModuleDllName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strDisplayName;

		public uint nWaitTime;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_INPUT_INT_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		public int nValueNum;

		public IntPtr pIntValue;
	}

	public struct IMVS_INPUT_FLOAT_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		public int nValueNum;

		public IntPtr pFloatValue;
	}

	public struct IMVS_STRING_DATA_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4096)]
		public byte[] strValue;
	}

	public struct IMVS_INPUT_STRING_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		public int nValueNum;

		public IntPtr pstStringValue;
	}

	public struct IMVS_INPUT_INT_LIST_INFO
	{
		public int nNum;

		public IntPtr pstIntValueList;
	}

	public struct IMVS_INPUT_FLOAT_LIST_INFO
	{
		public int nNum;

		public IntPtr pstFloatValueList;
	}

	public struct IMVS_INPUT_STRING_LIST_INFO
	{
		public int nNum;

		public IntPtr pstStringValueList;
	}

	public struct IMVS_MODULE_INPUT_DATA_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		public uint nDataLen;

		public IntPtr pData;
	}

	public struct IMVS_MODULE_ID_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024, ArraySubType = UnmanagedType.U4)]
		public uint[] anModuleId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_IMPORT_MODULE_LIST_DATA_INFO
	{
		public uint nParentId;

		public IMVS_MODULE_ID_LIST stModuIdList;

		public uint nWaitTime;

		public IntPtr pData;

		public uint nDataLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_NODE_UNIT_INFO
	{
		public uint nNodeId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strDisplayName;
	}

	public struct IMVS_IMPORT_NODE_INFO
	{
		public IMVS_NODE_UNIT_INFO stParentNodeInfo;

		public int nSonModuNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024, ArraySubType = UnmanagedType.Struct)]
		public IMVS_NODE_UNIT_INFO[] astSonNodeInfo;
	}

	public struct IMVS_IMPORT_NODE_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024, ArraySubType = UnmanagedType.Struct)]
		public IMVS_IMPORT_NODE_INFO[] astImportNodeInfo;
	}

	public struct IMVS_IMPORT_RET_MODULE_INFO
	{
		public IMVS_MODULE_INFO_LIST stModuInfoList;

		public IMVS_IMPORT_NODE_LIST stNodeInfoList;
	}

	public struct IMVS_GLOBAL_PROCESS_UI_OBJECT_INFO
	{
		public int nStatus;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_IMPORT_PROCESS_GET_UIDATA_INFO
	{
		public uint nProcessId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strProcessName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_IMPORT_GROUP_GET_UIDATA_INFO
	{
		public uint nGroupId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strGroupName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_REPORT_MODULE_STATUS_INFO
	{
		public uint nModuleID;

		public uint nModuProcessStatus;

		public uint nModuleStatus;

		public float fModuleTime;

		public float fAlgorithmTime;

		public float fProcessTime;

		public int bIsSelfRun;
	}

	public struct IMVS_REPORT_MODULE_STATUS_INFO_LIST
	{
		public int nNum;

		private IntPtr pstModuleStatuInfoPtr;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;

		public IMVS_REPORT_MODULE_STATUS_INFO[] pstModuleStatuInfo
		{
			get
			{
				_ = new IMVS_REPORT_MODULE_STATUS_INFO[nNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_REPORT_MODULE_STATUS_INFO>(pstModuleStatuInfoPtr, nNum);
			}
		}
	}

	public struct IMVS_MODULE_PARAM
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] strParamValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_MODULE_PARAM_LIST
	{
		public uint nParamNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public IMVS_MODULE_PARAM[] stModuleParamList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	public struct IMVS_UIPARAM_VALUE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		public IntPtr pData;

		public uint nLen;
	}

	public struct IMVS_UIPARAM_INFO
	{
		public int nObjectId;

		public int nValNum;

		private IntPtr pastParamValPtr;

		public IMVS_UIPARAM_VALUE[] astParamVal
		{
			get
			{
				_ = new IMVS_UIPARAM_VALUE[nValNum];
				return ExternalCallHelper.IntPtr2Structures<IMVS_UIPARAM_VALUE>(pastParamValPtr, nValNum);
			}
		}
	}

	public struct IMVS_UIPARAM_INFO_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
		public IMVS_UIPARAM_INFO[] astUiParamInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_SYNC_IMPORT_PROCESS_INFO
	{
		public uint nProcID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] strProcName;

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

		public int nIsP2PSend;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_MODULE_STATE_INFO
	{
		public uint nModuleId;

		public uint nEnable;

		public uint nCallback;
	}

	[Serializable]
	public struct IMVS_MODULE_STATE_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
		public IMVS_MODULE_STATE_INFO[] astModuState;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] nReserved;
	}

	[Serializable]
	public struct IMVS_THIRD_SOFTWARE_INFO
	{
		public uint nPid;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] strProcName;
	}

	[Serializable]
	public struct IMVS_THIRD_SOFTWARE_INFO_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public IMVS_THIRD_SOFTWARE_INFO[] astSoftwareInfo;
	}

	public enum IMVS_VALUE_TYPE
	{
		VALUE_TYPE_INT = 1,
		VALUE_TYPE_FLOAT,
		VALUE_TYPE_STRING,
		VALUE_TYPE_IMAGE,
		VALUE_TYPE_POINTSET,
		VALUE_TYPE_BYTE
	}

	public enum IMVS_COMBINATION_STYLE
	{
		COMBINATION_TYPE_COMBINATION,
		COMBINATION_TYPE_IMAGE,
		COMBINATION_TYPE_POINT,
		COMBINATION_TYPE_ROIBOX,
		COMBINATION_TYPE_ROIANNULUS,
		COMBINATION_TYPE_FIXTURE,
		COMBINATION_TYPE_CLASSINFO,
		COMBINATION_TYPE_LINE,
		COMBINATION_TYPE_CIRCLE,
		COMBINATION_TYPE_ACQUIMAGE,
		COMBINATION_TYPE_PIXELIMAGE,
		COMBINATION_TYPE_ANNULUS,
		COMBINATION_TYPE_CONTOURPOINT,
		COMBINATION_TYPE_RECT,
		COMBINATION_TYPE_DEBUG
	}

	[Serializable]
	public struct IMVS_BASE_DATA_VALUE
	{
		public IntPtr pData;

		public uint nLen;
	}

	[Serializable]
	public struct IMVS_VALUE_INFO
	{
		public IMVS_VALUE_TYPE eValType;

		public int nIntVal;

		public float fFloatVal;

		public IMVS_BASE_DATA_VALUE stStringInfo;

		public IMVS_BASE_DATA_VALUE stImgInfo;
	}

	[StructLayout(LayoutKind.Sequential)]
	public class IMVS_MODULE_IO_INFO_EX : ICloneable
	{
		public int nNum;

		public int nDataType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		public IMVS_COMBINATION_STYLE eCombinationType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] szCombinationType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public IntPtr[] pstInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] szExtraData;

		public byte[] pstInfoData;

		public List<IMVS_MODULE_IO_INFO_EX> childInfo;

		public IMVS_MODULE_IO_INFO_EX(IMVS_MODULE_IO_INFO info)
		{
			nNum = info.nNum;
			nDataType = info.nDataType;
			szExtraData = info.szExtraData;
		}

		public IMVS_MODULE_IO_INFO GetSourceValue()
		{
			return new IMVS_MODULE_IO_INFO
			{
				nNum = nNum,
				nDataType = nDataType
			};
		}

		public object Clone()
		{
			if (nDataType == 1)
			{
				pstInfoData = new byte[Marshal.SizeOf(typeof(IMVS_VALUE_INFO))];
				Marshal.Copy(pstInfo[0], pstInfoData, 0, Marshal.SizeOf(typeof(IMVS_VALUE_INFO)));
			}
			else if (nDataType == 2)
			{
				childInfo = new List<IMVS_MODULE_IO_INFO_EX>();
				for (int i = 0; i < nNum; i++)
				{
					IMVS_MODULE_IO_INFO structure = default;
					ExternalCallHelper.PtrToStructureWithoutFree(pstInfo[i], ref structure);
					IMVS_MODULE_IO_INFO_EX iMVS_MODULE_IO_INFO_EX = new IMVS_MODULE_IO_INFO_EX(structure);
					iMVS_MODULE_IO_INFO_EX.Clone();
					childInfo.Add(iMVS_MODULE_IO_INFO_EX);
				}
			}
			return this;
		}
	}

	[Serializable]
	public struct IMVS_MODULE_IO_INFO
	{
		public int nDataType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] szParamName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] szParamType;

		public int nNum;

		public IntPtr pstCombInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] szExtraData;

		public void Release()
		{
			if (1 != nDataType && 2 == nDataType && IntPtr.Zero != pstCombInfo)
			{
				for (int i = 0; i < nNum; i++)
				{
					IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = default;
					((IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(pstCombInfo + i * Marshal.SizeOf(typeof(IMVS_MODULE_IO_INFO)), typeof(IMVS_MODULE_IO_INFO))).Release();
				}
				Marshal.FreeHGlobal(pstCombInfo);
				pstCombInfo = IntPtr.Zero;
			}
		}
	}

	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public class IMVS_MODULE_IO_INFO_LIST
	{
		public int nIoClass;

		public int nNum;

		public IntPtr pstModuIoInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;

		~IMVS_MODULE_IO_INFO_LIST()
		{
			_ = pstModuIoInfo;
			if (IntPtr.Zero != pstModuIoInfo)
			{
				int i = 0;
				for (; i < nNum; i++)
				{
					IMVS_MODULE_IO_INFO iMVS_MODULE_IO_INFO = default;
					((IMVS_MODULE_IO_INFO)Marshal.PtrToStructure(pstModuIoInfo + i * Marshal.SizeOf(typeof(IMVS_MODULE_IO_INFO)), typeof(IMVS_MODULE_IO_INFO))).Release();
				}
				Marshal.FreeHGlobal(pstModuIoInfo);
				pstModuIoInfo = IntPtr.Zero;
			}
		}
	}

	[StructLayout(LayoutKind.Sequential)]
	public class IMVS_MODULE_IO_INFO_LIST_EX : ICloneable
	{
		public int nNum;

		public int nParamType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128, ArraySubType = UnmanagedType.Struct)]
		public IMVS_MODULE_IO_INFO[] astModuInputInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;

		public IList<IMVS_MODULE_IO_INFO_EX> astModuInputInfoData;

		public IMVS_MODULE_IO_INFO_LIST_EX(IMVS_MODULE_IO_INFO_LIST list)
		{
		}

		public IMVS_MODULE_IO_INFO_LIST GetSourceValue()
		{
			return new IMVS_MODULE_IO_INFO_LIST();
		}

		public object Clone()
		{
			astModuInputInfoData = new List<IMVS_MODULE_IO_INFO_EX>();
			for (int i = 0; i < nNum; i++)
			{
				IMVS_MODULE_IO_INFO_EX iMVS_MODULE_IO_INFO_EX = new IMVS_MODULE_IO_INFO_EX(astModuInputInfo[i]);
				iMVS_MODULE_IO_INFO_EX.Clone();
				astModuInputInfoData.Add(iMVS_MODULE_IO_INFO_EX);
			}
			return this;
		}
	}

	public enum IMVS_PF_MODU_NAME_KEY
	{
		IMVS_PF_MODU_LOCALIMAGEVIEW,
		IMVS_PF_MODU_CAMERAMODU,
		IMVS_PF_MODU_SAVEIMAGE,
		IMVS_PF_MODU_HPFEATUREMATCH,
		IMVS_PF_MODU_FASTFEATUREMATCH,
		IMVS_PF_MODU_CIRFINDMODU,
		IMVS_PF_MODU_LINEFINDMODU,
		IMVS_PF_MODU_BLOBFINDMODU,
		IMVS_PF_MODU_CALIPERMODU,
		IMVS_PF_MODU_CALIPEREDGEMODU,
		IMVS_PF_MODU_EDGEWIDTHFINDMODU,
		IMVS_PF_MODU_FIXTUREMODU,
		IMVS_PF_MODU_RECTFINDMODU,
		IMVS_PF_MODU_PEAKFINDMODU,
		IMVS_PF_MODU_CALIPERCORNERMODU,
		IMVS_PF_MODU_PAIRLINEMODU,
		IMVS_PF_MODU_L2CMEASUREMODU,
		IMVS_PF_MODU_C2CMEASUREMODU,
		IMVS_PF_MODU_P2CMEASUREMODU,
		IMVS_PF_MODU_P2LMEASUREMODU,
		IMVS_PF_MODU_L2LMEASUREMODU,
		IMVS_PF_MODU_P2PMEASUREMODU,
		IMVS_PF_MODU_CIRCLEFITMODU,
		IMVS_PF_MODU_LINEFITMODU,
		IMVS_PF_MODU_INTENSITYMEASUREMODU,
		IMVS_PF_MODU_PIXELCOUNTMODU,
		IMVS_PF_MODU_HISTTOOLMODU,
		IMVS_PF_MODU_GEOMETRYCREATE,
		IMVS_PF_MODU_2DCRMODU,
		IMVS_PF_MODU_BCRMODU,
		IMVS_PF_MODU_OCRMODU,
		IMVS_PF_MODU_VERICODEMODU,
		IMVS_PF_MODU_CALIBBOARDMODU,
		IMVS_PF_MODU_ALIGNCALIBMODU,
		IMVS_PF_MODU_CALIBTRANSFORMMODU,
		IMVS_PF_MODU_SCALETRANSFORMMODU,
		IMVS_PF_MODU_IMAGECORRECTMODU,
		IMVS_PF_MODU_IMAGEMORPHMODU,
		IMVS_PF_MODU_BINARYMODU,
		IMVS_PF_MODU_IMAGEFILTERMODU,
		IMVS_PF_MODU_IMAGEENHANCEMODU,
		IMVS_PF_MODU_IMAGEMATHMODU,
		IMVS_PF_MODU_IMAGESHARPNESSMODU,
		IMVS_PF_MODU_IMAGEFIXTUREMODU,
		IMVS_PF_MODU_SHADECORRECTMODU,
		IMVS_PF_MODU_AFFINETRANSFORMMODU,
		IMVS_PF_MODU_POLARUNWARMODU,
		IMVS_PF_MODU_COLOREXTRACTMODU,
		IMVS_PF_MODU_COLORMEASUREMODU,
		IMVS_PF_MODU_COLORTRANSFORMMODU,
		IMVS_PF_MODU_IFMODU,
		IMVS_PF_MODU_BRANCHMODU,
		IMVS_PF_MODU_ANDMODU,
		IMVS_PF_MODU_FORMATMODU,
		IMVS_PF_MODU_CALCULATORMODU,
		IMVS_PF_MODU_STRINGCOMPAREMODU,
		IMVS_PF_MODU_SHELLMODU,
		IMVS_PF_MODU_LOOPCONTROL,
		IMVS_PF_MODU_POINTSETMODU,
		IMVS_PF_MODU_UDPMODU,
		IMVS_PF_MODU_TCPCLIENTMODU,
		IMVS_PF_MODU_TCPSERVERMODU,
		IMVS_PF_MODU_SERIALCOMMMODU,
		IMVS_PF_MODU_IOMODU,
		IMVS_PF_MODU_MODBUSMODU,
		IMVS_PF_MODU_OCRDLMODU,
		IMVS_PF_MODU_BRANCHSTRINGCPMOLD,
		IMVS_PF_MODU_FRAMEMEAN,
		IMVS_PF_MODU_IMAGECALIB,
		IMVS_PF_MODU_IMAGECOMBINE,
		IMVS_PF_MODU_IMAGENORMLIZE,
		IMVS_PF_MODU_MARKINSP,
		IMVS_PF_MODU_REGIONCOPY,
		IMVS_PF_MODU_PLCMODULE,
		IMVS_PF_MODU_READDATAS,
		IMVS_PF_MODU_SAVETEXT,
		IMVS_PF_MODU_SENDDATAS,
		IMVS_PF_MODU_TIMESTATISTICS,
		IMVS_PF_MODU_CAMERAMAPMODU,
		IMVS_PF_MODU_SINGLEPOINTALIGNMODU,
		IMVS_PF_MODU_MULTIPOINTALIGNMODU,
		IMVS_PF_MODU_LINEALIGNMODU,
		IMVS_PF_MODU_XYT2UVWMODU,
		IMVS_PF_MODU_CNNFLAWMODU,
		IMVS_PF_MODU_CNNCHARDETECTMODU,
		IMVS_PF_MODU_CNNCLASSIFYMODU,
		IMVS_PF_MODU_CNNDETECTMODU,
		IMVS_PF_MODU_CNNTRAINTOOLMODU,
		IMVS_PF_MODU_CIRCLEEDGEINSPMODU,
		IMVS_PF_MODU_LINEEDGEINSPMODU,
		IMVS_PF_MODU_CIRCLEEDGEPAIRINSPMODU,
		IMVS_PF_MODU_LINEEDGEPAIRINSPMODU,
		IMVS_PF_MODU_EDGEINSPGROUPMODU,
		IMVS_PF_MODU_EDGEPAIRINSPGROUPMODU,
		IMVS_PF_MODU_EDGEFLAWINSPMODU,
		IMVS_PF_MODU_EDGEPAIRFLAWINSPMODU,
		IMVS_PF_MODU_BRANCHSTRINGCPML,
		IMVS_PF_MODU_CNNCHARDETECTMODUC,
		IMVS_PF_MODU_CNNCLASSIFYMODUC,
		IMVS_PF_MODU_CNNDETECTMODUC,
		IMVS_PF_MODU_IMAGEBUFFERMODULE,
		IMVS_PF_MODU_GRAYMATCHMODU,
		IMVS_PF_MODU_COLORDISTINGUISHMODU,
		IMVS_PF_MODU_IMAGEUNDODISTORTMODU,
		IMVS_PF_MODU_CAMERAIOMODULE,
		IMVS_PF_MODU_IMAGESOURCEMODULE,
		IMVS_PF_MODU_LIGHTMODULE,
		IMVS_PF_MODU_QUADRANGEFINDMODULE,
		IMVS_PF_MODU_LINEFINDGROUPMODULE,
		IMVS_PF_MODU_MULTILINEFINDMODULE,
		IMVS_PF_MODU_TWOIMAGECALIBMODULE,
		IMVS_PF_MODU_NIMGCALIBMODULE,
		IMVS_PF_MODU_IMGSTITCHMODULE,
		IMVS_PF_MODU_GEOMETRICTRANSFORMMODULE,
		IMVS_PF_MODU_DATASETMODULE,
		IMVS_PF_MODU_DATAASSEMBLEMODULE,
		IMVS_PF_MODU_DATAANALYSISMODULE,
		IMVS_PF_MODU_CNNSINGLECHARDETECTMODU,
		IMVS_PF_MODU_CNNSINGLECHARDETECTMODUC,
		IMVS_PF_MODU_GROUPMODULE,
		IMVS_PF_MODU_NAME_COUNT
	}

	[Serializable]
	public enum MVD_ERROR_CODE
	{
		MVD_OK = 0,
		MVD_E_HANDLE = -2146435072,
		MVD_E_SUPPORT = -2146435071,
		MVD_E_OVER_ABILITY = -2146435070,
		MVD_E_CALLORDER = -2146435069,
		MVD_E_PRECONDITION = -2146435068,
		MVD_E_PARAMETER_RANGE = -2146435067,
		MVD_E_PARAMETER_ILLEGAL = -2146435066,
		MVD_E_PARAMETER_MATCH = -2146435065,
		MVD_E_PARAMETER_GENERIC = -2146435064,
		MVD_E_RESOURCE = -2146435063,
		MVD_E_BUFOVER = -2146435062,
		MVD_E_NOOUTBUF = -2146435061,
		MVD_E_NOENOUGH_BUF = -2146435060,
		MVD_E_FILE_PATH = -2146435059,
		MVD_E_FILE_FORMAT = -2146435058,
		MVD_E_FILE_CORRUPTED = -2146435057,
		MVD_E_FILE_GENERIC = -2146435056,
		MVD_E_NODATA = -2146435055,
		MVD_E_ABNORMAL_IMAGE = -2146435054,
		MVD_E_VERSION = -2146435053,
		MVD_E_LOAD_LIBRARY = -2146435052,
		MVD_E_RUNTIME = -2146435051,
		MVD_E_NO_AVAILABLE_DEVICE = -2146435050,
		MVD_E_UNKNOW = -2146434817,
		MVD_ALGORITHM_E_ALGORITHM = -2146434559,
		MVD_ALGORITHM_E_CONFIG = -2146434558,
		MVD_ALGORITHM_E_UNKNOW = -2146434557,
		MVD_ALGORITHM_E_MKINSP_ROUGH_MATCH_FAILED = -2146434556,
		MVD_ALGORITHM_E_MKINSP_MODEL_VERSION_NOT_SUPPORT = -2146434555,
		MVALG_STS_ERR = 268435456,
		MVALG_STS_ERR_ABILITY_ARG = 268435457,
		MVALG_STS_ERR_MEM_NULL = 268435458,
		MVALG_STS_ERR_MEM_ALIGN = 268435459,
		MVALG_STS_ERR_MEM_LACK = 268435460,
		MVALG_STS_ERR_MEM_SIZE_ALIGN = 268435461,
		MVALG_STS_ERR_MEM_ADDR_ALIGN = 268435462,
		MVALG_STS_ERR_IMG_FORMAT = 268435463,
		MVALG_STS_ERR_IMG_SIZE = 268435464,
		MVALG_STS_ERR_IMG_STEP = 268435465,
		MVALG_STS_ERR_IMG_DATA_NULL = 268435466,
		MVALG_STS_ERR_CFG_TYPE = 268435467,
		MVALG_STS_ERR_CFG_SIZE = 268435468,
		MVALG_STS_ERR_PRC_TYPE = 268435469,
		MVALG_STS_ERR_PRC_SIZE = 268435470,
		MVALG_STS_ERR_FUNC_TYPE = 268435471,
		MVALG_STS_ERR_FUNC_SIZE = 268435472,
		MVALG_STS_ERR_PARAM_INDEX = 268435473,
		MVALG_STS_ERR_PARAM_VALUE = 268435474,
		MVALG_STS_ERR_PARAM_NUM = 268435475,
		MVALG_STS_ERR_NULL_PTR = 268435476,
		MVALG_STS_ERR_OVER_MAX_MEM = 268435477,
		MVALG_STS_ERR_CALL_BACK = 268435478,
		MVALG_STS_ERR_ENCRYPT = 268435479,
		MVALG_STS_ERR_EXPIRE = 268435480,
		MVALG_STS_ERR_BAD_ARG = 268435481,
		MVALG_STS_ERR_DATA_SIZE = 268435482,
		MVALG_STS_ERR_STEP = 268435483,
		MVALG_STS_ERR_CPUID = 268435484,
		MVALG_STS_WARNING = 268435485,
		MVALG_STS_ERR_TIME_OUT = 268435486,
		MVALG_STS_ERR_LIB_VERSION = 268435487,
		MVALG_STS_ERR_MODEL_VERSION = 268435488,
		MVALG_STS_ERR_GPU_MEM_ALLOC = 268435489,
		MVALG_STS_ERR_FILE_NON_EXIST = 268435490,
		MVALG_STS_ERR_NONE_STRING = 268435491,
		MVALG_STS_ERR_IMAGE_CODEC = 268435492,
		MVALG_STS_ERR_FILE_OPEN = 268435493,
		MVALG_STS_ERR_FILE_READ = 268435494,
		MVALG_STS_ERR_FILE_WRITE = 268435495,
		MVALG_STS_ERR_FILE_READ_SIZE = 268435496,
		MVALG_STS_ERR_FILE_TYPE = 268435497,
		MVALG_STS_ERR_MODEL_TYPE = 268435498,
		MVALG_STS_ERR_MALLOC_MEM = 268435499,
		MVALG_STS_ERR_BIND_CORE_FAILED = 268435500,
		MVALG_STS_ERR_ROI_RECT_PARAM = 268435501,
		MVALG_STS_ERR_ABILITY_MODELU_ERR = 268435502,
		MVALG_STS_ERR_ROI_MASK_IMAGE = 268435503,
		MVALG_STS_ERR_MVBALIGN_LINE_ERROR = 269524992,
		MVALG_STS_ERR_MVBALIGN_LINE_PARALLEL = 269524993,
		MVALG_STS_ERR_MVBALIGN_LINE_NOEXIST = 269524994,
		MVALG_STS_ERR_MVBALIGN_LINE_STATENOFIT = 269524995,
		MVALG_STS_ERR_MVBALIGN_MODU_POSE_FIXTURE_DISABLE = 269524996,
		MVALG_STS_ERR_MVBALIGN_MODU_PLATFORM_ALIGN_DISABLE = 269524997,
		MVALG_STS_ERR_MVBALIGN_MODU_COORDINATE_DISABLE = 269524998,
		MVALG_STS_ERR_MVBALIGN_PARAM_PLATFORM_TYPE = 269524999,
		MVALG_STS_ERR_MVBALIGN_PARAM_PLATFORM_MOVE_TYPE = 269525000,
		MVALG_STS_ERR_MVBALIGN_PARAM_IS_ROTATE_CENTER_MOVE = 269525001,
		MVALG_STS_ERR_MVBALIGN_PARAM_ALIGNBYLINE_EXCEP_ANGLE = 269525002,
		MVALG_STS_ERR_MVBALIGN_PARAM_ALIGN_MODE = 269525003,
		MVALG_STS_ERR_MVBCALIB_HOMO_CAL_WRONG = 269496322,
		MVALG_STS_ERR_MVBCALIB_HOMO_WRONG = 269496327,
		MVALG_STS_ERR_MVBCALIB_HOMO_EST_WRONG = 269496321,
		MVALG_STS_ERR_MVBCALIB_CIRCLE_FIT_FAILED = 269496328,
		MVALG_STS_ERR_MVBCALIB_CIRCLR_LOC_FAILED = 269496329,
		MVALG_STS_ERR_MVBCALIB_CIRCLR_SORT_FAILED = 269496330,
		MVALG_STS_ERR_MVBCALIB_RADIAL_CAL_WRONG = 269496331,
		MVALG_STS_ERR_MVBCALIB_PAT_SIZE_NOT_ENOUGH = 269496320,
		MVALG_STS_ERR_MVBCALIB_READ_CODE_FAILED = 269496332,
		MVALG_STS_ERR_MVBCALIB_CAMERA_PARA_EST_ERR = 269496333,
		MVALG_STS_ERR_MVBCALIB_WARP_IMG_NOT_MATCH = 269496323,
		MVALG_STS_ERR_MVBCALIB_FEW_CALIB_POINTS = 269496324,
		MVALG_STS_ERR_MVBCALIB_FEW_CALIB_SUCCEED_IMGS = 269496325,
		MVALG_STS_ERR_MVBCALIB_FEW_CALIB_POINTS_PAIR = 269496326,
		MVALG_STS_ERR_MVB3D_ROBOT_HEC_HAND_EYE_TYPE = 269496335,
		MVALG_STS_ERR_MVB3D_ROBOT_HEC_CALIB_BOARD_SIZE = 269496336,
		MVALG_STS_ERR_MVB3D_ROBOT_HEC_SQUARE_SIZE = 269496337,
		MVALG_STS_ERR_MVB3D_ROBOT_HEC_IMG_NUM = 269496338,
		MVALG_STS_ERR_MVB3D_ROBOT_HEC_CALIB_METHOD = 269496339,
		MVALG_STS_ERR_MVBCALIB_MODU_HOMO_EST_DISABLE = 269496340,
		MVALG_STS_ERR_MVBCALIB_MODU_HOMO_TRANS_DISABLE = 269496341,
		MVALG_STS_ERR_MVBCALIB_MODU_ALIGN_CALIB_DISABLE = 269496342,
		MVALG_STS_ERR_MVBCALIB_MODU_CALIBBOARD_LOC_DISABLE = 269496343,
		MVALG_STS_ERR_MVBCALIB_MODU_CALIBBOARD_CALIB_DISABLE = 269496344,
		MVALG_STS_ERR_MVBCALIB_MODU_DISTORT_CORRECT_DISABLE = 269496345,
		MVALG_STS_ERR_MVBCALIB_MODU_SINGLE_CAMERA_CALIB_DISABLE = 269496346,
		MVALG_STS_ERR_MVBCALIB_MODU_STEREO_CAMERA_CALIB_DISABLE = 269496347,
		MVALG_STS_ERR_MVBCALIB_MODU_HANDEYE_CALIB_DISABLE = 269496348,
		MVALG_STS_ERR_MVBCALIB_MODU_CALBOARD_CREATE_DISABLE = 269496349,
		MVALG_STS_ERR_MVBCALIB_MODU_CALIBBOARD_POSE_CHECK_DISABLE = 269496350,
		MVALG_STS_ERR_MVBCALIB_MODU_LENS_DISTORT_CORRECT_DISABLE = 269496351,
		MVALG_STS_ERR_MVBCALIB_MODU_CALIBBOARD_MAP_CALIB_DISABLE = 269496352,
		MVALG_STS_ERR_MVBCALIB_MODU_CALIBBOARD_N_POINT_DISABLE = 269496353,
		MVALG_STS_ERR_MVBCALIB_MODU_INCLINE_ASSESS_DISABLE = 269496354,
		MVALG_STS_ERR_MVBCALIB_MODU_HACCI_DISABLE = 269496355,
		MVALG_STS_ERR_MVBCALIB_MODU_CALIBBOARD_CALIB_DISTORT_CORRECT_DISABLE = 269496356,
		MVALG_STS_ERR_MVBCALIB_MODU_CCSSHCCCI_DISABLE = 269496357,
		MVALG_STS_ERR_MVBCALIB_PARAM_HOMO_EST_FREEDOM = 269496358,
		MVALG_STS_ERR_MVBCALIB_PARAM_HOMO_REGRESSION_FUN = 269496359,
		MVALG_STS_ERR_MVBCALIB_PARAM_HOMO_WFUN_PARAM = 269496360,
		MVALG_STS_ERR_MVBCALIB_PARAM_HOMO_DIST_TH = 269496361,
		MVALG_STS_ERR_MVBCALIB_PARAM_HOMO_SAMPLE_RATIO = 269496362,
		MVALG_STS_ERR_MVBCALIB_PARAM_HOMO_TRANSFORM_TYPE = 269496363,
		MVALG_STS_ERR_MVBCALIB_PARAM_ALIGN_TWO_CAMERA_MODE = 269496364,
		MVALG_STS_ERR_MVBCALIB_PARAM_CHECKERBOARD_THRESH = 269496365,
		MVALG_STS_ERR_MVBCALIB_PARAM_CHECKERBOARD_SUBPIXEL_WIN = 269496366,
		MVALG_STS_ERR_MVBCALIB_PARAM_CHECKERBOARD_LOC_FIDUCIAL_MARK = 269496367,
		MVALG_STS_ERR_MVBCALIB_PARAM_CHECKERBOARD_GRAY_CONTRAST = 269496368,
		MVALG_STS_ERR_MVBCALIB_PARAM_CHECKERBOARD_SUBPIXEL_WIN_AUTO = 269496369,
		MVALG_STS_ERR_MVBCALIB_PARAM_CHECKERBOARD_FILT_STS = 269496370,
		MVALG_STS_ERR_MVBCALIB_PARAM_CHECKERBOARD_WEAK_SORT_FLAG = 269496371,
		MVALG_STS_ERR_MVBCALIB_PARAM_CHECKERBOARD_SUBPIXEL_WIN2 = 269496372,
		MVALG_STS_ERR_MVBCALIB_PARAM_CHECKERBOARD_GRAY_CONTRAST2 = 269496373,
		MVALG_STS_ERR_MVBCALIB_PARAM_CHECKERBOARD_SUBPIXEL_WIN_AUTO2 = 269496374,
		MVALG_STS_ERR_MVBCALIB_PARAM_CHECKERBOARD_FILT_STS2 = 269496375,
		MVALG_STS_ERR_MVBCALIB_PARAM_CHECKERBOARD_WEAK_SORT_FLAG2 = 269496376,
		MVALG_STS_ERR_MVBCALIB_PARAM_CIRCLEBOARD_CIRCULARITY = 269496377,
		MVALG_STS_ERR_MVBCALIB_PARAM_CIRCLEBOARD_EDGE_THRESH_LOW = 269496378,
		MVALG_STS_ERR_MVBCALIB_PARAM_CIRCLEBOARD_EDGE_THRESH_HIGH = 269496379,
		MVALG_STS_ERR_MVBCALIB_PARAM_CIRCLEBOARD_CIRCLE_MODE = 269496380,
		MVALG_STS_ERR_MVBCALIB_PARAM_CALIBBOARD_CORRECT_MODEL = 269496381,
		MVALG_STS_ERR_MVBCALIB_PARAM_CALIBBOARD_PERSPECTIVE_CORRECT_CENTER_X = 269496382,
		MVALG_STS_ERR_MVBCALIB_PARAM_CALIBBOARD_PERSPECTIVE_CORRECT_CENTER_Y = 269496383,
		MVALG_STS_ERR_MVBCALIB_PARAM_ALIGN_AXIS_METHOD = 269496384,
		MVALG_STS_ERR_MVBCALIB_PARAM_STEREO_CAMERA_PARA_LM_MODE = 269496385,
		MVALG_STS_ERR_MVBCALIB_PARAM_ROBOT_HEC_HAND_EYE_TYPE = 269496386,
		MVALG_STS_ERR_MVBCALIB_PARAM_ROBOT_HEC_ROT_TYPE = 269496387,
		MVALG_STS_ERR_MVBCALIB_PARAM_ROBOT_HEC_CALIB_METHOD = 269496388,
		MVALG_STS_ERR_MVBCALIB_PARAM_ROBOT_HEC_PARAM_SX_LM_LAMBDA = 269496389,
		MVALG_STS_ERR_MVBCALIB_PARAM_ROBOT_HEC_PARAM_SX_LM_MAX_ITER_NUM = 269496390,
		MVALG_STS_ERR_MVBCALIB_PARAM_ROBOT_HEC_PARAM_SX_LM_EPS = 269496391,
		MVALG_STS_ERR_MVBCALIB_PARAM_SINGLE_CAMERA_CALIB_DIST_NUM = 269496392,
		MVALG_STS_ERR_MVBCALIB_ERR_CHECK_NORMAL = 269496393,
		MVALG_STS_ERR_MVBCALIB_TRANS_ERR_MAX_BEYOND = 269496394,
		MVALG_STS_ERR_MVBCALIB_TRANS_ERR_AVG_BEYOND = 269496395,
		MVALG_STS_ERR_MVBCALIB_ROT_ERR_MAX_BEYOND = 269496396,
		MVALG_STS_ERR_MVBCALIB_ROT_ERR_AVG_BEYOND = 269496397,
		MVALG_STS_ERR_MVBCALIB_TRANS_MOT_ERR_MAX_BEYOND = 269496398,
		MVALG_STS_ERR_MVBCALIB_ROT_MOT_ERR_MAX_BEYOND = 269496399,
		MVALG_STS_ERR_MVBCALIB_IMG_MAP_ERR_MAX_BEYOND = 269496400,
		MVALG_STS_ERR_MVBCALIB_POINTS_COLLINEATION = 269496401,
		MVALG_STS_ERR_MVBCOLOR_NO_FOUND_MODEL = 269512704,
		MVALG_STS_ERR_MVBCOLOR_MODEL_NUM_INVALID = 269512705,
		MVALG_STS_ERR_MVBCOLOR_BINARY_INDEX_INVALID = 269512706,
		MVALG_STS_ERR_MVBCOLOR_COLOR_MODEL_CONFUSE = 269512707,
		MVALG_STS_ERR_MVBCOLOR_COLOR_MODEL_MIX = 269512708,
		MVALG_STS_ERR_MVBCOLOR_HUE_SCALE_ERR = 269512709,
		MVALG_STS_ERR_MVBCOLOR_SATURATION_SCALE_ERR = 269512710,
		MVALG_STS_ERR_MVBCOLOR_INTENSITY_SCALE_ERR = 269512711,
		MVALG_STS_ERR_MVBCOLOR_COLOR_FILE_INVALID = 269512712,
		MVALG_STS_ERR_MVBCOLOR_NO_IMG_DATA_IN_MODEL = 269512713,
		MVALG_STS_ERR_MVBCOLOR_RECOGNITION_K_ERROR = 269512714,
		MVALG_STS_ERR_MVBCOLOR_MODEL_DATA_PTR_ERROR = 269512715,
		MVALG_STS_ERR_MVBCOLOR_MODEL_ARG_ERROR = 269512716,
		MVALG_STS_ERR_MVBCOLOR_MODU_COLOR_SPACE_CONVERT_DISABLE = 269512717,
		MVALG_STS_ERR_MVBCOLOR_MODU_COLOR_EXTRACT_DISABLE = 269512718,
		MVALG_STS_ERR_MVBCOLOR_MODU_COLOR_MULTI_EXTRACT_DISABLE = 269512719,
		MVALG_STS_ERR_MVBCOLOR_MODU_COLOR_MEASURE_DISABLE = 269512720,
		MVALG_STS_ERR_MVBCOLOR_MODU_COLOR_SEGMENT_MODEL_CREATE_DISABLE = 269512721,
		MVALG_STS_ERR_MVBCOLOR_MODU_COLOR_SEGMENT_DISABLE = 269512722,
		MVALG_STS_ERR_MVBCOLOR_MODU_COLOR_SEGMENT_ANALYSIS_DISABLE = 269512723,
		MVALG_STS_ERR_MVBCOLOR_MODU_COLOR_RECOGNITION_MODEL_CREATE_DISABLE = 269512724,
		MVALG_STS_ERR_MVBCOLOR_MODU_COLOR_RECOGNITION_DISABLE = 269512725,
		MVALG_STS_ERR_MVBCOLOR_PARAM_COLOR_SPACE_TYPE = 269512726,
		MVALG_STS_ERR_MVBCOLOR_PARAM_COLOR_SPACE_CONVERT_TYPE = 269512727,
		MVALG_STS_ERR_MVBCOLOR_PARAM_RGB_CONVERT_GRAY_TYPE = 269512728,
		MVALG_STS_ERR_MVBCOLOR_PARAM_RGB_CONVERT_GRAY_R_RATIO = 269512729,
		MVALG_STS_ERR_MVBCOLOR_PARAM_RGB_CONVERT_GRAY_G_RATIO = 269512730,
		MVALG_STS_ERR_MVBCOLOR_PARAM_RGB_CONVERT_GRAY_B_RATIO = 269512731,
		MVALG_STS_ERR_MVBCOLOR_PARAM_EXTRACT_C1_LOW_TOLERANCE = 269512732,
		MVALG_STS_ERR_MVBCOLOR_PARAM_EXTRACT_C1_HIGH_TOLERANCE = 269512733,
		MVALG_STS_ERR_MVBCOLOR_PARAM_EXTRACT_C2_LOW_TOLERANCE = 269512734,
		MVALG_STS_ERR_MVBCOLOR_PARAM_EXTRACT_C2_HIGH_TOLERANCE = 269512735,
		MVALG_STS_ERR_MVBCOLOR_PARAM_EXTRACT_C3_LOW_TOLERANCE = 269512736,
		MVALG_STS_ERR_MVBCOLOR_PARAM_EXTRACT_C3_HIGH_TOLERANCE = 269512737,
		MVALG_STS_ERR_MVBCOLOR_PARAM_MEASURE_HIST_BIN_NUM = 269512738,
		MVALG_STS_ERR_MVBCOLOR_PARAM_KERNEL_SIZE = 269512739,
		MVALG_STS_ERR_MVBCOLOR_PARAM_COLOR_SALIENCY_THRESH = 269512740,
		MVALG_STS_ERR_MVBCOLOR_PARAM_COLOR_SATURATION_THRESH = 269512741,
		MVALG_STS_ERR_MVBCOLOR_PARAM_COLOR_INTENSITY_LOW_THRESH = 269512742,
		MVALG_STS_ERR_MVBCOLOR_PARAM_COLOR_INTENSITY_HIGH_THRESH = 269512743,
		MVALG_STS_ERR_MVBCOLOR_PARAM_COLOR_SEGMENT_OUTPUT_TYPE = 269512744,
		MVALG_STS_ERR_MVBCOLOR_PARAM_COLOR_MINIMUM_PIXEL_COUNT = 269512745,
		MVALG_STS_ERR_MVBCOLOR_PARAM_COLOR_FEATURE_TYPE = 269512746,
		MVALG_STS_ERR_MVBCOLOR_PARAM_SENSITIVITY_MODE = 269512747,
		MVALG_STS_ERR_MVBCOLOR_PARAM_SATURATION_THRESH = 269512748,
		MVALG_STS_ERR_MVBCOLOR_PARAM_BLACK_GRAY_THRESH = 269512749,
		MVALG_STS_ERR_MVBCOLOR_PARAM_WHITE_GRAY_THRESH = 269512750,
		MVALG_STS_ERR_MVBCOLOR_PARAM_INTENSITY_ENABLE = 269512751,
		MVALG_STS_ERR_MVBCOLOR_PARAM_K = 269512752,
		MVALG_STS_ERR_MVBCOLOR_PARAM_DISTANCE_TYPE = 269512753,
		MVALG_STS_ERR_MVBCOLOR_MODU_COLOR_EXTRACT_MEASURE_DISABLE = 269512754,
		MVALG_STS_ERR_MVBCOLOR_MODU_COLOR_SEGMENT_SEGMENT_MODEL_CREATE_DISABLE = 269512755,
		MVALG_STS_ERR_MVBCOLOR_MODU_COLOR_RECOGNITION_MODEL_CREATE_RECOGNITION_DISABLE = 269512756,
		MVALG_STS_ERR_MVBCOLOR_MODU_COLOR_EXTRACT_MULTI_EXTRACT_MEASURE_DISABLE = 269512757,
		MVALG_STS_ERR_MVBCOLOR_PARAM_EXTRACT_CENTER_METHOD = 269512758,
		MVALG_STS_ERR_MVBCOLOR_PARAM_EXTRACT_FEATURE_INTERVAL_MIN = 269512759,
		MVALG_STS_ERR_MVBCOLOR_PARAM_EXTRACT_FEATURE_THRESH_VALUE = 269512760,
		MVALG_STS_ERR_MVBCOLOR_PARAM_RANGE_UNENABLE = 269512761,
		MVALG_STS_ERR_MVBCOLOR_PARAM_RANGE_C1_LOW_HIGH_TOLERANCE = 269512762,
		MVALG_STS_ERR_MVBCOLOR_PARAM_RANGE_C2_LOW_HIGH_TOLERANCE = 269512763,
		MVALG_STS_ERR_MVBCOLOR_PARAM_RANGE_C3_LOW_HIGH_TOLERANCE = 269512764,
		MVALG_STS_ERR_MVBGEOFIND_MODU_EDGE_FINDER = 269488128,
		MVALG_STS_ERR_MVBGEOFIND_MODU_EDGE_PAIR_FINDER = 269488129,
		MVALG_STS_ERR_MVBGEOFIND_MODU_LINE_FINDER = 269488130,
		MVALG_STS_ERR_MVBGEOFIND_MODU_PAIR_LINE_FINDER = 269488131,
		MVALG_STS_ERR_MVBGEOFIND_MODU_PARALLEL_FINDER = 269488132,
		MVALG_STS_ERR_MVBGEOFIND_MODU_MULTILINE_FINDER = 269488133,
		MVALG_STS_ERR_MVBGEOFIND_MODU_PEAK_FINDER = 269488134,
		MVALG_STS_ERR_MVBGEOFIND_MODU_CORNER_FINDER = 269488135,
		MVALG_STS_ERR_MVBGEOFIND_MODU_RECTANGLE_FINDER = 269488136,
		MVALG_STS_ERR_MVBGEOFIND_MODU_CIRCLE_FINDER = 269488137,
		MVALG_STS_ERR_MVBGEOFIND_MODU_ELLIPSE_FINDER = 269488138,
		MVALG_STS_ERR_MVBGEOFIND_MODU_BLOB_FINDER = 269488139,
		MVALG_STS_ERR_MVBGEOFIND_MODU_LUM_CHECK = 269488140,
		MVALG_STS_ERR_MVBGEOFIND_MODU_QUADRANGLE_FINDER = 269488141,
		MVALG_STS_ERR_MVBGEOFIND_MODU_CIRCLE_FINDER_V2 = 269488142,
		MVALG_STS_ERR_MVBGEOFIND_MODU_MARK_FIND = 269488143,
		MVALG_STS_ERR_MVBGEOFIND_MODU_REGION_PROJECTION = 269488144,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_MIN_RADIUS = 269488145,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_MAX_RADIUS = 269488146,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_EDGE_THRESHOLD = 269488147,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_EDGE_POLARITY = 269488148,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_FIND_MODE = 269488149,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_CALIPER_NUM = 269488150,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_START_ANGLE = 269488151,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_ANGLE_EXTEND = 269488152,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_CCD_SAMPLE_SCALE = 269488153,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_CCD_CIRCLE_THRESH = 269488154,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_HALF_KERNEL_SIZE = 269488155,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_PROJECTION_LENGTH = 269488156,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_FIT_FUN = 269488157,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_FIT_INIT_TYPE = 269488158,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_FIT_REJECT_NUM = 269488159,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_FIT_REJECT_DIST = 269488160,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_V2_FIND_MODE = 269488161,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_V2_CALIPER_NUM = 269488162,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_V2_PROJECTION_LENGTH = 269488163,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_V2_EDGE_POLARITY = 269488164,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_V2_EDGE_THRESHOLD = 269488165,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_V2_HALF_KERNEL_SIZE = 269488166,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_V2_FIT_FUN = 269488167,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_V2_FIT_INIT_TYPE = 269488168,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_V2_FIT_REJECT_NUM = 269488169,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_V2_FIT_FIT_REJECT_DIST = 269488170,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LINE_EDGE_POLARITY = 269488171,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LINE_FIND_MODE = 269488172,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LINE_FIND_ORIENT = 269488173,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LINE_EDGE_THRESHOLD = 269488174,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LINE_CALIPER_NUM = 269488175,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LINE_REGION_WIDTH = 269488176,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LINE_REJECT_DIST = 269488177,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LINE_HALF_KERNEL_SIZE = 269488178,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LINE_FIT_FUN = 269488179,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LINE_FIT_INIT_TYPE = 269488180,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LINE_REJECT_NUM = 269488181,
		MVALG_STS_ERR_MVBGEOFIND_MODU_CIRCLR_ANN_ROI = 269488182,
		MVALG_STS_ERR_MVBGEOFIND_MODU_LINE_BOX_ROI = 269488183,
		MVALG_STS_ERR_MVBGEOFIND_MUDO_MULTI_CLS_BLOB_FINDER = 269488184,
		MVALG_STS_ERR_MVBGEOFIND_MUDO_BOX_ROI = 269488185,
		MVALG_STS_ERR_MVBGEOFIND_MUDO_ANN_ROI = 269488186,
		MVALG_STS_ERR_MVBGEOFIND_MUDO_NEARST_POINT = 269488187,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_EDGE0_POLARITY = 269488188,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_EDGE1_POLARITY = 269488189,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_HALF_KERNEL_SIZE = 269488190,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_EDGE_THRESHOLD = 269488191,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_EDGE_PAIR_WIDTH = 269488192,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_MAXIMUM = 269488193,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_PROJECTION_TYPE = 269488194,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_SCORING_TYPE = 269488195,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_CONTRAST_DROP = 269488196,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_CONTRAST_X0 = 269488197,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_CONTRAST_X1 = 269488198,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_CONTRAST_XC = 269488199,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_CONTRAST_Y0 = 269488200,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_CONTRAST_Y1 = 269488201,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_DROP = 269488202,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_X0 = 269488203,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_X1 = 269488204,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_XC = 269488205,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_Y0 = 269488206,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_Y1 = 269488207,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NEG_DROP = 269488208,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NEG_X0 = 269488209,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NEG_X1 = 269488210,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NEG_XC = 269488211,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NEG_Y0 = 269488212,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NEG_Y1 = 269488213,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NORM_DROP = 269488214,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NORM_X0 = 269488215,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NORM_X1 = 269488216,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NORM_XC = 269488217,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NORM_Y0 = 269488218,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NORM_Y1 = 269488219,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NORM_NEG_DROP = 269488220,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NORM_NEG_X0 = 269488221,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NORM_NEG_X1 = 269488222,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NORM_NEG_XC = 269488223,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NORM_NEG_Y0 = 269488224,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_POSITION_NORM_NEG_Y1 = 269488225,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_NORM_DROP = 269488226,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_NORM_X0 = 269488227,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_NORM_X1 = 269488228,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_NORM_XC = 269488229,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_NORM_Y0 = 269488230,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_NORM_Y1 = 269488231,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_DROP = 269488232,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_X0 = 269488233,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_X1 = 269488234,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_XC = 269488235,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_Y0 = 269488236,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_Y1 = 269488237,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_ASYM_DROP = 269488238,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_ASYM_X0 = 269488239,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_ASYM_X1 = 269488240,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_ASYM_XC = 269488241,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_ASYM_Y0 = 269488242,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_ASYM_Y1 = 269488243,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_ASYM_DROPH = 269488244,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_ASYM_X0H = 269488245,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_ASYM_X1H = 269488246,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_ASYM_XCH = 269488247,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_ASYM_Y0H = 269488248,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_SIZE_DIFF_NORM_ASYM_Y1H = 269488249,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_GRAY_DROP = 269488250,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_GRAY_X0 = 269488251,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_GRAY_X1 = 269488252,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_GRAY_XC = 269488253,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_GRAY_Y0 = 269488254,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_S_GRAY_Y1 = 269488255,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_FIND_FUZZY_FLAG = 269488256,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_SORT_TYPE = 269488257,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_HALF_KERNEL_SIZE = 269488258,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_THRESHOLD = 269488259,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_POLARITY = 269488260,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_FIND_ORIENT = 269488261,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_FIND_MODE = 269488262,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_MAXIMUM = 269488263,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_MIN_SCORE = 269488264,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_SORT_TYPE = 269488265,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_WIDTH_HALF_KERNEL_SIZE = 269488266,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_WIDTH_EDGE_THRESHOLD = 269488267,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_WIDTH_EDGE0_POLARITY = 269488268,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_WIDTH_EDGE1_POLARITY = 269488269,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_WIDTH_FIND_ORIENT = 269488270,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_WIDTH_FIND_MODE = 269488271,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_WIDTH_MAXIMUM = 269488272,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_WIDTH_IDEA_WIDTH = 269488273,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_WIDTH_MIN_SCORE = 269488274,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_WIDTH_SORT_TYPE = 269488275,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_WIDTH_P2BOX_DIST = 269488276,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIRCLE_V2_FIND_P2BOX_DIST = 269488277,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_DETECT_LOW_THRESH = 269488278,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_DETECT_HIGH_THRESH = 269488279,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_DISTANCE_TOLERANCE = 269488280,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_EDGE_COLLECT_POINT_NUM = 269488281,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_POINT_ROI_WIDTH = 269488282,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_POINT_ROI_HEIGHT = 269488283,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_MIN_POINT_FIT_NUM = 269488284,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_MAX_POINT_FIT_NUM = 269488285,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIR_FIND_FIT_INIT_TYPE = 269488286,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIR_FIND_FIT_WEIGHT_FUN = 269488287,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIR_FIND_FIT_MAX_ITERS = 269488288,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIR_FIND_FIT_REJECT_NUM = 269488289,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIR_FIND_FIT_REJECT_DIST = 269488290,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIR_FIND_FIT_EXPECT_RADIUS = 269488291,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CIR_FIND_FIT_RADIUS_TOLERANCE = 269488292,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LINE_FIND_P2BOX_DIST = 269488293,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_LINE_TYPE = 269488294,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_FIND_ORIENT = 269488295,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_EDGE_POLARITY = 269488296,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_EDGE_STRENGTH = 269488297,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_KERNER_SIZE = 269488298,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_COUNT = 269488299,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_PROJECTION_LENGTH = 269488300,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_FIT_INIT_TYPE = 269488301,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_FIT_FUN = 269488302,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_FIT_MAX_ITER = 269488303,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_FIT_REJECT_NUM = 269488304,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CALIPER_FIT_REJECT_DIST = 269488305,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_EDGE_TYPE = 269488306,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_EDGE_ORIENT = 269488307,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_EDGE0_POLARITY = 269488308,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_EDGE1_POLARITY = 269488309,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_EDGE_THRESHOLD = 269488310,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_HALF_KERNEL_SIZE = 269488311,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_CALIPER_NUM = 269488312,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_PROJECTION_LENGTH = 269488313,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_IDEA_WIDTH = 269488314,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_FIT_INIT_TYPE = 269488315,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_FIT_FUN = 269488316,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_FIT_REJECT_NUM = 269488317,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_FIT_REJECT_DIST = 269488318,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PAIR_LINE_DETECT_ANGLE_TOL = 269488319,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_FIND_MODE = 269488320,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_EDGE_ORIENT = 269488321,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_EDGE_POLARITY = 269488322,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_EDGE_THRESHOLD = 269488323,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_HALF_KERNEL_SIZE = 269488324,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_CALIPER_NUM = 269488325,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_PROJECTION_LENGTH = 269488326,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_IDEA_WIDTH = 269488327,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_FIT_INIT_TYPE = 269488328,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_FIT_FUN = 269488329,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_FIT_REJECT_DIST = 269488330,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_MAXIMUM = 269488331,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_SEQ_NUM = 269488332,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PARALLEL_DETECT_SORT_TYPE = 269488333,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_MULTILINE_FIND_GRADIENT_FIELD_SIZE = 269488334,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_MULTILINE_FIND_PROJECTION_LENGTH = 269488335,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_MULTILINE_FIND_EDGE_THRESHOLD = 269488336,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_MULTILINE_FIND_NORMAL_CONTRAST_TH = 269488337,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_MULTILINE_FIND_EDGE_POLARITY = 269488338,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_MULTILINE_FIND_EDGE_ANGLE_TOLERANCE = 269488339,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_MULTILINE_FIND_EDGE_DIST_TOLERANCE = 269488340,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_MULTILINE_FIND_LINE_MAX_NUM = 269488341,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_MULTILINE_FIND_LINE_COVERAGE_TH = 269488342,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_MULTILINE_FIND_LINE_ROTATION_TOLERANCE = 269488343,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_MULTILINE_FIND_LINE_FIT_FUN = 269488344,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PEAK_DETECT_EDGE_POLARITY = 269488345,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PEAK_DETECT_EDGE_THRESHOLD = 269488346,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PEAK_DETECT_HALF_KERNEL_SIZE = 269488347,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PEAK_DETECT_SCAN_WIDTH = 269488348,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_PEAK_DETECT_FIND_ORIENT = 269488349,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_EDGE0_TYPE = 269488350,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_EDGE0_ORIENT = 269488351,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_EDGE0_POLARITY = 269488352,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_EDGE1_TYPE = 269488353,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_EDGE1_ORIENT = 269488354,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_EDGE1_POLARITY = 269488355,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_EDGE_THRESHOLD = 269488356,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_HALF_KERNEL_SIZE = 269488357,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_CALIPER_NUM = 269488358,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_PROJECTION_LENGTH = 269488359,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_FIT_INIT_TYPE = 269488360,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_FIT_FUN = 269488361,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_FIT_REJECT_NUM = 269488362,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_CORNER_DETECT_FIT_REJECT_DIST = 269488363,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_EDGE_TYPE = 269488364,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_EDGE_UP_POLARITY = 269488365,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_EDGE_DOWN_POLARITY = 269488366,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_EDGE_LEFT_POLARITY = 269488367,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_EDGE_RIGHT_POLARITY = 269488368,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_EDGE_THRESHOLD = 269488369,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_HALF_KERNEL_SIZE = 269488370,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_CALIPER_NUM = 269488371,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_PROJECTION_LENGTH = 269488372,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_IDEA_WIDTH = 269488373,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_IDEA_HEIGHT = 269488374,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_FIT_INIT_TYPE = 269488375,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_FIT_FUN = 269488376,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_FIT_REJECT_NUM = 269488377,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_RECT_DETECT_FIT_REJECT_DIST = 269488378,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_BIN_TYPE = 269488379,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_BIN_POLARITY = 269488380,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_BIN_LOW_TH = 269488381,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_BIN_HIGH_TH = 269488382,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_BIN_SOFTNESS = 269488383,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_BIN_SOFT_LOW_TH = 269488384,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_BIN_SOFT_HIGH_TH = 269488385,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_BIN_LEFT_RATIO = 269488386,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_BIN_RIGHT_RATIO = 269488387,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_BIN_LOW_TH_RATIO = 269488388,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_BIN_HIGHT_TH_RATIO = 269488389,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_CONNECTIVITY = 269488390,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_HOLE_MIN_AREA = 269488391,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_SELECT_BLOB_MAXIMUM = 269488392,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_SORT_FEATURE = 269488393,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_SORT_MODE = 269488394,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_SELECT_ENABLE = 269488395,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MIN_AREA = 269488396,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MAX_AREA = 269488397,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_AREA_WEIGHT = 269488398,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MIN_PERIMETER = 269488399,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MAX_PERIMETER = 269488400,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_PERIMETER_WEIGHT = 269488401,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MIN_SHORT_AXIS = 269488402,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MAX_SHORT_AXIS = 269488403,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_SHORT_AXIS_WEIGHT = 269488404,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MIN_LONG_AXIS = 269488405,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MAX_LONG_AXIS = 269488406,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_LONG_AXIS_WEIGHT = 269488407,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MIN_AXIS_RATIO = 269488408,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MAX_AXIS_RATIO = 269488409,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_AXIS_RATIO_WEIGHT = 269488410,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MIN_CIRCULARITY = 269488411,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MAX_CIRCULARITY = 269488412,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_CIRCULARITY_WEIGHT = 269488413,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MIN_RECTANGULARITY = 269488414,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MAX_RECTANGULARITY = 269488415,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_RECTANGULARITY_WEIGHT = 269488416,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MIN_CENTRA_BIAS = 269488417,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MAX_CENTRA_BIAS = 269488418,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_CENTRA_BIAS_WEIGHT = 269488419,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_BLOB_FIND_MIN_OVERLAP_RATIO = 269488420,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LUM_CHECK_MIN_LUM = 269488421,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LUM_CHECK_MAX_LUM = 269488422,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_LUM_CHECK_MIN_AREA = 269488423,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_ELLIPSE_MIN_RADIUS = 269488424,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_ELLIPSE_MAX_RADIUS = 269488425,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_ELLIPSE_EDGE_POLARITY = 269488426,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_ELLIPSE_FIND_MODE = 269488427,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_ELLIPSE_EDGE_THRESHOLD = 269488428,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_ELLIPSE_RAY_NUM = 269488429,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_ELLIPSE_EDGE_WIDTH = 269488430,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_ELLIPSE_REGION_WIDTH = 269488431,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_ELLIPSE_ANGLE_START = 269488432,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_ELLIPSE_ANGLE_EXTEND = 269488433,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_TOP_LINE_EDGE_POLARITY = 269488434,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_TOP_LINE_FIND_MODE = 269488435,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_TOP_LINE_FIND_ORIENT = 269488436,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_TOP_LINE_EDGE_THRESHOLD = 269488437,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_TOP_LINE_CALIPER_NUM = 269488438,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_TOP_LINE_REGION_WIDTH = 269488439,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_TOP_LINE_HALF_KERNEL_SIZE = 269488440,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_TOP_LINE_FIT_FUN = 269488441,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_TOP_LINE_FIT_INIT_TYPE = 269488442,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_TOP_LINE_REJECT_DIST = 269488443,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_TOP_LINE_REJECT_NUM = 269488444,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_RIGHT_LINE_EDGE_POLARITY = 269488445,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_RIGHT_LINE_FIND_MODE = 269488446,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_RIGHT_LINE_FIND_ORIENT = 269488447,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_RIGHT_LINE_EDGE_THRESHOLD = 269488448,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_RIGHT_LINE_CALIPER_NUM = 269488449,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_RIGHT_LINE_REGION_WIDTH = 269488450,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_RIGHT_LINE_HALF_KERNEL_SIZE = 269488451,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_RIGHT_LINE_FIT_FUN = 269488452,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_RIGHT_LINE_FIT_INIT_TYPE = 269488453,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_RIGHT_LINE_REJECT_DIST = 269488454,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_RIGHT_LINE_REJECT_NUM = 269488455,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_BOTTOM_LINE_EDGE_POLARITY = 269488456,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_BOTTOM_LINE_FIND_MODE = 269488457,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_BOTTOM_LINE_FIND_ORIENT = 269488458,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_BOTTOM_LINE_EDGE_THRESHOLD = 269488459,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_BOTTOM_LINE_CALIPER_NUM = 269488460,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_BOTTOM_LINE_REGION_WIDTH = 269488461,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_BOTTOM_LINE_HALF_KERNEL_SIZE = 269488462,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_BOTTOM_LINE_FIT_FUN = 269488463,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_BOTTOM_LINE_FIT_INIT_TYPE = 269488464,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_BOTTOM_LINE_REJECT_DIST = 269488465,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_BOTTOM_LINE_REJECT_NUM = 269488466,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_LEFT_LINE_EDGE_POLARITY = 269488467,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_LEFT_LINE_FIND_MODE = 269488468,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_LEFT_LINE_FIND_ORIENT = 269488469,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_LEFT_LINE_EDGE_THRESHOLD = 269488470,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_LEFT_LINE_CALIPER_NUM = 269488471,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_LEFT_LINE_REGION_WIDTH = 269488472,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_LEFT_LINE_HALF_KERNEL_SIZE = 269488473,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_LEFT_LINE_FIT_FUN = 269488474,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_LEFT_LINE_FIT_INIT_TYPE = 269488475,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_LEFT_LINE_REJECT_DIST = 269488476,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_QUADRANGLE_LEFT_LINE_REJECT_NUM = 269488477,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_FINDMARK_ROTATE_ANGLE = 269488478,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_FINDMARK_ROTATE_STEP = 269488479,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_FINDMARK_PROJECT_OFFSET = 269488480,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_FINDMARK_LOCATION_TYPE = 269488481,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_FINDMARK_MARK_TYPE = 269488482,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_REGION_PROJECTION_KERNEL_SIZE = 269488483,
		MVALG_STS_ERR_MVBGEOFIND_PARAM_REGION_PROJECTION_INTERPOLATION = 269488484,
		MVALG_STS_ERR_MVBGEOFIND_MODU_CIRCLE_RATE = 269488485,
		MVALG_STS_ERR_MVBGEOFIND_MODU_LINE_RATE = 269488486,
		MVALG_STS_ERR_MVBGEOFIND_MODU_CIRCLE_AREA_RATE = 269488487,
		MVALG_STS_ERR_MVBMEASURE_MODU_GEOMETRY_MEASURE_DISABLE = 269492224,
		MVALG_STS_ERR_MVBMEASURE_MODU_INTENSITY_MEASURE_DISABLE = 269492225,
		MVALG_STS_ERR_MVBMEASURE_MODU_GEOMETRY_FIT_DISABLE = 269492226,
		MVALG_STS_ERR_MVBMEASURE_PARAM_CIRCLE_FIT_INIT_TYPE = 269492227,
		MVALG_STS_ERR_MVBMEASURE_PARAM_CIRCLE_FIT_WEIGHT_FUN = 269492228,
		MVALG_STS_ERR_MVBMEASURE_PARAM_CIRCLE_FIT_MAX_ITERS = 269492229,
		MVALG_STS_ERR_MVBMEASURE_PARAM_CIRCLE_FIT_REJECT_NUM = 269492230,
		MVALG_STS_ERR_MVBMEASURE_PARAM_CIRCLE_FIT_REJECT_DIST = 269492231,
		MVALG_STS_ERR_MVBMEASURE_PARAM_CIRCLE_FIT_EXPECT_RADIUS = 269492232,
		MVALG_STS_ERR_MVBMEASURE_PARAM_CIRCLE_FIT_RADIUS_TOLERANCE = 269492233,
		MVALG_STS_ERR_MVBMEASURE_PARAM_LINE_FIT_INIT_TYPE = 269492234,
		MVALG_STS_ERR_MVBMEASURE_PARAM_LINE_FIT_WEIGHT_FUN = 269492235,
		MVALG_STS_ERR_MVBMEASURE_PARAM_LINE_FIT_MAX_ITERS = 269492236,
		MVALG_STS_ERR_MVBMEASURE_PARAM_LINE_FIT_REJECT_NUM = 269492237,
		MVALG_STS_ERR_MVBMEASURE_PARAM_LINE_FIT_REJECT_DIST = 269492238,
		MVALG_STS_ERR_MVBMEASURE_PARAM_PIXEL_COUNT_THRESH = 269492239,
		MVALG_STS_ERR_MVBPREPRO_MODU_ENHANCE_DISABLE = 269508608,
		MVALG_STS_ERR_MVBPREPRO_MODU_FILTER_DISABLE = 269508609,
		MVALG_STS_ERR_MVBPREPRO_MODU_TRAN_DISABLE = 269508610,
		MVALG_STS_ERR_MVBPREPRO_MODU_BINA_DISABLE = 269508611,
		MVALG_STS_ERR_MVBPREPRO_MODU_GRAY_MORP_DISABLE = 269508612,
		MVALG_STS_ERR_MVBPREPRO_MODU_BINARY_MORP_DISABLE = 269508613,
		MVALG_STS_ERR_MVBPREPRO_MODU_MATH_DISABLE = 269508614,
		MVALG_STS_ERR_MVBPREPRO_MODU_STATISTICS_DISABLE = 269508615,
		MVALG_STS_ERR_MVBPREPRO_MODU_SHARPNESS_DISABLE = 269508616,
		MVALG_STS_ERR_MVBPREPRO_MODU_NORMLIZE_DISABLE = 269508617,
		MVALG_STS_ERR_MVBPREPRO_MODU_FRAME_MEAN_DISABLE = 269508618,
		MVALG_STS_ERR_MVBPREPRO_MODU_UNDO_DISTORT_DISABLE = 269508619,
		MVALG_STS_ERR_MVBPREPRO_MODU_MASK_GENERATE_DISABLE = 269508620,
		MVALG_STS_ERR_MVBPREPRO_MODU_COPY_REGION_DISABLE = 269508621,
		MVALG_STS_ERR_MVBPREPRO_MODU_IMG_ROTATE_DISABLE = 269508622,
		MVALG_STS_ERR_MVBPREPRO_MODU_IMG_MIRROR_DISABLE = 269508623,
		MVALG_STS_ERR_MVBPREPRO_MODU_POLAR_UNWARP_DISABLE = 269508624,
		MVALG_STS_ERR_MVBPREPRO_MODU_AFFINE_TRANS_DISABLE = 269508625,
		MVALG_STS_ERR_MVBPREPRO_MODU_TRAN_ALL_DISABLE = 269508626,
		MVALG_STS_ERR_MVBPREPRO_PARAM_ENHANCE_TYPE = 269508627,
		MVALG_STS_ERR_MVBPREPRO_PARAM_ENHANCE_CONTRAST_FACTOR = 269508628,
		MVALG_STS_ERR_MVBPREPRO_PARAM_ENHANCE_SHARPEN_FACTOR = 269508629,
		MVALG_STS_ERR_MVBPREPRO_PARAM_ENHANCE_GAMMA = 269508630,
		MVALG_STS_ERR_MVBPREPRO_PARAM_ENHANCE_SHARPEN_KERNELSIZE = 269508631,
		MVALG_STS_ERR_MVBPREPRO_PARAM_ENHANCE_LBCE_STRENGTH = 269508632,
		MVALG_STS_ERR_MVBPREPRO_PARAM_ENHANCE_LBCE_CEIL_SLOPE = 269508633,
		MVALG_STS_ERR_MVBPREPRO_PARAM_ENHANCE_LBCE_FLOOR_SLOPE = 269508634,
		MVALG_STS_ERR_MVBPREPRO_PARAM_ENHANCE_LBCE_SHADOW = 269508635,
		MVALG_STS_ERR_MVBPREPRO_PARAM_ENHANCE_LBCE_BRIGHT = 269508636,
		MVALG_STS_ERR_MVBPREPRO_PARAM_ENHANCE_LBCE_CUT_OFF = 269508637,
		MVALG_STS_ERR_MVBPREPRO_PARAM_SHADE_CORRECT_DIR = 269508638,
		MVALG_STS_ERR_MVBPREPRO_PARAM_SHADE_CORRECT_RATIO = 269508639,
		MVALG_STS_ERR_MVBPREPRO_PARAM_SHADE_CORRECT_GAIN = 269508640,
		MVALG_STS_ERR_MVBPREPRO_PARAM_SHADE_CORRECT_OFFSET = 269508641,
		MVALG_STS_ERR_MVBPREPRO_PARAM_SHADE_CORRECT_NOISE = 269508642,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BRIGHT_ADJUST_GAIN = 269508643,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BRIGHT_ADJUST_OFFSET = 269508644,
		MVALG_STS_ERR_MVBPREPRO_PARAM_GRAY_MORP_TYPE = 269508645,
		MVALG_STS_ERR_MVBPREPRO_PARAM_GRAY_MORP_SHAPE = 269508646,
		MVALG_STS_ERR_MVBPREPRO_PARAM_GRAY_MORP_ITERATIONS = 269508647,
		MVALG_STS_ERR_MVBPREPRO_PARAM_GRAY_MORP_KERNELSIZE_X = 269508648,
		MVALG_STS_ERR_MVBPREPRO_PARAM_GRAY_MORP_KERNELSIZE_Y = 269508649,
		MVALG_STS_ERR_MVBPREPRO_PARAM_GRAY_MORP_ANCHOR_X = 269508650,
		MVALG_STS_ERR_MVBPREPRO_PARAM_GRAY_MORP_ANCHOR_Y = 269508651,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINARY_MORP_TYPE = 269508652,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINARY_MORP_SHAPE = 269508653,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINARY_MORP_ITERATIONS = 269508654,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINARY_MORP_KERNELSIZE_X = 269508655,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINARY_MORP_KERNELSIZE_Y = 269508656,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINARY_MORP_ANCHOR_X = 269508657,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINARY_MORP_ANCHOR_Y = 269508658,
		MVALG_STS_ERR_MVBPREPRO_PARAM_TRAN_TYPE = 269508659,
		MVALG_STS_ERR_MVBPREPRO_PARAM_TRAN_ANGLE = 269508660,
		MVALG_STS_ERR_MVBPREPRO_PARAM_TRAN_INTERPOLATION = 269508661,
		MVALG_STS_ERR_MVBPREPRO_PARAM_SCALE_SIZE_HEIGHT = 269508662,
		MVALG_STS_ERR_MVBPREPRO_PARAM_SCALE_SIZE_WIDTH = 269508663,
		MVALG_STS_ERR_MVBPREPRO_PARAM_TRAN_START_ANGLE = 269508664,
		MVALG_STS_ERR_MVBPREPRO_PARAM_TRAN_ANGLE_SPAN = 269508665,
		MVALG_STS_ERR_MVBPREPRO_PARAM_TRAN_IN_RADIUS = 269508666,
		MVALG_STS_ERR_MVBPREPRO_PARAM_TRAN_OUT_RADIUS = 269508667,
		MVALG_STS_ERR_MVBPREPRO_PARAM_TRAN_CENTER_X = 269508668,
		MVALG_STS_ERR_MVBPREPRO_PARAM_TRAN_CENTER_Y = 269508669,
		MVALG_STS_ERR_MVBPREPRO_PARAM_TRAN_MIRROR_TYPE = 269508670,
		MVALG_STS_ERR_MVBPREPRO_PARAM_REGION_COPY_TYPE = 269508671,
		MVALG_STS_ERR_MVBPREPRO_PARAM_REGION_COPY_FILL_VAL = 269508672,
		MVALG_STS_ERR_MVBPREPRO_PARAM_REGION_COPY_EXT_FILL_VAL = 269508673,
		MVALG_STS_ERR_MVBPREPRO_PARAM_TRAN_POLAR_UNWARP_ANGLE_DIR = 269508674,
		MVALG_STS_ERR_MVBPREPRO_PARAM_TRAN_POLAR_UNWARP_RADIUS_DIR = 269508675,
		MVALG_STS_ERR_MVBPREPRO_PARAM_AFFINE_TRAN_INTERPOLATION = 269508676,
		MVALG_STS_ERR_MVBPREPRO_PARAM_AFFINE_TRAN_EXTENT_TYPE = 269508677,
		MVALG_STS_ERR_MVBPREPRO_PARAM_AFFINE_TRAN_EXTENT_VAL = 269508678,
		MVALG_STS_ERR_MVBPREPRO_PARAM_FILT_TYPE = 269508679,
		MVALG_STS_ERR_MVBPREPRO_PARAM_FILT_KERNELSIZE_X = 269508680,
		MVALG_STS_ERR_MVBPREPRO_PARAM_FILT_KERNELSIZE_Y = 269508681,
		MVALG_STS_ERR_MVBPREPRO_PARAM_FILT_GAUSS_KERNELSIZE = 269508682,
		MVALG_STS_ERR_MVBPREPRO_PARAM_FILT_SIGMA = 269508683,
		MVALG_STS_ERR_MVBPREPRO_PARAM_FILT_HIGH_THRE = 269508684,
		MVALG_STS_ERR_MVBPREPRO_PARAM_FILT_LOW_THRE = 269508685,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINA_TYPE = 269508686,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINA_LOW_THRESH = 269508687,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINA_HIGH_THRESH = 269508688,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINA_KERNELSIZE_X = 269508689,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINA_KERNELSIZE_Y = 269508690,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINA_GAUSS_KERNELSIZE = 269508691,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINA_SIGMA = 269508692,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINA_LINE_SCAN_MODE = 269508693,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINA_LINE_SCAN_LEN = 269508694,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINA_LINE_SCAN_THRESH = 269508695,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINA_LINE_SCAN_SEG_TYPE = 269508696,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINA_COMPARE_TYPE = 269508697,
		MVALG_STS_ERR_MVBPREPRO_PARAM_BINA_DYN_OFFSET = 269508698,
		MVALG_STS_ERR_MVBPREPRO_PARAM_ARITHMETIC_TYPE = 269508699,
		MVALG_STS_ERR_MVBPREPRO_PARAM_STATISTICS_TYPE = 269508700,
		MVALG_STS_ERR_MVBPREPRO_PARAM_SHARPNESS_MODE = 269508701,
		MVALG_STS_ERR_MVBPREPRO_PARAM_SHARPNESS_NOISE_LEVEL = 269508702,
		MVALG_STS_ERR_MVBPREPRO_PARAM_NORMLIZE_TYPE = 269508703,
		MVALG_STS_ERR_MVBPREPRO_PARAM_NORMLIZE_MEAN_VAL = 269508704,
		MVALG_STS_ERR_MVBPREPRO_PARAM_NORMLIZE_STD_VAL = 269508705,
		MVALG_STS_ERR_MVBPREPRO_PARAM_NORMLIZE_LEFT_CLIP_PERCENT = 269508706,
		MVALG_STS_ERR_MVBPREPRO_PARAM_NORMLIZE_RIGHT_CLIP_PERCENT = 269508707,
		MVALG_STS_ERR_MVBPREPRO_PARAM_NORMLIZE_DST_LEFT_POS = 269508708,
		MVALG_STS_ERR_MVBPREPRO_PARAM_NORMLIZE_DST_RIGHT_POS = 269508709,
		MVALG_STS_ERR_MVBPREPRO_PARAM_FRAME_MEAN_LOW_SCALE = 269508710,
		MVALG_STS_ERR_MVBPREPRO_PARAM_FRAME_MEAN_LOW_OFFSET = 269508711,
		MVALG_STS_ERR_MVBPREPRO_PARAM_FRAME_MEAN_HIGH_SCALE = 269508712,
		MVALG_STS_ERR_MVBPREPRO_PARAM_FRAME_MEAN_HIGH_OFFSET = 269508713,
		MVALG_STS_ERR_MVBPREPRO_PARAM_UNDO_DISTORT_ZOOM = 269508714,
		MVALG_STS_ERR_MVBPREPRO_PARAM_UNDO_DISTORT_WARP = 269508715,
		MVALG_STS_ERR_MVBPREPRO_PARAM_WARP_DISCORRECT_MODEL = 269508716,
		MVALG_STS_ERR_MVBPREPRO_PARAM_WARP_DISCORRECT_FLAG = 269508717,
		MVALG_STS_ERR_MVBPREPRO_MODU_CALIB_DISTORT_DISABLE = 269508718,
		MVALG_STS_ERR_MVBPATMATCH_FEATURES_NOT_ENOUGH = 269484032,
		MVALG_STS_ERR_MVBPATMATCH_MATCH_VERSION = 269484033,
		MVALG_STS_ERR_MVBPATMATCH_MODEL_VERSION = 269484034,
		MVALG_STS_ERR_MVBPATMATCH_MALLOC_MODEL_BUFF_FAIL = 269484035,
		MVALG_STS_ERR_MVBPATMATCH_MODEL_NO_IMG = 269484036,
		MVALG_STS_ERR_MVBPATMATCH_MODEL_PLATFORM = 269484037,
		MVALG_STS_ERR_MVBPATMATCH_MALLOC_MATCH_BUFF_FAIL = 269484038,
		MVALG_STS_ERR_MVBPATMATCH_MODU_GRAY_MODEL_DISABLE = 269484039,
		MVALG_STS_ERR_MVBPATMATCH_MODU_GRAY_MATCH_DISABLE = 269484040,
		MVALG_STS_ERR_MVBPATMATCH_MODU_FEATURE_MODEL_DISABLE = 269484041,
		MVALG_STS_ERR_MVBPATMATCH_MODU_FEATURE_MATCH_DISABLE = 269484042,
		MVALG_STS_ERR_MVBPATMATCH_MODU_KEYPNT_MODEL_DISABLE = 269484043,
		MVALG_STS_ERR_MVBPATMATCH_MODU_KEYPNT_MATCH_DISABLE = 269484044,
		MVALG_STS_ERR_MVBPATMATCH_MODU_REFINE_MODEL_DISABLE = 269484045,
		MVALG_STS_ERR_MVBPATMATCH_MODU_REFINE_MATCH_DISABLE = 269484046,
		MVALG_STS_ERR_MVBPATMATCH_MODU_FAST_KEYPNT_MODEL_DISABLE = 269484047,
		MVALG_STS_ERR_MVBPATMATCH_MODU_FAST_KEYPNT_MATCH_DISABLE = 269484048,
		MVALG_STS_ERR_MVBPATMATCH_MODU_FAST_FEATURE_MODEL_DISABLE = 269484049,
		MVALG_STS_ERR_MVBPATMATCH_MODU_FAST_FEATURE_MATCH_DISABLE = 269484050,
		MVALG_STS_ERR_MVBPATMATCH_MODU_FEATURE_S16_MODEL_DISABLE = 269484051,
		MVALG_STS_ERR_MVBPATMATCH_MODU_FEATURE_S16_MATCH_DISABLE = 269484052,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_GRAY_MATCH_NUM_LEVEL = 269484053,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_GRAY_MATCH_MIN_SCORE = 269484054,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_GRAY_MATCH_MAX_MATCH_NUM = 269484055,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_GRAY_MATCH_MAX_OVERLAP = 269484056,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_GRAY_MATCH_ANGLE_STEP = 269484057,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_GRAY_MATCH_ANGLE_START = 269484058,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_GRAY_MATCH_ANGLE_END = 269484059,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_GRAY_MATCH_POLARITY = 269484060,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_GRAY_MATCH_SORT_TYPE = 269484061,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_GRAY_MATCH_TIME_OUT = 269484062,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MODEL_PYRAMIDSCALE_FLAG = 269484063,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MODEL_PYRAMIDSCALE_FINE = 269484064,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MODEL_PYRAMIDSCALE_ROUGH = 269484065,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MODEL_EDGE_THRESHOLD_FLAG = 269484066,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MODEL_EDGE_THRESHOLD = 269484067,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_MIN_SCORE = 269484068,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_MAX_MATCH_NUM = 269484069,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_POLARITY = 269484070,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_ANGLE_START = 269484071,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_ANGLE_END = 269484072,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_MAX_OVERLAP = 269484073,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_SCALE_START = 269484074,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_SCALE_END = 269484075,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_SCALE_X_START = 269484076,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_SCALE_X_END = 269484077,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_SCALE_Y_START = 269484078,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_SCALE_Y_END = 269484079,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_EXTENT_RATE = 269484080,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_ROUGH_FLAG = 269484081,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_ROUGH_THD = 269484082,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_SORT_TYPE = 269484083,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MATCH_TIME_OUT = 269484084,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MODEL_PYRAMIDSCALE_FLAG = 269484085,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MODEL_PYRAMIDSCALE_FINE = 269484086,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MODEL_PYRAMIDSCALE_ROUGH = 269484087,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MODEL_EDGE_THRESHOLD_FLAG = 269484088,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MODEL_EDGE_THRESHOLD = 269484089,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_MIN_SCORE = 269484090,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_MAX_MATCH_NUM = 269484091,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_POLARITY = 269484092,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_ANGLE_START = 269484093,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_ANGLE_END = 269484094,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_SCALE_START = 269484095,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_SCALE_END = 269484096,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_SPOTTER_FLAG = 269484097,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_MAX_OVERLAP = 269484098,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_SCALE_X_START = 269484099,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_SCALE_X_END = 269484100,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_SCALE_Y_START = 269484101,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_SCALE_Y_END = 269484102,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_EXTENT_RATE = 269484103,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_ROUGH_FLAG = 269484104,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_ROUGH_THD = 269484105,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_SORT_TYPE = 269484106,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_TIME_OUT = 269484107,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_THD_FLAG = 269484108,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MATCH_THD = 269484109,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MODEL_PYRAMIDSCALE_FLAG = 269484110,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MODEL_PYRAMIDSCALE_FINE = 269484111,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MODEL_EDGE_THRESHOLD_FLAG = 269484112,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MODEL_EDGE_THRESHOLD = 269484113,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_MIN_SCORE = 269484114,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_POLARITY = 269484115,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_ANGLE_START = 269484116,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_ANGLE_END = 269484117,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_SCALE_START = 269484118,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_SCALE_END = 269484119,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_SPOTTER_FLAG = 269484120,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_SCALE_X_START = 269484121,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_SCALE_X_END = 269484122,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_SCALE_Y_START = 269484123,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_SCALE_Y_END = 269484124,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_TIME_OUT = 269484125,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_THD_FLAG = 269484126,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_REFINE_MATCH_THD = 269484127,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MODEL_PYRAMIDSCALE_FLAG = 269484128,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MODEL_PYRAMIDSCALE_ROUGH = 269484129,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MODEL_EDGE_THRESHOLD_FLAG = 269484130,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MODEL_EDGE_THRESHOLD = 269484131,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_MIN_SCORE = 269484132,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_MAX_MATCH_NUM = 269484133,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_POLARITY = 269484134,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_ANGLE_START = 269484135,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_ANGLE_END = 269484136,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_SCALE_START = 269484137,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_SCALE_END = 269484138,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_SPOTTER_FLAG = 269484139,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_MAX_OVERLAP = 269484140,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_EXTENT_RATE = 269484141,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_ROUGH_FLAG = 269484142,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_ROUGH_THD = 269484143,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_SORT_TYPE = 269484144,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_TIME_OUT = 269484145,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_THD_FLAG = 269484146,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MATCH_THD = 269484147,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MODEL_PYRAMIDSCALE_FLAG = 269484148,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MODEL_PYRAMIDSCALE_ROUGH = 269484149,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATUREMODEL_EDGE_THRESHOLD_FLAG = 269484150,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MODEL_EDGE_THRESHOLD = 269484151,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MATCH_MIN_SCORE = 269484152,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MATCH_MAX_MATCH_NUM = 269484153,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MATCH_POLARITY = 269484154,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MATCH_ANGLE_START = 269484155,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MATCH_ANGLE_END = 269484156,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MATCH_MAX_OVERLAP = 269484157,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MATCH_SCALE_START = 269484158,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MATCH_SCALE_END = 269484159,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MATCH_EXTENT_RATE = 269484160,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MATCH_ROUGH_FLAG = 269484161,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MATCH_ROUGH_THD = 269484162,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MATCH_SORT_TYPE = 269484163,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_FEATURE_MATCH_TIME_OUT = 269484164,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MODEL_PYRAMIDSCALE_FLAG = 269484165,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MODEL_PYRAMIDSCALE_FINE = 269484166,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MODEL_PYRAMIDSCALE_ROUGH = 269484167,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MODEL_EDGE_THRESHOLD_FLAG = 269484168,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MODEL_EDGE_THRESHOLD_HIGH = 269484169,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MODEL_EDGE_THRESHOLD_LOW = 269484170,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_MIN_SCORE = 269484171,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_MAX_MATCH_NUM = 269484172,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_POLARITY = 269484173,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_ANGLE_START = 269484174,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_ANGLE_END = 269484175,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_MAX_OVERLAP = 269484176,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_SCALE_START = 269484177,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_SCALE_END = 269484178,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_SCALE_X_START = 269484179,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_SCALE_X_END = 269484180,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_SCALE_Y_START = 269484181,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_SCALE_Y_END = 269484182,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_EXTENT_FLAG = 269484183,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_EXTENT_THD = 269484184,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_ROUGH_FLAG = 269484185,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_ROUGH_THD = 269484186,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_SORT_TYPE = 269484187,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_S16_MATCH_TIME_OUT_CTL = 269484188,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_PROCESSOR_FREQUENCE = 269484189,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_KEYPNT_MODEL_IMAGE_FLAG = 269484190,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FAST_KEYPNT_MODEL_IMAGE_FLAG = 269484191,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_MODEL_SENSITIVITY = 269484192,
		MVALG_STS_ERR_MVBPATMATCH_PARAM_FEATURE_VALUE_SENSITIVITY = 269484193,
		MVALG_STS_ERR_MVBOCR_ROI_TOO_SMALL = 269500416,
		MVALG_STS_ERR_MVBOCR_IMG_ABILITY_TOO_SMALL = 269500417,
		MVALG_STS_ERR_MVBOCR_CHARACTER_ABILITY_TOO_SMALL = 269500418,
		MVALG_STS_ERR_MVBOCR_GENERATE_DATA_NUM = 269500419,
		MVALG_STS_ERR_MVBOCR_NO_FONT_FILE = 269500420,
		MVALG_STS_ERR_MVBOCR_NO_TRAIN_DATA = 269500421,
		MVALG_STS_ERR_MVBOCR_TEXT_DETECT_OUT = 269500422,
		MVALG_STS_ERR_MVBOCR_TEXT_BOX_INVALID = 269500423,
		MVALG_STS_ERR_MVBOCR_FONT_MISMATCH = 269500424,
		MVALG_STS_ERR_MVBOCR_FONT_NO_MATCHING_TYPE = 269500425,
		MVALG_STS_ERR_MVBOCR_EXCEED_MAX_LABEL_NUM = 269500426,
		MVALG_STS_ERR_MVBOCR_CHARACTER_FIELD = 269500427,
		MVALG_STS_ERR_MVBOCR_MODU_CHARACTER_SEGMENT = 269500428,
		MVALG_STS_ERR_MVBOCR_MODU_CHARACTER_PREDICT = 269500429,
		MVALG_STS_ERR_MVBOCR_MODU_FONT_TRAIN = 269500430,
		MVALG_STS_ERR_MVBOCR_MODU_CHARACTER_GENERATE = 269500431,
		MVALG_STS_ERR_MVBOCR_MODU_FONT_EXTRACT = 269500432,
		MVALG_STS_ERR_MVBOCR_MODU_CHARACTER_PREDICT_FONT_TRAIN = 269500433,
		MVALG_STS_ERR_MVBOCR_PARAM_CHARACTER_POLARITY = 269500434,
		MVALG_STS_ERR_MVBOCR_PARAM_BINARY_MODE = 269500435,
		MVALG_STS_ERR_MVBOCR_PARAM_BINARY_COEF = 269500436,
		MVALG_STS_ERR_MVBOCR_PARAM_CHARACTER_FRAGMENT_MIN_AREA = 269500437,
		MVALG_STS_ERR_MVBOCR_PARAM_CHARACTER_FRAGMENT_MAX_AREA = 269500438,
		MVALG_STS_ERR_MVBOCR_PARAM_STROKE_WIDTH_FILTER_ENABLE = 269500439,
		MVALG_STS_ERR_MVBOCR_PARAM_CHARACTER_MIN_STROKE_WIDTH = 269500440,
		MVALG_STS_ERR_MVBOCR_PARAM_CHARACTER_MAX_STROKE_WIDTH = 269500441,
		MVALG_STS_ERR_MVBOCR_PARAM_IGNORE_BORDER_FRAGMENT_ENABLE = 269500442,
		MVALG_STS_ERR_MVBOCR_PARAM_MAIN_LINE_DIST_THRE = 269500443,
		MVALG_STS_ERR_MVBOCR_PARAM_ORIENT_HALF_RANGE = 269500444,
		MVALG_STS_ERR_MVBOCR_PARAM_SLANT_HALF_RANGE = 269500445,
		MVALG_STS_ERR_MVBOCR_PARAM_PROJECT_THRE = 269500446,
		MVALG_STS_ERR_MVBOCR_PARAM_GAP_MERGE_ENABLE = 269500447,
		MVALG_STS_ERR_MVBOCR_PARAM_MIN_INTER_CHARACTER_GAP = 269500448,
		MVALG_STS_ERR_MVBOCR_PARAM_CHARACTER_MIN_WIDTH = 269500449,
		MVALG_STS_ERR_MVBOCR_PARAM_CHARACTER_MAX_WIDTH = 269500450,
		MVALG_STS_ERR_MVBOCR_PARAM_CHARACTER_MIN_HEIGHT = 269500451,
		MVALG_STS_ERR_MVBOCR_PARAM_CHARACTER_MAX_HEIGHT = 269500452,
		MVALG_STS_ERR_MVBOCR_PARAM_MAX_LENTH_WIDTH_RATIO = 269500453,
		MVALG_STS_ERR_MVBOCR_PARAM_WIDTH_TYPE = 269500454,
		MVALG_STS_ERR_MVBOCR_PARAM_MIN_INTER_TEXT_GAP = 269500455,
		MVALG_STS_ERR_MVBOCR_PARAM_CHARACTER_FEATURE = 269500456,
		MVALG_STS_ERR_MVBOCR_PARAM_CLASSIFICATION = 269500457,
		MVALG_STS_ERR_MVBOCR_PARAM_KNN_K_VALUE = 269500458,
		MVALG_STS_ERR_MVBOCR_PARAM_KNN_DISTANCE = 269500459,
		MVALG_STS_ERR_MVBOCR_PARAM_KNN_CLASSES_METHOD = 269500460,
		MVALG_STS_ERR_MVBOCR_PARAM_SVM_C_VALUE = 269500461,
		MVALG_STS_ERR_MVBOCR_PARAM_ACCEPT_THRESHOLD = 269500462,
		MVALG_STS_ERR_MVBOCR_PARAM_GENERATE_TYPE = 269500463,
		MVALG_STS_ERR_MVBMKINSP_PRC_TYPE_OR_MODU_ENABLE = 269516800,
		MVALG_STS_ERR_MVBMKINSP_MARK_NUM = 269516801,
		MVALG_STS_ERR_MVBMKINSP_MARK_BOX_SCALE = 269516802,
		MVALG_STS_ERR_MVBMKINSP_PROC_ORDER = 269516803,
		MVALG_STS_ERR_MVBMKINSP_MODEL_TYPE = 269516804,
		MVALG_STS_ERR_MVBMKINSP_MODEL_VERSION = 269516805,
		MVALG_STS_ERR_MVBMKINSP_MODEL_CONFIG = 269516806,
		MVALG_STS_ERR_MVBMKINSP_MODEL_TRAIN_NUM = 269516807,
		MVALG_STS_ERR_MVBMKINSP_MODU_COAR_CORRE_MODEL_CREATE_DISABLE = 269516808,
		MVALG_STS_ERR_MVBMKINSP_MODU_FINE_MEAN_STD_MODEL_CREATE_DISABLE = 269516809,
		MVALG_STS_ERR_MVBMKINSP_MODU_PROJ_MEAN_STD_MODEL_CREATE_DISABLE = 269516810,
		MVALG_STS_ERR_MVBMKINSP_MODU_PROJ_MEAN_STD_INSP_DISABLE = 269516811,
		MVALG_STS_ERR_MVBMKINSP_MODU_STROKE_WIDTH_MODEL_CREATE_DISABLE = 269516812,
		MVALG_STS_ERR_MVBMKINSP_MODU_STROKE_WIDTH_INSP_DISABLE = 269516813,
		MVALG_STS_ERR_MVBMKINSP_MODU_PROJCORRE_MOD_DISABLE = 269516814,
		MVALG_STS_ERR_MVBMKINSP_MODU_PROJCORRE_DISABLE = 269516815,
		MVALG_STS_ERR_MVBMKINSP_MODU_COAR_CORRE_INSP_DISABLE = 269516816,
		MVALG_STS_ERR_MVBMKINSP_MODU_FINE_MEAN_STD_INSP_DISABLE = 269516817,
		MVALG_STS_ERR_MVBMKINSP_MODU_TRAIN_MODEL_DISABLE = 269516818,
		MVALG_STS_ERR_MVBMKINSP_MODU_MARK_SEGMENT_DISABLE = 269516819,
		MVALG_STS_ERR_MVBMKINSP_PARAM_PROJCORRE_SCORE_THRESH = 269516820,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_PROJ_MEANSTD_HIGH_SCALE = 269516821,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_PROJ_MEANSTD_HIGH_OFFSET = 269516822,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_PROJ_MEANSTD_LOW_SCALE = 269516823,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_PROJ_MEANSTD_LOW_OFFSET = 269516824,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_PROJ_MEANSTD_FLAW_TYPE = 269516825,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_PROJ_MEANSTD_FLAW_MIN_LEN = 269516826,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_TEMPL_DILATE_WIDTH = 269516827,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_TEMPL_DILATE_HEIGHT = 269516828,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_DILATE_NUM = 269516829,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_LACK_FLAW_ENABLE = 269516830,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_LACK_FLAW_TYPE = 269516831,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_LACK_FLAW_SCALE = 269516832,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_LACK_FLAW_MIN_STROKE_WIDTH = 269516833,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_EXCESS_FLAW_ENABLE = 269516834,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_EXCESS_FLAW_SCALE = 269516835,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_EXCESS_FLAW_MIN_STROKE_WIDTH = 269516836,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_STROKE_WIDTH_IS_LARGE_RES = 269516837,
		MVALG_STS_ERR_MVBMKINSP_PARAM_COARCORRE_BLOCK_NUM_HEIGHT = 269516838,
		MVALG_STS_ERR_MVBMKINSP_PARAM_COARCORRE_BLOCK_NUM_WIDTH = 269516839,
		MVALG_STS_ERR_MVBMKINSP_PARAM_COARCORRE_SCORE_THRESH = 269516840,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_FINE_MEANSTD_HIGH_SCALE = 269516841,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_FINE_MEANSTD_HIGH_OFFSET = 269516842,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_FINE_MEANSTD_LOW_SCALE = 269516843,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_FINE_MEANSTD_LOW_OFFSET = 269516844,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_FINE_MEANSTD_FLAW_TYPE = 269516845,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_FINE_MEANSTD_IS_LARGE_RES = 269516846,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_FINE_MEANSTD_TOLERANCE_FLAG = 269516847,
		MVALG_STS_ERR_MVBMKINSP_PARAM_INSPECT_FINE_MEANSTD_TOLERANCE_VAL = 269516848,
		MVALG_STS_ERR_MVBMKINSP_PARAM_NORMLIZE_LEFT_CLIP_PERCENT = 269516849,
		MVALG_STS_ERR_MVBMKINSP_PARAM_NORMLIZE_RIGHT_CLIP_PERCENT = 269516850,
		MVALG_STS_ERR_MVBMKINSP_PARAM_NORMLIZE_TYPE = 269516851,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_SEGMENT_MIN_AREA = 269516852,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_SEGMENT_MIN_MARK_WIDTH = 269516853,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_SEGMENT_MIN_MARK_HEIGHT = 269516854,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_SEGMENT_MAX_MARK_WIDTH = 269516855,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_SEGMENT_MAX_MARK_HEIGHT = 269516856,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_SEGMENT_IS_MERGE = 269516857,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_SEGMENT_MERGE_DIST_X = 269516858,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_SEGMENT_MERGE_DIST_Y = 269516859,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_SEGMENT_GRAY_POLARITY = 269516860,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_SEGMENT_GRAY_THRESH = 269516861,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_FINE_MATCH_CORRECT_FLAG = 269516862,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_FINE_MATCH_TOLERANCE_X = 269516863,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_FINE_MATCH_TOLERANCE_Y = 269516864,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_FINE_MATCH_SCORE = 269516865,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_FINE_MATCH_ANGLE_START = 269516866,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_FINE_MATCH_ANGLE_END = 269516867,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_FINE_MATCH_COARSE_FLAG = 269516868,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_FINE_MATCH_COARSE_VAL = 269516869,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_FINE_MATCH_THD_FLAG = 269516870,
		MVALG_STS_ERR_MVBMKINSP_PARAM_MARK_FINE_MATCH_THD_VAL = 269516871,
		MVALG_STS_ERR_MVBEDGEINSP_PRC_TYPE_OR_MODU_ENABLE = 269520896,
		MVALG_STS_ERR_MVBEDGEINSP_TRAJ_ELEM_NUM = 269520897,
		MVALG_STS_ERR_MVBEDGEINSP_TRAJ_GEO_ELEM_TYPE = 269520898,
		MVALG_STS_ERR_MVBEDGEINSP_TRAJ_GEO_ELEM_PT = 269520899,
		MVALG_STS_ERR_MVBEDGEINSP_BASIS_ANGEL_OUT = 269520900,
		MVALG_STS_ERR_MVBEDGEINSP_MAX_TRAJ_LEN = 269520901,
		MVALG_STS_ERR_MVBEDGEINSP_MAX_TRAJ_NUM = 269520902,
		MVALG_STS_ERR_MVBEDGEINSP_VISION_CHECKOUT = 269520903,
		MVALG_STS_ERR_START_INDICATOR_OUT = 269520904,
		MVALG_STS_ERR_MVBEDGEINSP_MODU_LINE_DEFECT_INSP_DISABLE = 269520905,
		MVALG_STS_ERR_MVBEDGEINSP_MODU_CIRCLE_DEFECT_INSP_DISABLE = 269520906,
		MVALG_STS_ERR_MVBEDGEINSP_MODU_TREND_EDGE_POS_DISABLE = 269520907,
		MVALG_STS_ERR_MVBEDGEINSP_MODU_EDGE_PAIR_MOD_DISABLE = 269520908,
		MVALG_STS_ERR_MVBEDGEINSP_MODU_EDGE_PAIR_FLAW_DISABLE = 269520909,
		MVALG_STS_ERR_MVBEDGEINSP_MODU_EDGE_POINT_MOD_DISABLE = 269520910,
		MVALG_STS_ERR_MVBEDGEINSP_MODU_EDGE_POINT_FLAW_DISABLE = 269520911,
		MVALG_STS_ERR_MVBEDGEINSP_MODU_EDGE_PAIR_FLAW_NO_MOD_DISABLE = 269520912,
		MVALG_STS_ERR_MVBEDGEINSP_MODU_LINE_PAIR_DEFECT_INSP_DISABLE = 269520913,
		MVALG_STS_ERR_MVBEDGEINSP_MODU_CIRCLE_PAIR_DEFECT_INSP_DISABLE = 269520914,
		MVALG_STS_ERR_MVBEDGEINSP_MODU_TREND_PAIR_POS_DISABLE = 269520915,
		MVALG_STS_ERR_MVBEDGEINSP_MODU_AUTO_GET_TRAJ_DISABLE = 269520916,
		MVALG_STS_ERR_MVBEDGEINSP_MODU_TRAJ_POS_GUIDE_DISABLE = 269520917,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_FIND_MODE = 269520918,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_EDGE_POLARITY = 269520919,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_HALF_KERNEL_SIZE = 269520920,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_EDGE_STRENGTH = 269520921,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_CALIPER_DIST_TRAJ = 269520922,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_CALIPER_HEIGHT = 269520923,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_CALIPER_WIDTH = 269520924,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_FLAW_POLARITY_ENABLE = 269520925,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_SIZE_ENABLE = 269520927,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_AREA_ENABLE = 269520928,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_ROUGH_MIN_DIS = 269520929,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_ROUGH_MIN_SIZE = 269520930,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_ROUGH_MIN_AREA = 269520931,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_LINE_CALIPER_COUNT = 269520932,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_LINE_FIT_REJECT_NUM = 269520933,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_LINE_FIT_REJECT_DIS = 269520934,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_TRACK_DIS_TOL = 269520935,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_ROUGH_MAX_DIS = 269520936,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_ROUGH_MAX_SIZE = 269520937,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_ROUGH_MAX_AREA = 269520938,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_CRACK_MIN_SIZE = 269520939,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_DEFECT_INSP_CRACK_MAX_SIZE = 269520940,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_FIND_MODE = 269520941,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_EDGE_POLARITY = 269520942,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_HALF_KERNEL_SIZE = 269520943,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_EDGE_STRENGTH = 269520944,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_CALIPER_DIST_TRAJ = 269520945,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_CALIPER_HEIGHT = 269520946,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_CALIPER_WIDTH = 269520947,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_FLAW_POLARITY_ENABLE = 269520948,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_SIZE_ENABLE = 269520949,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_AREA_ENABLE = 269520950,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_ROUGH_MIN_DIS = 269520951,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_ROUGH_MIN_SIZE = 269520952,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_ROUGH_MIN_AREA = 269520953,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_CIRCLE_CALIPER_NUM = 269520954,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_FIT_REJECT_NUM = 269520955,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_FIT_REJECT_DIST = 269520956,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_TRACK_DIS_TOL = 269520957,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_ROUGH_MAX_SIZE = 269520958,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_ROUGH_MAX_DIS = 269520959,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_ROUGH_MAX_AREA = 269520960,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_CRACK_MIN_SIZE = 269520961,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_DEFECT_INSP_CRACK_MAX_SIZE = 269520962,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_FIND_MODE = 269520963,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_EDGE0_POLARITY = 269520964,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_EDGE1_POLARITY = 269520965,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_HALF_KERNEL_SIZE = 269520966,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_EDGE_STRENGTH = 269520967,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_IDEA_WIDTH = 269520968,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_CALIPER_DIST_TRAJ = 269520969,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_CALIPER_HEIGHT = 269520970,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_CALIPER_WIDTH = 269520971,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_SIZE_ENABLE = 269520972,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_AREA_ENABLE = 269520973,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_ROUGH_MIN_WID = 269520974,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_ROUGH_MAX_WID = 269520975,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_ROUGH_MIN_SIZE = 269520976,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_ROUGH_MIN_AREA = 269520977,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_LINE_CALIPER_COUNT = 269520978,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_LINE_FIT_REJECT_NUM = 269520979,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_LINE_FIT_REJECT_DIS = 269520980,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_LINE_ANGLE_TOL = 269520981,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_TRACK_DIS_TOL = 269520982,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_ROUGH_MAX_SIZE = 269520983,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_ROUGH_MAX_AREA = 269520984,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_CRACK_MIN_SIZE = 269520985,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_LINE_PAIR_DEFECT_INSP_CRACK_MAX_SIZE = 269520986,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_FIND_MODE = 269520987,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_EDGE0_POLARITY = 269520988,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_EDGE1_POLARITY = 269520989,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_HALF_KERNEL_SIZE = 269520990,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_EDGE_STRENGTH = 269520991,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_IDEA_WIDTH = 269520992,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_CALIPER_DIST_TRAJ = 269520993,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_CALIPER_HEIGHT = 269520994,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_CALIPER_WIDTH = 269520995,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_SIZE_ENABLE = 269520996,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_AREA_ENABLE = 269520997,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_ROUGH_MIN_WID = 269520998,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_ROUGH_MAX_WID = 269520999,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_ROUGH_MIN_SIZE = 269521000,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_ROUGH_MIN_AREA = 269521001,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_FIT_CALIPER_COUNT = 269521002,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_FIT_REJECT_NUM = 269521003,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_FIT_REJECT_DIS = 269521004,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_FIT_CONCENTRIC_TOL = 269521005,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_TRACK_DIS_TOL = 269521006,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_ROUGH_MAX_SIZE = 269521007,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_ROUGH_MAX_AREA = 269521008,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_CRACK_MIN_SIZE = 269521009,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_CIRCLE_PAIR_DEFECT_INSP_CRACK_MAX_SIZE = 269521010,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_EDGE_FIND_MODE = 269521011,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_EDGE_EDGE_POLARITY = 269521012,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_EDGE_HALF_KERNEL_SIZE = 269521013,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_EDGE_EDGE_STRENGTH = 269521014,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_EDGE_CALIPER_COUNT = 269521015,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_EDGE_DETECT_ORIENT = 269521016,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_EDGE_PROJECTION_LENGTH = 269521017,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_EDGE_DIST_LOW = 269521018,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_EDGE_DIST_HIGH = 269521019,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_PAIR_FIND_MODE = 269521020,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_PAIR_PAIR_POLARITY0 = 269521021,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_PAIR_PAIR_POLARITY1 = 269521022,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_PAIR_HALF_KERNEL_SIZE = 269521023,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_PAIR_PAIR_STRENGTH = 269521024,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_PAIR_PAIR_IDEA_WID = 269521025,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_PAIR_CALIPER_COUNT = 269521026,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_PAIR_DETECT_ORIENT = 269521027,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_PAIR_PROJECTION_LENGTH = 269521028,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_PAIR_DIST_LOW = 269521029,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TREND_PAIR_DIST_HIGH = 269521030,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_EDGE_PAIR_IDEAL_WIDTH = 269521031,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_FINE_EDGE_ENABLE = 269521032,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_CALIPER_DIST_COURSE = 269521033,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_CALIPER_WIDTH = 269521034,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_CALIPER_HEIGHT = 269521035,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_EDGE_PAIR_FIND_MODE = 269521036,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_EDGE_PAIR_EDGE0_POLARITY = 269521037,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_EDGE_PAIR_EDGE1_POLARITY = 269521038,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_EDGE_STRENGTH = 269521039,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_HALF_KERNENL_SIZE = 269521040,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_MAX_CALIPER_NUM = 269521041,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_CALIPER_DETECT_ORIENT = 269521042,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_CALIPER_DIST_FINE = 269521043,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_MODIFY_WRONG_PTS = 269521044,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_MODIFY_PTS_NUM = 269521045,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_MODIFY_THRESH = 269521046,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_MODIFY_BREAK_PT_DIST = 269521047,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_POLY_CURVE_LEN = 269521048,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_MOD_TRACK_ENABLE = 269521049,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_MAX_FLAW_NUM = 269521050,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_EDGE_PAIR_IDEAL_WIDTH = 269521051,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_CALIPER_WIDTH = 269521052,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_CALIPER_HEIGHT = 269521053,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_EDGE_PAIR_FIND_MODE = 269521054,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_EDGE_PAIR_EDGE0_POLARITY = 269521055,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_EDGE_PAIR_EDGE1_POLARITY = 269521056,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_EDGE_STRENGTH = 269521057,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_HALF_KERNENL_SIZE = 269521058,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_WIDTH_ENABLE = 269521059,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_WIDTH_LOW_OFFSET = 269521060,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_WIDTH_HIGH_OFFSET = 269521061,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_OFFSET_ENABLE = 269521062,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_OFFSET_THRESH = 269521063,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_CRACK_ENABLE = 269521064,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_LEN_THRESH = 269521065,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_TRACK_ENABLE = 269521066,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_GRAD_ENABLE = 269521067,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_GRAD_THRESH = 269521068,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_GRAD_LEN = 269521069,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_GRAY_TRACK_ENABLE = 269521070,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_BUBBLE_ENABLE = 269521071,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_BUBBLE_LOW_OFFSET = 269521072,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_BUBBLE_HIGH_OFFSET = 269521073,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_BUBBLE_CHANGE_THRESH = 269521074,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_BUBBLE_LEN = 269521075,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_BUBBLE_GRAY_CHANGE_NUM = 269521076,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_GRAY_TRACK_DIS_TOL = 269521077,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_MODIFY_WRONG_PTS = 269521078,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_MODIFY_PTS_NUM = 269521079,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_MODIFY_THRESH = 269521080,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_MODIFY_BREAK_PT_DIST = 269521081,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_WIDTH_LOW = 269521082,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_WIDTH_HIGH = 269521083,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_ROUGH_ENABLE = 269521084,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_AREA_THRESH = 269521085,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_CRACK_THRESH = 269521086,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_MAX_CALIPER_NUM = 269521087,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_CALIPER_DIST = 269521088,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_CALIPER_WIDTH = 269521089,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_CALIPER_HEIGHT = 269521090,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_EDGE_POINT_FIND_MODE = 269521091,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_EDGE_POINT_POLARITY = 269521092,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_EDGE_STRENGTH = 269521093,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_HALF_KERNENL_SIZE = 269521094,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_FINE_EDGE_ENABLE = 269521095,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_CALIPER_DETECT_ORIENT = 269521096,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_MODIFY_WRONG_PTS = 269521097,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_MODIFY_PTS_NUM = 269521098,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_MODIFY_THRESH = 269521099,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_MODIFY_BREAK_PT_DIST = 269521100,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_MOD_POLY_CURVE_LEN = 269521101,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_MAX_FLAW_NUM = 269521102,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_CALIPER_WIDTH = 269521103,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_CALIPER_HEIGHT = 269521104,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_EDGE_FIND_MODE = 269521105,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_EDGE_POINT_POLARITY = 269521106,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_EDGE_STRENGTH = 269521107,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_HALF_KERNENL_SIZE = 269521108,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_OFFSET_ENABLE = 269521109,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_CRACK_ENABLE = 269521110,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_GRAD_ENABLE = 269521111,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_LEN_THRESH = 269521112,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_OFFSET_THRESH = 269521113,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_GRAD_THRESH = 269521114,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_GRAD_LEN = 269521115,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_GRAY_TRACK_ENABLE = 269521116,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_GRAY_TRACK_DIS_TOL = 269521117,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_MODIFY_WRONG_PTS = 269521118,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_MODIFY_PTS_NUM = 269521119,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_MODIFY_THRESH = 269521120,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_MODIFY_BREAK_PT_DIST = 269521121,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_ROUGH_ENABLE = 269521122,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_CRACK_THRESH = 269521123,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_AREA_THRESH = 269521124,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_POS = 269521125,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_MAX_CALIPER_NUM = 269521126,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_CALIPER_DETECT_ORIENT = 269521127,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_EDGE_PAIR_IDEAL_WIDTH = 269521128,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_FINE_EDGE_ENABLE = 269521129,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_CALIPER_DIST_COURSE = 269521130,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_CALIPER_DIST_FINE = 269521131,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_CALIPER_WIDTH = 269521132,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_CALIPER_HEIGHT = 269521133,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_CALIPER_WIDTH_FINE = 269521134,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_CALIPER_HEIGHT_FINE = 269521135,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_EDGE_PAIR_FIND_MODE = 269521136,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_EDGE_PAIR_EDGE0_POLARITY = 269521137,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_EDGE_PAIR_EDGE1_POLARITY = 269521138,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_EDGE_STRENGTH = 269521139,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_HALF_KERNENL_SIZE = 269521140,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_MODIFY_WRONG_PTS = 269521141,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_MODIFY_PTS_NUM = 269521142,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_MODIFY_THRESH = 269521143,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_MODIFY_BREAK_PT_DIST = 269521144,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_POLY_CURVE_LEN = 269521145,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_MAX_FLAW_NUM = 269521146,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_WIDTH_ENABLE = 269521147,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_WIDTH_LOW = 269521148,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_WIDTH_HIGH = 269521149,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_CRACK_ENABLE = 269521150,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_ROUGH_ENABLE = 269521151,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_LEN_THRESH = 269521152,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_AREA_THRESH = 269521153,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_PAIR_FLAW_NO_MOD_CRACK_THRESH = 269521154,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_AUTO_GET_TRAJ_AUTO_CFG_ENABLE = 269521155,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_AUTO_GET_TRAJ_START_EDGE0_POLARITY = 269521156,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_AUTO_GET_TRAJ_START_EDGE1_POLARITY = 269521157,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_AUTO_GET_TRAJ_START_EDGE_STRENGTH = 269521158,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_AUTO_GET_TRAJ_START_IDEA_WIDHT = 269521159,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_AUTO_GET_TRAJ_MAX_WIDTH_BIAS = 269521160,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_AUTO_GET_TRAJ_SMO_COEF = 269521161,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TRAJ_POS_GUIDE_CALIPER_WIDTH = 269521162,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TRAJ_POS_GUIDE_CALIPER_HEIGHT = 269521163,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TRAJ_POS_GUIDE_EDGE_FIND_MODE = 269521164,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TRAJ_POS_GUIDE_EDGE_POINT_POLARITY = 269521165,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TRAJ_POS_GUIDE_EDGE_STRENGTH = 269521166,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_TRAJ_POS_GUIDE_HALF_KERNENL_SIZE = 269521167,
		MVALG_STS_ERR_MVBEDGEINSP_PARAM_EDGE_POINT_FLAW_POLARITY_TYPE = 269521168,
		MVALG_STS_ERR_MVBSTITCH_PAT_SIZE_NOT_ENOUGH = 269529088,
		MVALG_STS_ERR_MVBSTITCH_HOMO_CAL_WRONG = 269529089,
		MVALG_STS_ERR_MVBSTITCH_MODEL_CREATE_FAILED = 269529090,
		MVALG_STS_ERR_MVBSTITCH_IMG_STITCH_FAILED = 269529091,
		MVALG_STS_ERR_MVBSTITCH_MODEL_NOT_MATCH = 269529092,
		MVALG_STS_ERR_MVBSTITCH_HOMO_WRONG = 269529344,
		MVALG_STS_ERR_MVBSTITCH_MODU_CALIBBOARD_LOC_DISABLE = 269529093,
		MVALG_STS_ERR_MVBSTITCH_MODU_STITCH_MODEL_CREATE_CALIBBOARD_DISABLE = 269529094,
		MVALG_STS_ERR_MVBSTITCH_MODU_STITCH_MODEL_CREATE_CORNERS_DISABLE = 269529095,
		MVALG_STS_ERR_MVBSTITCH_MODU_IMG_STITCH_DISABLE = 269529096,
		MVALG_STS_ERR_MVBSTITCH_MODU_STITCH_MODEL_CREATE_DISABLE = 269529097,
		MVALG_STS_ERR_MVBSTITCH_MODU_STITCH_CALIBBOARD_LOC_MODEL_CREATE_DISABLE = 269529098,
		MVALG_STS_ERR_MVBSTITCH_PARAM_IMG_STITCH_MODEL_TYPE = 269529099,
		MVALG_STS_ERR_MVBSTITCH_PARAM_CHECKERBOARD_SUBPIXEL_WIN_AUTO = 269529100,
		MVALG_STS_ERR_MVBSTITCH_PARAM_CHECKERBOARD_SUBPIXEL_WIN = 269529101,
		MVALG_STS_ERR_MVBSTITCH_PARAM_CHECKERBOARD_GRAY_CONTRAST = 269529102,
		MVALG_STS_ERR_MVBSTITCH_PARAM_CHECKERBOARD_FILT_STS = 269529103,
		MVALG_STS_ERR_MVBSTITCH_PARAM_IMG_STITCH_MERGE_TYPE = 269529104,
		MVALG_STS_ERR_MVBSTITCH_PARAM_IMG_STITCH_CUT_RATIO = 269529105,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_MODU_VERIFY_ISO_15415_DISABLE = 269537280,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_MODU_VERIFY_ISO_15416_DISABLE = 269537281,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_ISO_15415_POLARITY = 269537282,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_ISO_15415_SYMBOL_COLS = 269537283,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_ISO_15415_SYMBOL_ROWS = 269537284,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_ISO_15415_MIN_CELL_SIZE = 269537285,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_ISO_15415_APERTURE = 269537286,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_ISO_15415_MIRROR_MODE = 269537287,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_ISO_15415_STD_APERTURE = 269537288,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_ISO_15415_SYS_MAG = 269537289,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_ISO_15415_EDGE_FEATURE = 269537290,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_DEC_FLAG = 269537291,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_EDGE_FLAG = 269537292,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_SC_FLAG = 269537293,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MINR_FLAG = 269537294,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MINE_FLAG = 269537295,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MOD_FLAG = 269537296,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_DCD_FLAG = 269537297,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_DEF_FLAG = 269537298,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_QZ_FLAG = 269537299,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_DCD_THR_A = 269537300,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_DCD_THR_B = 269537301,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_DCD_THR_C = 269537302,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_DCD_THR_D = 269537303,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_DEF_THR_A = 269537304,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_DEF_THR_B = 269537305,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_DEF_THR_C = 269537306,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_DEF_THR_D = 269537307,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MINR_THR_A = 269537308,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MINR_THR_B = 269537309,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MINR_THR_C = 269537310,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MINR_THR_D = 269537311,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MINE_THR_A = 269537312,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MINE_THR_B = 269537313,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MINE_THR_C = 269537314,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MINE_THR_D = 269537315,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MOD_THR_A = 269537316,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MOD_THR_B = 269537317,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MOD_THR_C = 269537318,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_MOD_THR_D = 269537319,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_SC_THR_A = 269537320,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_SC_THR_B = 269537321,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_SC_THR_C = 269537322,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_SC_THR_D = 269537323,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_APERTURE_ENABLE = 269537324,
		MVALG_STS_ERR_MVBSYMBOLVERIFY_PARAM_BARCODE_ISO_15416_APERTURE = 269537325,
		MVALG_STS_ERR_MVB2D_TRACK_PKG_NUM_OVERFLOW = 271618049,
		MVALG_STS_ERR_MVB2D_TRACK_ROI_RECT_OVERFLOW = 271618050,
		MVALG_STS_ERR_MVBFINDMARK_FEATURE_POINTS_TOO_FEW = 272633857,
		MVALG_STS_ERR_MVBFINDMARK_FEATURE_POINTS_TOO_FEW_IN_BOX = 272633858,
		MVALG_STS_ERR_MVBFINDMARK_BOX_VERTEX_OUT_OF_RANGE = 272633859,
		MVALG_STS_ERR_MVBFINDMARK_CENTER_NOT_IN_ROI = 272633860,
		MVALG_STS_ERR_MVBFINDMARK_NOT_ENOUGH_MEMORY = 272633861,
		MVALG_STS_ERR_MVBFINDMARK_NO_RESULT_IN_PATMATCH = 272633862,
		MVALG_STS_ERR_MVBFINDMARK_FIT_CROSS_ERR = 272633863,
		MVALG_STS_ERR_CUDA_INVALID_VALUE = 270532608,
		MVALG_STS_ERR_CUDA_MEMORY_ALLOC = 270532609,
		MVALG_STS_ERR_CUDA_INITIAL = 270532610,
		MVALG_STS_ERR_CUDA_RT_UNLOAD = 270532611,
		MVALG_STS_ERR_CUDA_NO_DEVICE = 270532612,
		MVALG_STS_ERR_CUDA_INVALID_DEVICE = 270532613,
		MVALG_STS_ERR_CUDA_OTHER = 270532614,
		MVALG_STS_ERR_CUBLAS_NOT_INITIALIZED = 270532615,
		MVALG_STS_ERR_CUBLAS_ALLOC_FAILED = 270532616,
		MVALG_STS_ERR_CUBLAS_INVALID_VALUE = 270532617,
		MVALG_STS_ERR_CUBLAS_ARCH_MISMATCH = 270532618,
		MVALG_STS_ERR_CUBLAS_MAPPING_ERROR = 270532619,
		MVALG_STS_ERR_CUBLAS_EXECUTION_FAILED = 270532620,
		MVALG_STS_ERR_CUBLAS_INTERNAL_ERROR = 270532621,
		MVALG_STS_ERR_CUBLAS_NOT_SUPPORTED = 270532622,
		MVALG_STS_ERR_CUBLAS_LICENSE_ERROR = 270532623,
		MVALG_STS_ERR_CUBLAS_OTHER = 270532624,
		MVALG_STS_ERR_CUDNN_NOT_INITIALIZED = 270532625,
		MVALG_STS_ERR_CUDNN_ALLOC_FAILED = 270532626,
		MVALG_STS_ERR_CUDNN_BAD_PARAM = 270532627,
		MVALG_STS_ERR_CUDNN_INTERNAL_ERROR = 270532628,
		MVALG_STS_ERR_CUDNN_INVALID_VALUE = 270532629,
		MVALG_STS_ERR_CUDNN_ARCH_MISMATCH = 270532630,
		MVALG_STS_ERR_CUDNN_MAPPING_ERROR = 270532631,
		MVALG_STS_ERR_CUDNN_EXECUTION_FAILED = 270532632,
		MVALG_STS_ERR_CUDNN_NOT_SUPPORTED = 270532633,
		MVALG_STS_ERR_CUDNN_LICENSE_ERROR = 270532634,
		MVALG_STS_ERR_CUDNN_OTHER = 270532635,
		MVALG_STS_ERR_HCNN_ERR = 270536704,
		MVALG_STS_ERR_LABEL_MAP_ERR = 270536705,
		MVALG_STS_ERR_CLASS_NUM_ERR = 270536706,
		MVALG_STS_ERR_CNN_MODEL_PARSE = 270536707,
		MVALG_STS_ERR_CNN_MODEL_HEAD_INFO = 270536708,
		MVALG_STS_ERR_CNN_MODEL_TYPE = 270536709,
		MVALG_STS_ERR_CNN_MODEL_IMCOMPLETE = 270536710,
		MVALG_STS_ERR_MVBCNN_CLASSIFY_PARAM_RESIZE_FILL_VAL = 270540800,
		MVALG_STS_ERR_MVBCNN_CLASSIFY_PARAM_RESIZE_TYPE = 270540801,
		MVALG_STS_ERR_MVBCNN_CLASSIFY_MODU_CLS_DISABLE = 270540802,
		MVALG_STS_ERR_MVBCNN_CLASSIFY_BAD_MODEL = 270540803,
		MVALG_STS_ERR_MVBCNN_DETECT_VCA_MEM_SPACE = 270544896,
		MVALG_STS_ERR_MVBCNN_DETECT_VCA_PLAT = 270544897,
		MVALG_STS_ERR_MVBCNN_DETECT_VCA = 270544898,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_MAX_OBJ_NUM = 270544899,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_MIN_SCORE = 270544900,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_MAX_OVERLAP = 270544901,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_RESIZE_FILL_VAL = 270544902,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_RESIZE_TYPE = 270544903,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_START_ANGLE = 270544904,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_END_ANGLE = 270544905,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_MIN_WIDTH = 270544906,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_MAX_WIDTH = 270544907,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_MIN_HEIGHT = 270544908,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_MAX_HEIGHT = 270544909,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_ANGLE_ENABLE = 270544910,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_WIDTH_ENABLE = 270544911,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_HEIGHT_ENABLE = 270544912,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_OBJ_COMBINE_ENABLE = 270544913,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_ORDER_TYPE = 270544914,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_OUT_FILTER_ENABLE = 270544915,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_MAX_COVERAGE = 270544916,
		MVALG_STS_ERR_MVBCNN_DETECT_PARAM_OUT_FILTER_SCORE = 270544917,
		MVALG_STS_ERR_MVBCNN_DETECT_MODU_DETECT_DISABLE = 270544918,
		MVALG_STS_ERR_MVBCNN_DETECT_DIFFCLASSNMS_ENABLE = 270544919,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_MODU_DETECT_DISABLE = 270548992,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_MODU_RECOG_DISABLE = 270548993,
		MVALG_STS_ERR_MVBCNN_OCR_MODU_RECOG_DISABLE = 270548994,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_MAX_OBJ_NUM = 270548995,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_MIN_SCORE = 270548996,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_BOX_SCORE = 270548997,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_MAX_OVERLAP = 270548998,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_LINK_THRESHOLD = 270548999,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_START_ANGLE = 270549000,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_END_ANGLE = 270549001,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_MIN_WIDTH = 270549002,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_MAX_WIDTH = 270549003,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_MIN_HEIGHT = 270549004,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_MAX_HEIGHT = 270549005,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_ANGLE_ENABLE = 270549006,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_WIDTH_ENABLE = 270549007,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_HEIGHT_ENABLE = 270549008,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_RESIZE_FILL_VAL = 270549009,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_RESIZE_TYPE = 270549010,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_ORDER_TYPE = 270549011,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_OUT_FILTER_ENABLE = 270549012,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_OUT_FILTER_SCORE = 270549013,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_PARAM_MAX_OBJ_NUM = 270549014,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_PARAM_MIN_SCORE = 270549015,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_PARAM_MAX_OVERLAP = 270549016,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_PARAM_MIN_WIDTH = 270549017,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_PARAM_MAX_WIDTH = 270549018,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_PARAM_MIN_HEIGHT = 270549019,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_PARAM_MAX_HEIGHT = 270549020,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_PARAM_WIDTH_ENABLE = 270549021,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_PARAM_HEIGHT_ENABLE = 270549022,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_PARAM_TOP_N = 270549023,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_PARAM_ORDER_TYPE = 270549024,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_PARAM_OUT_FILTER_ENABLE = 270549025,
		MVALG_STS_ERR_MVBCNN_CHAR_RECOG_PARAM_OUT_FILTER_SCORE = 270549026,
		MVALG_STS_ERR_MVBCNNOCR_PARAM_MIN_SCORE = 270549027,
		MVALG_STS_ERR_MVBCNNOCR_PARAM_TOP_N = 270549028,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_SHRINK_BACK = 270549029,
		MVALG_STS_ERR_MVBCNN_CHAR_DETECT_PARAM_USE_RESPONSE = 270549030,
		MVALG_STS_ERR_MVBOCRDL_FAIL = 270553088,
		MVALG_STS_ERR_MVBOCRDL_RESOLUTION_UNSUPPORT = 270553089,
		MVALG_STS_ERR_MVBOCRDL_MEM_ALLOC_FAIL = 270553090,
		MVALG_STS_ERR_MVBOCRDL_MEM_OVER = 270553091,
		MVALG_STS_ERR_MVBOCRDL_MEM_CHECK_FAIL = 270553092,
		MVALG_STS_ERR_MVBOCRDL_PTR_NULL = 270553093,
		MVALG_STS_ERR_MVBOCRDL_MODEL_MEM_ERROR = 270553094,
		MVALG_STS_ERR_MVBOCRDL_CUDA_HANDLE_ERROR = 270553095,
		MVALG_STS_ERR_MVBOCRDL_MODEL_PARAM_PTR_NULL = 270553096,
		MVALG_STS_ERR_MVBOCRDL_MODEL_ITF_PTR_NULL = 270553097,
		MVALG_STS_ERR_MVBOCRDL_LOAD_MODEL_SIZE_ERR = 270553098,
		MVALG_STS_ERR_MVBOCRDL_LOAD_MODEL_TYPE_ERR = 270553099,
		MVALG_STS_ERR_MVBOCRDL_POS_INFO_FAIL = 270553100,
		MVALG_STS_ERR_MVBOCRDL_GET_MODEL_SIZE = 270553101,
		MVALG_STS_ERR_MVBOCRDL_CREATE_MODEL = 270553102,
		MVALG_STS_ERR_MVBOCRDL_MODEL_INFO_ERR = 270553103,
		MVALG_STS_ERR_MVBOCRDL_MODEL_CNNLIB_MODEL_ERR = 270553104,
		MVALG_STS_ERR_MVBOCRDL_LOAD_MODEL_ERR = 270553105,
		MVALG_STS_ERR_MVBCNN_FLAW_MODEL = 270557184,
		MVALG_STS_ERR_MVBCNN_FLAW_MODEL_SIZE = 270557185,
		MVALG_STS_ERR_MVBCNN_FLAW_MODEL_VERSIONE = 270557186,
		MVALG_STS_ERR_MVBCNN_FLAW_UNREALIZE = 270557187,
		MVALG_STS_ERR_MVBCNN_FLAW_ASI_GET_MODEL_SIZE = 270557188,
		MVALG_STS_ERR_MVBCNN_FLAW_CREATE_MODEL = 270557189,
		MVALG_STS_ERR_MVBCNN_FLAW_GET_MODEL_TYPE = 270557190,
		MVALG_STS_ERR_MVBCNN_FLAW_MODU_FORWARD_DISABLE = 270557191,
		MVALG_STS_ERR_MVBCNN_FLAW_PARAM_SAMPLE_INTERVAL = 270557192,
		MVALG_STS_ERR_MVBCNN_FLAW_PARAM_IMG_PAD_TYPE = 270557193,
		MVALG_STS_ERR_MVBCNN_FLAW_PARAM_APP_MODE = 270557194,
		MVALG_STS_ERR_MVBCNN_FLAW_PARAM_MIN_SCORE = 270557195,
		MVALG_STS_ERR_MVBCNN_FLAW_PLATFORM = 270557196,
		MVALG_STS_ERR_MVBCNN_FLAW_MODEL_PLATFORM = 270557197,
		MVALG_STS_ERR_MVBCNN_RETRIEVAL_MODU_RETRIEVAL_DISABLE = 270581760,
		MVALG_STS_ERR_MVBCNN_RETRIEVAL_MODU_COMPARE_DISABLE = 270581761,
		MVALG_STS_ERR_MVBCNN_RETRIEVAL_MODU_GALLERY_DISABLE = 270581762,
		MVALG_STS_ERR_MVBCNN_RETRIEVAL_PARAM_MIN_SIMILARITY = 270581763,
		MVALG_STS_ERR_MVBCNN_RETRIEVAL_PARAM_II_TOP_NUM = 270581764,
		MVALG_STS_ERR_MVBCNN_SEG_VCA_MEM_SPACE = 270585856,
		MVALG_STS_ERR_MVBCNN_SEG_VCA_PLAT = 270585857,
		MVALG_STS_ERR_MVBCNN_SEG_VCA = 270585858,
		MVALG_STS_ERR_MVBCNN_SEG_MASK_PTS_NUM = 270585859,
		MVD_CAM_E_HANDLE = int.MinValue,
		MVD_CAM_E_SUPPORT = -2147483647,
		MVD_CAM_E_BUFOVER = -2147483646,
		MVD_CAM_E_CALLORDER = -2147483645,
		MVD_CAM_E_PARAMETER = -2147483644,
		MVD_CAM_E_RESOURCE = -2147483642,
		MVD_CAM_E_NODATA = -2147483641,
		MVD_CAM_E_PRECONDITION = -2147483640,
		MVD_CAM_E_VERSION = -2147483639,
		MVD_CAM_E_NOENOUGH_BUF = -2147483638,
		MVD_CAM_E_ABNORMAL_IMAGE = -2147483637,
		MVD_CAM_E_LOAD_LIBRARY = -2147483636,
		MVD_CAM_E_NOOUTBUF = -2147483635,
		MVD_CAM_E_UNKNOW = -2147483393,
		MVD_CAM_E_GC_GENERIC = -2147483392,
		MVD_CAM_E_GC_ARGUMENT = -2147483391,
		MVD_CAM_E_GC_RANGE = -2147483390,
		MVD_CAM_E_GC_PROPERTY = -2147483389,
		MVD_CAM_E_GC_RUNTIME = -2147483388,
		MVD_CAM_E_GC_LOGICAL = -2147483387,
		MVD_CAM_E_GC_ACCESS = -2147483386,
		MVD_CAM_E_GC_TIMEOUT = -2147483385,
		MVD_CAM_E_GC_DYNAMICCAST = -2147483384,
		MVD_CAM_E_GC_UNKNOW = -2147483137,
		MVD_CAM_E_NOT_IMPLEMENTED = -2147483136,
		MVD_CAM_E_INVALID_ADDRESS = -2147483135,
		MVD_CAM_E_WRITE_PROTECT = -2147483134,
		MVD_CAM_E_ACCESS_DENIED = -2147483133,
		MVD_CAM_E_BUSY = -2147483132,
		MVD_CAM_E_PACKET = -2147483131,
		MVD_CAM_E_NETER = -2147483130,
		MVD_CAM_E_IP_CONFLICT = -2147483103,
		MVD_CAM_E_USB_READ = -2147482880,
		MVD_CAM_E_USB_WRITE = -2147482879,
		MVD_CAM_E_USB_DEVICE = -2147482878,
		MVD_CAM_E_USB_GENICAM = -2147482877,
		MVD_CAM_E_USB_BANDWIDTH = -2147482876,
		MVD_CAM_E_USB_DRIVER = -2147482875,
		MVD_CAM_E_USB_UNKNOW = -2147482625,
		MVD_CAM_E_UPG_FILE_MISMATCH = -2147482624,
		MVD_CAM_E_UPG_LANGUSGE_MISMATCH = -2147482623,
		MVD_CAM_E_UPG_CONFLICT = -2147482622,
		MVD_CAM_E_UPG_INNER_ERR = -2147482621,
		MVD_CAM_E_UPG_UNKNOW = -2147482369,
		MVD_ALGORITHM_E_ALGORITHM_CPUID = -2146434816,
		MVD_ALGORITHM_E_ALGORITHM_STEP = -2146434815,
		MVD_ALGORITHM_E_ALGORITHM_DATA_SIZE = -2146434814,
		MVD_ALGORITHM_E_ALGORITHM_BAD_ARG = -2146434813,
		MVD_ALGORITHM_E_ALGORITHM_EXPIRE = -2146434812,
		MVD_ALGORITHM_E_ALGORITHM_ENCRYPT = -2146434811,
		MVD_ALGORITHM_E_ALGORITHM_CALL_BACK = -2146434810,
		MVD_ALGORITHM_E_ALGORITHM_OVER_MAX_MEM = -2146434809,
		MVD_ALGORITHM_E_ALGORITHM_NULL_PTR = -2146434808,
		MVD_ALGORITHM_E_ALGORITHM_PARAM_NUM = -2146434807,
		MVD_ALGORITHM_E_ALGORITHM_PARAM_VALUE = -2146434806,
		MVD_ALGORITHM_E_ALGORITHM_PARAM_INDEX = -2146434805,
		MVD_ALGORITHM_E_ALGORITHM_FUNC_SIZE = -2146434804,
		MVD_ALGORITHM_E_ALGORITHM_FUNC_TYPE = -2146434803,
		MVD_ALGORITHM_E_ALGORITHM_PRC_SIZE = -2146434802,
		MVD_ALGORITHM_E_ALGORITHM_PRC_TYPE = -2146434801,
		MVD_ALGORITHM_E_ALGORITHM_CFG_SIZE = -2146434800,
		MVD_ALGORITHM_E_ALGORITHM_CFG_TYPE = -2146434799,
		MVD_ALGORITHM_E_ALGORITHM_IMG_DATA_NULL = -2146434798,
		MVD_ALGORITHM_E_ALGORITHM_IMG_STEP = -2146434797,
		MVD_ALGORITHM_E_ALGORITHM_IMG_SIZE = -2146434796,
		MVD_ALGORITHM_E_ALGORITHM_IMG_FORMAT = -2146434795,
		MVD_ALGORITHM_E_ALGORITHM_MEM_ADDR_ALIGN = -2146434794,
		MVD_ALGORITHM_E_ALGORITHM_MEM_SIZE_ALIGN = -2146434793,
		MVD_ALGORITHM_E_ALGORITHM_MEM_LACK = -2146434792,
		MVD_ALGORITHM_E_ALGORITHM_MEM_ALIGN = -2146434791,
		MVD_ALGORITHM_E_ALGORITHM_MEM_NULL = -2146434790,
		MVD_ALGORITHM_E_ALGORITHM_ABILITY_ARG = -2146434789,
		MVD_ALGORITHM_E_ALGORITHM_UNKNOW = -2146434788,
		MVD_ALGORITHM_E_ALGORITHM_WARNING = -2146434787,
		MVD_ALGORITHM_E_OCR_ROI_TOO_SMALL = -2146434303,
		MVD_ALGORITHM_E_OCR_IMG_ABILITY_TOO_SMALL = -2146434302,
		MVD_ALGORITHM_E_OCR_CHARACTER_ABILITY_TOO_SMALL = -2146434301,
		MVD_ALGORITHM_E_OCR_GENERATE_DATA_NUM = -2146434300,
		MVD_ALGORITHM_E_OCR_NO_FONT_FILE = -2146434299,
		MVD_ALGORITHM_E_OCR_NO_TRAIN_DATA = -2146434298,
		MVD_ALGORITHM_E_OCR_TEXT_DETECT_OUT = -2146434297,
		MVD_ALGORITHM_E_OCR_TEXT_BOX_INVALID = -2146434296,
		MVD_ALGORITHM_E_OCR_FONT_MISMATCH = -2146434295,
		MVD_ALGORITHM_E_OCR_FONT_NO_MATCHING_TYPE = -2146434288,
		MVD_ALGORITHM_E_MKINSP_PRC_TYPE_OR_MODU_ENABLE = -2146434047,
		MVD_ALGORITHM_E_MKINSP_MARK_NUM = -2146434046,
		MVD_ALGORITHM_E_MKINSP_MARK_BOX_SCALE = -2146434045,
		MVD_ALGORITHM_E_MKINSP_PROC_ORDER = -2146434044,
		MVD_ALGORITHM_E_MKINSP_MODEL_TYPE = -2146434043,
		MVD_ALGORITHM_E_MKINSP_MODEL_VERSION = -2146434042,
		MVD_ALGORITHM_E_MKINSP_MODEL_CONFIG = -2146434041,
		MVD_ALGORITHM_E_PATMATCH_FEATURES_NOT_ENOUGH = -2146433791,
		MVD_ALGORITHM_E_PATMATCH_MATCH_TIME_OUT = -2146433790,
		MVD_ALGORITHM_E_PATMATCH_MATCH_VERSION_ERROR = -2146433789,
		MVD_ALGORITHM_E_PATMATCH_MODEL_VERSION_ERROR = -2146433788,
		MVD_ALGORITHM_E_PATMATCH_MALLOC_MODEL_BUFF_FAIL = -2146433787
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

	public const int IMVS_EC_MODULE_SUB_CONNECTION_ERROR = -536870099;

	public const int IMVS_EC_MODULE_SCALE_VALUE_OVERFLOW = -536870098;

	public const int IMVS_EC_MODULE_PARAM_INPUT = -536870095;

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

	public const int IMVS_EC_ENCRYPT_WITHOUT_DEVELOP_AUTH = -536869097;

	public const int IMVS_EC_ENCRYPT_CAMERA_COUNT_BEYOND = -536869096;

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

	public const int IMVS_E_MAX_PROCESSID = 10999;

	public const int IMVS_MODULE_GLOBAL_VAR = 13000;

	public const uint IMVS_LIGHT_CONTROL_MODULE = 14000u;

	public const uint IMVS_COMMU_CONTROL_MODULE = 11000u;

	public const uint IMVS_GLOBAL_TRRIGER_MODULE = 14200u;

	public const int IMVS_MAX_MODULE_NAME_LENGTH = 64;

	public const int IMVS_MAX_MODULE_NUM = 1024;

	public const int IMVS_MAX_INPUT_NUM = 64;

	public const int IMVS_MAX_OUTPUT_NUM = 64;

	public const int IMVS_MAX_SUBSCRIBE_CONTENT_LENGTH = 256;

	public const int IMVS_MAX_PLATFORM_NUM = 16;

	public const int IMVS_MAX_USERNAME_LENGTH = 16;

	public const int IMVS_MAX_PASSWORD_LENGTH = 32;

	public const int IMVS_MAX_VENDORNAME_LENGTH = 16;

	public const int IMVS_MAX_PATH_LENGTH = 260;

	public const int IMVS_DEFINE_CUSTOM_OUTPUT_PAGE_SIZE = 10;

	public const int IMVS_MAX_PROCESS_NAME_LENGTH = 64;

	public const int IMVS_MAX_PROCESS_NUM = 1000;

	public const int IMVS_MAX_ADD_MODULE_NUM = 1020;

	public const int IMVS_MAX_DEL_MODULE_NUM = 1020;

	public const int IMVS_MAX_TRANS_DATA_LENGTH = 1024;

	public const int IMVS_PF_MAX_PROCESS_NAME_LENGTH = 64;

	public const int IMVS_AUTO_LOAD_SOLU_STATE_STOP_EXECUTE = 0;

	public const int IMVS_AUTO_LOAD_SOLU_STATE_EXECUTE_ONCE = 1;

	public const int IMVS_AUTO_LOAD_SOLU_STATE_CONTINUE_EXECUTE = 2;

	public const int IMVS_CLIENT_TAKE_OVER_STATE_NOT_NEED = 0;

	public const int IMVS_CLIENT_TAKE_OVER_STATE_NEED = 1;

	public const int IMVS_CLIENT_TAKE_OVER_STATE_HB_EXCEPTION = 2;

	public const int IMVS_CAMPICINFO_LIST_NUM = 256;

	public const int IMVS_MAX_CORE_NUM = 64;

	public const int IMVS_MAX_RUN_POLICY_NUM = 32;

	public const int IMVS_DEFAULT_GUID_LEN = 256;

	public const int IMVS_MAX_MODULE_PARAM_NUM = 128;

	public const int IMVS_MAX_PARAM_NAME_LENGTH = 128;

	public const int IMVS_MAX_PARAM_VALUE_LENGTH = 512;

	public const int IMVS_DEFINE_MODULE_RES_STRING_LENGTH = 4096;

	public const int IMVS_MAX_SHARE_MEMORY_ADDR_LENGTH = 260;

	public const int IMVS_MAX_PATH_UTF8_LENGTH = 780;

	public const int IMVS_DEFINE_PUB_ADDRESS_LENGTH = 64;

	public const int IMVS_MAX_RESULT_PARAM_NAME_LENGTH = 128;

	public const int IMVS_SOLUTION_VERSION_LENGTH = 32;

	public const int IMVS_BINARY_DATA_PARAM_LENGTH = 256;

	public const int IMVS_MAX_MODULE_PARAMVALUE_LENGTH = 512;

	public const int IMVS_MAX_MODULE_DISPLAY_NAME_LENGTH = 256;

	public const int IMVS_PF_MAX_IMPORT_NUM = 16;

	public const int IMVS_MAX_THIRD_SOFTWARE_NUM = 16;

	public const int IMVS_MAX_GLOBAL_TYPE_NUM = 5;

	public const int IMVS_MAX_MODULE_IO_NUM = 128;

	public const int NORMAL_MIN_ID_GROUP = 21000;

	public const int NORMAL_MAX_ID_GROUP = 21999;

	public const int INDEPENDENT_GROUP_MIN_ID = 101000;

	public const int INDEPENDENT_GROUP_MAX_ID = 105999;

	public const int INDEPENDENT_MODULE_MIN_ID = 110000;

	public const int INDEPENDENT_MODULE_MAX_ID = 119999;

	public const int MODULE_MIN_ID_PROCESS_CONTROL = 10000;

	public const int MODULE_MAX_ID_PROCESS_CONTROL = 10999;

	public const int IMVS_MAX_OBJECT_IO_NUM = 1024;

	public const int IMVS_MAX_MODULE_INPUT_IO_NUM = 128;

	public const int IMVS_DEFAULT_DATA_NUM = 512;

	public const int IMVS_DEFAULT_STYLE_NUM = 32;

	public const int IMVS_REENTRANT_MAX_CMD_LEN = 16;

	public const int IMVS_CAMERA_MAX_SN_LEN = 64;

	public const int IMVS_CAMERA_MAX_NAME_LEN = 64;

	public const int IMVS_CAMERA_MAX_NUM = 256;

	public const int IMVS_MAX_POLYGON_VERTEX_NUM = 32;

	public const int MODULE_TYPE_NORMAL = 0;

	public const int MODULE_TYPE_PROCESS_CONTROL = 1;

	public const int MODULE_TYPE_LOOP_CONTROL = 2;

	public const int MODULE_TYPE_GLOBAL_COMMUNICAT = 3;

	public const int MODULE_TYPE_GLOBAL_QUEUE = 4;

	public const int MODULE_TYPE_GLOBAL_VARIABLE = 5;

	public const int MODULE_TYPE_GLOBAL_CAMERA = 6;

	public const int MODULE_TYPE_GLOBAL_LIGHT = 7;

	public const int MODULE_TYPE_GROUP = 20;

	public const int MODULE_TYPE_SOLUTION = 100;

	public const int GLOBAL_BASE_ID = 12000;

	public const int GLOBAL_MODULE_PARENT_ID = 10999;

	public const int IMVS_MODURES_TYPE_INT = 1;

	public const int IMVS_MODURES_TYPE_FLOAT = 2;

	public const int IMVS_MODURES_TYPE_STRING = 3;

	public const int IMVS_MODURES_TYPE_IMAGE = 4;

	public const int IMVS_MODURES_TYPE_CHUNK = 5;

	public const int IMVS_PF_MODURES_TYPE_BYTEDATA = 6;

	public const int IMVS_IMG_FORMAT_MONO8 = 17301505;

	public const int IMVS_IMG_FORMAT_RGB24 = 35127316;

	public const int SERVER_EC_OK = 0;

	public const int SERVER_EC_AUTH_NORMAL = 0;

	public const int SERVER_EC_AUTH_ABNORMAL = 10001;

	public const int SERVER_EC_AUTH_DONGLE_OUTDATE = 11000;

	public const int SERVER_EC_AUTH_DONGLE_OLDVER_EXPIRE = 11001;

	public const int SERVER_EC_AUTH_TRIAL_OUTDATE = 12000;

	public const int AUTH_TRUE = 1;

	public const int AUTH_FALSE = 0;

	public const int AUTH_REMIND_DEADTIME = 3;

	public const int AUTH_TIME_INTERVAL = 300;

	private const int sdkMemoryOffset = 16;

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

	public const string MODU_NAME_ALIGNCALIBMODU = "IMVSAlignCalibModu";

	public const string MODU_NAME_CALIBTRANSFORMMODU = "IMVSCalibTransformModu";

	public const string MODU_NAME_SCALETRANSFORMMODU = "IMVSScaleTransformModu";

	public const string MODU_NAME_IMAGECORRECTMODU = "IMVSImageCorrectModu";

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

	public const string MODU_NAME_IMAGEUNDODISTORTMODU = "IMVSImageUndoDistortModu";

	public const string MODU_NAME_CAMERAIOMODULE = "CameraIOModule";

	public const string MODU_NAME_IMAGESOURCEMODULE = "ImageSourceModule";

	public const string MODU_NAME_LIGHTMODULE = "LightModule";

	public const string MODU_NAME_QUADRANGEFINDMODULE = "IMVSQuadrangleFindModu";

	public const string MODU_NAME_LINEFINDGROUPMODULE = "IMVSLineFindGroupModu";

	public const string MODU_NAME_MULTILINEFINDMODULE = "IMVSMultiLineFindModu";

	public const string MODU_NAME_TWOIMGCALIBMODULE = "IMVSTwoImgCalibModu";

	public const string MODU_NAME_NIMGCALIBMODULE = "IMVSNImgCalibModu";

	public const string MODU_NAME_IMGSTITCHMODULE = "IMVSImgStitchCalibModu";

	public const string MODU_NAME_GEOMETRICTRANSFORMMODULE = "IMVSGeometricTransformModu";

	public const string MODU_NAME_DATASETMODULE = "DataSetModule";

	public const string MODU_NAME_DATAASSEMBLEMODULE = "DataAssembleModule";

	public const string MODU_NAME_DATAANALYSISMODULE = "DataAnalysisModule";

	public const string MODU_NAME_CNNSINGLECHARDETECTMODU = "IMVSCnnSingleCharDetectModu";

	public const string MODU_NAME_CNNSINGLECHARDETECTMODUC = "IMVSCnnSingleCharDetectModuC";

	public const string MODU_NAME_GROUPMODULE = "IMVSGroup";

	public static bool IsGlobalModule(uint moduleType)
	{
		if (moduleType == 3 || moduleType == 4 || moduleType == 5 || moduleType == 7 || moduleType == 6)
		{
			return true;
		}
		return false;
	}

	internal static IntPtr GetByteFromMemoryAddress(string memoryAddress, out int lenth)
	{
		return MemoryHelper.VMReadFromMemory(memoryAddress, 16, out lenth);
	}

	internal static IntPtr GetByteFromMemoryIntptr(IntPtr memoryPtr, int size)
	{
		return MemoryHelper.VMReadFromMemoryPtr(memoryPtr, size);
	}
}
