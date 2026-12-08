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
/// 模块脚本访问变量系统的通道尚未接入（依赖平台变量管理器在服务端的接口），调用即显式报错。
/// </summary>
public sealed class VarModule
{
	internal static readonly VarModule Unavailable = new VarModule();

	private VarModule()
	{
	}

	/// <summary>读变量值（原厂 <c>VarModule.GetValue</c>）。</summary>
	public object GetValue(string param)
	{
		throw new NotSupportedException(
			$"脚本读取变量 {param} 的通道尚未接入：依赖平台变量管理器在服务端的读写接口。");
	}

	/// <summary>写变量值（原厂 <c>VarModule.SetValue</c>）。</summary>
	public int SetValue(string param, string paramValue)
	{
		throw new NotSupportedException(
			$"脚本写入变量 {param} 的通道尚未接入：依赖平台变量管理器在服务端的读写接口。");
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
			$"脚本取通信设备 {deviceID} 的通道尚未接入：依赖通信网关在服务端的发送接口。");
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
		throw new NotSupportedException("脚本向通信设备发送数据的通道尚未接入。");
	}

	/// <summary>按设备发送字节（原厂 <c>CommDevice.SendData</c>）。</summary>
	public int SendData(byte[] databytes, DataType dataType)
	{
		throw new NotSupportedException("脚本向通信设备发送数据的通道尚未接入。");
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
		throw new NotSupportedException("脚本向通信地址发送数据的通道尚未接入。");
	}

	/// <summary>按地址发送字节（原厂 <c>DeviceAddress.SendData</c>）。</summary>
	public int SendData(byte[] databytes, DataType dataType)
	{
		throw new NotSupportedException("脚本向通信地址发送数据的通道尚未接入。");
	}
}
