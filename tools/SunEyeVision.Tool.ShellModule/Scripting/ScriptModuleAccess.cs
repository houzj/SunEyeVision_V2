using System;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.ShellModule.Scripting;

/// <summary>
/// 脚本宿主注入的运行时服务（模块查找、变量、通信、显示）。
/// 未注入的能力在调用处显式抛 <see cref="NotSupportedException"/>，不做静默占位。
/// </summary>
public sealed class ShellScriptRuntimeServices
{
	/// <summary>按名称（模块名或全路径）查当前方案里的模块；未接入时为 null。</summary>
	public Func<string, ModuleBase> ResolveModule { get; set; }

	/// <summary>
	/// 取当前流程/组的局部变量模块 ID（原厂 <c>Shell_GetLocalVarModuleByID</c>，
	/// <c>Script.Algorithm.decompiled.cs:5171</c>）；未接入时为 null。
	/// </summary>
	public Func<uint> ResolveLocalVariableModuleId { get; set; }

	/// <summary>
	/// 读变量字符串（参数：变量模块 ID、变量名；返回变量值，失败返回 null）。
	/// 未注入时退回 <c>SevScriptVariableChannel</c> 的平台实现。
	/// </summary>
	public Func<uint, string, object> ReadVariable { get; set; }

	/// <summary>
	/// 写变量字符串（参数：变量模块 ID、变量名、值；返回原厂口径错误码，0=成功）。
	/// 未注入时退回 <c>SevScriptVariableChannel</c> 的平台实现。
	/// </summary>
	public Func<uint, string, string, int> WriteVariable { get; set; }

	/// <summary>
	/// 脚本 ShowImage / DrawShape 的渲染出口（原厂 <c>Script.Render.IRender</c>，
	/// <c>IRender.cs:5-13</c>；由参数页注册，<c>ShellRun.xaml.cs:415/471</c>）。
	/// 未注入表示跨进程渲染通道未接入，调用脚本渲染方法时显式抛
	/// <see cref="NotSupportedException"/>，不伪造显示成功。
	/// </summary>
	public ISevScriptRenderSink RenderSink { get; set; }
}

/// <summary>
/// 当前流程里的模块（原厂 <c>Script.Methods.ModuleBase</c>）：
/// <c>GetValue("Height")</c> 读输出参数、<c>SetValue("FindNum","4")</c> 写运行参数。
/// </summary>
public sealed class ModuleBase
{
	private readonly Func<string, object> _getValue;

	private readonly Action<string, string> _setValue;

	internal ModuleBase(Func<string, object> getValue, Action<string, string> setValue)
	{
		_getValue = getValue ?? throw new ArgumentNullException(nameof(getValue));
		_setValue = setValue ?? throw new ArgumentNullException(nameof(setValue));
	}

	/// <summary>读模块输出参数（原厂 <c>ModuleBase.GetValue</c>）。</summary>
	public object GetValue(string param)
	{
		return _getValue(param);
	}

	/// <summary>写模块运行参数（原厂 <c>ModuleBase.SetValue</c>，字符串值与参数类型由底层转换）。</summary>
	public int SetValue(string param, string paramValue)
	{
		_setValue(param, paramValue);
		return 0;
	}

	/// <summary>读模块运行参数的字符串形式（原厂 <c>ModuleBase.GetParamValue</c>）。</summary>
	public int GetParamValue(string param, ref string paramValue)
	{
		object value = _getValue(param);
		paramValue = Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
		return 0;
	}
}

/// <summary>当前流程（原厂 <c>Script.Methods.ModuleGroup</c>）。</summary>
public sealed class ModuleGroup
{
	private readonly Func<string, ModuleBase> _resolve;

	internal ModuleGroup(Func<string, ModuleBase> resolve)
	{
		_resolve = resolve ?? throw new ArgumentNullException(nameof(resolve));
	}

	/// <summary>
	/// 按模块名称取模块（原厂语义：模块在 Group 内时用 <c>组合模块1.图像源1</c> 形式）。
	/// </summary>
	public ModuleBase GetModule(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException("脚本取模块时名称为空", nameof(name));
		}
		return _resolve(name)
			?? throw new InvalidOperationException($"当前方案里找不到模块：{name}");
	}
}

/// <summary>
/// 全局变量 / 局部变量（原厂 <c>Script.Methods.VarModule</c>）。
/// 全局变量模块 ID 固定 13000（<c>Script.Methods.decompiled.cs:954</c>）；局部变量模块由宿主按当前
/// 流程/组解析（<c>Shell_GetLocalVarModuleByID</c>，<c>Script.Algorithm.decompiled.cs:5171</c>）。
/// 读写都落到本侧变量表的 <c>GlobalScipt-&lt;名&gt;</c> 通道，由变量模块按变量类型解析并回写
/// （<c>SevGlobalVariableModule.cs:915-938</c>）。
/// </summary>
public sealed class VarModule
{
	private readonly ShellScriptRuntimeServices _services;

	private readonly uint _varModuleId;

	private readonly Func<uint> _resolveId;

	internal VarModule(ShellScriptRuntimeServices services, uint varModuleId)
	{
		_services = services;
		_varModuleId = varModuleId;
	}

	internal VarModule(ShellScriptRuntimeServices services, Func<uint> resolveId)
	{
		_services = services;
		_resolveId = resolveId ?? throw new ArgumentNullException(nameof(resolveId));
	}

	/// <summary>
	/// 读变量值（原厂 <c>VarModule.GetValue</c>）：变量或通道不存在返回 null
	/// （原厂 <c>GetVarValueString</c> 非 0 时同样返回 null，<c>Script.Methods.decompiled.cs:2927-2935</c>）。
	/// </summary>
	public object GetValue(string param)
	{
		uint varModuleId = ResolveId();
		if (_services?.ReadVariable != null)
		{
			return _services.ReadVariable(varModuleId, param);
		}
		return SunEyeVision.Core.SevScriptVariableChannel.ReadValue(varModuleId, param, out string value) == 0
			? value
			: null;
	}

	/// <summary>
	/// 写变量值（原厂 <c>VarModule.SetValue</c>），返回原厂口径错误码（0=成功）；
	/// 变量不存在返回 <c>IMVS_EC_PARAM</c>，不静默新建变量。
	/// </summary>
	public int SetValue(string param, string paramValue)
	{
		uint varModuleId = ResolveId();
		if (_services?.WriteVariable != null)
		{
			return _services.WriteVariable(varModuleId, param, paramValue);
		}
		return SunEyeVision.Core.SevScriptVariableChannel.WriteValue(varModuleId, param, paramValue);
	}

	private uint ResolveId()
	{
		uint id = _resolveId != null ? _resolveId() : _varModuleId;
		if (id == 0u)
		{
			throw new InvalidOperationException(
				"脚本局部变量模块不可用：当前流程/组没有局部变量模块（原厂 LocalVariable 此时为 null）。");
		}
		return id;
	}
}

/// <summary>数据类型（原厂 <c>Script.Methods.DataType</c>）。</summary>
public enum DataType
{
	StringType = 1,
	IntType = 2,
	FloatType = 3,
	ByteType = 4
}

/// <summary>设备类型（原厂 <c>Script.Methods.DeviceType</c>）。</summary>
public enum DeviceType
{
	TCPClient = 1,
	TCPServer = 2,
	UDP = 3,
	Serial = 4,
	IO = 5,
	PLC = 6,
	Modbus = 7
}

/// <summary>
/// 通信模块（原厂 <c>Script.Methods.GlobalCommModule</c>，固定模块 ID 11000）。
/// 写请求按原厂键格式 <c>WriteXxx-{dev}#{addr}</c> 交给平台二进制参数（模块 11000），
/// 由模块内的网关引擎写设备（验收文档第 105 节：平台内核 <c>CClientManager::PF_SetBinaryData</c>
/// 恒带地址段、硬编码模块 11000）。写失败时返回错误码，不伪造成功。
/// </summary>
public sealed class GlobalCommModule
{
	/// <summary>原厂固定通信模块 ID（<c>Script.Methods.decompiled.cs:935-938</c>）。</summary>
	public int ModuleID { get; set; } = 11000;

	internal static readonly GlobalCommModule Instance = new GlobalCommModule();

	private GlobalCommModule()
	{
	}

	/// <summary>按设备 ID 取设备（原厂 <c>GlobalCommModule.GetDevice</c>）。</summary>
	public CommDevice GetDevice(int deviceID)
	{
		return new CommDevice(ModuleID, deviceID);
	}
}

/// <summary>通信设备（原厂 <c>Script.Methods.CommDevice</c>）。</summary>
public sealed class CommDevice
{
	internal CommDevice(int moduleId, int deviceID)
	{
		DeviceID = deviceID;
	}

	/// <summary>设备 ID（原厂 <c>CommDevice.DeviceID</c>）。</summary>
	public int DeviceID { get; }

	/// <summary>按地址 ID 取地址（原厂 <c>CommDevice.GetAddress</c>）。</summary>
	public DeviceAddress GetAddress(int addressID)
	{
		return new DeviceAddress(DeviceID, addressID);
	}

	/// <summary>按设备发送字符串（原厂 <c>CommDevice.SendData</c>；空值返回 -1）。</summary>
	public int SendData(string data, DataType dataType)
	{
		if (string.IsNullOrEmpty(data))
		{
			return -1;
		}
		return SendCore(data, null, -1, dataType);
	}

	/// <summary>按设备发送字节（原厂 <c>CommDevice.SendData</c>；空值返回 -1）。</summary>
	public int SendData(byte[] databytes, DataType dataType)
	{
		if (databytes == null || databytes.Length == 0)
		{
			return -1;
		}
		return SendCore(null, databytes, -1, dataType);
	}

	private int SendCore(string text, byte[] bytes, int addressId, DataType dataType)
	{
		string key = CommWriteKey.Build(dataType, DeviceID, addressId);
		return CommWriteKey.Send(key, CommWriteKey.ToBytes(text, bytes, dataType));
	}
}

/// <summary>通信地址（原厂 <c>Script.Methods.DeviceAddress</c>）。</summary>
public sealed class DeviceAddress
{
	internal DeviceAddress(int deviceID, int addressID)
	{
		DeviceID = deviceID;
		AddressID = addressID;
	}

	/// <summary>设备 ID。</summary>
	public int DeviceID { get; }

	/// <summary>地址 ID。</summary>
	public int AddressID { get; }

	/// <summary>按地址发送字符串（原厂 <c>DeviceAddress.SendData</c>；空值返回 -1）。</summary>
	public int SendData(string strSend, DataType dataType)
	{
		if (string.IsNullOrEmpty(strSend))
		{
			return -1;
		}
		return SendCore(strSend, null, dataType);
	}

	/// <summary>按地址发送字节（原厂 <c>DeviceAddress.SendData</c>；空值返回 -1）。</summary>
	public int SendData(byte[] databytes, DataType dataType)
	{
		if (databytes == null || databytes.Length == 0)
		{
			return -1;
		}
		return SendCore(null, databytes, dataType);
	}

	private int SendCore(string text, byte[] bytes, DataType dataType)
	{
		string key = CommWriteKey.Build(dataType, DeviceID, AddressID);
		return CommWriteKey.Send(key, CommWriteKey.ToBytes(text, bytes, dataType));
	}
}

/// <summary>
/// 脚本通信写的键与值转换（原厂键格式 <c>WriteXxx-{dev}#{addr}</c>，见验收文档第 105 节）。
/// 写失败返回网关错误码，不伪造成功。
/// </summary>
internal static class CommWriteKey
{
	internal static string Build(DataType dataType, int deviceId, int addressId)
	{
		string prefix;
		switch (dataType)
		{
			case DataType.IntType:
				prefix = "WriteInt";
				break;
			case DataType.FloatType:
				prefix = "WriteFloat";
				break;
			case DataType.ByteType:
				prefix = "WriteBytes";
				break;
			default:
				prefix = "WriteString";
				break;
		}
		return prefix + "-" + deviceId.ToString(System.Globalization.CultureInfo.InvariantCulture)
			+ "#" + addressId.ToString(System.Globalization.CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// 值转换（对照原厂 <c>UserGlobalMethods.SendCommDeviceData</c>）：
	/// 字节重载原样；字符串重载按类型转（int/float 用 <c>;</c> 分隔，byte 用 UTF-8）。
	/// </summary>
	internal static byte[] ToBytes(string text, byte[] bytes, DataType dataType)
	{
		if (bytes != null)
		{
			return bytes;
		}
		switch (dataType)
		{
			case DataType.IntType:
			{
				string[] parts = text.Split(';');
				byte[] result = new byte[parts.Length * 4];
				for (int i = 0; i < parts.Length; i++)
				{
					int value = int.Parse(parts[i], System.Globalization.CultureInfo.InvariantCulture);
					Array.Copy(BitConverter.GetBytes(value), 0, result, i * 4, 4);
				}
				return result;
			}

			case DataType.FloatType:
			{
				string[] parts = text.Split(';');
				byte[] result = new byte[parts.Length * 4];
				for (int i = 0; i < parts.Length; i++)
				{
					float value = float.Parse(parts[i], System.Globalization.CultureInfo.InvariantCulture);
					Array.Copy(BitConverter.GetBytes(value), 0, result, i * 4, 4);
				}
				return result;
			}

			default:
				return System.Text.Encoding.UTF8.GetBytes(text);
		}
	}

	internal static int Send(string key, byte[] value)
	{
		// 原厂脚本写通信的同一接缝：脚本 → 平台二进制参数（模块 11000）→ 模块内网关写设备。
		// 模块 11000 与网关引擎同处本进程（验收文档第 105 节），键由平台后端直接落到网关运行时；
		// 返回网关错误码（0=成功），非法键/设备不存在/未连接/写失败均为非 0，不伪造成功。
		return ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(
			SevSolution.CommManagerModuleId, key, value);
	}
}
