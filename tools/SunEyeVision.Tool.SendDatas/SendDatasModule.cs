using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Tool.SendDatas;

/// <summary>
/// 发送数据模块（原厂 Communication/SendDatasModule）。
///
/// 证据：
///   · 端口：modules/Communication/SendDatasModule/SendDatasModule.xml:32-195（SendData1..32 字符串输入、
///     InputImage1..16 图像组合输入）、:196-202（输出 ModuRunTime / SendData / ModuStatus）；
///   · 参数：SendDatasModuleAlgorithm.xml:3-398（OutputType/DataCenter/CommunicationModuleID/GlobalVar/
///     FunctionCode=4/HexSend/HexToHexSend/End*/Split*/VisionDeviceType/SendEventId/IODeviceID/
///     IOSendData8 与 Data1..16、GlobalVar1..16、ModbusItem1..16、PLCItem1..16、BasicItem1..16 行）；
///   · 参数页：SendDatasModuleAlgorithmTab.xml:3-2848；
///   · 执行链：SendDatasModule.dll @0x18000bcf0（CMyAlgorithmManager::Process）按 OutputType 分派：
///     0 → 组队列帧（键 "DataQueue"）、1 → 通信设备（键 WriteString-/WriteBytes-/WriteBlend-/WriteInt-/
///     WriteFloat-）、2 → 变量（键 "GlobalValueIndex" + "G%d-%s"/"L%d-%s"）、
///     3 → 视觉控制器（键 "ControllerIO-&lt;设备&gt;-&lt;…&gt;"）、4 → 发送事件（键 "WriteSendEvent-&lt;设备&gt;"）；
///   · 组帧细节：@0x180014de0（GenerateMsg_Basic，HexSend 决定 WriteString-/WriteBytes-，Split/End 拼接）。
///
/// 实现范围（与本仓既有接缝对齐，缺接缝处显式失败，不假成功）：
///   1) OutputType=1 + 设备类型 Serial/TCPClient/TCPServer/UDP：按 BasicItem1..16（参数页 BasicSend 行，
///      默认 BasicItem1#SendData1#1，Algorithm.xml:199-202）取 SendData&lt;n&gt; 端口值，走真实写链
///      <c>ModuleManager.SetBinaryData(SevSolution.CommManagerModuleId, "WriteString-/WriteBytes-&lt;设备&gt;", …)</c>
///      （SevCommManagerModule.SetString/SetBytes，SevCommManagerModule.cs:36-116；模块 11000 与网关引擎
///      同进程，键由 SevCorePlatformBackend.SetBinaryParam 直接落网关运行时，SevCorePlatformBackend.cs:2146）；
///   2) OutputType=2：按 GlobalVar1..16 行逐行写变量表（SevScriptVariableChannel.WriteValue，真实的变量模块
///      二进制参数入口）；
///   3) OutputType=0（数据队列）、3（视觉控制器 IO）、4（发送事件）以及 1 的 Modbus/PLC 设备分支：
///      本仓没有对应写接缝，抛 NotSupportedException 并在交付报告登记；帧组装逻辑已实现并被单元测试覆盖。
/// </summary>
public class SendDatasModule : SevModule
{
	public SendDatasModule(object param)
		: base(param, "SendDatasModule")
	{
	}

	protected override void OnModuleCreated()
	{
		// 原厂 SendDatasParam 构造时建立 16 个图像输入项与 IgnoreErroneousDataEnable
		// （artifacts/decompile/Communication-SendDatas/SendDatasModuleCs.decompiled.cs:281-301）。
		_ = new SendDatasParam(ID);
	}

	public override void ExecuteModule()
	{
		SevIO runTimePort = Outputs["ModuRunTime"] ?? throw new InvalidOperationException(
			"发送数据缺少输出端口 ModuRunTime（检查 SendDatasModule.xml 声明）");
		SevIO sendDataPort = Outputs["SendData"] ?? throw new InvalidOperationException(
			"发送数据缺少输出端口 SendData（检查 SendDatasModule.xml 声明）");
		SevIO statusPort = Outputs["ModuStatus"] ?? throw new InvalidOperationException(
			"发送数据缺少输出端口 ModuStatus（检查 SendDatasModule.xml 声明）");

		Stopwatch watch = Stopwatch.StartNew();
		SendDatasRequest request;
		try
		{
			request = SendDatasLogic.ParseRequest(key => Params[key]);
		}
		catch (Exception)
		{
			watch.Stop();
			PublishOutputValue(runTimePort, new object[] { (float)watch.Elapsed.TotalMilliseconds });
			PublishOutputValue(sendDataPort, new object[] { string.Empty });
			PublishOutputValue(statusPort, new object[] { 0 });
			ReportedResultOk = false;
			throw;
		}

		string sent = string.Empty;
		try
		{
			switch (request.Source)
			{
				case SendDataSource.Communication:
					sent = SendToCommunication(request);
					break;
				case SendDataSource.GlobalVariable:
					sent = SendToVariables(request);
					break;
				case SendDataSource.DataQueue:
					throw new NotSupportedException(
						"发送数据 OutputType=DataQueue 未实现：原厂把组好的帧写进数据队列模块" +
						"（SendDatasModule.dll @0x18000bcf0 的 OutputType=0 分支，键 \"DataQueue\"），" +
						"本仓尚无数据队列写接缝（只有读侧 GetBinaryDataForDataqueue）。" +
						"帧组装（Data1..16 行 + Split/End）已在 SendDatasLogic 实现并被单元测试覆盖。");
				case SendDataSource.VisionController:
					throw new NotSupportedException(
						"发送数据 OutputType=Vision Controller 未实现：原厂按 IOControllerType 拼 " +
						"\"ControllerIO-<设备>-<IO 项>\" 写键（SendDatasModule.dll @0x18000bcf0 的 OutputType=3 分支，" +
						"字符串表 ControllerIO- @0x18001c938），本仓没有视觉控制器 IO 写接缝；" +
						"参数页 IOSendData4/7/8/16/20 与 VisionDeviceType 仅作声明保留。");
				case SendDataSource.SendEvent:
					throw new NotSupportedException(
						"发送数据 OutputType=Send Event 未实现：原厂拼 \"WriteSendEvent-<设备>\" 键并按发送事件参数" +
						"（SendEventRule / 事件输入结构）写（SendDatasModule.dll @0x18000bcf0 的 OutputType=4 分支，" +
						"字符串表 WriteSendEvent- @0x18001c948），本仓发送事件写通道未接到该键。");
				default:
					throw new InvalidOperationException($"发送数据 OutputType={request.Source} 未取证");
			}
		}
		catch (Exception)
		{
			watch.Stop();
			PublishOutputValue(runTimePort, new object[] { (float)watch.Elapsed.TotalMilliseconds });
			PublishOutputValue(sendDataPort, new object[] { string.Empty });
			PublishOutputValue(statusPort, new object[] { 0 });
			ReportedResultOk = false;
			throw;
		}

		watch.Stop();
		PublishOutputValue(runTimePort, new object[] { (float)watch.Elapsed.TotalMilliseconds });
		PublishOutputValue(sendDataPort, new object[] { sent });
		PublishOutputValue(statusPort, new object[] { 1 });
		ReportedResultOk = true;
	}

	/// <summary>
	/// OutputType=1：按设备类型走真实写通道。
	/// 设备类型取自 CommunicationModuleID 管道地址第 3 段（EnumerationCommunication.cs:297-314）。
	/// </summary>
	private string SendToCommunication(SendDatasRequest request)
	{
		if (request.DeviceId <= 0)
		{
			throw new InvalidOperationException(
				"发送数据 OutputType=Communication 需要选择通信设备：参数 CommunicationModuleID 为空或设备序号无效" +
				$"（当前值 \"{request.CommunicationModuleId}\"）。原厂同分支返回 0xE0000001（SendDatasModule.dll @0x18000bcf0）。");
		}
		if (LooksLikeModbusOrPlc(request))
		{
			throw new NotSupportedException(
				$"发送数据 OutputType=Communication 的设备类型 \"{DescribeDeviceType(request)}\" 未实现：" +
				"原厂按设备类型码 0x10/0x20/0x40 分别拼 WriteBlend-/WriteInt-/WriteFloat- 写键并按 " +
				"ModbusItem<n>/PLCItem<n> 地址行逐个写寄存器（SendDatasModule.dll @0x18000bcf0 → " +
				"@0x1800135c0 / @0x180014090），本仓尚未迁移寄存器地址映射与功能码 0x10 组包。");
		}
		if (!SendDatasLogic.IsBasicDevice(request.DeviceType))
		{
			throw new NotSupportedException(
				$"发送数据 OutputType=Communication 的设备类型未取证：\"{DescribeDeviceType(request)}\"。" +
				"已取证可写的是透传类型 Serial/TCPClient/TCPServer/UDP（原生设备类型码 1/2/4/8，" +
				"SendDatasModule.dll @0x18000bcf0）；其余类型需先补设备族写实现。");
		}

		List<SendFrameValue> frames = ReadRowFrames(request.BasicItems, request.IgnoreErroneousData);
		if (frames.Count == 0)
		{
			throw new InvalidOperationException(
				"发送数据 OutputType=Communication 没有可发送的行：参数页 BasicItem1..16 未启用任何一行" +
				"（行值第 3 段为 1 表示启用；默认值为 BasicItem1#SendData1#1，SendDatasModuleAlgorithm.xml:199-202）。");
		}

		if (request.HexSend)
		{
			byte[] payload = SendDatasLogic.BuildBinaryFrame(frames, request.EndEnable, request.EndInfo);
			SendDatasLogic.EnsureCommLength(payload.Length);
			string key = SendDatasLogic.BuildCommunicationWriteKey(request.DeviceId, binary: true);
			WriteBinaryKey(key, payload);
			return SendDatasLogic.BytesToHexText(payload);
		}

		string[] values = new string[frames.Count];
		for (int i = 0; i < frames.Count; i++)
		{
			values[i] = frames[i].Text;
		}
		string text = SendDatasLogic.BuildTextFrame(values, request.SplitEnable, request.SplitInfo, request.EndEnable, request.EndInfo);
		SendDatasLogic.EnsureCommLength(text.Length);
		string textKey = SendDatasLogic.BuildCommunicationWriteKey(request.DeviceId, binary: false);
		WriteBinaryKey(textKey, StringUtil.UTF8GetBytes(text));
		return text;
	}

	/// <summary>
	/// OutputType=2：逐行写变量表。行值第 5 段 <c>&lt;模块ID&gt;+&lt;变量名&gt;</c> 决定目标模块
	/// （SendDatasModuleControl.decompiled.cs:2044-2063）。
	/// </summary>
	private string SendToVariables(SendDatasRequest request)
	{
		IReadOnlyList<SendDataItem> items = SendDatasLogic.AddedItems(request.GlobalVarItems);
		if (items.Count == 0)
		{
			throw new InvalidOperationException(
				"发送数据 OutputType=VariableManager 没有可发送的行：参数页 GlobalVar1..16 未启用任何一行" +
				"（SendDatasModuleControl.decompiled.cs:1993-2021）。");
		}
		List<string> written = new List<string>(items.Count);
		foreach (SendDataItem item in items)
		{
			(int moduleId, string name) = ParseVariableAddress(item.VariableAddress, item.Name);
			List<SendFrameValue> rowValues = ReadRowFrames(new[] { item }, request.IgnoreErroneousData);
			string value = rowValues.Count == 0 ? string.Empty : rowValues[0].Text;
			if (value.Length > SendDatasLogic.VarValueLengthLimit)
			{
				throw new InvalidOperationException(
					$"发送数据：变量 {name} 的值长度 {value.Length} 超过上限 {SendDatasLogic.VarValueLengthLimit}" +
					"（GetValueLen.cfg 的 Var 值）");
			}
			int code = SevScriptVariableChannel.WriteValue((uint)moduleId, name, value);
			if (code != 0)
			{
				throw new InvalidOperationException(
					$"发送数据：写变量 {name} 失败（模块 {moduleId}，错误码 0x{code:X8}）。" +
					"变量不存在时按原厂口径失败，不静默新建。");
			}
			written.Add(value);
		}
		return string.Join(request.SplitEnable ? SendDatasLogic.NormalizeSplitInfo(request.SplitInfo) : string.Empty, written);
	}

	private static (int ModuleId, string Name) ParseVariableAddress(string address, string rowName)
	{
		if (string.IsNullOrWhiteSpace(address))
		{
			throw new InvalidOperationException(
				$"发送数据行 {rowName} 缺少变量地址段（应为 \"<模块ID>+<变量名>\"，见 SendDatasModuleControl.decompiled.cs:2044-2063）");
		}
		int plus = address.IndexOf('+');
		if (plus <= 0 || plus == address.Length - 1)
		{
			throw new InvalidOperationException($"发送数据行 {rowName} 的变量地址格式不正确：{address}");
		}
		if (!int.TryParse(address.Substring(0, plus).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int moduleId)
			|| moduleId <= 0)
		{
			throw new InvalidOperationException($"发送数据行 {rowName} 的变量模块 ID 无效：{address}");
		}
		return (moduleId, address.Substring(plus + 1).Trim());
	}

	/// <summary>
	/// 逐行取输入端口值：端口名 = "SendData" + 行名尾号（BasicItem3 → SendData3），
	/// 对应参数页每行触发器写死的 SetFilterSourceOperation 参数（AlgorithmTab.xml:1093-1094 同形）。
	/// 行值第 4 段是取值下标（原厂 QueueItemList，Control:4812-4836）；Basic 行没有该段，取 0。
	/// 值类型取端口声明类型（原厂从输入值本身取类型码 1..4，SendDatasModule.dll @0x180014de0）。
	/// </summary>
	private List<SendFrameValue> ReadRowFrames(IReadOnlyList<SendDataItem> items, bool ignoreErroneousData)
	{
		List<SendFrameValue> frames = new List<SendFrameValue>();
		foreach (SendDataItem item in SendDatasLogic.AddedItems(items))
		{
			int ordinal = SendDatasLogic.RowOrdinal(item.Name);
			if (ordinal > SendDatasParam.MaxStringPortCount)
			{
				throw new InvalidOperationException($"发送数据行 {item.Name} 的端口序号超出声明范围 SendData1..32");
			}
			SevIO port = Inputs["SendData" + ordinal.ToString(CultureInfo.InvariantCulture)];
			if (port == null)
			{
				if (ignoreErroneousData)
				{
					continue;
				}
				throw new InvalidOperationException(
					$"发送数据行 {item.Name} 对应的输入端口 SendData{ordinal} 不存在（检查 SendDatasModule.xml:34-65）");
			}
			int count = port.GetValueCount();
			if (count == 0)
			{
				if (ignoreErroneousData)
				{
					continue;
				}
				throw new InvalidOperationException(
					$"发送数据行 {item.Name} 的输入端口 SendData{ordinal} 没有值（上游未赋值/未执行）：" +
					"原厂同情形返回 0xE0000314（SendDatasModule.dll @0x18000bcf0 的 VmModule_Common_GetInputValue 失败分支）");
			}
			int index = item.Index >= 0 && item.Index < count ? item.Index : 0;
			object raw = port.GetValue(ExecuteCount, index);
			SendValueType type = MapValueType(port.TypeName, item.Name);
			string text = raw?.ToString() ?? string.Empty;
			frames.Add(new SendFrameValue
			{
				Type = type,
				Text = text,
				Bytes = type == SendValueType.Byte ? SendDatasLogic.HexTextToBytes(text) : null
			});
		}
		return frames;
	}

	private static SendValueType MapValueType(string typeName, string rowName)
	{
		switch ((typeName ?? string.Empty).Trim().ToLowerInvariant())
		{
			case "string":
				return SendValueType.String;
			case "int":
				return SendValueType.Int;
			case "float":
			case "double":
				return SendValueType.Float;
			case "byte":
				return SendValueType.Byte;
			default:
				throw new InvalidOperationException(
					$"发送数据行 {rowName} 的输入端口类型 \"{typeName}\" 未取证（原厂类型码仅 string/int/float/byte 四种）");
		}
	}

	/// <summary>
	/// 真实写入口：与读侧对称的平台写接缝（SevCommManagerModule.SetString/SetBytes，
	/// SevCommManagerModule.cs:36-116）。模块 11000 与网关引擎同进程，键由平台后端直接落网关（验收文档第 105 节）。
	/// </summary>
	private void WriteBinaryKey(string key, byte[] payload)
	{
		int code = ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(
			SevSolution.CommManagerModuleId, key, payload);
		if (code != 0)
		{
			throw new InvalidOperationException($"发送数据：写通信设备失败（键 {key}，错误码 0x{code:X8}）");
		}
	}

	/// <summary>
	/// 设备是否属于 Modbus/PLC 族：设备类型名命中，或参数页已配置 ModbusItem/PLCItem 地址行。
	/// </summary>
	private static bool LooksLikeModbusOrPlc(SendDatasRequest request)
	{
		string type = (request.DeviceType ?? string.Empty).Trim();
		if (type.Equals("Modbus", StringComparison.OrdinalIgnoreCase)
			|| type.Equals("PLC", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return SendDatasLogic.AddedItems(request.ModbusItems).Count > 0
			|| SendDatasLogic.AddedItems(request.PlcItems).Count > 0;
	}

	private static string DescribeDeviceType(SendDatasRequest request)
	{
		return string.IsNullOrWhiteSpace(request.DeviceType) ? "(未声明)" : request.DeviceType;
	}
}
