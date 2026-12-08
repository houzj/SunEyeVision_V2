using System;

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
/// 通信模块（原厂 <c>Script.Methods.GlobalCommModule</c>）。
/// 模块脚本访问通信网关的通道尚未接入，取设备即显式报错。
/// 依赖：脚本在平台服务端进程执行，网关在主程序进程；写请求需要「服务端 → 客户端网关」的跨进程通道
/// （原厂由平台内核 <c>CClientManager::PF_SetBinaryData</c> 拼 <c>WriteXxx-{dev}#{addr}</c> 后经 SM_SetBinaryData 下发，
/// 证据见验收文档第 29/50 节）。
/// </summary>
public sealed class GlobalCommModule
{
	internal static readonly GlobalCommModule Unavailable = new GlobalCommModule();

	private GlobalCommModule()
	{
	}

	/// <summary>按设备 ID 取设备（原厂 <c>GlobalCommModule.GetDevice</c>）。</summary>
	public CommDevice GetDevice(int deviceID)
	{
		throw new NotSupportedException(
			$"脚本取通信设备 {deviceID} 的通道尚未接入：写请求需要服务端到客户端网关的跨进程通道。");
	}
}

/// <summary>通信设备（原厂 <c>Script.Methods.CommDevice</c>）。</summary>
public sealed class CommDevice
{
	internal CommDevice()
	{
	}

	/// <summary>按地址 ID 取地址（原厂 <c>CommDevice.GetAddress</c>）。</summary>
	public DeviceAddress GetAddress(int addressID)
	{
		throw new NotSupportedException($"脚本取通信地址 {addressID} 的通道尚未接入。");
	}

	/// <summary>按设备发送字符串（原厂 <c>CommDevice.SendData</c>）。</summary>
	public int SendData(string data, DataType dataType)
	{
		throw new NotSupportedException("脚本向通信设备发送数据的通道尚未接入：写请求需要服务端到客户端网关的跨进程通道。");
	}

	/// <summary>按设备发送字节（原厂 <c>CommDevice.SendData</c>）。</summary>
	public int SendData(byte[] databytes, DataType dataType)
	{
		throw new NotSupportedException("脚本向通信设备发送数据的通道尚未接入：写请求需要服务端到客户端网关的跨进程通道。");
	}
}

/// <summary>通信地址（原厂 <c>Script.Methods.DeviceAddress</c>）。</summary>
public sealed class DeviceAddress
{
	internal DeviceAddress()
	{
	}

	/// <summary>按地址发送字符串（原厂 <c>DeviceAddress.SendData</c>）。</summary>
	public int SendData(string strSend, DataType dataType)
	{
		throw new NotSupportedException("脚本向通信地址发送数据的通道尚未接入：写请求需要服务端到客户端网关的跨进程通道。");
	}

	/// <summary>按地址发送字节（原厂 <c>DeviceAddress.SendData</c>）。</summary>
	public int SendData(byte[] databytes, DataType dataType)
	{
		throw new NotSupportedException("脚本向通信地址发送数据的通道尚未接入：写请求需要服务端到客户端网关的跨进程通道。");
	}
}
