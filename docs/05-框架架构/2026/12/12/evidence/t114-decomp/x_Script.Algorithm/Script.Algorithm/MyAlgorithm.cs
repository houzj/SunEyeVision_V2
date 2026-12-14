using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using Apps.Json;
using VM.Utility;

namespace Script.Algorithm;

public class MyAlgorithm : MarshalByRefObject, IAlgorithm
{
	private const int RECEIVE_BUFFER_SIZE = 1024;

	private const int RECEIVE_MAX_BUFFER_SIZE = 102400;

	private const int RECEIVE_MAX_RESULT_BUFFER_SIZE = 1024000;

	private const int HEART_BUFFER_SIZE = 256;

	private const int PROCESS_TIME_OUT = 2000;

	private const int HEART_SEND_TIME = 10000;

	private const int KEY_MAX_LEN = 64;

	private const int VALUE_MAX_LEN = 4096;

	private const string ProxyExeName = "VisionMaster.exe";

	private const int INVALID_HANDLE_VALUE = -1;

	private const int PAGE_READWRITE = 4;

	private const int FILE_MAP_ALL_ACCESS = 2;

	private AddressInfo myAddressInfo = null;

	private IntPtr myZmqContext;

	private int nRcvTimout = 500;

	private int nWriteTimeout = 500;

	private BaseZmqCommunicate heartPairMq = null;

	private BaseZmqCommunicate setParamRepMq = null;

	private BaseZmqCommunicate getParamPairMq = null;

	private BaseZmqCommunicate processReqMq = null;

	private IntPtr pHeartPairScoket = IntPtr.Zero;

	private IntPtr pSetRepScoket = IntPtr.Zero;

	private IntPtr pProcessRepScoket = IntPtr.Zero;

	private IntPtr pGetPairScoket = IntPtr.Zero;

	private bool bSetRepTask;

	private bool bProcessRepTask;

	private int uMySeqId = 0;

	private System.Timers.Timer m_heartTimer = null;

	private List<SetValueInfo> m_listSetValueInfo = null;

	private Dictionary<string, GetModuleResultInfo> m_dictSubModuleResultInfo = null;

	private int nSetParamsLength = 0;

	private bool _dispose = false;

	private object lockObj = new object();

	private Task processTask = null;

	private Task setParamTask = null;

	private bool _enterDispose = false;

	private bool _enterHeartTime = false;

	private int GlobalCommModuleId = 11000;

	private string strDefaultJson = "{\"head\": {\"command\": 4005,\"type\": \"request\",\"seqId\": 1},\"body\": []}";

	private Mutex getParamPairMutex = null;

	private bool m_isExit = false;

	public Dictionary<string, MemoryInfo> ImageMemoryInfo = new Dictionary<string, MemoryInfo>();

	public int ModuleID => -1;

	public event ParamEventDelegate SetParamEventHandler = null;

	public event ParamEventDelegate GetParamEventHandler = null;

	public event ProcessEventDelegate ProcessEventHandler = null;

	public event HeartEventDelegate HeartEventHandler = null;

	public MyAlgorithm()
	{
		myZmqContext = IntPtr.Zero;
		pHeartPairScoket = IntPtr.Zero;
		pSetRepScoket = IntPtr.Zero;
		pProcessRepScoket = IntPtr.Zero;
		pGetPairScoket = IntPtr.Zero;
		bSetRepTask = false;
		bProcessRepTask = false;
		m_listSetValueInfo = new List<SetValueInfo>();
		m_dictSubModuleResultInfo = new Dictionary<string, GetModuleResultInfo>();
		getParamPairMutex = new Mutex();
	}

	public override object InitializeLifetimeService()
	{
		return null;
	}

	public void SetInOutputHandle(long input, long output)
	{
	}

	public void SetData(string key, object obj)
	{
	}

	public int GetModuleParamValue(int ModuleID, string paramName, ref string paramValue)
	{
		return 0;
	}

	public int GetLocalVarModuleID(ref int nVarID)
	{
		return 0;
	}

	public int Init(AddressInfo info)
	{
		if (info == null)
		{
			return -536870911;
		}
		myAddressInfo = info;
		Task.Run(() =>
		{
			try
			{
				ProcessResult processResult = JsonConvert.DeserializeObject<ProcessResult>(strDefaultJson);
			}
			catch
			{
			}
		});
		ZmqDataContext zmqDataContext = new ZmqDataContext();
		zmqDataContext.ConnectionString = myAddressInfo.strSetParamRepAddress;
		zmqDataContext.RcvTimout = nRcvTimout;
		zmqDataContext.Encod = Encoding.UTF8;
		zmqDataContext.ZmqType = 1;
		zmqDataContext.ServerOrClient = true;
		zmqDataContext.WriteTimeOut = nWriteTimeout;
		zmqDataContext.StartReceiveTask = true;
		ZmqDataContext zmqDataContext2 = zmqDataContext;
		zmqDataContext2.ConnectionString = myAddressInfo.strProcessRepAddress;
		zmqDataContext2.StartReceiveTask = true;
		processReqMq = new HkrMqCommunicate(zmqDataContext2);
		bool flag = processReqMq.InitCommuncate();
		if (!flag)
		{
			LogHelper.Error("开启运行socket失败,nRet:" + flag);
			return -536870911;
		}
		bProcessRepTask = true;
		processReqMq.GetReceiveData = ReceiveProcessParamEvent;
		zmqDataContext2.ConnectionString = myAddressInfo.strGetParamReqAddress;
		zmqDataContext2.StartReceiveTask = false;
		getParamPairMq = new HkrMqCommunicate(zmqDataContext2);
		flag = getParamPairMq.InitCommuncate();
		if (!flag)
		{
			LogHelper.Error("开启获取参数socket失败,nRet:" + flag);
			return -536870911;
		}
		m_heartTimer_Elapsed(null, null);
		InitHeartTime();
		return 0;
	}

	private int InitContext()
	{
		try
		{
			if (myZmqContext == IntPtr.Zero)
			{
				myZmqContext = Libzmq.zmq_ctx_new();
				if (myZmqContext == IntPtr.Zero)
				{
					return -536870657;
				}
			}
			return 0;
		}
		catch (Exception)
		{
			return -536870657;
		}
	}

	private void InitHeartTime()
	{
		m_heartTimer = new System.Timers.Timer(10000.0);
		m_heartTimer.AutoReset = true;
		m_heartTimer.Elapsed += m_heartTimer_Elapsed;
		m_heartTimer.Enabled = true;
	}

	public bool GetExitFlag()
	{
		return m_isExit;
	}

	private void m_heartTimer_Elapsed(object sender, ElapsedEventArgs e)
	{
		if (!_enterDispose)
		{
			_enterHeartTime = true;
			bool flag = false;
			try
			{
				GetSeqId();
				int num = uMySeqId;
				string sendInfo = JoinRequestJsonData(4001, uMySeqId, "heart");
				object receiveDyInfo = null;
				flag = CommunToModule(sendInfo, uMySeqId, ref receiveDyInfo, "list");
			}
			catch (Exception ex)
			{
				LogHelper.Error("Heart time is catch. exception:" + ex.ToString());
			}
			_enterHeartTime = false;
			if (!flag && !isCheckServer("VisionMaster.exe", myAddressInfo.nProxyID))
			{
				LogHelper.Error("Heart error. kill process");
				Dispose();
			}
		}
	}

	public void Dispose()
	{
		_enterDispose = true;
		int num = 0;
		while (_enterHeartTime)
		{
			Thread.Sleep(1);
			num++;
			if (num > 30000)
			{
				break;
			}
		}
		lock (lockObj)
		{
			if (_dispose)
			{
				return;
			}
			try
			{
				m_isExit = true;
				bSetRepTask = false;
				bProcessRepTask = false;
				if (m_heartTimer != null)
				{
					m_heartTimer.Enabled = false;
					m_heartTimer.Dispose();
					m_heartTimer = null;
				}
				if (processTask != null)
				{
					processTask.Wait(2000);
					processTask = null;
				}
				if (setParamTask != null)
				{
					setParamTask.Wait(2000);
					setParamTask = null;
				}
				if (heartPairMq != null)
				{
					heartPairMq.Dispose();
				}
				if (setParamRepMq != null)
				{
					setParamRepMq.GetReceiveData = null;
					setParamRepMq.Dispose();
				}
				if (getParamPairMq != null)
				{
					getParamPairMq.Dispose();
				}
				if (processReqMq != null)
				{
					processReqMq.GetReceiveData = null;
					processReqMq.Dispose();
				}
				_dispose = true;
			}
			catch (Exception ex)
			{
				LogHelper.Error("Dispose error.ex:" + ex.ToString());
			}
		}
		if (HeartEventHandler != null)
		{
			HeartEventHandler();
		}
	}

	private bool isCheckServer(string processName, int processID)
	{
		try
		{
			if (myAddressInfo.nProxyID <= 0)
			{
				return true;
			}
			Process processById = Process.GetProcessById(processID);
			if (processName.Contains("."))
			{
				processName = processName.Substring(0, processName.IndexOf('.'));
			}
			if (processById.ProcessName == processName)
			{
				return true;
			}
			LogHelper.Info(processName + " exe pid is not equal name");
			return false;
		}
		catch (Exception ex)
		{
			LogHelper.Info("isCheckServer is exception:" + ex.ToString());
			return false;
		}
	}

	private IntPtr InitZmqSocket(string address, Socket_Types types, out int nRet)
	{
		nRet = 0;
		IntPtr zero = IntPtr.Zero;
		try
		{
			zero = Libzmq.zmq_socket(myZmqContext, (int)types);
			if (zero == IntPtr.Zero)
			{
				nRet = -536870656;
				return zero;
			}
			if (Libzmq.zmq_setsockopt(zero, 27, ref nRcvTimout, 4) != 0)
			{
				nRet = -536870885;
				return zero;
			}
			if (Libzmq.zmq_setsockopt(zero, 28, ref nWriteTimeout, 4) != 0)
			{
				nRet = -536870885;
				return zero;
			}
			int num = Libzmq.zmq_bind(zero, address);
			if (num != 0)
			{
				LogHelper.Error($"Global Script Start Zmq Listen Faild:{address},ReturnCode:{num}");
				nRet = -536870656;
				return zero;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("InitZmqSocket error " + ex.Message);
			nRet = -536870656;
			zero = IntPtr.Zero;
		}
		return zero;
	}

	private void ReceiveProcessParamEvent(string strCommandMsg)
	{
		if (string.IsNullOrEmpty(strCommandMsg))
		{
			return;
		}
		try
		{
			ParamEventArgs e = new ParamEventArgs();
			e.Status = -536870888;
			int num = 0;
			int num2 = 0;
			string text = "";
			try
			{
				ProcessResult processResult = JsonConvert.DeserializeObject<ProcessResult>(strCommandMsg);
				if (processResult != null)
				{
					num = processResult.head.command;
					num2 = processResult.head.seqId;
					switch (num)
					{
					case 4007:
						Task.Run(() =>
						{
							Dispose();
						});
						return;
					case 4002:
					{
						if (SetParamEventHandler != null)
						{
							e.ParamName = "ShellContent";
							e.ParamValue = processResult.body.extrainfo;
							SetParamEventHandler(this, e);
						}
						dynamic val = new
						{
							filePath = e.ParamValue
						};
						text = JoinResponseJsonData(num, num2, e.Status, val);
						break;
					}
					case 4003:
					{
						e.ParamName = processResult.body.extrainfo;
						if (GetParamEventHandler != null)
						{
							GetParamEventHandler(this, e);
						}
						dynamic val = new
						{
							filePath = e.ParamValue
						};
						text = JoinResponseJsonData(num, num2, e.Status, val);
						break;
					}
					case 4009:
					{
						if (SetParamEventHandler != null)
						{
							e.ParamName = "Refrences";
							e.ParamValue = processResult.body.extrainfo;
							SetParamEventHandler(this, e);
						}
						dynamic val = new
						{
							filePath = e.ParamValue
						};
						text = JoinResponseJsonData(num, num2, e.Status, val);
						break;
					}
					case 4011:
					{
						if (SetParamEventHandler != null)
						{
							e.ParamName = "Exportsln";
							SetParamEventHandler(this, e);
						}
						dynamic val = new
						{
							filePath = e.ParamValue
						};
						text = JoinResponseJsonData(num, num2, e.Status, val);
						break;
					}
					case 4008:
						e.Status = 0;
						text = JoinResponseJsonData(num, num2, e.Status, null);
						break;
					case 4005:
						if (processResult.body != null && processResult.body.resultinfo.Length > 0)
						{
							for (int i = 0; i < processResult.body.resultinfo.Length; i++)
							{
								m_dictSubModuleResultInfo.Add(processResult.body.resultinfo[i].id + "." + processResult.body.resultinfo[i].key, processResult.body.resultinfo[i]);
							}
						}
						if (ProcessEventHandler != null)
						{
							ClearSetObjectInfo();
							ProcessEventHandler(this, e);
						}
						m_dictSubModuleResultInfo.Clear();
						text = ((m_listSetValueInfo != null && m_listSetValueInfo.Count != 0) ? JoinResponseJsonData(4005, num2, e.Status, m_listSetValueInfo) : JoinResponseJsonData(4005, num2, e.Status, null));
						break;
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.Error($"prase process params error:{strCommandMsg},exeption:{ex.Message}");
			}
			if (!string.IsNullOrEmpty(text) && !processReqMq.SendData(text))
			{
				LogHelper.Error("process send data faild:" + text);
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error($"ReceiveProcessParamEvent error:{strCommandMsg},exeption:{ex.Message}");
		}
	}

	private int PraseJsonData(string strCommandMsg, out uint seqID, out int cmdID)
	{
		int result = 0;
		seqID = 0u;
		cmdID = 0;
		try
		{
			dynamic val = JsonConvert.DeserializeObject(strCommandMsg);
			if (val == null)
			{
				result = -536870911;
			}
			else
			{
				string s = val.head.command;
				string s2 = val.head.seqId;
				string text = val.head.errorCode;
				uint.TryParse(s2, out seqID);
				int.TryParse(s, out cmdID);
				bool flag = false;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("PraseJsonData Error,error = " + ex.Message);
			result = -536870657;
		}
		return result;
	}

	public int GetObjectValueSend(string paramKey, int type, int index, ref string paramValue, ref int arrayCount)
	{
		paramValue = string.Empty;
		int result = 0;
		arrayCount = 0;
		if (string.IsNullOrEmpty(paramKey))
		{
			return -536870911;
		}
		try
		{
			dynamic val = new
			{
				index = index,
				type = type,
				paramKey = paramKey,
				array = 0
			};
			GetSeqId();
			string sendInfo = JoinRequestJsonData(4004, uMySeqId, val);
			dynamic receiveDyInfo = null;
			if (!CommunToModule(sendInfo, uMySeqId, ref receiveDyInfo, paramKey))
			{
				result = -536870888;
			}
			else
			{
				string s = receiveDyInfo.head.errorCode;
				int.TryParse(s, out result);
				if (result == 0)
				{
					dynamic val2 = receiveDyInfo.body.paramValue;
					if (val2 != null && val2.Count > 0)
					{
						paramValue = val2[0].ToString();
					}
					else
					{
						paramValue = "";
					}
					string s2 = receiveDyInfo.body.count;
					int.TryParse(s2, out arrayCount);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("GetObjectValueSend error " + ex.ToString());
			result = -536870657;
		}
		return result;
	}

	public int GetObjectValue(string paramKey, int type, int index, ref object paramValue, ref int arrayCount, int moduleId = -1)
	{
		int result = 0;
		string paramValue2 = "";
		string key = moduleId + "." + paramKey;
		if (m_dictSubModuleResultInfo.ContainsKey(key))
		{
			GetModuleResultInfo getModuleResultInfo = m_dictSubModuleResultInfo[key];
			if (getModuleResultInfo == null)
			{
				return -536870888;
			}
			if (getModuleResultInfo.ret != 0)
			{
				return getModuleResultInfo.ret;
			}
			arrayCount = getModuleResultInfo.count;
			if (index < getModuleResultInfo.count)
			{
				paramValue2 = getModuleResultInfo.value[index];
			}
			else
			{
				result = -536870892;
			}
		}
		else
		{
			result = GetObjectValueSend(paramKey, type, index, ref paramValue2, ref arrayCount);
		}
		if (type == 3)
		{
			paramValue = Convert.FromBase64String(paramValue2);
		}
		else
		{
			paramValue = paramValue2;
		}
		return result;
	}

	public int GetFloatArrayValue(string paramKey, ref float[] paramValue)
	{
		string[] paramValue2 = new string[0];
		int objectArrayValue = GetObjectArrayValue(paramKey, 1, ref paramValue2);
		paramValue = new float[paramValue2.Length];
		paramValue = Array.ConvertAll(paramValue2, (string x) => float.Parse(x));
		return objectArrayValue;
	}

	public int GetIntArrayValue(string paramKey, ref int[] paramValue)
	{
		string[] paramValue2 = new string[0];
		int objectArrayValue = GetObjectArrayValue(paramKey, 0, ref paramValue2);
		paramValue = new int[paramValue2.Length];
		paramValue = Array.ConvertAll(paramValue2, (string x) => int.Parse(x));
		return objectArrayValue;
	}

	public int GetObjectArrayValue(string paramKey, int type, ref string[] paramValue, int moduleId = -1)
	{
		int result = 0;
		string key = moduleId + "." + paramKey;
		if (m_dictSubModuleResultInfo.ContainsKey(key))
		{
			if (m_dictSubModuleResultInfo[key].count <= 0)
			{
				result = -536870888;
			}
			else
			{
				paramValue = m_dictSubModuleResultInfo[key].value;
			}
		}
		else
		{
			dynamic val = new
			{
				index = 0,
				type = type,
				paramKey = paramKey,
				array = 1
			};
			int num = 0;
			result = GetObjectArrayValueSend(paramKey, val, ref num, ref paramValue);
		}
		return result;
	}

	public int GetObjectArrayValueForModule(int moduleId, int index, string paramKey, ref int nType, ref Array paramValue)
	{
		int result = 0;
		string key = moduleId + "." + paramKey;
		string[] array = new string[0];
		if (m_dictSubModuleResultInfo.ContainsKey(key))
		{
			if (m_dictSubModuleResultInfo[key].count <= 0)
			{
				result = -536870888;
			}
			else
			{
				nType = m_dictSubModuleResultInfo[key].type;
				array = m_dictSubModuleResultInfo[key].value;
			}
		}
		else
		{
			int array2 = 1;
			if (index == 0)
			{
				array2 = 0;
			}
			dynamic val = new
			{
				id = moduleId,
				paramKey = paramKey,
				index = index,
				array = array2,
				getType = 1
			};
			result = GetObjectArrayValueSend(paramKey, val, ref nType, ref array);
		}
		if (nType == 3)
		{
			paramValue = new byte[1][];
			paramValue.SetValue(ReadDataFromMemory(array[0]), 0);
		}
		else if (nType == 4)
		{
			paramValue = new byte[1][];
			paramValue.SetValue(Convert.FromBase64String(array[0]), 0);
		}
		else
		{
			paramValue = array;
		}
		return result;
	}

	public int SetImageData(string paramKey, int type, byte[] imageBuffer, int nWidth, int nHeight, int nPxiFormat)
	{
		int num = 0;
		if (string.IsNullOrEmpty(paramKey))
		{
			return -1;
		}
		if (imageBuffer == null || imageBuffer.Length <= 0)
		{
			return -1;
		}
		MemoryInfo info = new MemoryInfo();
		if (ImageMemoryInfo.ContainsKey(paramKey))
		{
			info = ImageMemoryInfo[paramKey];
		}
		else
		{
			info.index = ImageMemoryInfo.Count;
			ImageMemoryInfo.Add(paramKey, info);
		}
		if (info == null)
		{
			return -1;
		}
		if (string.IsNullOrEmpty(info.memoryFileName))
		{
			info.memoryFileName = string.Format("Global\\ShellImage_{0}", Guid.NewGuid().ToString("N"));
		}
		num = WriteToMemory(imageBuffer, ref info);
		if (num == 0)
		{
			string paramValue = $"{info.memoryFileName}\r{nWidth}\r{nHeight}\r{nPxiFormat}\r{info.index}";
			return SetObjectValueSend(0, type, paramKey, paramValue);
		}
		return num;
	}

	public int GetImageData(string paramKey, int type, ref byte[] imageBuffer, ref int nWidth, ref int nHeight, ref int nPxiFormat)
	{
		try
		{
			object paramValue = "";
			int arrayCount = 0;
			int objectValue = GetObjectValue(paramKey, type, 0, ref paramValue, ref arrayCount);
			if (objectValue != 0)
			{
				return objectValue;
			}
			string text = (string)paramValue;
			if (text.Contains("\r"))
			{
				string[] array = text.Split('\r');
				if (array.Length < 4)
				{
					return -536870911;
				}
				imageBuffer = ReadDataFromMemory(array[0]);
				nWidth = Convert.ToInt32(array[1]);
				nHeight = Convert.ToInt32(array[2]);
				nPxiFormat = Convert.ToInt32(array[3]);
				return 0;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("GetImageData is error," + ex.ToString());
		}
		return -536870657;
	}

	public int SetRoiBoxData(string paramKey, int type, int index, float fCenterX, float fCenterY, float fWidth, float fHeight, float fAngle)
	{
		if (string.IsNullOrEmpty(paramKey))
		{
			return -1;
		}
		string paramValue = $"{fCenterX}\r{fCenterY}\r{fWidth}\r{fHeight}\r{fAngle}";
		return SetObjectValueEx(index, type, paramKey, paramValue);
	}

	public int GetRoiBoxData(string paramKey, int type, ref float fCenterX, ref float fCenterY, ref float fWidth, ref float fHeight, ref float fAngle)
	{
		try
		{
			object paramValue = "";
			int arrayCount = 0;
			int objectValue = GetObjectValue(paramKey, type, 0, ref paramValue, ref arrayCount);
			if (objectValue != 0)
			{
				return objectValue;
			}
			string text = (string)paramValue;
			if (text.Contains("\r"))
			{
				string[] array = text.Split('\r');
				if (array.Length < 4)
				{
					return -536870911;
				}
				fCenterX = float.Parse(array[0]);
				fCenterY = float.Parse(array[1]);
				fWidth = float.Parse(array[2]);
				fHeight = float.Parse(array[3]);
				fAngle = float.Parse(array[4]);
				return 0;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("GetImageData is error," + ex.ToString());
		}
		return -536870657;
	}

	public int SetRoiBoxArrayData(string paramKey, RoiBoxArrayData roiBoxArray)
	{
		return 0;
	}

	public int GetRoiBoxArrayData(string paramKey, ref RoiBoxArrayData roiBoxArray)
	{
		return 0;
	}

	public int SetAnnulusArrayData(string paramKey, AnnulusArrayData annulusArray)
	{
		return 0;
	}

	public int GetAnnulusArrayData(string paramKey, ref AnnulusArrayData annulusArray)
	{
		return 0;
	}

	public int SetPolygonArrayData(string paramKey, PolygonArrayData polygonArray)
	{
		return 0;
	}

	public int GetPolygonArrayData(string paramKey, ref PolygonArrayData polygonArray)
	{
		return 0;
	}

	public int SetPointArrayData(string paramKey, PointArrayData pointArray)
	{
		return 0;
	}

	public int GetPointArrayData(string paramKey, ref PointArrayData pointArray)
	{
		return 0;
	}

	public int SetLineArrayData(string paramKey, LineArrayData lineArray)
	{
		return 0;
	}

	public int GetLineArrayData(string paramKey, ref LineArrayData lineArray)
	{
		return 0;
	}

	public int SetFixtureArrayData(string paramKey, FixtureArrayData fixtureArray)
	{
		return 0;
	}

	public int GetFixtureArrayData(string paramKey, ref FixtureArrayData fixtureArray)
	{
		return 0;
	}

	public int SetCircleArrayData(string paramKey, CircleArrayData circleArray)
	{
		return 0;
	}

	public int GetCircleArrayData(string paramKey, ref CircleArrayData circleArray)
	{
		return 0;
	}

	public int SetRectArrayData(string paramKey, RectArrayData rectArray)
	{
		return 0;
	}

	public int GetRectArrayData(string paramKey, ref RectArrayData rectArray)
	{
		return 0;
	}

	public int SetEllipseArrayData(string paramKey, EllipseArrayData ellipseArray)
	{
		return 0;
	}

	public int GetEllipseArrayData(string paramKey, ref EllipseArrayData ellipseArray)
	{
		return 0;
	}

	public int SetPointsetData(string paramKey, byte[] pointset)
	{
		return 0;
	}

	public int GetPointsetData(string paramKey, ref byte[] pointset)
	{
		return 0;
	}

	public byte[] ReadDataFromMemory(string address)
	{
		return MemoryHelper.VMReadFromMemory(address, 16);
	}

	public int SetObjectValueForModule(int moduleId, string paramKey, string paramValue, int valueType)
	{
		if (moduleId == GlobalCommModuleId)
		{
			return SetObjectValueSend(0, valueType, paramKey, paramValue, moduleId, 1);
		}
		SetValueInfo setValueInfo = new SetValueInfo();
		setValueInfo.Id = moduleId;
		setValueInfo.ParamKey = paramKey;
		setValueInfo.ParamValue = paramValue;
		setValueInfo.SetType = 1;
		SetValueInfo item = setValueInfo;
		m_listSetValueInfo.Add(item);
		return 0;
	}

	public int GetObjectArrayValueSend(string paramKey, dynamic body, ref int nDataType, ref string[] paramValue)
	{
		paramValue = new string[0];
		int result = 0;
		if (string.IsNullOrEmpty(paramKey))
		{
			return -536870911;
		}
		try
		{
			GetSeqId();
			string sendInfo = JoinRequestJsonData(4004, uMySeqId, body);
			dynamic receiveDyInfo = null;
			if (!CommunToModule(sendInfo, uMySeqId, ref receiveDyInfo, paramKey))
			{
				result = -536870888;
			}
			else
			{
				string s = receiveDyInfo.head.errorCode;
				int.TryParse(s, out result);
				if (result == 0)
				{
					nDataType = receiveDyInfo.body.type;
					dynamic val = receiveDyInfo.body.paramValue;
					if (val != null)
					{
						List<string> list = new List<string>();
						foreach (dynamic item in val)
						{
							list.Add(item.ToString());
						}
						paramValue = list.ToArray();
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("GetObjectArrayValue error " + ex.Message);
			result = -536870657;
		}
		return result;
	}

	public int SetObjectValueEx(int index, int type, string paramKey, string paramValue)
	{
		if (string.IsNullOrEmpty(paramKey))
		{
			return -536870911;
		}
		if (paramKey.Length >= 64)
		{
			return -536870911;
		}
		SetValueInfo setValueInfo = new SetValueInfo();
		setValueInfo.Index = index;
		setValueInfo.Type = type;
		setValueInfo.ParamKey = paramKey;
		setValueInfo.ParamValue = paramValue;
		setValueInfo.SetType = 0;
		SetValueInfo item = setValueInfo;
		m_listSetValueInfo.Add(item);
		return 0;
	}

	public int SetObjectValue(int index, int type, string paramKey, object paramValue)
	{
		int num = 0;
		string text = "";
		text = ((type != 3 || !(paramValue is byte[])) ? (paramValue as string) : Convert.ToBase64String((byte[])paramValue));
		int byteCount = Encoding.UTF8.GetByteCount(text);
		return SetObjectValueEx(index, type, paramKey, text);
	}

	public int SetBasicArrayValue(int type, string paramKey, object paramValue)
	{
		int num = 0;
		if (paramValue == null)
		{
			return -536870911;
		}
		switch (type)
		{
		case 0:
		{
			int[] array2 = (int[])paramValue;
			for (int i = 0; i < array2.Length; i++)
			{
				num = SetObjectValue(i, 0, paramKey, array2[i].ToString());
				if (num != 0)
				{
					break;
				}
			}
			break;
		}
		case 1:
		{
			float[] array = (float[])paramValue;
			for (int i = 0; i < array.Length; i++)
			{
				num = SetObjectValue(i, 1, paramKey, array[i].ToString());
				if (num != 0)
				{
					break;
				}
			}
			break;
		}
		}
		return num;
	}

	public void ClearSetObjectInfo()
	{
		nSetParamsLength = 0;
		if (m_listSetValueInfo != null)
		{
			m_listSetValueInfo.Clear();
		}
		else
		{
			m_listSetValueInfo = new List<SetValueInfo>();
		}
	}

	public int SendSetObjectInfo()
	{
		if (m_listSetValueInfo == null || m_listSetValueInfo.Count == 0)
		{
			return 0;
		}
		GetSeqId();
		string sendInfo = JoinRequestJsonData(4006, uMySeqId, m_listSetValueInfo);
		int result = 0;
		dynamic receiveDyInfo = null;
		if (!CommunToModule(sendInfo, uMySeqId, ref receiveDyInfo, "list"))
		{
			result = -536870888;
		}
		else
		{
			string text = receiveDyInfo.head.errorCode;
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out result);
			}
		}
		return result;
	}

	public int SetObjectValueSend(int index, int type, string paramKey, string paramValue, int nModuleId = -1, int mode = 0)
	{
		if (string.IsNullOrEmpty(paramKey))
		{
			return -536870911;
		}
		if (paramKey.Length >= 64)
		{
			return -536870911;
		}
		if (paramValue == null)
		{
			return -536870911;
		}
		int result = 0;
		List<SetValueInfo> list = new List<SetValueInfo>();
		list.Add(new SetValueInfo
		{
			Id = nModuleId,
			Index = index,
			Type = type,
			ParamKey = paramKey,
			ParamValue = paramValue,
			SetType = mode
		});
		List<SetValueInfo> respbody = list;
		try
		{
			GetSeqId();
			string sendInfo = JoinRequestJsonData(4006, uMySeqId, respbody);
			dynamic receiveDyInfo = null;
			if (!CommunToModule(sendInfo, uMySeqId, ref receiveDyInfo, "list"))
			{
				result = -536870888;
			}
			else
			{
				string s = receiveDyInfo.head.errorCode;
				int.TryParse(s, out result);
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("SetObjectValue error " + ex.Message);
			result = -536870657;
		}
		return result;
	}

	public int UpdateScriptCode()
	{
		int result = 0;
		try
		{
			GetSeqId();
			dynamic val = new
			{
				index = 0
			};
			string sendInfo = JoinRequestJsonData(4010, uMySeqId, val);
			dynamic receiveDyInfo = null;
			if (!CommunToModule(sendInfo, uMySeqId, ref receiveDyInfo, "updatecode"))
			{
				result = -536870888;
			}
			else
			{
				string s = receiveDyInfo.head.errorCode;
				int.TryParse(s, out result);
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("SetObjectValue error " + ex.Message);
			result = -536870657;
		}
		m_dictSubModuleResultInfo.Clear();
		return result;
	}

	private bool CommunToModule(string sendInfo, int nSeqid, ref dynamic receiveDyInfo, string paramkey)
	{
		bool result = false;
		receiveDyInfo = null;
		string msg = string.Empty;
		int i = 0;
		if (!getParamPairMutex.WaitOne(5000))
		{
			getParamPairMutex.ReleaseMutex();
			return false;
		}
		try
		{
			if (getParamPairMq != null && getParamPairMq.SendData(sendInfo))
			{
				for (; i <= 2000; i += nRcvTimout)
				{
					if (!getParamPairMq.ReceiveData(ref msg))
					{
						continue;
					}
					receiveDyInfo = JsonConvert.DeserializeObject(msg);
					if (receiveDyInfo != null)
					{
						string text = receiveDyInfo.head.seqId;
						if (text == nSeqid.ToString())
						{
							result = true;
							break;
						}
					}
				}
			}
		}
		catch (Exception)
		{
			result = false;
		}
		getParamPairMutex.ReleaseMutex();
		return result;
	}

	private bool ReceiveMsg(IntPtr socket, int receiveSize, ref string retStr)
	{
		bool result = false;
		retStr = null;
		IntPtr intPtr = Marshal.AllocHGlobal(receiveSize);
		int num = Libzmq.zmq_recv(socket, intPtr, (uint)receiveSize, 0);
		if (num > 0)
		{
			byte[] array = new byte[num];
			Marshal.Copy(intPtr, array, 0, num);
			retStr = Encoding.UTF8.GetString(array);
			result = true;
		}
		Marshal.FreeCoTaskMem(intPtr);
		return result;
	}

	private string JoinResponseJsonData(int cmdID, int seqID, int errorCode, dynamic respbody)
	{
		dynamic val = null;
		object head = new
		{
			command = cmdID,
			type = "response",
			seqId = seqID,
			errorCode = errorCode
		};
		val = ((!((respbody == null) ? true : false)) ? ((object)new
		{
			head = head,
			body = (object)respbody
		}) : ((object)new { head }));
		return JsonConvert.SerializeObject(val);
	}

	private string JoinRequestJsonData(int cmdID, int seqID, dynamic respbody)
	{
		dynamic val = null;
		object head = new
		{
			command = cmdID,
			type = "request",
			seqId = seqID
		};
		val = ((!((respbody == null) ? true : false)) ? ((object)new
		{
			head = head,
			body = (object)respbody
		}) : ((object)new { head }));
		return JsonConvert.SerializeObject(val);
	}

	private void GetSeqId()
	{
		Interlocked.Increment(ref uMySeqId);
	}

	public void ReleaseMapFileHandle()
	{
		if (ImageMemoryInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<string, MemoryInfo> item in ImageMemoryInfo)
		{
			if (item.Value.hBufferView != IntPtr.Zero)
			{
				MemoryHelper.UnmapViewOfFile(item.Value.hBufferView);
				item.Value.hBufferView = IntPtr.Zero;
			}
			if (item.Value.hShareMemoryHandle != IntPtr.Zero)
			{
				MemoryHelper.CloseHandle(item.Value.hShareMemoryHandle);
				item.Value.hShareMemoryHandle = IntPtr.Zero;
			}
		}
		ImageMemoryInfo.Clear();
	}

	private int WriteToMemory(byte[] byteData, ref MemoryInfo info)
	{
		IntPtr hFile = new IntPtr(-1);
		int num = byteData.Length + 16 + 64;
		try
		{
			if (info.dataLen < num)
			{
				if (info.hBufferView != IntPtr.Zero)
				{
					MemoryHelper.UnmapViewOfFile(info.hBufferView);
					info.hBufferView = IntPtr.Zero;
				}
				if (info.hShareMemoryHandle != IntPtr.Zero)
				{
					MemoryHelper.CloseHandle(info.hShareMemoryHandle);
					info.hShareMemoryHandle = IntPtr.Zero;
				}
				info.dataLen = num;
				info.hShareMemoryHandle = MemoryHelper.CreateFileMapping(hFile, IntPtr.Zero, 4, 0, num, info.memoryFileName);
				if (info.hShareMemoryHandle == IntPtr.Zero)
				{
					LogHelper.Error("create filemap error");
					return -536870891;
				}
				info.hBufferView = MemoryHelper.MapViewOfFile(info.hShareMemoryHandle, 2, 0, 0, new IntPtr(num));
				if (info.hBufferView == IntPtr.Zero)
				{
					MemoryHelper.CloseHandle(info.hShareMemoryHandle);
					LogHelper.Error("create MapViewOfFile error");
					return -536870891;
				}
			}
			if (info.hShareMemoryHandle == IntPtr.Zero || info.hBufferView == IntPtr.Zero)
			{
				LogHelper.Error("hShareMemoryHandle or hBufferView is error");
				return -536870891;
			}
			byte[] bytes = BitConverter.GetBytes(byteData.Length);
			Marshal.Copy(bytes, 0, info.hBufferView, bytes.Length);
			Marshal.Copy(byteData, 0, info.hBufferView + 16, byteData.Length);
		}
		catch (Exception ex)
		{
			LogHelper.Error("create MapViewOfFile error," + ex.Message);
			return -536870657;
		}
		return 0;
	}
}
