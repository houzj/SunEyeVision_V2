using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.GateWay.Server;

public class GatewaySdkDefine
{
	public enum eEVENT_TYPE
	{
		EVENT_INVALID = 0,
		EVENT_CONNECT = 1,
		EVENT_DISCONNECT = 2,
		EVENT_LOAD_SOLUTION_START = 3,
		EVENT_LOAD_SOLUTION_FINISHED = 4,
		EVENT_SAVE_SOLUTION_START = 5,
		EVENT_SAVE_SOLUTION_FINISHED = 6,
		EVENT_CLOSE_SOLUTION_START = 7,
		EVENT_CLOSE_SOLUTION_FINISHED = 8,
		GW_EVENT_ANALYZE = 16,
		GW_EVENT_SEND = 17
	}

	public enum SEND_EVENT_TYPE
	{
		EVENT_TYPETYPE_INVALID,
		EVENT_TYPETYPE_ONE,
		EVENT_TYPETYPE_TWO
	}

	private enum GW_HEART_TYPE
	{
		GW_HEART_TYPE_INVALID,
		GW_HEART_TYPE_SINGLE,
		GW_HEART_TYPE_MORE
	}

	public enum GW_PF_HANDLE_TYPE
	{
		TYPE_INVALID,
		TYPE_STRING,
		TYPE_SCRIPT,
		TYPE_BYTES
	}

	public enum GW_PF_eFIELD_TYPE
	{
		FIELD_TYPE_INVALID,
		FIELD_TYPE_INT,
		FIELD_TYPE_FLOAT,
		FIELD_TYPE_STRING,
		FIELD_TYPE_BYTE
	}

	public enum GW_PF_eCOMPARE_TYPE
	{
		COMPARE_TYPE_INVALID,
		COMPARE_TYPE_EQUAL,
		COMPARE_TYPE_NOEQUAL,
		COMPARE_TYPE_NO_COMPARE,
		COMPARE_TYPE_RANGE,
		COMPARE_TYPE_UP,
		COMPARE_TYPE_DOWN,
		COMPARE_TYPE_CHANGE
	}

	public enum GW_PF_eDATA_SOURCE
	{
		DATA_SOURCE_INVALID,
		DATA_SOURCE_INPUT,
		DATA_SOURCE_SUB
	}

	public enum GW_PF_RECV_EVENT_TYPE
	{
		RECV_TYPE_INVALID,
		RECV_TYPE_ANALYSIS,
		RECV_TYPE_ASSEMBLE,
		RECV_TYPE_REPLY
	}

	public enum MODULE_NODE_TYPE
	{
		NODE_TYPE_INVALID,
		NODE_TYPE_NORMAL,
		NODE_TYPE_RECVEVENT,
		NODE_TYPE_SENDEVENT,
		NODE_TYPE_HEART
	}

	public enum MODULE_DEVICE_TYPE
	{
		DEVICE_TYPE_INVALID = 0,
		DEVICE_TYPE_TCP_CLIEND = 1,
		DEVICE_TYPE_TCP_SERVER = 2,
		DEVICE_TYPE_UDP = 3,
		DEVICE_TYPE_SERIAL = 4,
		DEVICE_TYPE_PLC = 5,
		DEVICE_TYPE_MODBUS = 6,
		DEVICE_TYPE_EIP = 7,
		DEVICE_TYPE_LIGHT_4C = 101,
		DEVICE_TYPE_LIGHT_6C = 102,
		DEVICE_TYPE_LIGHT_VB2200 = 103,
		DEVICE_TYPE_LIGHT_VB2300 = 104,
		DEVICE_TYPE_LIGHT_VC2000 = 105,
		DEVICE_TYPE_LIGHT_VC3000_IO = 106,
		DEVICE_TYPE_LIGHT_VC3000_LIGHT = 107,
		DEVICE_TYPE_LIGHT_GPIO = 108,
		DEVICE_TYPE_LIGHT_VC3000H = 109,
		DEVICE_TYPE_LIGHT_VC4000 = 110,
		DEVICE_TYPE_LIGHT_VT3000 = 111,
		DEVICE_TYPE_LIGHT_VT2000 = 112
	}

	public enum GW_ORDER_TYPE
	{
		ORDER_TYPE_INVALID,
		ORDER_TYPE_ABCD,
		ORDER_TYPE_BADC,
		ORDER_TYPE_DCBA,
		ORDER_TYPE_CDAB
	}

	public struct GW_EVENT_INFO
	{
		public int nEventId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] szEventName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public byte[] szReserved;
	}

	public struct GW_ALL_EVENT_INFO
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 990)]
		public GW_EVENT_INFO[] stSendEventInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] szReserved;
	}

	public struct GW_PF_PARAM_VALUE_INFO
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] strParamValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] nReserved;
	}

	public struct MODULE_INFO
	{
		public int nModuleId;

		public MODULE_DEVICE_TYPE eModuleType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byModuleName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] byDisplayName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 40)]
		public byte[] byGuid;

		public int eLightIOType;

		public int nIoNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 248)]
		public byte[] byReserve;
	}

	public struct PARAM_VALUE_INFO_LIST
	{
		public int nParamNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public GW_PF_PARAM_VALUE_INFO[] stModuleParam;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] nReserved;
	}

	public struct GW_PF_MODULE_INFO_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		private GW_PF_MODULE_INFO[] stModuleInfo;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byReserve;
	}

	public struct EVENT_ID
	{
		public uint nParamNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 990)]
		public int[] EventID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] nReserved;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct GW_PF_MODULE_INFO
	{
		public int nModuleID;

		public MODULE_DEVICE_TYPE eDeviceType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] pModuleName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] pModuleDisplayName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 40)]
		public byte[] pGuid;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] byReserve;
	}

	public struct RECV_EVENT_PARAM
	{
		public int nRecvEventId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byEventName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byEventType;

		public GW_PF_HANDLE_TYPE eHandleType;

		public GW_PF_RECV_EVENT_TYPE eRecvEventType;

		public int nModuleId;

		public int nAddressId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] bySeparator;

		public int nCompareSize;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] byReserve;
	}

	public struct GW_PF_RECV_EVENT_INFO_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 990)]
		public RECV_EVENT_PARAM[] stRecvEventInfoList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byReserve;
	}

	public struct GW_PF_SEND_EVENT_INFO
	{
		public int nSendEventID;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] bySendEventName;

		public GW_PF_HANDLE_TYPE eHandleType;

		public int nModuleId;

		public int nAddressId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] byReserve;
	}

	public struct GW_PF_SEND_EVENT_INFO_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 990)]
		public GW_PF_SEND_EVENT_INFO[] stSendEventInfoList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byReserve;
	}

	public struct SEND_EVENT_PARAM
	{
		public int nEventId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] bySendEventName;

		public GW_PF_HANDLE_TYPE eHandleType;

		public SEND_EVENT_TYPE eSendEventType;

		public int nModuleId;

		public int nAddressId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] byReserve;
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct LIMIT_VALUE_UNION
	{
		[FieldOffset(0)]
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public int[] nMinMaxVaule;

		[FieldOffset(0)]
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public float[] fMinMaxVaule;

		[FieldOffset(0)]
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] byInputValue;
	}

	public struct COMPARE_PARAM
	{
		public GW_PF_eCOMPARE_TYPE eCompareType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] uLimitValue;
	}

	public struct RECV_EVENT_INPUT_TEXT_RULE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byParamName;

		public GW_PF_eFIELD_TYPE eFieldType;

		public COMPARE_PARAM stCompareParam;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct GW_PF_RECV_EVENT_INPUT_RULE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		public GW_PF_eFIELD_TYPE eFieldType;

		public GW_PF_eCOMPARE_TYPE eCompareType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] pLimitValue1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] pLimitValue2;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct GW_PF_RECV_EVENT_INPUT_RULE_LIST
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] bySeparator;

		public int nComparaSize;

		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public GW_PF_RECV_EVENT_INPUT_RULE[] stRecvInputRuleList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byReserve;
	}

	public struct RECV_EVENT_OUTPUT_TEXT_RULE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byParamName;

		public GW_PF_eFIELD_TYPE eFieldType;

		public GW_PF_eDATA_SOURCE eDataSource;

		public int nValueLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] pOutputValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct GW_PF_RECV_EVENT_OUTPUT_RULE_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public RECV_EVENT_OUTPUT_TEXT_RULE[] stRecvOutputRuleList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct RECV_EVENT_INPUT_BYTES_RULE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byParamName;

		public GW_PF_eFIELD_TYPE eFieldType;

		public GW_ORDER_TYPE eOrderType;

		public int nStartIndex;

		public int nEndIndex;

		public COMPARE_PARAM stCompareParam;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct GW_PF_RECV_EVENT_INPUT_BYTES
	{
		public int nNum;

		public int nCompareSize;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public RECV_EVENT_INPUT_BYTES_RULE stRecvInputBytesRuleList;

		public byte byLogic;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 127)]
		public byte[] byReserve;
	}

	public struct SEND_EVENT_INPUT_RULE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] strParamName;

		public GW_PF_eFIELD_TYPE eFieldType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct GW_PF_SEND_EVENT_INPUT_RULE_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public SEND_EVENT_INPUT_RULE[] stRecvInputRuleList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byReserve;
	}

	public struct SEND_EVENT_OUTPUT_TEXT_RULE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byParamName;

		public GW_PF_eFIELD_TYPE eFieldType;

		public GW_PF_eDATA_SOURCE eDataSource;

		public int nValueLength;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] pOutputValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct GW_PF_SEND_EVENT_OUTPUT_RULE_LIST
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] bySeparator;

		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public SEND_EVENT_OUTPUT_TEXT_RULE[] stRecvOutputRuleList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct GW_PF_GET_RECV_EVENT_OUTPUT_RULE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byParamName;

		public GW_PF_eFIELD_TYPE eFieldType;

		public GW_PF_eDATA_SOURCE eDataSource;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] byValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct GW_PF_GET_RECV_EVENT_OUTPUT_RULE_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public GW_PF_GET_RECV_EVENT_OUTPUT_RULE[] stRecvOutputRuleList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct RECV_EVENT_OUTPUT_RULE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byParamName;

		public GW_PF_eFIELD_TYPE eFieldType;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct GW_PF_GET_RECV_EVENT_OUTPUT_EXTERNAL_RULE_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public RECV_EVENT_OUTPUT_RULE[] stRecvOutputRuleList;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct SEND_EVENT_VALUE_SINGLE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byParamName;

		public GW_PF_eFIELD_TYPE eFieldType;

		public int nValueLength;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] byMatchValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct GW_PF_SEND_EVENT_VALUE_LIST
	{
		public int nNum;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 990)]
		public SEND_EVENT_VALUE_SINGLE[] stSendEventValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct ADDRESS_INFO
	{
		public int nAddressId;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] byDisplayName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] byReserve;
	}

	public struct RECV_EVENT_OUTPUT_RESULT_SINGLE
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byParamName;

		public GW_PF_eFIELD_TYPE eFieldType;

		public int nValueLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] uOutPutValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct GW_EVNET_SINGLE_ANALYSIS
	{
		public int nEventId;

		public int nIndex;

		public int nResult;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] byParamName;

		public GW_PF_eFIELD_TYPE eFieldType;

		public int nValueLen;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] uOutPutValue;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public byte[] byReserve;
	}

	public struct LOAD_SOLUTION_FINISHED_PARAM
	{
		public int nErrCode;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] byReserve;
	}

	public struct SAVE_SOLUTION_FINISHED_PARAM
	{
		public int nErrCode;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		public byte[] byReserve;
	}

	public struct EVENT_STATUS
	{
		public int nModuleId;

		public LOAD_SOLUTION_FINISHED_PARAM stLoadParam;

		public SAVE_SOLUTION_FINISHED_PARAM stSaveParam;
	}

	public const string GW_TCPClient_Module = "TcpClientModule";

	public const string GW_TCPServer_Module = "TcpServerModule";

	public const string GW_UDP_Module = "UdpModule";

	public const string GW_Serial_Module = "SerialModule";

	public const string GW_Mitsu_Module = "MitsuModule";

	public const string GW_Keyence_Module = "KeyenceModule";

	public const string GW_Modbus_Module = "ModbusModule";

	public const string GW_InovanceH2U_Module = "InovanceH2UModule";

	public const string GW_MewTocol_Module = "MewTocolModule";

	public const string GW_OmronCIP_Module = "OmronCIPModule";

	public const string GW_OmronFinsTcp_Module = "OmronFinsTcpModule";

	public const string GW_OmronFinsUdp_Module = "OmronFinsUdpModule";

	public const string GW_Eip_Module = "EipModule";

	public const string HandleType = "HandleType";

	public const string EventType = "EventType";

	public const string SelectDeviceID = "SelectDeviceID";

	public const string SelectAddressID = "SelectAddressID";

	public const string EventName = "EventName";

	public const string EventMark = "EventMark";

	public const string AnalysisSeparator = "AnalysisSeparator";

	public const string CompareSize = "CompareSize";

	public const string InputTextRule = "InputTextRule";

	public const string ReplyDevice = "ReplyDevice";

	public const string ReplySeparator = "ReplySeparator";

	public const string OutputRule = "OutputRule";

	public const string SrciptPath = "SrciptPath";

	public const string InputBytesRule = "InputBytesRule";

	public const string AsciiToHex = "AsciiToHex";

	public const string Logic = "Logic";

	public const string SendSeparator = "Separator";

	public const string InputRule = "InputRule";

	public const string HeartType = "HeartType";

	public const string Interval = "Interval";

	public const string Enable = "Enable";

	public const string ProtocolParse = "协议解析";

	public const string ProtocolAssemble = "协议组装";

	public const string Directoutput = "直接输出";

	public const string AssembleOutput = "组装输出";

	public const string EventText = "文本";

	public const string EventScript = "脚本";

	public const string EventByte = "字节匹配";

	public const string Int0 = "Int0";

	public const string Int1 = "Int1";

	public const string String0 = "String0";

	public const string String1 = "String1";

	public const int GW_MAX_NAME_LEN = 128;

	public const int GW_PARAM_VALUE_LEN = 512;

	public const int GW_MAX_PARAM_NUM = 128;

	public const int GW_MODULE_NAME_LEN = 64;

	public const int GW_MODULE_DISPLAY_NAME_LEN = 256;

	public const int GW_MAX_USER_BINARY_BLOCK_BUM = 10;

	public const int GW_CUSTOM_OUTPUT_PAGE_SIZE = 10;

	public const int GW_MODULE_ERRLIST_SIZE = 12;

	public const int GW_GUID_LEN = 40;

	public const int GW_MAX_MOUULE_NUM = 256;

	public const int GW_MAX_SEPARATOR_LEN = 64;

	public const int GW_MAX_RULE_NUM = 64;

	public const int GW_MAX_PATH_LEN = 720;

	public const int GW_MAX_RECV_EVENT_NUM = 990;

	public const int GW_MAX_SEND_EVENT_NUM = 990;

	public const int GW_MAX_SINGLE_RULE_SIZE = 512;

	public const int GW_MAX_COMPARE_LEN = 2;

	public const int GW_MAX_HEART_SIZE = 990;

	public const int GW_MAX_RECEIVEBYTE_SIZE = 510;
}
