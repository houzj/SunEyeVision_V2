using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 通信网关的托管运行时。
/// <para>
/// 原件 <c>GW-PlatformSDK.dll</c> 是 <c>CServerManager</c>：<c>SM_Init</c> 依次执行
/// <c>InitReadSendBuffer → InitReq → InitProxySub → StartSub</c>（证据：
/// <c>GW-PlatformSDK.dll!FUN_18002faf0@0x18002faf0</c>，调用方 <c>GW_PF_Init@0x180002ce0</c>），
/// 之后每个 <c>GW_PF_*</c> 都是「按命令码组包 → 发服务 → 解包」的客户端封装
/// （证据：<c>FUN_180033710@0x180033710</c>，AddModule 组包后以命令码 <c>0x3e9</c>=1001 发送）。
/// </para>
/// <para>
/// 本类把这条「客户端 + 服务端」整体换成进程内托管实现：调用方（含已迁移的
/// <c>GatewaySdkManager</c> 与 UI）完全不变，<see cref="NativeMethods"/> 由 DllImport 改为转发到这里。
/// </para>
/// <para>
/// 状态：模型层（模块 / 地址 / 参数 / 事件）已托管；数据面（读写、传输、设备驱动）未迁移，
/// 由 <see cref="ThrowNotMigrated"/> 显式抛出，绝不返回伪造成功。
/// </para>
/// </summary>
internal sealed class SevGatewayRuntime
{
	/// <summary>原厂通用失败码 <c>0xE0000001</c>（证据：<c>FUN_180033710</c> 在入参为 NULL 时返回 <c>-0x1fffffff</c>）。</summary>
	internal const int InvalidParam = -0x1fffffff;

	/// <summary>
	/// 原厂「个数/类型不符」失败码 <c>0xE0000018</c>
	/// （证据：<c>FUN_180034130</c> 入参个数或类型与输入规则不一致、
	/// <c>FUN_180033580</c> 组装成功条数不足、<c>FUN_18002c850</c> 回发转换条数不一致）。
	/// </summary>
	internal const int ErrorValueMismatch = -0x1fffffe8;

	/// <summary>
	/// 原厂「模块通信对象不可用」失败码 <c>0xE0000105</c>
	/// （证据：<c>TcpClientModule.dll FUN_180003c30</c> / <c>SerialModule.dll FUN_1800065d0</c>
	/// 在通信对象为空、未连接或值项数 &lt; 1 时返回）。
	/// </summary>
	internal const int ErrorDeviceNotReady = -0x1ffffefb;

	/// <summary>成功码。</summary>
	internal const int Ok = 0;

	private static readonly object _sync = new object();

	private static readonly SevGatewayRuntime _instance = new SevGatewayRuntime();

	private readonly Dictionary<int, SevGatewayModuleEntry> _modules = new Dictionary<int, SevGatewayModuleEntry>();

	private readonly Dictionary<int, SevGatewayRecvEventEntry> _recvEvents = new Dictionary<int, SevGatewayRecvEventEntry>();

	private readonly Dictionary<int, SevGatewaySendEventEntry> _sendEvents = new Dictionary<int, SevGatewaySendEventEntry>();

	/// <summary>事件普通参数，键为 <c>{eventId}#{paramName}</c>。</summary>
	private readonly Dictionary<string, string> _normalParams = new Dictionary<string, string>();

	private bool _isInitialized;

	private bool _isServer;

	private string _serverIp;

	private int _serverPort;

	private int _nextModuleId = 1;

	/// <summary>
	/// 接收事件号起点。原厂界面显示名按 <c>NodeID - 1000</c> 计算
	/// （<c>EventDataItem.cs:293</c> 的 <c>DisplayName</c>），发送事件按 <c>NodeID - 2000</c>，
	/// 因此接收事件从 1001 起、发送事件从 2001 起；从 1 起会让列表显示 -999。
	/// </summary>
	private int _nextRecvEventId = 1001;

	/// <summary>发送事件号起点，与接收事件同源规则（显示名 <c>NodeID - 2000</c>）。</summary>
	private int _nextSendEventId = 2001;

	/// <summary>
	/// 心跳表。心跳参数与事件参数共用 <c>GW_PF_SetNormalParam</c> 的同一张表
	/// （<c>HeartParams.SetHeartInfo</c> → <c>GW_SetEventParams</c> → <c>GW_PF_SetNormalParam</c>），
	/// 因此号段必须与接收（1001+）/发送（2001+）隔离，否则参数键会互相覆盖。
	/// </summary>
	private readonly Dictionary<int, string> _hearts = new Dictionary<int, string>();

	private int _nextHeartId = 3001;

	private int _nextAddressId = 1;

	private delegateResultCallBack _resultCallback;

	private IntPtr _resultUserData;

	private delegateEventCallBack _eventCallback;

	private IntPtr _eventUserData;

	private delegateRecvEventCallBack _recvEventCallback;

	private IntPtr _recvEventUserData;

	/// <summary>接收事件未命中/未迁移原因去重，避免同一条数据每帧刷日志。</summary>
	private readonly HashSet<string> _recvEventWarned = new HashSet<string>(StringComparer.Ordinal);

	/// <summary>会话内事件号（原厂 <c>GW_PF_AddHeart</c> 之外的事件分配同源，托管实现每个会话从 1 起）。</summary>
	private SevGatewayRuntime()
	{
	}

	internal static SevGatewayRuntime Instance => _instance;

	internal bool IsInitialized
	{
		get
		{
			lock (_sync)
			{
				return _isInitialized;
			}
		}
	}

	/// <summary>
	/// 网关 cmd 端口（<see cref="Init"/> 收到的 <c>port</c>）。
	/// 原厂由平台模块代理从端口池分配后交给网关引擎，界面侧再经模块 11000 参数
	/// <c>GetProxyInitPort</c> 读回（验收文档第 105 节）；未初始化/未给端口时为 0。
	/// </summary>
	internal int CmdPort
	{
		get
		{
			lock (_sync)
			{
				return _serverPort;
			}
		}
	}

	/// <summary>cmd 通道监听地址（<see cref="Init"/> 收到的 <c>ip</c>）；未初始化时为 null。</summary>
	internal string CmdIp
	{
		get
		{
			lock (_sync)
			{
				return _serverIp;
			}
		}
	}

	#region 生命周期

	/// <summary>
	/// 对应原件 <c>SM_Init</c>：初始化收发缓冲、请求通道与代理订阅。
	/// 托管实现不需要服务子进程，只记录会话参数；重复调用保持幂等。
	/// <para>
	/// 进程形态按原厂口径（验收文档第 105 节）：引擎随模块 11000 在平台服务端进程内，
	/// <paramref name="isServer"/> 为 true 时 <paramref name="port"/> 即网关 cmd 端口，
	/// 经模块 11000 参数 <c>GetProxyInitPort</c> 公布给界面侧（<c>GlobalCommunication.xaml.cs:621</c>）。
	/// </para>
	/// </summary>
	internal int Init(bool isServer, string ip, int port)
	{
		lock (_sync)
		{
			_isServer = isServer;
			_serverIp = ip;
			_serverPort = port;
			_isInitialized = true;
			LogHelper.objLog.Info($"[网关托管] 初始化完成 isServer={isServer} ip={ip} port={port}");
			return Ok;
		}
	}

	internal int DeInit()
	{
		lock (_sync)
		{
			foreach (SevGatewayTransport transport in _transports.Values)
			{
				transport.Dispose();
			}
			_transports.Clear();
			_modules.Clear();
			DisposeEventScripts();
			_recvEvents.Clear();
			_sendEvents.Clear();
			_hearts.Clear();
			_normalParams.Clear();
			_serverPort = 0;
			_isInitialized = false;
			LogHelper.objLog.Info("[网关托管] 已注销");
			return Ok;
		}
	}

	/// <summary>未初始化时按原件语义返回通用失败码，并记录明确日志（不做静默成功）。</summary>
	private int RequireInit(string operation)
	{
		if (_isInitialized)
		{
			return Ok;
		}
		LogHelper.objLog.Error($"[网关托管] 未初始化：{operation}");
		return InvalidParam;
	}

	#endregion

	#region 模块

	internal int AddModule(string name, string displayName, ref uint moduleId)
	{
		if (name == null || displayName == null)
		{
			LogHelper.objLog.Error("[网关托管] AddModule 入参为 NULL");
			return InvalidParam;
		}
		lock (_sync)
		{
			int code = RequireInit("GW_PF_AddModule");
			if (code != Ok)
			{
				return code;
			}
			// 模块编号在原厂由服务端分配；托管实现按会话单调递增，保证本进程内唯一。
			SevGatewayModuleEntry entry = new SevGatewayModuleEntry
			{
				Id = _nextModuleId++,
				Name = name,
				DisplayName = displayName,
				DeviceType = ResolveDeviceType(name),
				Guid = Guid.NewGuid().ToString("D")
			};
			_modules[entry.Id] = entry;
			moduleId = (uint)entry.Id;
			LogHelper.objLog.Info($"[网关托管] 新增模块 id={entry.Id} name={name} display={displayName}");
			SeedDefaultParams(entry);
			// 建模块只登记，不在这里阻塞建连：连接由设备级 ConnectState 开关驱动
			// （ModbusModuleParam.xml 的 ConnectState 说明是「true 打开连接、false 关闭连接」，
			// 界面设备开关写的就是该参数，见 CommunicationDevice.cs:761）。
			// 原实现无条件 Open 会让「创建设备」被 TCP 连接超时阻塞数秒（实测 2.0s）。
			OpenTransportIfRequested(entry, "GW_PF_AddModule");
			return Ok;
		}
	}

	internal int UpdateModule(uint moduleId, string displayName)
	{
		if (displayName == null)
		{
			return InvalidParam;
		}
		lock (_sync)
		{
			if (!TryGetModule(moduleId, "GW_PF_UpdateModule", out SevGatewayModuleEntry entry))
			{
				return InvalidParam;
			}
			entry.DisplayName = displayName;
			return Ok;
		}
	}

	internal int DeleteModule(uint moduleId)
	{
		lock (_sync)
		{
			if (!_modules.Remove((int)moduleId))
			{
				LogHelper.objLog.Error($"[网关托管] DeleteModule 模块不存在 id={moduleId}");
				return InvalidParam;
			}
			CloseTransport((int)moduleId);
			return Ok;
		}
	}

	internal int GetModuleInfo(uint moduleId, ref GatewaySdkDefine.MODULE_INFO info)
	{
		lock (_sync)
		{
			if (!TryGetModule(moduleId, "GW_PF_GetModuleInfo", out SevGatewayModuleEntry entry))
			{
				return InvalidParam;
			}
			GatewaySdkDefine.MODULE_INFO result = default;
			result.nModuleId = entry.Id;
			result.eModuleType = entry.DeviceType;
			result.byModuleName = FixedBytes(entry.Name, 64);
			result.byDisplayName = FixedBytes(entry.DisplayName, 256);
			result.byGuid = FixedBytes(entry.Guid, 40);
			result.eLightIOType = entry.LightIoType;
			result.nIoNum = entry.IoNum;
			result.byReserve = new byte[248];
			info = result;
			return Ok;
		}
	}

	/// <summary>
	/// 对应原件 <c>GW_PF_GetAllModules(IntPtr, int, ref int)</c>：
	/// 数组元素类型为 <see cref="GatewaySdkDefine.GW_PF_MODULE_INFO"/>（Pack=1），
	/// 按 <paramref name="arraySize"/> 截断写出，真实总数经 <paramref name="realNum"/> 返回。
	/// </summary>
	internal int GetAllModules(IntPtr buffer, int arraySize, ref int realNum)
	{
		lock (_sync)
		{
			int count = _modules.Count;
			// 两段式协议：缓冲区不足时返回非 0 并把需要的条数回填 realNum，调用方扩容后二次调用。
			// 证据：GatewaySdkManager.GetAllModules 先以 nArraySize=0 调用，num!=0 且 realNum>0 才扩容重取；
			// 若这里在"探数量"阶段返回 Ok，调用方会得到长度 0 的数组——
			// 现象就是 CommunicationDeviceMgr.IsExitByDeviceId 判否、「开关不在服务端模块表」。
			if (arraySize < count)
			{
				realNum = count;
				return InvalidParam;
			}
			if (buffer != IntPtr.Zero && arraySize > 0)
			{
				int elementSize = global::System.Runtime.InteropServices.Marshal.SizeOf(typeof(GatewaySdkDefine.GW_PF_MODULE_INFO));
				int index = 0;
				foreach (SevGatewayModuleEntry entry in _modules.Values)
				{
					if (index >= arraySize)
					{
						break;
					}
					GatewaySdkDefine.GW_PF_MODULE_INFO item = default;
					item.nModuleID = entry.Id;
					item.eDeviceType = entry.DeviceType;
					item.pModuleName = FixedBytes(entry.Name, 64);
					item.pModuleDisplayName = FixedBytes(entry.DisplayName, 256);
					item.pGuid = FixedBytes(entry.Guid, 40);
					item.byReserve = new byte[256];
					global::System.Runtime.InteropServices.Marshal.StructureToPtr(item, buffer + index * elementSize, false);
					index++;
				}
			}
			realNum = count;
			return Ok;
		}
	}

	#endregion

	#region 地址

	internal int AddModuleAddress(uint moduleId, string addressName, ref int addressId)
	{
		if (addressName == null)
		{
			return InvalidParam;
		}
		lock (_sync)
		{
			if (!TryGetModule(moduleId, "GW_PF_AddModuleAddress", out SevGatewayModuleEntry entry))
			{
				return InvalidParam;
			}
			SevGatewayAddressEntry address = new SevGatewayAddressEntry
			{
				Id = _nextAddressId++,
				Name = addressName
			};
			entry.Addresses[address.Id] = address;
			addressId = address.Id;
			return Ok;
		}
	}

	internal int DeleteModuleAddress(uint moduleId, uint addressId)
	{
		lock (_sync)
		{
			if (!TryGetModule(moduleId, "GW_PF_DeleteModuleAddress", out SevGatewayModuleEntry entry)
				|| !entry.Addresses.Remove((int)addressId))
			{
				return InvalidParam;
			}
			return Ok;
		}
	}

	internal int GetModuleAllAddressInfo(int moduleId, IntPtr buffer, int arraySize, ref int realNum)
	{
		lock (_sync)
		{
			if (!TryGetModule((uint)moduleId, "GW_PF_GetModuleAllAddressInfo", out SevGatewayModuleEntry entry))
			{
				return InvalidParam;
			}
			int count = entry.Addresses.Count;
			// 原厂协议：缓冲区不足时返回非 0 并把「需要的条数」回填到 realNum，
			// 调用方据此扩容后二次调用（证据：GatewaySdkManager.GetAllAddressInfo 先以
			// nArraySize=0 试读，num!=0 且 realNum>0 时重新分配再取）。
			if (arraySize < count)
			{
				realNum = count;
				return InvalidParam;
			}
			int elementSize = global::System.Runtime.InteropServices.Marshal.SizeOf(typeof(GatewaySdkDefine.ADDRESS_INFO));
			int index = 0;
			foreach (SevGatewayAddressEntry address in entry.Addresses.Values)
			{
				GatewaySdkDefine.ADDRESS_INFO info = default;
				info.nAddressId = address.Id;
				info.byDisplayName = FixedBytes(address.Name, 256);
				info.byReserve = new byte[256];
				global::System.Runtime.InteropServices.Marshal.StructureToPtr(info, buffer + index * elementSize, false);
				index++;
			}
			realNum = count;
			return Ok;
		}
	}

	#endregion

	#region 参数

	internal int SetModuleParam(uint moduleId, IntPtr paramList, int addressId)
	{
		lock (_sync)
		{
			if (!TryGetModule(moduleId, "GW_PF_SetModuleParam", out SevGatewayModuleEntry entry))
			{
				return InvalidParam;
			}
			GatewaySdkDefine.PARAM_VALUE_INFO_LIST list = ReadParamList(paramList);
			ApplyParamList(entry, list, addressId);
			// 连接开关：ConnectState 是设备级参数，连接只由它驱动（ModbusModuleParam.xml：
			// 「true：打开连接，false：关闭连接」；界面设备开关写的就是该参数）。
			if (TryReadParamFromList(list, "ConnectState", out string connectState)
				&& bool.TryParse(connectState, out bool enableConnect))
			{
				if (enableConnect)
				{
					OpenTransportCore(entry, "GW_PF_SetModuleParam");
				}
				else
				{
					CloseTransport(entry.Id);
				}
				return Ok;
			}
			if (ContainsTransportParam(list))
			{
				// 连接参数变了只丢弃旧连接，不自动重连：原厂改端口后设备开关保持原状，
				// 连接要用户拨开关（写 ConnectState）才建立。ReConnectState 只是「断线自动重连使能」，
				// 不能当成「参数写入即连接」。
				CloseTransport(entry.Id);
			}
			return Ok;
		}
	}

	/// <summary>从写入列表里取一个具名参数值（调用方一次可写多项）。</summary>
	private static bool TryReadParamFromList(GatewaySdkDefine.PARAM_VALUE_INFO_LIST list, string name, out string value)
	{
		value = null;
		if (list.stModuleParam == null)
		{
			return false;
		}
		int count = Math.Min(list.nParamNum, list.stModuleParam.Length);
		for (int i = 0; i < count; i++)
		{
			if (string.Equals(FixedString(list.stModuleParam[i].strParamName), name, StringComparison.Ordinal))
			{
				value = FixedString(list.stModuleParam[i].strParamValue);
				return true;
			}
		}
		return false;
	}

	/// <summary>判断本次写入是否影响连接参数（各设备包 AlgorithmTab 声明的传输参数名）。</summary>
	private static bool ContainsTransportParam(GatewaySdkDefine.PARAM_VALUE_INFO_LIST list)
	{
		if (list.stModuleParam == null)
		{
			return false;
		}
		int count = Math.Min(list.nParamNum, list.stModuleParam.Length);
		for (int i = 0; i < count; i++)
		{
			string name = FixedString(list.stModuleParam[i].strParamName);
			if (name == "TargetIP" || name == "TargetPort" || name == "HostIP" || name == "HostPort")
			{
				return true;
			}
		}
		return false;
	}

	internal int GetModuleParam(uint moduleId, IntPtr paramList, int addressId)
	{
		lock (_sync)
		{
			if (!TryGetModule(moduleId, "GW_PF_GetModuleParam", out SevGatewayModuleEntry entry))
			{
				return InvalidParam;
			}
			GatewaySdkDefine.PARAM_VALUE_INFO_LIST list = ReadParamList(paramList);
			FillParamList(entry, ref list, addressId);
			WriteParamList(paramList, list);
			return Ok;
		}
	}

	/// <summary>原厂 <c>GW_PF_GetAllParam</c> 与 <c>GetModuleParam</c> 同形：一次取全量参数。</summary>
	internal int GetAllParam(uint moduleId, IntPtr paramList, int addressId)
	{
		return GetModuleParam(moduleId, paramList, addressId);
	}

	private static GatewaySdkDefine.PARAM_VALUE_INFO_LIST ReadParamList(IntPtr paramList)
	{
		if (paramList == IntPtr.Zero)
		{
			return default;
		}
		return (GatewaySdkDefine.PARAM_VALUE_INFO_LIST)global::System.Runtime.InteropServices.Marshal
			.PtrToStructure(paramList, typeof(GatewaySdkDefine.PARAM_VALUE_INFO_LIST));
	}

	private static void WriteParamList(IntPtr paramList, GatewaySdkDefine.PARAM_VALUE_INFO_LIST list)
	{
		if (paramList == IntPtr.Zero)
		{
			return;
		}
		EnsureParamArray(ref list);
		global::System.Runtime.InteropServices.Marshal.StructureToPtr(list, paramList, false);
	}

	private static void EnsureParamArray(ref GatewaySdkDefine.PARAM_VALUE_INFO_LIST list)
	{
		if (list.stModuleParam == null)
		{
			list.stModuleParam = new GatewaySdkDefine.GW_PF_PARAM_VALUE_INFO[128];
		}
		if (list.nReserved == null)
		{
			list.nReserved = new byte[128];
		}
		for (int i = 0; i < list.stModuleParam.Length; i++)
		{
			if (list.stModuleParam[i].strParamName == null)
			{
				list.stModuleParam[i].strParamName = new byte[128];
			}
			if (list.stModuleParam[i].strParamValue == null)
			{
				list.stModuleParam[i].strParamValue = new byte[512];
			}
			if (list.stModuleParam[i].nReserved == null)
			{
				list.stModuleParam[i].nReserved = new byte[128];
			}
		}
	}

	private static void ApplyParamList(SevGatewayModuleEntry entry, GatewaySdkDefine.PARAM_VALUE_INFO_LIST list, int addressId)
	{
		if (list.stModuleParam == null)
		{
			return;
		}
		int count = Math.Min(list.nParamNum, list.stModuleParam.Length);
		for (int i = 0; i < count; i++)
		{
			string name = FixedString(list.stModuleParam[i].strParamName);
			if (string.IsNullOrEmpty(name))
			{
				continue;
			}
			entry.Params[ParamKey(addressId, name)] = FixedString(list.stModuleParam[i].strParamValue);
		}
	}

	/// <summary>
	/// 按调用方预置的参数名逐项回填值（原厂 GetModuleParam 语义：调用方先填名称，服务端按名回值）。
	/// 证据：<c>GatewaySdkManager.GW_GetModuleParam</c> 只预置一条 <c>strParamName</c> 就调用原生接口，
	/// 读回 <c>stModuleParam[0].strParamValue</c>；若按「全部参数」回填，调用方取到的是别的参数值。
	/// <para>
	/// <c>ConnectState</c> 由运行时按传输连接状态给出（原件由设备模块 GetParam 提供），
	/// 界面以它判定「设备已连接」后才允许发送。
	/// </para>
	/// </summary>
	private void FillParamList(SevGatewayModuleEntry entry, ref GatewaySdkDefine.PARAM_VALUE_INFO_LIST list, int addressId)
	{
		EnsureParamArray(ref list);
		int requested = list.nParamNum;
		if (requested <= 0)
		{
			return;
		}
		for (int i = 0; i < requested && i < list.stModuleParam.Length; i++)
		{
			string name = FixedString(list.stModuleParam[i].strParamName);
			if (string.IsNullOrEmpty(name))
			{
				continue;
			}
			list.stModuleParam[i].strParamValue = FixedBytes(ResolveParamValue(entry, addressId, name), 512);
		}
	}

	/// <summary>取参数值：模块已存参数优先；<c>ConnectState</c> 由传输状态计算；其余按空串回（原件未知参数不报错）。</summary>
	private string ResolveParamValue(SevGatewayModuleEntry entry, int addressId, string name)
	{
		if (string.Equals(name, "ConnectState", StringComparison.Ordinal))
		{
			return IsModuleConnected(entry) ? "true" : "false";
		}
		return TryGetParam(entry, addressId, name, out string value) ? value : string.Empty;
	}

	/// <summary>设备连接状态：有传输实例且已打开（TCP 客户端已连上、服务端已监听、UDP 已绑定）。</summary>
	private bool IsModuleConnected(SevGatewayModuleEntry entry)
	{
		return _transports.TryGetValue(entry.Id, out SevGatewayTransport transport) && transport.IsOpen;
	}

	private static string ParamKey(int addressId, string name)
	{
		return addressId + "#" + name;
	}

	private static bool ParamKeyMatches(string key, int addressId)
	{
		int sep = key.IndexOf('#');
		if (sep <= 0)
		{
			return false;
		}
		return int.TryParse(key.Substring(0, sep), out int id) && id == addressId;
	}

	#endregion

	#region 普通参数与事件

	internal int SetNormalParam(uint eventId, IntPtr paramList)
	{
		lock (_sync)
		{
			GatewaySdkDefine.PARAM_VALUE_INFO_LIST list = ReadParamList(paramList);
			if (list.stModuleParam != null)
			{
				int count = Math.Min(list.nParamNum, list.stModuleParam.Length);
				for (int i = 0; i < count; i++)
				{
					string name = FixedString(list.stModuleParam[i].strParamName);
					if (!string.IsNullOrEmpty(name))
					{
						string value = FixedString(list.stModuleParam[i].strParamValue);
						_normalParams[eventId + "#" + name] = value;
						// 原厂 CRecvEventNode::SetEventParam@0x180031910 对 "SrciptPath" 直接调
						// SetRecvEventSrciptPath@0x18002e390：编译脚本并把 getOutputParam 写回节点规则表；
						// 界面随后经 GW_GetRecvEventOutputRule 读到的就是脚本声明的输出参数。
						// 发送事件的参数设置走同一个入口（SetSendEventSrciptPath@0x1800324c0），
						// 编译后取 getInputParam 回填输入规则表（CSendEventNode::GetOutputParam@0x180032cc0）。
						if (string.Equals(name, GatewaySdkDefine.SrciptPath, StringComparison.Ordinal))
						{
							if (_recvEvents.TryGetValue((int)eventId, out SevGatewayRecvEventEntry recvEntry))
							{
								ApplyRecvScript(recvEntry, value);
							}
							else if (_sendEvents.TryGetValue((int)eventId, out SevGatewaySendEventEntry sendEntry))
							{
								ApplySendScript(sendEntry, value);
							}
						}
					}
				}
			}
			return Ok;
		}
	}

	/// <summary>
	/// 加载脚本型接收事件的脚本并回填输出规则。原厂设置脚本路径不因脚本错误返回失败：
	/// 只记日志（<c>pyModule load is error</c>），规则表保持空。此处同样只记日志并清空规则。
	/// </summary>
	private void ApplyRecvScript(SevGatewayRecvEventEntry entry, string scriptPath)
	{
		entry.ScriptPath = scriptPath;
		entry.Script?.Dispose();
		entry.Script = null;
		entry.OutputRules = null;
		string error;
		SevEventScriptModule script = SevEventScriptHost.Load(scriptPath, SevEventScriptDirection.Receive, out error);
		if (script == null)
		{
			LogHelper.objLog.Error($"[网关托管] 接收事件 {entry.Id} 脚本加载失败：{error}");
			return;
		}
		entry.Script = script;
		GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE[] rules =
			new GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE[script.Parameters.Count];
		for (int i = 0; i < rules.Length; i++)
		{
			rules[i] = new GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE
			{
				byParamName = FixedBytes(script.Parameters[i].Name, 128),
				eFieldType = script.Parameters[i].Type,
				eDataSource = GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_INVALID,
				nValueLen = 0,
				pOutputValue = new byte[512],
				byReserve = new byte[64]
			};
		}
		entry.OutputRules = rules;
	}

	/// <summary>
	/// 加载脚本型发送事件的脚本并回填输入规则。对照原厂 <c>SetSendEventSrciptPath@0x1800324c0</c>
	/// 与 <c>GetOutputParam@0x180032cc0</c>：脚本错误同样只记日志（<c>pyModule load is error</c>），规则表保持空。
	/// </summary>
	private void ApplySendScript(SevGatewaySendEventEntry entry, string scriptPath)
	{
		entry.ScriptPath = scriptPath;
		entry.Script?.Dispose();
		entry.Script = null;
		entry.InputRules = null;
		string error;
		SevEventScriptModule script = SevEventScriptHost.Load(scriptPath, SevEventScriptDirection.Send, out error);
		if (script == null)
		{
			LogHelper.objLog.Error($"[网关托管] 发送事件 {entry.Id} 脚本加载失败：{error}");
			return;
		}
		entry.Script = script;
		GatewaySdkDefine.SEND_EVENT_INPUT_RULE[] rules =
			new GatewaySdkDefine.SEND_EVENT_INPUT_RULE[script.Parameters.Count];
		for (int i = 0; i < rules.Length; i++)
		{
			rules[i] = new GatewaySdkDefine.SEND_EVENT_INPUT_RULE
			{
				strParamName = FixedBytes(script.Parameters[i].Name, 128),
				eFieldType = script.Parameters[i].Type,
				byReserve = new byte[64]
			};
		}
		entry.InputRules = rules;
	}

	internal int GetNormalParam(int eventId, IntPtr paramList)
	{
		lock (_sync)
		{
			GatewaySdkDefine.PARAM_VALUE_INFO_LIST list = ReadParamList(paramList);
			EnsureParamArray(ref list);
			// 按调用方给出的参数名逐项回值、保持顺序：原厂界面 GetAllEventParam 先填名字数组再按下标读回
			// （GatewaySdkManager.cs:1446-1495），若按字典顺序回写会让 EventName 位置拿到别的值。
			int count = Math.Min(list.nParamNum, list.stModuleParam.Length);
			for (int i = 0; i < count; i++)
			{
				string name = FixedString(list.stModuleParam[i].strParamName);
				_normalParams.TryGetValue(eventId + "#" + name, out string value);
				list.stModuleParam[i].strParamValue = FixedBytes(value, 512);
			}
			list.nParamNum = count;
			WriteParamList(paramList, list);
			return Ok;
		}
	}

	/// <summary>
	/// 按事件类型取事件号列表，对应原厂 <c>SM_GetEventId</c>。
	/// 类型取值见原厂界面：2=接收事件、3=发送事件、4=心跳
	/// （<c>EventDataItemMgr.cs:616-624</c>、<c>HeartParams.cs:543</c>）。
	/// </summary>
	internal int GetEventId(int eventType, ref GatewaySdkDefine.EVENT_ID eventIdList)
	{
		lock (_sync)
		{
			ICollection<int> ids;
			if (eventType == 2)
			{
				ids = _recvEvents.Keys;
			}
			else if (eventType == 3)
			{
				ids = _sendEvents.Keys;
			}
			else if (eventType == 4)
			{
				ids = _hearts.Keys;
			}
			else
			{
				LogHelper.objLog.Error($"[网关托管] GW_PF_GetEventId 未知事件类型 {eventType}");
				return InvalidParam;
			}
			int capacity = eventIdList.EventID == null ? 0 : eventIdList.EventID.Length;
			if (capacity == 0)
			{
				eventIdList.EventID = new int[990];
				capacity = eventIdList.EventID.Length;
			}
			int count = 0;
			foreach (int id in ids)
			{
				if (count >= capacity)
				{
					break;
				}
				eventIdList.EventID[count++] = id;
			}
			eventIdList.nParamNum = (uint)count;
			return Ok;
		}
	}

	private static bool TrySplitEventKey(string key, out int eventId, out string name)
	{
		eventId = 0;
		name = null;
		int sep = key.IndexOf('#');
		if (sep <= 0)
		{
			return false;
		}
		name = key.Substring(sep + 1);
		return int.TryParse(key.Substring(0, sep), out eventId);
	}

	internal int AddRecvEvent(string eventName, ref uint eventId)
	{
		if (eventName == null)
		{
			return InvalidParam;
		}
		lock (_sync)
		{
			int code = RequireInit("GW_PF_AddRecvEvent");
			if (code != Ok)
			{
				return code;
			}
			int id = _nextRecvEventId++;
			_recvEvents[id] = new SevGatewayRecvEventEntry { Id = id, Name = eventName };
			eventId = (uint)id;
			return Ok;
		}
	}

	internal int DeleteRecvEvent(uint eventId)
	{
		lock (_sync)
		{
			if (!_recvEvents.TryGetValue((int)eventId, out SevGatewayRecvEventEntry entry))
			{
				return InvalidParam;
			}
			_recvEvents.Remove((int)eventId);
			entry.Script?.Dispose();
			entry.Script = null;
			RemoveEventParams((int)eventId);
			return Ok;
		}
	}

	/// <summary>释放全部事件脚本（注销/装载新配置前调用，避免脚本模块跨方案残留）。</summary>
	private void DisposeEventScripts()
	{
		foreach (SevGatewayRecvEventEntry entry in _recvEvents.Values)
		{
			entry.Script?.Dispose();
			entry.Script = null;
		}
		foreach (SevGatewaySendEventEntry entry in _sendEvents.Values)
		{
			entry.Script?.Dispose();
			entry.Script = null;
		}
	}

	/// <summary>删除事件时清理共用参数表里的该事件参数，避免号复用后读到上一个事件的残留值。</summary>
	private void RemoveEventParams(int eventId)
	{
		List<string> stale = new List<string>();
		foreach (string key in _normalParams.Keys)
		{
			if (TrySplitEventKey(key, out int id, out _) && id == eventId)
			{
				stale.Add(key);
			}
		}
		foreach (string key in stale)
		{
			_normalParams.Remove(key);
		}
	}

	/// <summary>
	/// 新增心跳，对应原厂 <c>SM_AddHeart</c>。心跳号与接收/发送事件号段隔离
	/// （心跳参数同样落在 <c>GW_PF_SetNormalParam</c> 共用的参数表里）。
	/// </summary>
	internal int AddHeart(ref int heartId)
	{
		lock (_sync)
		{
			int code = RequireInit("GW_PF_AddHeart");
			if (code != Ok)
			{
				return code;
			}
			int id = _nextHeartId++;
			_hearts[id] = "Heart";
			heartId = id;
			return Ok;
		}
	}

	internal int DeleteHeart(int heartId)
	{
		lock (_sync)
		{
			if (!_hearts.Remove(heartId))
			{
				return InvalidParam;
			}
			RemoveEventParams(heartId);
			return Ok;
		}
	}

	internal int AddSendEvent(string eventName, ref uint eventId)
	{
		if (eventName == null)
		{
			return InvalidParam;
		}
		lock (_sync)
		{
			int code = RequireInit("GW_PF_AddSendEvent");
			if (code != Ok)
			{
				return code;
			}
			int id = _nextSendEventId++;
			_sendEvents[id] = new SevGatewaySendEventEntry { Id = id, Name = eventName };
			eventId = (uint)id;
			return Ok;
		}
	}

	internal int DeleteSendEvent(uint eventId)
	{
		lock (_sync)
		{
			if (!_sendEvents.TryGetValue((int)eventId, out SevGatewaySendEventEntry entry))
			{
				return InvalidParam;
			}
			_sendEvents.Remove((int)eventId);
			entry.Script?.Dispose();
			entry.Script = null;
			RemoveEventParams((int)eventId);
			return Ok;
		}
	}

	#endregion

	#region 事件规则与回调

	internal int SetRecvEventInputRule(uint eventId, Array rules, int arraySize)
	{
		return StoreRecvRules(eventId, rules, arraySize, (entry, value) => entry.InputRules = value, "GW_PF_SetRecvEventInputRule");
	}

	internal int GetRecvEventInputRule(uint eventId, IntPtr buffer, int arraySize, ref int realNum)
	{
		return ReadRecvRules(eventId, buffer, arraySize, ref realNum, entry => entry.InputRules, "GW_PF_GetRecvEventInputRule");
	}

	internal int SetRecvEventOutputRule(uint eventId, Array rules, int arraySize)
	{
		return StoreRecvRules(eventId, rules, arraySize, (entry, value) => entry.OutputRules = value, "GW_PF_SetRecvEventOutputRule");
	}

	internal int GetRecvEventOutputRule(uint eventId, IntPtr buffer, int arraySize, ref int realNum)
	{
		return ReadRecvRules(eventId, buffer, arraySize, ref realNum, entry => entry.OutputRules, "GW_PF_GetRecvEventOutputRule");
	}

	internal int SetRecvEventInputBytesParam(uint eventId, Array rules, int arraySize)
	{
		return StoreRecvRules(eventId, rules, arraySize, (entry, value) => entry.InputBytes = value, "GW_PF_SetRecvEventInputBytesParam");
	}

	internal int GetRecvEventInputBytesParam(uint eventId, IntPtr buffer, int arraySize, ref int realNum)
	{
		return ReadRecvRules(eventId, buffer, arraySize, ref realNum, entry => entry.InputBytes, "GW_PF_GetRecvEventInputBytesParam");
	}

	internal int SetSendEventInputRule(uint eventId, Array rules, int arraySize)
	{
		lock (_sync)
		{
			if (!_sendEvents.TryGetValue((int)eventId, out SevGatewaySendEventEntry entry))
			{
				LogHelper.objLog.Error($"[网关托管] GW_PF_SetSendEventInputRule 事件不存在 id={eventId}");
				return InvalidParam;
			}
			entry.InputRules = Slice(rules, arraySize);
			return Ok;
		}
	}

	internal int GetSendEventInputRule(uint eventId, IntPtr buffer, int arraySize, ref int realNum)
	{
		lock (_sync)
		{
			if (!_sendEvents.TryGetValue((int)eventId, out SevGatewaySendEventEntry entry))
			{
				LogHelper.objLog.Error($"[网关托管] GW_PF_GetSendEventInputRule 事件不存在 id={eventId}");
				return InvalidParam;
			}
			return NativeMethods.CopyArrayToBuffer(entry.InputRules, buffer, arraySize, ref realNum, 0);
		}
	}

	internal int SetSendEventOutputRule(uint eventId, Array rules, int arraySize)
	{
		lock (_sync)
		{
			if (!_sendEvents.TryGetValue((int)eventId, out SevGatewaySendEventEntry entry))
			{
				LogHelper.objLog.Error($"[网关托管] GW_PF_SetSendEventOutputRule 事件不存在 id={eventId}");
				return InvalidParam;
			}
			entry.OutputRules = Slice(rules, arraySize);
			return Ok;
		}
	}

	internal int GetSendEventOutputRule(uint eventId, IntPtr buffer, int arraySize, ref int realNum)
	{
		lock (_sync)
		{
			if (!_sendEvents.TryGetValue((int)eventId, out SevGatewaySendEventEntry entry))
			{
				LogHelper.objLog.Error($"[网关托管] GW_PF_GetSendEventOutputRule 事件不存在 id={eventId}");
				return InvalidParam;
			}
			return NativeMethods.CopyArrayToBuffer(entry.OutputRules, buffer, arraySize, ref realNum, 0);
		}
	}

	/// <summary>
	/// 发送事件写设备，对照原厂 <c>CSendEventNode::WriteSendEvent@0x180033150</c>：
	/// <list type="bullet">
	/// <item><c>HandleType=2</c> 走脚本：输入值个数/类型须与 <c>getInputParam</c> 声明一致，
	/// 交 <c>handleMessage(list)</c>（<c>CSendEventNode::HandleOutputByPython@0x180033a30</c>），
	/// 返回字节按单地址写（模块虚表 <c>+0x40</c>，地址取 <c>SelectAddressID</c>）。</item>
	/// <item><c>HandleType=1, EventType=1</c> 文本直出（<c>FUN_180034130</c>）：
	/// 入参个数须等于输入规则数（否则 <c>0xE0000018</c>），逐项类型须与声明一致（否则 <c>0xE0000018</c>）。</item>
	/// <item><c>HandleType=1, EventType=2</c> 文本组装（<c>FUN_180033580</c>）：
	/// 按输出规则逐条取「直接值」（<c>DATA_SOURCE_INPUT</c>）或「引用输入参数」（<c>DATA_SOURCE_SUB</c>），
	/// 任一条取不到都返回 <c>0xE0000018</c>。</item>
	/// </list>
	/// 后两种最后调模块虚表 <c>+0x48</c>（模块、分隔符、值数组、项数），分隔符取参数 <c>Separator</c>
	/// （证据：托管 SDK <c>GW_GetSendEventInputRule/GW_GetSendEventOutputRule</c> 都从 <c>Separator</c> 读回分隔符）。
	/// </summary>
	internal int WriteBySendEvent(uint eventId, GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE[] values, int arraySize)
	{
		lock (_sync)
		{
			if (!_sendEvents.TryGetValue((int)eventId, out SevGatewaySendEventEntry entry))
			{
				LogHelper.objLog.Error($"[网关托管] GW_PF_WriteBySendEvent 事件不存在 id={eventId}");
				return InvalidParam;
			}
			int count = values == null ? 0 : (arraySize > 0 ? Math.Min(arraySize, values.Length) : values.Length);
			int handleType = GetEventIntParam(entry.Id, "HandleType", 1);
			int eventType = GetEventIntParam(entry.Id, "EventType", 1);
			int moduleId = GetEventIntParam(entry.Id, "SelectDeviceID", -1);
			int addressId = GetEventIntParam(entry.Id, "SelectAddressID", -1);
			string separator = GetEventSeparator(entry.Id, "Separator", ";");

			if (handleType == 2)
			{
				return WriteByScript(entry, values, count, moduleId, addressId);
			}
			if (handleType != 1)
			{
				LogHelper.objLog.Error($"[网关托管] 发送事件 {entry.Name} 的 HandleType={handleType} 不在 1/2 内，拒绝执行。");
				return InvalidParam;
			}

			int buildCode;
			List<SevSendValue> sendValues;
			string error;
			if (eventType == 1)
			{
				buildCode = BuildDirectValues(entry, values, count, out sendValues, out error);
			}
			else if (eventType == 2)
			{
				buildCode = BuildAssemblyValues(entry, values, count, out sendValues, out error);
			}
			else
			{
				LogHelper.objLog.Error($"[网关托管] 发送事件 {entry.Name} 的 EventType={eventType} 不在 1/2 内，拒绝执行。");
				return InvalidParam;
			}
			if (buildCode != Ok)
			{
				LogHelper.objLog.Error($"[网关托管] 发送事件 {entry.Name} 取值失败：{error}");
				return buildCode;
			}
			return SendBatch(moduleId, addressId, separator, sendValues, "发送事件 " + entry.Name);
		}
	}

	/// <summary>文本直出（<c>FUN_180034130</c>）：个数与类型必须与输入规则一致，再按声明类型拷值。</summary>
	internal static int BuildDirectValues(SevGatewaySendEventEntry entry,
		GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE[] values, int count,
		out List<SevSendValue> result, out string error)
	{
		result = null;
		error = null;
		GatewaySdkDefine.SEND_EVENT_INPUT_RULE[] rules =
			entry.InputRules as GatewaySdkDefine.SEND_EVENT_INPUT_RULE[];
		int ruleCount = rules?.Length ?? 0;
		if (count != ruleCount)
		{
			error = $"入参 {count} 项，与输入规则 {ruleCount} 项不一致（原厂错误码 0xE0000018）";
			return ErrorValueMismatch;
		}
		List<SevSendValue> list = new List<SevSendValue>(count);
		for (int i = 0; i < count; i++)
		{
			if (rules[i].eFieldType != values[i].eFieldType)
			{
				error = $"第 {i + 1} 项类型 {(int)values[i].eFieldType} 与输入规则声明的 {(int)rules[i].eFieldType}"
					+ " 不一致（原厂错误码 0xE0000018）";
				return ErrorValueMismatch;
			}
			list.Add(SevSendValue.FromBuffer(
				FixedString(values[i].byParamName), values[i].eFieldType,
				values[i].nValueLength, values[i].byMatchValue));
		}
		result = list;
		return Ok;
	}

	/// <summary>
	/// 文本组装（<c>FUN_180033580</c>）：逐条输出规则取值。
	/// <c>DATA_SOURCE_INPUT</c> 从规则自带文本按类型解析（int/float 严格解析失败即失败）；
	/// <c>DATA_SOURCE_SUB</c> 按规则文本里的名字在入参里找同名字段并按其类型取值。
	/// 任一条失败直接 <c>0xE0000018</c>，不做部分发送。
	/// </summary>
	internal static int BuildAssemblyValues(SevGatewaySendEventEntry entry,
		GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE[] values, int count,
		out List<SevSendValue> result, out string error)
	{
		result = null;
		error = null;
		GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE[] rules =
			entry.OutputRules as GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE[];
		if (rules == null || rules.Length == 0)
		{
			error = "发送事件未设置输出规则";
			return InvalidParam;
		}
		List<SevSendValue> list = new List<SevSendValue>(rules.Length);
		for (int i = 0; i < rules.Length; i++)
		{
			GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE rule = rules[i];
			string ruleName = FixedString(rule.byParamName);
			string literal = FixedString(rule.pOutputValue);
			if (rule.eDataSource == GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_INPUT)
			{
				SevSendValue constant = BuildConstantValue(ruleName, rule, out error);
				if (constant == null)
				{
					return ErrorValueMismatch;
				}
				list.Add(constant);
				continue;
			}
			if (rule.eDataSource == GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB)
			{
				int index = FindInputValue(values, count, literal);
				if (index < 0)
				{
					error = $"输出规则 [{ruleName}] 引用的输入参数 [{literal}] 不在本次入参里（原厂错误码 0xE0000018）";
					return ErrorValueMismatch;
				}
				// 原厂按输出规则声明的类型从该入参项取值，不再校验入参自身类型。
				list.Add(SevSendValue.FromBuffer(ruleName, rule.eFieldType,
					values[index].nValueLength, values[index].byMatchValue));
				continue;
			}
			error = $"输出规则 [{ruleName}] 的数据源 {(int)rule.eDataSource} 无效（原厂错误码 0xE0000018）";
			return ErrorValueMismatch;
		}
		result = list;
		return Ok;
	}

	/// <summary>组装模式的直接值：原厂从规则 <c>+0x8c</c> 按类型解析（int/float 严格解析失败即失败）。</summary>
	private static SevSendValue BuildConstantValue(string ruleName,
		GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE rule, out string error)
	{
		error = null;
		byte[] source = rule.pOutputValue ?? Array.Empty<byte>();
		switch (rule.eFieldType)
		{
			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT:
				if (!int.TryParse(FixedString(source), NumberStyles.Integer, CultureInfo.InvariantCulture, out int intValue))
				{
					error = $"输出规则 [{ruleName}] 的值不是整数（原厂错误码 0xE0000018）";
					return null;
				}
				return new SevSendValue
				{
					Name = ruleName,
					Type = rule.eFieldType,
					Length = 4,
					Value = BitConverter.GetBytes(intValue)
				};

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT:
				if (!float.TryParse(FixedString(source), NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue))
				{
					error = $"输出规则 [{ruleName}] 的值不是浮点数（原厂错误码 0xE0000018）";
					return null;
				}
				return new SevSendValue
				{
					Name = ruleName,
					Type = rule.eFieldType,
					Length = 4,
					Value = BitConverter.GetBytes(floatValue)
				};

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING:
				int textLength = SevSendValue.TextLength(source);
				byte[] text = new byte[textLength];
				Array.Copy(source, text, textLength);
				return new SevSendValue
				{
					Name = ruleName,
					Type = rule.eFieldType,
					Length = textLength,
					Value = text
				};

			case GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE:
				// 原厂按规则声明的长度（+0x88）从内联值区拷贝；界面未给长度时即 0 字节。
				int byteCount = Math.Min(Math.Max(rule.nValueLength, 0), source.Length);
				byte[] raw = new byte[byteCount];
				Array.Copy(source, raw, byteCount);
				return new SevSendValue
				{
					Name = ruleName,
					Type = rule.eFieldType,
					Length = byteCount,
					Value = raw
				};

			default:
				error = $"输出规则 [{ruleName}] 的类型 {(int)rule.eFieldType} 不在 1/2/3/4 内（原厂错误码 0xE0000018）";
				return null;
		}
	}

	/// <summary>按名字在入参里找输入值（原厂比较规则文本与入参名字，取第一个匹配）。</summary>
	private static int FindInputValue(GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE[] values, int count, string name)
	{
		if (values == null || string.IsNullOrEmpty(name))
		{
			return -1;
		}
		for (int i = 0; i < count; i++)
		{
			if (string.Equals(FixedString(values[i].byParamName), name, StringComparison.Ordinal))
			{
				return i;
			}
		}
		return -1;
	}

	/// <summary>脚本型发送（<c>CSendEventNode::HandleOutputByPython@0x180033a30</c>）：脚本返回字节后按单地址写。</summary>
	private int WriteByScript(SevGatewaySendEventEntry entry,
		GatewaySdkDefine.SEND_EVENT_VALUE_SINGLE[] values, int count, int moduleId, int addressId)
	{
		if (entry.Script == null)
		{
			LogHelper.objLog.Error($"[网关托管] 发送事件 {entry.Name} 为脚本型但脚本未加载（原厂节点 +0x3d0/+0x3e0 为空）。");
			return InvalidParam;
		}
		IReadOnlyList<SevEventScriptParam> declared = entry.Script.Parameters;
		if (count != declared.Count)
		{
			LogHelper.objLog.Error($"[网关托管] 发送事件 {entry.Name} 入参 {count} 项，"
				+ $"与 getInputParam 声明的 {declared.Count} 项不一致（原厂错误码 0xE0000018）。");
			return ErrorValueMismatch;
		}
		List<SevSendValue> scriptValues = new List<SevSendValue>(count);
		for (int i = 0; i < count; i++)
		{
			if (values[i].eFieldType != declared[i].Type)
			{
				LogHelper.objLog.Error($"[网关托管] 发送事件 {entry.Name} 第 {i + 1} 项类型 "
					+ $"{(int)values[i].eFieldType} 与 getInputParam 声明的 {(int)declared[i].Type}"
					+ " 不一致（原厂错误码 0xE0000018）。");
				return ErrorValueMismatch;
			}
			scriptValues.Add(SevSendValue.FromBuffer(declared[i].Name,
				values[i].eFieldType, values[i].nValueLength, values[i].byMatchValue));
		}
		if (!entry.Script.TryExecuteSend(scriptValues, out byte[] payload, out string reason))
		{
			LogHelper.objLog.Error($"[网关托管] 发送事件 {entry.Name} 脚本执行失败：{reason}");
			return string.IsNullOrEmpty(reason) ? InvalidParam : ErrorValueMismatch;
		}
		return WriteBytesBuffer((uint)moduleId, addressId, payload);
	}

	/// <summary>把一组值交设备驱动批量写（原厂模块虚表 +0x48）。</summary>
	private int SendBatch(int moduleId, int addressId, string separator,
		IReadOnlyList<SevSendValue> values, string operation)
	{
		if (moduleId < 0)
		{
			LogHelper.objLog.Error($"[网关托管] {operation} 未绑定发送设备（SelectDeviceID={moduleId}）。");
			return InvalidParam;
		}
		if (!TryGetModule((uint)moduleId, operation, out SevGatewayModuleEntry entry))
		{
			return InvalidParam;
		}
		SevGatewayTransport transport;
		try
		{
			transport = GetTransport(entry, operation);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关托管] {operation} 取设备 {entry.Name} 传输失败：{ex.Message}");
			return InvalidParam;
		}
		int code = SevGatewayDeviceDriver.Create(entry).SendValues(entry, transport, values, separator, addressId);
		if (code != Ok)
		{
			LogHelper.objLog.Error($"[网关托管] {operation} 写设备失败（设备={entry.Name} 地址={addressId} 项数={values?.Count ?? 0}）：0x{code:X8}");
		}
		return code;
	}

	private int StoreRecvRules(uint eventId, Array rules, int arraySize,
		Action<SevGatewayRecvEventEntry, Array> assign, string operation)
	{
		lock (_sync)
		{
			if (!_recvEvents.TryGetValue((int)eventId, out SevGatewayRecvEventEntry entry))
			{
				LogHelper.objLog.Error($"[网关托管] {operation} 事件不存在 id={eventId}");
				return InvalidParam;
			}
			assign(entry, Slice(rules, arraySize));
			return Ok;
		}
	}

	private int ReadRecvRules(uint eventId, IntPtr buffer, int arraySize, ref int realNum,
		Func<SevGatewayRecvEventEntry, Array> read, string operation)
	{
		lock (_sync)
		{
			if (!_recvEvents.TryGetValue((int)eventId, out SevGatewayRecvEventEntry entry))
			{
				LogHelper.objLog.Error($"[网关托管] {operation} 事件不存在 id={eventId}");
				return InvalidParam;
			}
			return NativeMethods.CopyArrayToBuffer(read(entry), buffer, arraySize, ref realNum, 0);
		}
	}

	/// <summary>按调用方声明条数截断并复制，避免把宿主数组引用直接暴露给运行期。</summary>
	private static Array Slice(Array source, int arraySize)
	{
		if (source == null)
		{
			return null;
		}
		int count = arraySize > 0 ? Math.Min(arraySize, source.Length) : source.Length;
		Array copy = Array.CreateInstance(source.GetType().GetElementType(), count);
		Array.Copy(source, copy, count);
		return copy;
	}

	internal int SetResultCallback(delegateResultCallBack callback, IntPtr userData)
	{
		lock (_sync)
		{
			_resultCallback = callback;
			_resultUserData = userData;
			LogHelper.objLog.Info("[网关托管] 结果回调已登记（执行结果回传属 T4，尚未触发）");
			return Ok;
		}
	}

	internal int SetEventCallback(delegateEventCallBack callback, IntPtr userData)
	{
		_eventCallback = callback;
		_eventUserData = userData;
		LogHelper.objLog.Info("[网关托管] 连接事件回调已登记（连接状态事件属 T4，尚未触发）");
		return Ok;
	}

	internal int SetRecvEventCallback(delegateRecvEventCallBack callback, IntPtr userData)
	{
		_recvEventCallback = callback;
		_recvEventUserData = userData;
		LogHelper.objLog.Info("[网关托管] 接收事件回调已登记");
		return Ok;
	}

	#endregion

	#region 数据面

	private readonly Dictionary<int, SevGatewayTransport> _transports = new Dictionary<int, SevGatewayTransport>();

	internal int WriteString(uint moduleId, int addressId, string text)
	{
		if (text == null)
		{
			LogHelper.objLog.Error("[网关托管] GW_PF_WriteString 内容为 NULL");
			return InvalidParam;
		}
		return WritePayload(moduleId, addressId, Encoding.UTF8.GetBytes(text), "GW_PF_WriteString");
	}

	internal int WriteInt(uint moduleId, uint addressId, int intCount, string content)
	{
		// 原件 GW_PF_WriteInt → FUN_1800385a0：把 模块/地址/个数/数值文本 组包后按命令码 2007
		// （0x7d7）发给网关服务端，由服务端按设备模块编码成设备报文（证据：
		// GW_PF_WriteInt@0x18003ce0 → FUN_1800385a0 → FUN_180018cd0 → FUN_180032b90(...,0x7d7,...)）。
		// 托管实现下没有独立服务端，数值文本即设备要接收的内容，与 WriteString 同一条发送链；
		// intCount 与文本内数值个数的校验属设备协议层（#31），此处不做静默截断或补值。
		return WriteNumeric(moduleId, addressId, intCount, content, "GW_PF_WriteInt");
	}

	internal int WriteFloat(uint moduleId, uint addressId, int floatCount, string content)
	{
		// 原厂 GW_PF_WriteFloat → FUN_1800387f0，命令码 2008（0x7d8，mov@0x18003896a），
		// 与 WriteInt 的 2007 是两个独立组包函数；服务端按设备模块类型做编码。
		return WriteNumeric(moduleId, addressId, floatCount, content, "GW_PF_WriteFloat");
	}

	private int WriteNumeric(uint moduleId, uint addressId, int count, string content, string operation)
	{
		if (content == null)
		{
			LogHelper.objLog.Error($"[网关托管] {operation} 内容为 NULL");
			return InvalidParam;
		}
		return WritePayload(moduleId, (int)addressId, Encoding.UTF8.GetBytes(content), operation);
	}

	internal int WriteBytes(uint moduleId, int addressId, uint dataLength, IntPtr data)
	{
		if (data == IntPtr.Zero || dataLength == 0)
		{
			LogHelper.objLog.Error("[网关托管] GW_PF_WriteBytes 缓冲区为空");
			return InvalidParam;
		}
		byte[] payload = new byte[dataLength];
		global::System.Runtime.InteropServices.Marshal.Copy(data, payload, 0, (int)dataLength);
		return WritePayload(moduleId, addressId, payload, "GW_PF_WriteBytes");
	}

	/// <summary>托管侧字节写入口（供模块 11000 通信键与脚本发送事件使用，等价 <see cref="WriteBytes"/> 但直接收托管缓冲）。</summary>
	internal int WriteBytesBuffer(uint moduleId, int addressId, byte[] payload)
	{
		if (payload == null || payload.Length == 0)
		{
			LogHelper.objLog.Error("[网关托管] WriteBytesBuffer 缓冲区为空");
			return InvalidParam;
		}
		return WritePayload(moduleId, addressId, payload, "GW_PF_WriteBytes");
	}

	/// <summary>
	/// 模块 11000 通信写键的进程内消费：<c>WriteString-/WriteInt-/WriteFloat-/WriteBytes-{dev}#{addr}</c>。
	/// 键格式证据：<c>iMVS-6000PlatformSDK.dll</c> <c>CClientManager::PF_SetBinaryData</c> 拼
	/// <c>WriteXxx-%d#%d</c>、硬编码模块 11000，键原样作为二进制参数名下发，无额外序列化
	/// （验收文档第 105 节）。模块 11000 与引擎同进程时该键直接落到本运行时，不需要任何中间通道。
	/// </summary>
	internal int WriteCommKey(string key, byte[] value)
	{
		if (!SevCommParamKey.TryParseWriteKey(key, out string operation, out uint moduleId, out int addressId))
		{
			LogHelper.objLog.Error($"[网关托管] 通信写键格式非法：{key}（应为 WriteXxx-设备#地址）");
			return InvalidParam;
		}
		byte[] payload = value ?? Array.Empty<byte>();
		try
		{
			switch (operation)
			{
				case "WriteString":
					return WriteString(moduleId, addressId, Encoding.UTF8.GetString(payload));

				case "WriteBytes":
					return WriteBytesBuffer(moduleId, addressId, payload);

				case "WriteInt":
					return WriteInt(moduleId, unchecked((uint)addressId), payload.Length / 4,
						SevCommParamKey.FormatInts(payload));

				case "WriteFloat":
					return WriteFloat(moduleId, unchecked((uint)addressId), payload.Length / 4,
						SevCommParamKey.FormatFloats(payload));

				default:
					return InvalidParam;
			}
		}
		catch (Exception ex)
		{
			// 缺传输参数、传输类型未迁移等属配置/未实现：返回失败码，绝不把异常抛给平台命令线程。
			LogHelper.objLog.Error($"[网关托管] 通信写键 {key} 处理失败：{ex.Message}");
			return InvalidParam;
		}
	}

	/// <summary>
	/// 模块 11000 通信读键的进程内消费：<c>ReadData-{dev}#{addr}</c>（地址缺省为设备级 -1）。
	/// 键格式证据：原厂内核 <c>ReadData-%d#%d</c>（<c>ReadDatasModule.dll</c> 字符串表
	/// <c>ReadData-%d#</c>/<c>ReadData-%d</c>），平台取数入口
	/// <c>GetBinaryDataForDataqueue(ID, nDataSize, "ReadData-设备#地址")</c>。
	/// <paramref name="maxBytes"/> 不为正时按默认缓冲 1024 字节读；失败时 <paramref name="data"/> 为 null。
	/// </summary>
	internal int ReadCommKey(string key, int maxBytes, out byte[] data)
	{
		data = null;
		if (!SevCommParamKey.TryParseReadKey(key, out uint moduleId, out int addressId))
		{
			LogHelper.objLog.Error($"[网关托管] 通信读键格式非法：{key}（应为 ReadData-设备#地址）");
			return InvalidParam;
		}
		int size = maxBytes > 0 ? maxBytes : SevCommParamKey.DefaultReadSize;
		try
		{
			return ReadDataBytes(moduleId, addressId, size, out data);
		}
		catch (Exception ex)
		{
			// 缺传输参数、传输类型未迁移等属配置/未实现：返回失败码而非抛给平台命令线程。
			LogHelper.objLog.Error($"[网关托管] 通信读键 {key} 处理失败：{ex.Message}");
			data = null;
			return InvalidParam;
		}
	}

	internal int ReadData(uint moduleId, uint addressId, uint dataSize, ref int dataLength, IntPtr data)
	{
		int code = ReadDataBytes(moduleId, unchecked((int)addressId), (int)Math.Min(dataSize, int.MaxValue), out byte[] payload);
		if (code != Ok)
		{
			dataLength = 0;
			return code;
		}
		if (payload.Length > 0 && data != IntPtr.Zero)
		{
			global::System.Runtime.InteropServices.Marshal.Copy(payload, 0, data, payload.Length);
		}
		dataLength = payload.Length;
		return Ok;
	}

	/// <summary>
	/// 托管侧按地址读设备（<see cref="ReadData"/> 与 <see cref="ReadCommKey"/> 共用）。
	/// 返回 0 表示成功；<paramref name="payload"/> 为设备字节（失败时为 null，绝不以空数组冒充成功）。
	/// </summary>
	internal int ReadDataBytes(uint moduleId, int addressId, int maxBytes, out byte[] payload)
	{
		payload = null;
		lock (_sync)
		{
			if (!TryGetModule(moduleId, "GW_PF_ReadData", out SevGatewayModuleEntry entry))
			{
				return InvalidParam;
			}
			SevGatewayTransport transport = GetTransport(entry, "GW_PF_ReadData");
			// 按设备类型分派：Modbus 等协议设备是「按地址发请求-等响应」；TCP/UDP/串口透传设备取接收队列。
			// 依据 CommunicationDevice.DataSynCmdExecute → GW_ReadData(moduleId, addressId, 2*元素数)。
			SevGatewayDeviceDriver driver = SevGatewayDeviceDriver.Create(entry);
			int size = Math.Max(0, Math.Min(maxBytes, MaxReadDataBytes));
			// 本次问答绑定该地址：接收事件按 模块/地址 匹配（原厂数据头带 moduleId/addressId）。
			transport.CurrentAddressId = addressId;
			int code = driver.Read(entry, transport, addressId, size, out payload);
			if (code != Ok)
			{
				payload = null;
				return code;
			}
			if (payload == null)
			{
				payload = Array.Empty<byte>();
			}
			else if (payload.Length > size)
			{
				Array.Resize(ref payload, size);
			}
			return Ok;
		}
	}

	/// <summary>单次读设备缓冲上限（1 MiB）：调用方给的 Size 超出该上限时按此截断。</summary>
	private const int MaxReadDataBytes = 1024 * 1024;

	/// <summary>
	/// 浏览 OPC UA 节点的子节点（新增能力，非原厂对标）。
	/// 每项格式 <c>nodeId\tbrowseName\tnodeClass</c>，供界面构建地址空间树。
	/// 取传输在锁内、网络浏览在锁外：<c>ReadData</c> 全程持锁，此处避免长耗时操作冻结其它网关 API。
	/// </summary>
	internal int BrowseAddressNodes(uint moduleId, string nodeIdText, out string[] items, out string error)
	{
		items = null;
		error = null;
		SevGatewayTransport transport;
		lock (_sync)
		{
			if (!TryGetModule(moduleId, "GW_PF_BrowseNodes", out SevGatewayModuleEntry entry))
			{
				error = $"模块 {moduleId} 不存在";
				return InvalidParam;
			}
			transport = GetTransport(entry, "GW_PF_BrowseNodes");
			if (!(transport is SevOpcUaTransport))
			{
				error = $"模块 {entry.Name} 不是 OPC UA 会话，不支持浏览";
				return InvalidParam;
			}
		}
		items = ((SevOpcUaTransport)transport).BrowseChildren(nodeIdText, out error);
		return items == null ? InvalidParam : Ok;
	}

	/// <summary>
	/// 读 OPC UA 节点元数据（数据类型/是否数组/访问级别/显示名/描述），
	/// 供调试列表的类型与权限列、以及新建地址时自动填 ValueType。
	/// 取传输在锁内、网络读在锁外。
	/// </summary>
	internal int ReadOpcUaNodeInfo(uint moduleId, string nodeIdText,
		out int valueType, out int arrayLength, out string accessLevel,
		out string displayName, out string description, out string error)
	{
		valueType = 0;
		arrayLength = 1;
		accessLevel = string.Empty;
		displayName = string.Empty;
		description = string.Empty;
		error = null;
		SevGatewayTransport transport;
		lock (_sync)
		{
			if (!TryGetModule(moduleId, "GW_PF_ReadNodeInfo", out SevGatewayModuleEntry entry))
			{
				error = $"模块 {moduleId} 不存在";
				return InvalidParam;
			}
			transport = GetTransport(entry, "GW_PF_ReadNodeInfo");
			if (!(transport is SevOpcUaTransport))
			{
				error = $"模块 {entry.Name} 不是 OPC UA 会话，不支持读节点元数据";
				return InvalidParam;
			}
		}
		int code = ((SevOpcUaTransport)transport).ReadNodeInfo(nodeIdText,
			out valueType, out arrayLength, out accessLevel, out displayName, out description, out error);
		return code == 0 ? Ok : InvalidParam;
	}

	/// <summary>
	/// 按 NodeId 直接写值（调试用）：不经过地址记录，因此不需要 addressId。
	/// 生产写入仍走 <c>WritePayload</c>（地址 → NodeId 映射）。
	/// </summary>
	internal int WriteOpcUaNodeByNodeId(uint moduleId, string nodeIdText, string text,
		int valueType, int arrayLength, out string error)
	{
		error = null;
		SevGatewayTransport transport;
		lock (_sync)
		{
			if (!TryGetModule(moduleId, "GW_PF_WriteNodeByNodeId", out SevGatewayModuleEntry entry))
			{
				error = $"模块 {moduleId} 不存在";
				return InvalidParam;
			}
			transport = GetTransport(entry, "GW_PF_WriteNodeByNodeId");
			if (!(transport is SevOpcUaTransport))
			{
				error = $"模块 {entry.Name} 不是 OPC UA 会话";
				return InvalidParam;
			}
		}
		int code = ((SevOpcUaTransport)transport).WriteNode(nodeIdText, text, valueType, arrayLength, out error);
		return code == 0 ? Ok : InvalidParam;
	}

	/// <summary>
	/// 按 NodeId 直接读值（调试用，不经地址记录），返回格式化后的可读文本。
	/// 数组用逗号分隔；Bad 状态码按失败返回，不返回 0 冒充有效值。
	/// </summary>
	internal int ReadOpcUaNodeByNodeId(uint moduleId, string nodeIdText, out string text, out string error)
	{
		text = null;
		error = null;
		SevGatewayTransport transport;
		int timeout;
		lock (_sync)
		{
			if (!TryGetModule(moduleId, "GW_PF_ReadNodeByNodeId", out SevGatewayModuleEntry entry))
			{
				error = $"模块 {moduleId} 不存在";
				return InvalidParam;
			}
			transport = GetTransport(entry, "GW_PF_ReadNodeByNodeId");
			if (!(transport is SevOpcUaTransport))
			{
				error = $"模块 {entry.Name} 不是 OPC UA 会话";
				return InvalidParam;
			}
			timeout = ((SevOpcUaTransport)transport).RequestTimeoutMs;
		}
		try
		{
			Opc.Ua.DataValue value = ((SevOpcUaTransport)transport).ReadNode(nodeIdText, timeout);
			if (value == null || Opc.Ua.StatusCode.IsBad(value.StatusCode))
			{
				error = $"节点 {nodeIdText} 质量码 {value?.StatusCode}";
				return InvalidParam;
			}
			text = FormatOpcUaDataValue(value.Value);
			return Ok;
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return InvalidParam;
		}
	}

	private static string FormatOpcUaDataValue(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		if (value is Array array)
		{
			List<string> parts = new List<string>(array.Length);
			foreach (object item in array)
			{
				parts.Add(item?.ToString() ?? string.Empty);
			}
			return string.Join(", ", parts);
		}
		return value.ToString();
	}

	private int WritePayload(uint moduleId, int addressId, byte[] payload, string operation)
	{
		lock (_sync)
		{
			if (!TryGetModule(moduleId, operation, out SevGatewayModuleEntry entry))
			{
				return InvalidParam;
			}
			SevGatewayTransport transport = GetTransport(entry, operation);
			if (transport is SevOpcUaTransport opcUa)
			{
				// OPC UA 没有裸字节语义：界面输入的 int/float/string 文本按地址声明的
				// ValueType/ArrayLength 转成 UA 值写入节点，Bool/Double/数组都能写。
				if (!TryGetParam(entry, addressId, "NodeId", out string nodeId) || string.IsNullOrEmpty(nodeId))
				{
					LogHelper.objLog.Error($"[网关托管] {operation} 地址 {addressId} 未配置 NodeId，无法写入。");
					return InvalidParam;
				}
				int valueType = Convert.ToInt32(GetAddressParam(entry, addressId, "ValueType", "4"));
				int arrayLength = Math.Max(1, Convert.ToInt32(GetAddressParam(entry, addressId, "ArrayLength", "1")));
				string text = Encoding.UTF8.GetString(payload);
				int writeCode = opcUa.WriteNode(nodeId, text, valueType, arrayLength, out string error);
				if (writeCode != 0)
				{
					LogHelper.objLog.Error($"[网关托管] {operation} 写节点失败 id={moduleId} 地址={addressId} 节点={nodeId}: {error}");
					return InvalidParam;
				}
				LogHelper.objLog.Info($"[网关托管] {operation} 写节点成功 id={moduleId} 地址={addressId} 节点={nodeId} 值={text}");
				return Ok;
			}
			// 协议族按设备族组帧（原厂模块虚表 +0x40 / mode 4），透传族保持原样直接发。
			// 依据：脚本发送事件 HandleOutputByPython@0x180033a30 在原件调模块 +0x40（模块、返回字节、长度、地址）；
			// 托管 GW_PF_WriteBytes 的入参同为「缓冲/长度/地址」，按同一接缝处理。
			if (ProtocolDeviceNames.Contains(entry.Name ?? string.Empty))
			{
				return WriteProtocolSingle(entry, transport, addressId, payload, operation);
			}
			byte[] send = ApplyEndCode(entry, addressId, payload);
			try
			{
				transport.Send(send);
				return Ok;
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error($"[网关托管] {operation} 发送失败 id={moduleId}: {ex.Message}");
				return InvalidParam;
			}
		}
	}

	/// <summary>
	/// 协议设备的单地址写（原厂虚表 <c>+0x40</c> / <c>CMitsuModule::WriteBytes@0x180013020</c>）。
	///
	/// 已证实：<c>WriteBytes(this, buffer, length, addressId)</c> → <c>CAddressNode::Write(mode=4, buffer, length)</c>，
	/// mode 4 把项数强制为 1、用 <c>Py_BuildValue("y#", buffer, length)</c> 生成 <b>一个 bytes 值</b>，
	/// 再走与 <c>+0x48</c> 相同的 <c>WriteArrayAssembly</c>；即「整段缓冲 = 一个字节值」，各协议族驱动用
	/// <see cref="SevGatewayDeviceDriver.WriteSingle"/> 复用已有批量写组帧。
	///
	/// 未取证：<c>CAddressNode::Write</c> 另有 mode 1/2/3（整数/浮点/字符串）分支，入参分别是整数数组、
	/// 浮点数组、字符串指针；本入口只拿到 UTF-8 文本，无法还原这些入参形态，故 <c>WriteString/Int/Float</c>
	/// 对协议设备显式拒绝，不把文本直发当成功。
	/// </summary>
	private int WriteProtocolSingle(SevGatewayModuleEntry entry, SevGatewayTransport transport, int addressId,
		byte[] payload, string operation)
	{
		if (!string.Equals(operation, "GW_PF_WriteBytes", StringComparison.Ordinal))
		{
			LogHelper.objLog.Error(
				$"[网关托管] {operation} 写协议设备 {entry.Name} 的文本/数值模式"
				+ $"（CAddressNode::Write 的 mode 1/2/3）尚未取证：本入口只有文本字节，无法还原整数/浮点数组，拒绝写入（地址={addressId}）。");
			return InvalidParam;
		}
		if (payload == null || payload.Length == 0)
		{
			LogHelper.objLog.Error($"[网关托管] GW_PF_WriteBytes 写协议设备 {entry.Name} 的缓冲为空，原厂返回 0xE0000001。");
			return InvalidParam;
		}

		SevSendValue value = new SevSendValue
		{
			Name = "bytes",
			Type = GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE,
			Length = payload.Length,
			Value = payload
		};
		int code = SevGatewayDeviceDriver.Create(entry).WriteSingle(entry, transport, value, addressId);
		if (code == Ok)
		{
			LogHelper.objLog.Info($"[网关托管] {operation} 单地址写成功 设备={entry.Name} 地址={addressId} 字节数={payload.Length}");
		}
		else
		{
			LogHelper.objLog.Error(
				$"[网关托管] {operation} 单地址写失败 设备={entry.Name} 地址={addressId} 字节数={payload.Length} 错误码=0x{code:X8}");
		}
		return code;
	}

	/// <summary>读地址参数（键 <c>{addressId}#{name}</c>），未配置返回 <paramref name="fallback"/>。</summary>
	private static string GetAddressParam(SevGatewayModuleEntry entry, int addressId, string name, string fallback)
	{
		return entry.Params.TryGetValue(addressId + "#" + name, out string value) && !string.IsNullOrEmpty(value)
			? value.Trim()
			: fallback;
	}

	/// <summary>
	/// 结束码：原件模块声明 <c>EndCodeEnable</c>（布尔，默认 false）与 <c>EndCode</c>（EndChar，最长 32，默认空），
	/// 证据 <c>GateWay/Module/TcpClientModule/TcpClientModuleAlgorithmTab.xml:49-80</c>。
	/// 开启时在每次发送内容尾部追加该字符串的 UTF-8 字节。
	/// </summary>
	internal static byte[] ApplyEndCode(SevGatewayModuleEntry entry, int addressId, byte[] payload)
	{
		if (!TryGetParam(entry, addressId, "EndCodeEnable", out string enable)
			|| !bool.TryParse(enable, out bool enabled)
			|| !enabled)
		{
			return payload;
		}
		if (!TryGetParam(entry, addressId, "EndCode", out string endCode) || string.IsNullOrEmpty(endCode))
		{
			return payload;
		}
		byte[] suffix = Encoding.UTF8.GetBytes(endCode);
		byte[] result = new byte[payload.Length + suffix.Length];
		Array.Copy(payload, result, payload.Length);
		Array.Copy(suffix, 0, result, payload.Length, suffix.Length);
		return result;
	}

	/// <summary>
	/// 按模块名取传输实现。模块目录名即模块名（<c>GateWay/Module/&lt;模块&gt;</c>），
	/// 参数名来自各模块 <c>AlgorithmTab.xml</c>（HostIP/HostPort、TargetIP/TargetPort）。
	/// </summary>
	/// <summary>
	/// 结果回调：原件设备模块收到数据后回调 <c>Instance_DeviceResultCallBack</c>，
	/// 载荷是模块号、地址号（设备级数据为 0）与原始字节（证据：<c>GatewaySdkManager.cs:222-231</c>）。
	/// 界面「接收数据」列表即由此推送。
	/// </summary>
	private void FireResultCallback(int moduleId, int addressId, byte[] data, int length)
	{
		delegateResultCallBack callback = _resultCallback;
		if (callback == null || data == null || length <= 0)
		{
			return;
		}
		IntPtr buffer = global::System.Runtime.InteropServices.Marshal.AllocHGlobal(length);
		try
		{
			global::System.Runtime.InteropServices.Marshal.Copy(data, 0, buffer, length);
			callback(moduleId, addressId, buffer, length, _resultUserData);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关托管] 结果回调异常 id={moduleId}: {ex.Message}");
		}
		finally
		{
			global::System.Runtime.InteropServices.Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>
	/// 接收事件匹配：对应原厂 <c>CRecvEventMgr::DoRecvDataWork@0x18002a850</c> 的
	/// 「收到数据 → 按 模块/地址 绑定找事件 → 匹配 → 上报」链路。
	/// 事件参数来自 <c>GW_SetRecvInfo</c> 写入的事件参数表，规则来自
	/// <c>GW_SetRecvEventInputRule/OutputRule/InputBytesParam</c>。
	/// internal：由传输层接收回调调用，测试用它验证「收数据 → 脚本执行 → 回调上报」整链。
	/// </summary>
	internal void FireRecvEvents(int moduleId, int addressId, byte[] data, int length)
	{
		if (_recvEventCallback == null || data == null || length <= 0)
		{
			return;
		}
		List<KeyValuePair<SevGatewayRecvEventEntry, SevRecvEventProcessor.Context>> candidates =
			new List<KeyValuePair<SevGatewayRecvEventEntry, SevRecvEventProcessor.Context>>();
		lock (_sync)
		{
			foreach (SevGatewayRecvEventEntry entry in _recvEvents.Values)
			{
				SevRecvEventProcessor.Context context = BuildRecvContext(entry);
				// 原厂先按 模块/地址 精确匹配（收到数据头的 moduleId 与 addressId）。
				if (context.ModuleId != moduleId || context.AddressId != addressId)
				{
					continue;
				}
				candidates.Add(new KeyValuePair<SevGatewayRecvEventEntry, SevRecvEventProcessor.Context>(entry, context));
			}
		}
		foreach (KeyValuePair<SevGatewayRecvEventEntry, SevRecvEventProcessor.Context> pair in candidates)
		{
			SevGatewayRecvEventEntry entry = pair.Key;
			SevRecvEventProcessor.Context context = pair.Value;
			if (!SevRecvEventProcessor.TryProcess(context, entry.InputRules, entry.OutputRules, entry.InputBytes,
				data, length, out GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results, out string reason))
			{
				WarnRecvEventOnce(context, reason);
				continue;
			}
			if (context.ReplyDevice)
			{
				// 原厂 DoRecvDataWork 的回复分支：FUN_18002c850 把接收结果转成发送值后，
				// 调模块虚表 +0x48（模块、ReplySeparator、值数组、项数）写回同一设备。
				int replyCode = ReplyToDevice(context, results);
				if (replyCode != Ok)
				{
					WarnRecvEventOnce(context,
						$"事件开启设备回发（ReplyDevice=1），写设备返回 0x{replyCode:X8}（原厂 FUN_18002c850 后调模块虚表 +0x48）");
				}
			}
			FireRecvEventDataCallback(context.EventId, results);
		}
	}

	private SevRecvEventProcessor.Context BuildRecvContext(SevGatewayRecvEventEntry entry)
	{
		SevRecvEventProcessor.Context context = new SevRecvEventProcessor.Context
		{
			EventId = entry.Id,
			EventName = entry.Name
		};
		context.EventType = GetEventIntParam(entry.Id, "EventType", 1);
		context.HandleType = GetEventIntParam(entry.Id, "HandleType", 1);
		context.CompareSize = GetEventIntParam(entry.Id, "CompareSize", 0);
		context.ModuleId = GetEventIntParam(entry.Id, "SelectDeviceID", -1);
		context.AddressId = GetEventIntParam(entry.Id, "SelectAddressID", -1);
		context.ReplyDevice = GetEventIntParam(entry.Id, "ReplyDevice", 0) == 1;
		context.AsciiToHex = GetEventIntParam(entry.Id, "AsciiToHex", 0) == 1;
		context.LogicOr = GetEventIntParam(entry.Id, "Logic", 0) == 1;
		context.Separator = GetEventSeparator(entry.Id, "AnalysisSeparator", ";");
		context.ReplySeparator = GetEventSeparator(entry.Id, "ReplySeparator", ";");
		// 脚本型接收事件（HandleType=2）：脚本在设置 SrciptPath 时已编译并解析输出参数。
		context.ScriptPath = GetEventStringParam(entry.Id, GatewaySdkDefine.SrciptPath, null);
		context.Script = entry.Script;
		// 沿比较（上穿/下穿/变化）需要跨帧历史，随事件条目持有（原厂存在每条规则的常驻缓冲里）。
		context.EdgeHistory = entry.EdgeHistory;
		context.RawHistory = entry.RawHistory;
		return context;
	}

	private int GetEventIntParam(int eventId, string name, int fallback)
	{
		return _normalParams.TryGetValue(eventId + "#" + name, out string text)
			&& int.TryParse(text, out int value)
			? value
			: fallback;
	}

	private string GetEventStringParam(int eventId, string name, string fallback)
	{
		return _normalParams.TryGetValue(eventId + "#" + name, out string value)
			&& !string.IsNullOrEmpty(value)
			? value
			: fallback;
	}

	/// <summary>
	/// 分隔符读取：区分「参数从未设置」（返回 <paramref name="fallback"/>）与「参数被用户清空」
	/// （原厂 <c>SendEventDataItem.cs:75</c> 会把空分隔符原样写入，组装时就是空串，不能回退成 ";"）。
	/// </summary>
	private string GetEventSeparator(int eventId, string name, string fallback)
	{
		return _normalParams.TryGetValue(eventId + "#" + name, out string value) ? value : fallback;
	}

	/// <summary>
	/// 接收事件回发，对照原厂 <c>FUN_18002c850</c>：把接收结果逐项转成发送值
	/// （类型 1/2 取 4 字节、类型 3 取到 NUL 的文本、类型 4 按长度拷贝），
	/// 任一项类型不在 1..4 时返回 <c>0xE0000018</c> 且不发送；
	/// 转换成功后调模块虚表 <c>+0x48</c>（分隔符为参数 <c>ReplySeparator</c>）。
	/// </summary>
	private int ReplyToDevice(SevRecvEventProcessor.Context context,
		GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results)
	{
		int code = BuildReplyValues(results, out List<SevSendValue> values, out string error);
		if (code != Ok)
		{
			LogHelper.objLog.Error($"[网关托管] 接收事件 {context.EventName} 回发转换失败：{error}");
			return code;
		}
		return SendBatch(context.ModuleId, context.AddressId, context.ReplySeparator,
			values, "接收事件 " + context.EventName + " 回发");
	}

	/// <summary>
	/// 接收结果转发送值（原厂 <c>FUN_18002c850</c>）：类型 1/2 拷前 4 字节、类型 3 取到 NUL 的文本、
	/// 类型 4 按 <c>nValueLen</c> 拷字节；类型不在 1..4 时中止整批（原厂返回 <c>0xE0000018</c>）。
	/// </summary>
	internal static int BuildReplyValues(GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results,
		out List<SevSendValue> values, out string error)
	{
		values = null;
		error = null;
		if (results == null || results.Length == 0)
		{
			error = "接收结果为空（原厂 FUN_18002c850 返回 0xE0000018）";
			return ErrorValueMismatch;
		}
		List<SevSendValue> list = new List<SevSendValue>(results.Length);
		foreach (GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE item in results)
		{
			if (item.eFieldType < GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT
				|| item.eFieldType > GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE)
			{
				error = $"接收结果类型 {(int)item.eFieldType} 不在 1/2/3/4 内（原厂错误码 0xE0000018）";
				return ErrorValueMismatch;
			}
			list.Add(SevSendValue.FromBuffer(
				FixedString(item.byParamName), item.eFieldType, item.nValueLen, item.uOutPutValue));
		}
		values = list;
		return Ok;
	}

	private void WarnRecvEventOnce(SevRecvEventProcessor.Context context, string reason)
	{
		if (string.IsNullOrEmpty(reason))
		{
			return;
		}
		string key = context.EventId + "#" + reason;
		lock (_recvEventWarned)
		{
			if (!_recvEventWarned.Add(key))
			{
				return;
			}
		}
		if (reason.Contains("未迁移"))
		{
			LogHelper.objLog.Error($"[网关接收事件] 事件 {context.EventName}(id={context.EventId}) 未触发：{reason}");
		}
		else
		{
			LogHelper.objLog.Info($"[网关接收事件] 事件 {context.EventName}(id={context.EventId}) 未命中：{reason}");
		}
	}

	private void FireRecvEventDataCallback(int eventId,
		GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results)
	{
		delegateRecvEventCallBack callback = _recvEventCallback;
		if (callback == null || results == null || results.Length == 0)
		{
			return;
		}
		int size = global::System.Runtime.InteropServices.Marshal.SizeOf(
			typeof(GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE));
		IntPtr buffer = global::System.Runtime.InteropServices.Marshal.AllocHGlobal(size * results.Length);
		try
		{
			for (int i = 0; i < results.Length; i++)
			{
				global::System.Runtime.InteropServices.Marshal.StructureToPtr(
					results[i], new IntPtr(buffer.ToInt64() + i * size), false);
			}
			callback(eventId, IntPtr.Zero, IntPtr.Zero, results.Length, buffer, _recvEventUserData);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关托管] 接收事件回调异常 id={eventId}: {ex.Message}");
		}
		finally
		{
			global::System.Runtime.InteropServices.Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>事件/心跳参数节点：来自 <c>GW_PF_SetNormalParam</c> 写入的共用参数表（键 <c>id#name</c>）。</summary>
	private XElement BuildEventParamsNode(int eventId)
	{
		XElement node = new XElement("Params");
		foreach (KeyValuePair<string, string> pair in _normalParams)
		{
			if (TrySplitEventKey(pair.Key, out int id, out string name) && id == eventId)
			{
				node.Add(new XElement("Param", new XAttribute("Key", name), new XAttribute("Value", pair.Value)));
			}
		}
		return node;
	}

	/// <summary>
	/// 规则数组按原结构体逐条序列化（base64 无损），装入时原样还原。
	/// 原厂 <c>.gw</c> 由原生 <c>SM_SaveSolution</c> 二进制落盘（<c>CControlDelegate::SaveRecvEventData</c>），
	/// 字段与结构体一一对应；托管侧用文本表达同等数据，与原厂文件互通尚未验证，不做跨实现混用。
	/// </summary>
	private static List<XElement> PackRules(Array rules)
	{
		List<XElement> nodes = new List<XElement>();
		if (rules == null || rules.Length == 0)
		{
			return nodes;
		}
		Type elementType = rules.GetType().GetElementType();
		int size = Marshal.SizeOf(elementType);
		for (int i = 0; i < rules.Length; i++)
		{
			object item = rules.GetValue(i);
			EnsureRuleArrays(item);
			IntPtr pointer = Marshal.AllocHGlobal(size);
			try
			{
				Marshal.StructureToPtr(item, pointer, false);
				byte[] buffer = new byte[size];
				Marshal.Copy(pointer, buffer, 0, size);
				nodes.Add(new XElement("Rule", new XAttribute("Data", Convert.ToBase64String(buffer))));
			}
			finally
			{
				Marshal.FreeHGlobal(pointer);
			}
		}
		return nodes;
	}

	private static Array UnpackRules(List<XElement> nodes, Type elementType)
	{
		if (nodes == null || nodes.Count == 0)
		{
			return null;
		}
		int size = Marshal.SizeOf(elementType);
		Array rules = Array.CreateInstance(elementType, nodes.Count);
		for (int i = 0; i < nodes.Count; i++)
		{
			string data = (string)nodes[i].Attribute("Data");
			if (string.IsNullOrEmpty(data))
			{
				continue;
			}
			byte[] buffer = Convert.FromBase64String(data);
			IntPtr pointer = Marshal.AllocHGlobal(size);
			try
			{
				Marshal.Copy(buffer, 0, pointer, Math.Min(buffer.Length, size));
				rules.SetValue(Marshal.PtrToStructure(pointer, elementType), i);
			}
			finally
			{
				Marshal.FreeHGlobal(pointer);
			}
		}
		return rules;
	}

	/// <summary>
	/// <c>StructureToPtr</c> 不允许定长字节数组字段为 null；规则由界面构造时比较参数可能整体为 default
	/// （<c>ReceiveText.SetModifyConfigRule</c> 对「不比较」就是 <c>stCompareParam = default</c>），
	/// 序列化前按 <see cref="MarshalAsAttribute.SizeConst"/> 补零数组。嵌套结构体需回写副本。
	/// </summary>
	private static void EnsureRuleArrays(object rule)
	{
		if (rule == null)
		{
			return;
		}
		foreach (FieldInfo field in rule.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (field.FieldType == typeof(byte[]))
			{
				if (field.GetValue(rule) != null)
				{
					continue;
				}
				MarshalAsAttribute attribute = field.GetCustomAttribute<MarshalAsAttribute>();
				if (attribute != null && attribute.SizeConst > 0)
				{
					field.SetValue(rule, new byte[attribute.SizeConst]);
				}
				continue;
			}
			if (field.FieldType.IsPrimitive || field.FieldType.IsEnum || !field.FieldType.IsValueType)
			{
				continue;
			}
			object nested = field.GetValue(rule);
			if (nested == null)
			{
				continue;
			}
			EnsureRuleArrays(nested);
			field.SetValue(rule, nested);
		}
	}

	internal int SaveSolution(string filePath)
	{
		if (string.IsNullOrEmpty(filePath))
		{
			return InvalidParam;
		}
		lock (_sync)
		{
			// 原件通信配置与方案分开保存（界面过滤器 *.gw，调用 GW_PF_SaveSolution；
			// 实测原厂 .sol 内不含 CommManager/Gateway 设备段）。托管实现同口径：
			// 模块/地址/参数/事件写成网关自己的配置文件，不含兼容旧格式的迁移层。
			XElement modules = new XElement("Modules");
			foreach (SevGatewayModuleEntry module in _modules.Values)
			{
				XElement paramsNode = new XElement("Params");
				foreach (KeyValuePair<string, string> pair in module.Params)
				{
					paramsNode.Add(new XElement("Param", new XAttribute("Key", pair.Key), new XAttribute("Value", pair.Value)));
				}
				XElement addressesNode = new XElement("Addresses");
				foreach (SevGatewayAddressEntry address in module.Addresses.Values)
				{
					addressesNode.Add(new XElement("Address", new XAttribute("Id", address.Id), new XAttribute("Name", address.Name)));
				}
				modules.Add(new XElement("Module",
					new XAttribute("Id", module.Id),
					new XAttribute("Name", module.Name),
					new XAttribute("DisplayName", module.DisplayName),
					new XAttribute("DeviceType", (int)module.DeviceType),
					new XAttribute("Guid", module.Guid ?? string.Empty),
					paramsNode,
					addressesNode));
			}
			XElement recvEvents = new XElement("RecvEvents");
			foreach (SevGatewayRecvEventEntry entry in _recvEvents.Values)
			{
				recvEvents.Add(new XElement("Event",
					new XAttribute("Id", entry.Id),
					new XAttribute("Name", entry.Name),
					BuildEventParamsNode(entry.Id),
					new XElement("InputRules", PackRules(entry.InputRules)),
					new XElement("OutputRules", PackRules(entry.OutputRules)),
					new XElement("InputBytes", PackRules(entry.InputBytes))));
			}
			XElement sendEvents = new XElement("SendEvents");
			foreach (SevGatewaySendEventEntry entry in _sendEvents.Values)
			{
				sendEvents.Add(new XElement("Event",
					new XAttribute("Id", entry.Id),
					new XAttribute("Name", entry.Name),
					BuildEventParamsNode(entry.Id),
					new XElement("InputRules", PackRules(entry.InputRules)),
					new XElement("OutputRules", PackRules(entry.OutputRules))));
			}
			XElement hearts = new XElement("Hearts");
			foreach (int heartId in _hearts.Keys)
			{
				hearts.Add(new XElement("Heart",
					new XAttribute("Id", heartId),
					BuildEventParamsNode(heartId)));
			}
			XElement root = new XElement("GatewaySolution",
				new XAttribute("Version", 2),
				modules,
				recvEvents,
				sendEvents,
				hearts);
			root.Save(filePath);
			LogHelper.objLog.Info($"[网关托管] 通信配置已保存 {filePath}（模块 {_modules.Count} 个）");
			return Ok;
		}
	}

	internal int LoadSolution(string filePath)
	{
		if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
		{
			LogHelper.objLog.Error($"[网关托管] 通信配置不存在：{filePath}");
			return InvalidParam;
		}
		XDocument document;
		try
		{
			document = XDocument.Load(filePath);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关托管] 通信配置解析失败 {filePath}: {ex.Message}");
			return InvalidParam;
		}
		lock (_sync)
		{
			ResetState();
			foreach (XElement node in document.Root.Elements("Modules").Elements("Module"))
			{
				SevGatewayModuleEntry entry = new SevGatewayModuleEntry
				{
					Id = (int)node.Attribute("Id"),
					Name = (string)node.Attribute("Name"),
					DisplayName = (string)node.Attribute("DisplayName"),
					DeviceType = (GatewaySdkDefine.MODULE_DEVICE_TYPE)(int)node.Attribute("DeviceType"),
					Guid = (string)node.Attribute("Guid")
				};
				foreach (XElement p in node.Elements("Params").Elements("Param"))
				{
					entry.Params[(string)p.Attribute("Key")] = (string)p.Attribute("Value");
				}
				foreach (XElement a in node.Elements("Addresses").Elements("Address"))
				{
					int id = (int)a.Attribute("Id");
					entry.Addresses[id] = new SevGatewayAddressEntry { Id = id, Name = (string)a.Attribute("Name") };
				}
				_modules[entry.Id] = entry;
				_nextModuleId = Math.Max(_nextModuleId, entry.Id + 1);
				foreach (int addressId in entry.Addresses.Keys)
				{
					_nextAddressId = Math.Max(_nextAddressId, addressId + 1);
				}
			}
			foreach (XElement node in document.Root.Elements("RecvEvents").Elements("Event"))
			{
				int id = (int)node.Attribute("Id");
				_recvEvents[id] = new SevGatewayRecvEventEntry
				{
					Id = id,
					Name = (string)node.Attribute("Name"),
					InputRules = UnpackRules(node.Element("InputRules")?.Elements("Rule").ToList(),
						typeof(GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE)),
					OutputRules = UnpackRules(node.Element("OutputRules")?.Elements("Rule").ToList(),
						typeof(GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE)),
					InputBytes = UnpackRules(node.Element("InputBytes")?.Elements("Rule").ToList(),
						typeof(GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE))
				};
				LoadEventParams(node, id);
				_nextRecvEventId = Math.Max(_nextRecvEventId, id + 1);
			}
			foreach (XElement node in document.Root.Elements("SendEvents").Elements("Event"))
			{
				int id = (int)node.Attribute("Id");
				_sendEvents[id] = new SevGatewaySendEventEntry
				{
					Id = id,
					Name = (string)node.Attribute("Name"),
					InputRules = UnpackRules(node.Element("InputRules")?.Elements("Rule").ToList(),
						typeof(GatewaySdkDefine.SEND_EVENT_INPUT_RULE)),
					OutputRules = UnpackRules(node.Element("OutputRules")?.Elements("Rule").ToList(),
						typeof(GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE))
				};
				LoadEventParams(node, id);
				_nextSendEventId = Math.Max(_nextSendEventId, id + 1);
			}
			foreach (XElement node in document.Root.Elements("Hearts").Elements("Heart"))
			{
				int id = (int)node.Attribute("Id");
				_hearts[id] = "Heart";
				LoadEventParams(node, id);
				_nextHeartId = Math.Max(_nextHeartId, id + 1);
			}
			// 装载后只为保存过 ConnectState=true 的设备恢复连接（连接由开关参数决定，
			// 不因「打开配置」就把全部设备同步连一遍，否则设备多时打开会被逐个超时拖慢）。
			foreach (SevGatewayModuleEntry entry in _modules.Values)
			{
				OpenTransportIfRequested(entry, "GW_PF_LoadSolution");
			}
			LogHelper.objLog.Info($"[网关托管] 通信配置已装载 {filePath}（模块 {_modules.Count} 个）");
			return Ok;
		}
	}

	/// <summary>从节点读回该事件/心跳的参数，写入共用参数表（键 <c>id#name</c>）。</summary>
	private void LoadEventParams(XElement node, int eventId)
	{
		XElement paramsNode = node.Element("Params");
		if (paramsNode == null)
		{
			return;
		}
		foreach (XElement element in paramsNode.Elements("Param"))
		{
			string key = (string)element.Attribute("Key");
			if (string.IsNullOrEmpty(key))
			{
				continue;
			}
			_normalParams[eventId + "#" + key] = (string)element.Attribute("Value") ?? string.Empty;
		}
	}

	/// <summary>清空会话内模块/事件/传输（装载新配置前调用）。</summary>
	private void ResetState()
	{
		foreach (int id in new List<int>(_transports.Keys))
		{
			CloseTransport(id);
		}
		_modules.Clear();
		DisposeEventScripts();
		_recvEvents.Clear();
		_sendEvents.Clear();
		_hearts.Clear();
		_normalParams.Clear();
		_nextModuleId = 1;
		_nextAddressId = 1;
		_nextRecvEventId = 1001;
		_nextSendEventId = 2001;
		_nextHeartId = 3001;
	}

	/// <summary>仅这三个模块的传输已托管实现（其余设备驱动的协议层属 #31）。</summary>
	private static bool IsTransportModule(string name)
	{
		return name == "TcpClientModule" || name == "TcpServerModule" || name == "UdpModule" || name == "SerialModule"
			|| name == "OpcUaModule"
			|| ProtocolDeviceNames.Contains(name);
	}

	/// <summary>
	/// OPC UA 会话传输：参数来自 <c>OpcUaModuleParam.xml</c> / <c>OpcUaModuleAlgorithmTab.xml</c>。
	/// 与其它协议设备不同，OPC UA 不用 Communicationmode/TargetIP，直接按 EndpointUrl 建会话。
	/// </summary>
	private static SevGatewayTransport CreateOpcUaTransport(SevGatewayModuleEntry entry, string operation)
	{
		string endpointUrl = RequireParam(entry, "EndpointUrl", operation);
		bool useUserName = RequireIntParam(entry, "UserIdentity", operation, 1) == 2;
		TryGetParam(entry, -1, "UserName", out string userName);
		TryGetParam(entry, -1, "Password", out string password);
		TryGetParam(entry, -1, "ApplicationName", out string applicationName);
		bool autoAccept = TryGetParam(entry, -1, "AutoAcceptUntrustedCertificate", out string acceptText)
			&& bool.TryParse(acceptText, out bool acceptValue)
			&& acceptValue;
		return new SevOpcUaTransport(
			endpointUrl,
			RequireIntParam(entry, "SecurityPolicy", operation, 1),
			RequireIntParam(entry, "SecurityMode", operation, 1),
			useUserName,
			userName,
			password,
			RequireIntParam(entry, "SessionTimeout", operation, 60000),
			RequireIntParam(entry, "RequestTimeout", operation, 5000),
			applicationName,
			autoAccept);
	}

	/// <summary>
	/// 协议设备（PLC/Modbus/灯控等）：通信方式由设备参数 <c>Communicationmode</c> 决定，
	/// 不再用固定模块名对应一种传输。原始设备清单见 <c>GateWay/Module/DeviceItemInfo.xml</c>（33 项）。
	/// 已接入协议驱动的设备名列在此处，才能建立传输；未列入的仍按裸通道处理。
	/// </summary>
	private static readonly HashSet<string> ProtocolDeviceNames = new HashSet<string>(StringComparer.Ordinal)
	{
		"ModbusModule",
		// S7（TPKT/COTP/S7comm）
		"SiemensS7S1200Module",
		"SiemensS200SmartModule",
		// 欧姆龙（FINS TCP/UDP、HostLink 串口、CIP）
		"OmronFinsTcpModule",
		"OmronFinsUdpModule",
		"OmronHostLinkSerialModule",
		"OmronCIPModule",
		// 三菱 MC/FX、松下 MewTocol、PLC Link
		"MitsuModule",
		"MitsuFxModule",
		"MewTocolModule",
		"PClinkModule",
		// 基恩士、汇川
		"KeyenceModule",
		"InovanceH2UModule",
		// 灯控 / IO（厂家私有协议；帧定义缺证据者由驱动显式拒绝）
		"GENERNAL_LIGHT",
		"GPIO",
		"DPS2",
		"VC2000",
		"VC3000(Light)",
		"VC3000(IO)",
		"VC3000H",
		"VC4000",
		"VC5000",
		"VB2200",
		"VB2230",
		"VT2000",
		"VT3000",
		"MV-AP1024-2T",
		"MV-LECML-PROTO",
		"MV-LEVD-125-4-SY",
		"MV-LEVD-200-6-SY"
	};

	/// <summary>
	/// 模块名到设备类型的映射。原厂映射表在原生实现里（配置文件中不存在该字段，
	/// <c>GateWay/Module/DeviceItemInfo.xml</c> 只有设备名），这里按 <c>MODULE_DEVICE_TYPE</c> 与模块名的一一对应关系落地；
	/// 未登记的名字保持 <c>DEVICE_TYPE_INVALID</c>，由传输层按裸通道处理并记日志，不猜协议。
	/// </summary>
	private static GatewaySdkDefine.MODULE_DEVICE_TYPE ResolveDeviceType(string name)
	{
		switch (name)
		{
		case "TcpClientModule":
			return GatewaySdkDefine.MODULE_DEVICE_TYPE.DEVICE_TYPE_TCP_CLIEND;
		case "TcpServerModule":
			return GatewaySdkDefine.MODULE_DEVICE_TYPE.DEVICE_TYPE_TCP_SERVER;
		case "UdpModule":
			return GatewaySdkDefine.MODULE_DEVICE_TYPE.DEVICE_TYPE_UDP;
		case "SerialModule":
			return GatewaySdkDefine.MODULE_DEVICE_TYPE.DEVICE_TYPE_SERIAL;
		case "ModbusModule":
			return GatewaySdkDefine.MODULE_DEVICE_TYPE.DEVICE_TYPE_MODBUS;
		// PLC 族：枚举 PLC 是粗粒度值，具体协议由设备名在驱动分派里区分。
		case "SiemensS7S1200Module":
		case "SiemensS200SmartModule":
		case "OmronFinsTcpModule":
		case "OmronFinsUdpModule":
		case "OmronHostLinkSerialModule":
		case "MitsuModule":
		case "MitsuFxModule":
		case "MewTocolModule":
		case "PClinkModule":
		case "KeyenceModule":
		case "InovanceH2UModule":
			return GatewaySdkDefine.MODULE_DEVICE_TYPE.DEVICE_TYPE_PLC;
		case "OmronCIPModule":
			return GatewaySdkDefine.MODULE_DEVICE_TYPE.DEVICE_TYPE_EIP;
		default:
			// 灯控细分枚举（LIGHT_4C/6C/VB/VC/VT 等 101-112）与设备名的对应关系无逐项证据，
			// 保持 INVALID，不按名字猜；协议分派走设备名，不受此影响。
			return GatewaySdkDefine.MODULE_DEVICE_TYPE.DEVICE_TYPE_INVALID;
		}
	}

	/// <summary>
	/// 协议设备的传输：按设备参数 <c>Communicationmode</c>（1=TCPCLIENT、2=TCPSERVER、3=UDP、4=SERIAL，
	/// 依 <c>ModbusModuleParam.xml</c> 的说明「从1开始顺序传递」）选择承载，与裸通道模块共用同一批传输实现。
	/// </summary>
	private static SevGatewayTransport CreateProtocolDeviceTransport(SevGatewayModuleEntry entry, string operation)
	{
		int mode = RequireIntParam(entry, "Communicationmode", operation, 1);
		switch (mode)
		{
		case 1:
			return new SevTcpClientTransport(
				RequireParam(entry, "TargetIP", operation),
				RequireIntParam(entry, "TargetPort", operation),
				RequireIntParam(entry, "OverTime", operation, 3000));
		case 2:
			return new SevTcpServerTransport(
				RequireParam(entry, "HostIP", operation),
				RequireIntParam(entry, "HostPort", operation));
		case 3:
			return new SevUdpTransport(
				RequireParam(entry, "HostIP", operation),
				RequireIntParam(entry, "HostPort", operation),
				RequireParam(entry, "TargetIP", operation),
				RequireIntParam(entry, "TargetPort", operation));
		case 4:
			return CreateSerialTransport(entry, operation);
		default:
			throw new NotSupportedException($"{operation}：模块 {entry.Name} 的 Communicationmode={mode} 不在 1..4 内。");
		}
	}

	/// <summary>
	/// 串口传输的参数口径来自原厂 <c>SerialModule/SerialModuleAlgorithmTab.xml</c>：
	/// <c>ComPort</c> / <c>Baudrate</c> / <c>DataBits</c> / <c>StopBits</c> / <c>Parity</c> /
	/// <c>ReadIntervalTimeout</c>。ComPort 未给出时取本机枚举的第一个串口（与界面下拉同源）。
	/// </summary>
	private static SevSerialTransport CreateSerialTransport(SevGatewayModuleEntry entry, string operation)
	{
		string portName;
		if (!TryGetParam(entry, -1, "ComPort", out portName) || string.IsNullOrEmpty(portName))
		{
			string[] ports = EnumerateSerialPorts();
			portName = ports.Length > 0 ? ports[0] : null;
			if (portName == null)
			{
				throw new NotSupportedException($"{operation}：模块 {entry.Name} 未指定 ComPort，且本机没有可用串口。");
			}
		}
		return new SevSerialTransport(
			portName,
			RequireIntParam(entry, "Baudrate", operation, 9600),
			RequireIntParam(entry, "DataBits", operation, 8),
			RequireIntParam(entry, "StopBits", operation, 0),
			RequireIntParam(entry, "Parity", operation, 0),
			RequireIntParam(entry, "ReadIntervalTimeout", operation, 100));
	}

	/// <summary>
	/// 按设备包声明注入默认参数。原件服务端建模块时设备模块自带 <c>AlgorithmTab.xml</c> 的默认值，
	/// 界面随后 <c>GetModuleParam</c> 读回的就是这些值（证据：<c>CommunicationDeviceMgr.AddCommunicateDevice</c>
	/// 在 <c>GW_AddModule</c> 之后立刻按 <c>GetModuleParam</c> 回填界面）；托管实现必须同样在
	/// AddModule 时注入默认值，否则既连不上（缺 Host/Target）也读不到界面显示的默认端口。
	/// 只取带 <c>DefaultValue</c> 子节点的项，分组/静态文本（如 <c>Tab_Com Param</c>）自然跳过。
	/// </summary>
	private void SeedDefaultParams(SevGatewayModuleEntry entry)
	{
		string path = Path.Combine(AppContext.BaseDirectory, "SunEyeVision.GateWay", "Module", entry.Name,
			entry.Name + "AlgorithmTab.xml");
		if (!File.Exists(path))
		{
			LogHelper.objLog.Error($"[网关托管] 模块 {entry.Name} 缺少声明包：{path}");
			return;
		}
		XDocument document = XDocument.Load(path);
		int count = 0;
		foreach (XElement element in document.Descendants())
		{
			string name = (string)element.Attribute("Name");
			if (string.IsNullOrEmpty(name))
			{
				continue;
			}
			// CurValue 是界面显示/生效值（枚举项存的是项 Value，如 Baudrate=9600、StopBits=0），
			// DefaultValue 对枚举是选中项序号，两者混用会取错；优先 CurValue，回退 DefaultValue。
			XElement current = element.Element("CurValue");
			XElement fallback = element.Element("DefaultValue");
			if (current == null && fallback == null)
			{
				continue;
			}
			string value = current != null ? current.Value : fallback.Value;
			entry.Params[ParamKey(-1, name)] = value;
			count++;
		}
		LogHelper.objLog.Info($"[网关托管] 模块 {entry.Name}(id={entry.Id}) 注入默认参数 {count} 项");
	}

	/// <summary>
	/// 建模块/改参数后按声明参数建立连接。失败只记日志、保持「未连接」，
	/// 由界面读取 <c>ConnectState</c> 得到 false（原件同样以设备模块的连接状态为准）。
	/// </summary>
	private void TryOpenTransportCore(SevGatewayModuleEntry entry)
	{
		OpenTransportCore(entry, "GW_PF_AddModule");
	}

	/// <summary>
	/// 按设备级 <c>ConnectState</c> 参数决定是否连接：只有显式保存/写入 <c>true</c> 才建立连接。
	/// 依据 <c>ModbusModuleParam.xml</c> 对该参数的说明（true 打开连接 / false 关闭连接）与界面开关
	/// （<c>CommunicationDevice.cs:761</c> 写的就是该参数），避免建模块或装载配置时无条件同步建连。
	/// </summary>
	private void OpenTransportIfRequested(SevGatewayModuleEntry entry, string operation)
	{
		if (TryGetParam(entry, -1, "ConnectState", out string state)
			&& bool.TryParse(state, out bool enabled)
			&& enabled)
		{
			OpenTransportCore(entry, operation);
		}
	}

	/// <summary>建立连接（失败只记日志，不把异常抛给界面调用）。返回是否连接成功。</summary>
	private bool OpenTransportCore(SevGatewayModuleEntry entry, string operation)
	{
		if (!IsTransportModule(entry.Name))
		{
			return false;
		}
		try
		{
			SevGatewayTransport transport = GetTransport(entry, operation);
			transport.Open();
			LogHelper.objLog.Info($"[网关托管] 模块 {entry.Name}(id={entry.Id}) 已建立连接");
			return true;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关托管] 模块 {entry.Name}(id={entry.Id}) 连接失败：{ex.Message}");
			return false;
		}
	}

	/// <summary>
	/// 连接状态事件：原件 <c>EVENT_CONNECT</c>/<c>EVENT_DISCONNECT</c> 的回调载荷是模块编号
	/// （证据：<c>GatewaySdkManager.Instance_EventStatusCallBack</c> 用 <c>PtrToStructure(typeof(int))</c>
	/// 取 <c>nModuleId</c>，nDataLen=4）。界面据此置 <c>IsConnected</c>，未连接时禁止发送。
	/// </summary>
	private void FireConnectionEvent(int moduleId, bool connected)
	{
		delegateEventCallBack callback = _eventCallback;
		if (callback == null)
		{
			return;
		}
		IntPtr data = global::System.Runtime.InteropServices.Marshal.AllocHGlobal(sizeof(int));
		try
		{
			global::System.Runtime.InteropServices.Marshal.WriteInt32(data, moduleId);
			GatewaySdkDefine.eEVENT_TYPE type = connected
				? GatewaySdkDefine.eEVENT_TYPE.EVENT_CONNECT
				: GatewaySdkDefine.eEVENT_TYPE.EVENT_DISCONNECT;
			callback(type, data, _eventUserData, sizeof(int));
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关托管] 连接事件回调异常 id={moduleId}: {ex.Message}");
		}
		finally
		{
			global::System.Runtime.InteropServices.Marshal.FreeHGlobal(data);
		}
	}

	private SevGatewayTransport GetTransport(SevGatewayModuleEntry entry, string operation)
	{
		if (_transports.TryGetValue(entry.Id, out SevGatewayTransport exist))
		{
			return exist;
		}
		SevGatewayTransport created = entry.Name switch
		{
			"TcpClientModule" => new SevTcpClientTransport(
				RequireParam(entry, "TargetIP", operation),
				RequireIntParam(entry, "TargetPort", operation),
				RequireIntParam(entry, "TimeoutMs", operation, 3000)),
			"TcpServerModule" => new SevTcpServerTransport(
				RequireParam(entry, "HostIP", operation),
				RequireIntParam(entry, "HostPort", operation)),
			"UdpModule" => new SevUdpTransport(
				RequireParam(entry, "HostIP", operation),
				RequireIntParam(entry, "HostPort", operation),
				RequireParam(entry, "TargetIP", operation),
				RequireIntParam(entry, "TargetPort", operation)),
			"SerialModule" => CreateSerialTransport(entry, operation),
			// OPC UA 是应用层协议，不需要 Communicationmode/TargetIP；单独建会话传输（新增能力）。
			"OpcUaModule" => CreateOpcUaTransport(entry, operation),
			_ => ProtocolDeviceNames.Contains(entry.Name)
				? CreateProtocolDeviceTransport(entry, operation)
				: throw new NotSupportedException(
					$"网关托管迁移未完成：模块 {entry.Name} 的传输类型。设备驱动迁移属 T31。")
		};
		_transports[entry.Id] = created;
		int moduleId = entry.Id;
		created.ConnectionChanged += connected => FireConnectionEvent(moduleId, connected);
		created.DataReceived += (data, length) =>
		{
			FireResultCallback(moduleId, created.CurrentAddressId, data, length);
			FireRecvEvents(moduleId, created.CurrentAddressId, data, length);
		};
		LogHelper.objLog.Info($"[网关托管] 已为模块 {entry.Name}(id={entry.Id}) 创建传输 {created.GetType().Name}");
		return created;
	}

	private static bool TryGetParam(SevGatewayModuleEntry entry, int addressId, string name, out string value)
	{
		return entry.Params.TryGetValue(addressId + "#" + name, out value);
	}

	private static string RequireParam(SevGatewayModuleEntry entry, string name, string operation)
	{
		if (TryGetParam(entry, -1, name, out string value) && !string.IsNullOrEmpty(value))
		{
			return value;
		}
		throw new NotSupportedException($"{operation}：模块 {entry.Name} 缺少参数 {name}，无法建立连接（未提供默认值）。");
	}

	private static int RequireIntParam(SevGatewayModuleEntry entry, string name, string operation, int? fallback = null)
	{
		if (TryGetParam(entry, -1, name, out string value) && int.TryParse(value, out int parsed))
		{
			return parsed;
		}
		if (fallback.HasValue)
		{
			return fallback.Value;
		}
		throw new NotSupportedException($"{operation}：模块 {entry.Name} 缺少整型参数 {name}，无法建立连接（未提供默认值）。");
	}

	/// <summary>模块注销/删除时释放传输。</summary>
	private void CloseTransport(int moduleId)
	{
		if (_transports.TryGetValue(moduleId, out SevGatewayTransport transport))
		{
			transport.Dispose();
			_transports.Remove(moduleId);
		}
	}

	#endregion

	#region 环境枚举

	/// <summary>
	/// 对应原件 <c>GW_PF_GetSerialList</c>。
	/// 输出格式由已迁移的消费方确定：UTF-8 文本、端口名之间以制表符 <c>\t</c> 分隔、
	/// 有效字节数经 <c>pDataLen</c> 返回（证据：
	/// <c>gateway/SunEyeVision.GateWay.Xml/GateWay.XmlParser.ParamTab/EnumEntryCOM.cs:222-235</c>
	/// 用 <c>Encoding.UTF8.GetString(buffer, 0, pDataLen)</c> 后 <c>Split('\t')</c>）。
	/// </summary>
	internal int GetSerialList(IntPtr buffer, int bufferSize, ref int dataLen)
	{
		string[] ports = EnumerateSerialPorts();
		byte[] payload = Encoding.UTF8.GetBytes(string.Join("\t", ports));
		dataLen = payload.Length;
		if (buffer == IntPtr.Zero || bufferSize <= 0)
		{
			return Ok;
		}
		int copy = Math.Min(payload.Length, bufferSize);
		global::System.Runtime.InteropServices.Marshal.Copy(payload, 0, buffer, copy);
		return Ok;
	}

	/// <summary>
	/// 枚举本机串口。取 <c>HKLM\HARDWARE\DEVICEMAP\SERIALCOMM</c> 的值（与
	/// <c>System.IO.Ports.SerialPort.GetPortNames</c> 同源），不额外引入串口包依赖。
	/// </summary>
	private static string[] EnumerateSerialPorts()
	{
		List<string> ports = new List<string>();
		try
		{
			using Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.LocalMachine
				.OpenSubKey(@"HARDWARE\DEVICEMAP\SERIALCOMM");
			if (key != null)
			{
				foreach (string name in key.GetValueNames())
				{
					if (key.GetValue(name) is string port && !string.IsNullOrEmpty(port))
					{
						ports.Add(port);
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("[网关托管] 枚举串口失败：" + ex.Message);
		}
		ports.Sort(StringComparer.OrdinalIgnoreCase);
		return ports.ToArray();
	}

	#endregion

	#region 内部工具

	private bool TryGetModule(uint moduleId, string operation, out SevGatewayModuleEntry entry)
	{
		if (_modules.TryGetValue((int)moduleId, out entry))
		{
			return true;
		}
		LogHelper.objLog.Error($"[网关托管] {operation} 模块不存在 id={moduleId}");
		return false;
	}

	internal static byte[] FixedBytes(string text, int size)
	{
		byte[] buffer = new byte[size];
		if (string.IsNullOrEmpty(text))
		{
			return buffer;
		}
		byte[] raw = Encoding.UTF8.GetBytes(text);
		int copy = Math.Min(raw.Length, size - 1);
		Array.Copy(raw, buffer, copy);
		return buffer;
	}

	internal static string FixedString(byte[] buffer)
	{
		if (buffer == null)
		{
			return string.Empty;
		}
		int end = Array.IndexOf(buffer, (byte)0);
		if (end < 0)
		{
			end = buffer.Length;
		}
		return Encoding.UTF8.GetString(buffer, 0, end);
	}

	/// <summary>
	/// 未迁移能力统一入口：抛 <see cref="NotSupportedException"/> 并带函数名，
	/// 由调用方（<c>GatewaySdkManager</c>）记录错误，禁止返回伪成功。
	/// </summary>
	internal static void ThrowNotMigrated(string api)
	{
		throw new NotSupportedException(
			$"网关托管迁移未完成：{api}。原件实现在 GW-PlatformSDK.dll / GateWayProxy.dll，"
			+ "托管数据面与传输层尚未落地，见任务板 T3/T4/T5（#26/#27/#28）。");
	}

	/// <summary>带具体依赖的未迁移抛错，用于说明缺的是哪一环（不泛泛写「未迁移」）。</summary>
	internal static void ThrowNotMigrated(string api, string detail)
	{
		throw new NotSupportedException($"网关托管迁移未完成：{api}。{detail}");
	}

	#endregion
}

/// <summary>托管模块条目。</summary>
internal sealed class SevGatewayModuleEntry
{
	internal int Id;

	internal string Name;

	internal string DisplayName;

	internal GatewaySdkDefine.MODULE_DEVICE_TYPE DeviceType;

	internal string Guid;

	internal int LightIoType;

	internal int IoNum;

	internal readonly Dictionary<int, SevGatewayAddressEntry> Addresses = new Dictionary<int, SevGatewayAddressEntry>();

	/// <summary>参数键为 <c>{addressId}#{paramName}</c>，与原件 <c>nDeviceId#nAddressId#ParamName</c> 口径一致。</summary>
	internal readonly Dictionary<string, string> Params = new Dictionary<string, string>();
}

/// <summary>托管地址条目。</summary>
internal sealed class SevGatewayAddressEntry
{
	internal int Id;

	internal string Name;
}

/// <summary>托管接收事件条目。</summary>
internal sealed class SevGatewayRecvEventEntry
{
	internal int Id;

	internal string Name;

	internal Array InputRules;

	internal Array OutputRules;

	internal Array InputBytes;

	internal string InputBytesParam;

	/// <summary>脚本型接收事件的脚本路径（原厂参数 <c>SrciptPath</c>）。</summary>
	internal string ScriptPath;

	/// <summary>已加载的脚本模块（原厂节点 <c>+1000</c> 模块对象与 <c>+0x3f8</c> handleMessage）。</summary>
	internal SevEventScriptModule Script;

	/// <summary>
	/// 上穿/下穿/变化的沿比较历史（键 <c>规则序号#参数名</c>）。
	/// 原厂把历史存在每条规则的常驻缓冲里（<c>RuleDataInt</c> 对象 +4 的历史值 + 0x204 初始化标志，
	/// 证据 <c>GateWayFrame.dll FUN_18002cee0/18002cf30/18002cf80</c>），跨帧持久；
	/// 托管侧用会话内字典等价实现，事件删除时随条目一起释放。
	/// </summary>
	internal readonly Dictionary<string, double> EdgeHistory = new Dictionary<string, double>(StringComparer.Ordinal);

	/// <summary>
	/// 字符串/字节「变化」比较的上次原文（键同上）。
	/// 原厂 <c>RuleDataBytes</c> 槽 6（<c>FUN_18002ccd0</c>）保存上次长度与字节缓冲；
	/// 字节按十六进制文本与 <c>IsInside</c> 的限值口径保持一致。
	/// </summary>
	internal readonly Dictionary<string, string> RawHistory = new Dictionary<string, string>(StringComparer.Ordinal);
}

/// <summary>托管发送事件条目。</summary>
internal sealed class SevGatewaySendEventEntry
{
	internal int Id;

	internal string Name;

	internal Array InputRules;

	internal Array OutputRules;

	/// <summary>脚本型发送事件的脚本路径（原厂参数 <c>SrciptPath</c>）。</summary>
	internal string ScriptPath;

	/// <summary>已加载的发送脚本模块（原厂节点 <c>+0x3d0</c> 模块与 <c>+0x3e0</c> handleMessage）。</summary>
	internal SevEventScriptModule Script;
}
