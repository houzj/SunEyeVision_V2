using System;
using System.Globalization;
using Opc.Ua;
using SunEyeVision.GateWay.CommonLib;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// OPC UA 客户端驱动：按地址节点读一次值。
/// <para>
/// 地址参数（键 <c>{addressId}#{name}</c>，声明见 <c>modules/GateWay/Module/OpcUaModule/</c>）：
/// <c>NodeId</c>（UA 节点文本，如 <c>ns=2;s=Demo.Static.Scalar.Double</c>）、
/// <c>ValueType</c>（1=Bool 2=Int16 3=UInt16 4=Int32 5=UInt32 6=Float 7=Double 8=String 9=ByteString）、
/// <c>ArrayLength</c>（元素个数）、<c>SoftElementNum</c>（框架缓冲单位，可用字节上限 = 20×N）、
/// <c>OverTime</c>（单次读超时毫秒）。
/// </para>
/// <para>
/// 新增能力，非原厂对标：原厂通信网关不支持 OPC UA；本批只实现 Read 服务路径，
/// 订阅推送（SamplingInterval / Deadband）未实现，参数页也不暴露，避免配了却不生效。
/// </para>
/// </summary>
internal sealed class SevOpcUaDeviceDriver : SevGatewayDeviceDriver
{
	internal override int Read(SevGatewayModuleEntry entry, SevGatewayTransport transport,
		int addressId, int dataSize, out byte[] data)
	{
		data = null;
		if (addressId < 0)
		{
			// 设备级（无地址）读取没有节点语义，保持透传取队列。
			data = transport.TakeReceived(dataSize);
			return SevGatewayRuntime.Ok;
		}
		if (!(transport is SevOpcUaTransport session))
		{
			LogHelper.objLog.Error($"[网关 OPC UA] 模块 {entry.Name} 的传输类型为 {transport.GetType().Name}，不是 OPC UA 会话。");
			return SevGatewayRuntime.InvalidParam;
		}

		string nodeIdText = GetAddressString(entry, addressId, "NodeId", null);
		if (string.IsNullOrEmpty(nodeIdText))
		{
			LogHelper.objLog.Error($"[网关 OPC UA] 地址 {addressId}（设备={entry.Name}）未配置 NodeId，无法读取。");
			return SevGatewayRuntime.InvalidParam;
		}
		int valueType = GetAddressInt(entry, addressId, "ValueType", 0);
		int arrayLength = GetAddressInt(entry, addressId, "ArrayLength", 1);
		int softElementNum = Math.Clamp(GetAddressInt(entry, addressId, "SoftElementNum", 8), 1, 2048);
		int overTime = Math.Clamp(GetAddressInt(entry, addressId, "OverTime", 2000), 50, 60000);

		// ValueType=0 表示「自动」：按服务器节点的 DataType/ValueRank 现场识别，
		// 免得用户在地址里手选类型（选错就 BadTypeMismatch）。
		if (valueType <= 0)
		{
			int detectedType;
			int detectedLength;
			if (session.ReadNodeInfo(nodeIdText, out detectedType, out detectedLength,
				out _, out _, out _, out string infoError) != 0)
			{
				LogHelper.objLog.Error($"[网关 OPC UA] 地址 {addressId} 自动识别类型失败 节点={nodeIdText}：{infoError}");
				return SevGatewayRuntime.InvalidParam;
			}
			valueType = detectedType;
			if (detectedLength != 0)
			{
				arrayLength = detectedLength;
			}
		}
		if (arrayLength == 0)
		{
			arrayLength = 1;
		}

		// 框架按 SoftElementNum 申请缓冲，运行时上限是 20×N 字节；超出自检直接报错，不静默截断。
		int elementSize = SevOpcUaValueCodec.GetElementSize(valueType);
		if (elementSize > 0)
		{
			long need = (long)elementSize * arrayLength;
			long capacity = 20L * softElementNum;
			if (need > capacity)
			{
				LogHelper.objLog.Error(
					$"[网关 OPC UA] 地址 {addressId}（设备={entry.Name}）需要 {need} 字节，可用 {capacity} 字节（SoftElementNum={softElementNum}）；请调大 SoftElementNum。");
				return SevGatewayRuntime.InvalidParam;
			}
		}

		DataValue value;
		try
		{
			value = session.ReadNode(nodeIdText, overTime);
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error($"[网关 OPC UA] 地址 {addressId} 节点 {nodeIdText} 读取失败：{ex.Message}");
			return SevGatewayRuntime.InvalidParam;
		}

		if (value == null || StatusCode.IsBad(value.StatusCode))
		{
			LogHelper.objLog.Error(
				$"[网关 OPC UA] 地址 {addressId} 节点 {nodeIdText} 返回质量码 {value?.StatusCode}，按失败处理（不伪造 0）。");
			return SevGatewayRuntime.InvalidParam;
		}

		if (!SevOpcUaValueCodec.TryEncode(value.Value, valueType, arrayLength, out byte[] payload, out string reason))
		{
			LogHelper.objLog.Error($"[网关 OPC UA] 地址 {addressId} 节点 {nodeIdText} 编码失败：{reason}");
			return SevGatewayRuntime.InvalidParam;
		}
		if (payload.Length > dataSize)
		{
			LogHelper.objLog.Error(
				$"[网关 OPC UA] 地址 {addressId} 编码结果 {payload.Length} 字节超过调用方缓冲 {dataSize}，拒绝截断。");
			return SevGatewayRuntime.InvalidParam;
		}
		data = payload;
		return SevGatewayRuntime.Ok;
	}

	private static int GetAddressInt(SevGatewayModuleEntry entry, int addressId, string name, int fallback)
	{
		if (entry.Params.TryGetValue(addressId + "#" + name, out string value)
			&& !string.IsNullOrEmpty(value)
			&& int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
		{
			return parsed;
		}
		return fallback;
	}

	private static string GetAddressString(SevGatewayModuleEntry entry, int addressId, string name, string fallback)
	{
		if (entry.Params.TryGetValue(addressId + "#" + name, out string value) && !string.IsNullOrEmpty(value))
		{
			return value;
		}
		return fallback;
	}
}
