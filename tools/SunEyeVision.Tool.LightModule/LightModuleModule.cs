using System;
using System.Collections.Generic;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.LightModule;

/// <summary>
/// 光源模块（原厂 Collection/LightModule）。
///
/// 端口与参数声明沿用原厂包（LightModule.xml / …Algorithm.xml / …AlgorithmTab.xml / …Display.xml）。
/// 执行链（原生 LightModule.dll，SHA256 9AD00658…A8043C3，Process @0x18000a790）：
///   读参数与输入覆盖 → 按 OutputType/InputString 判定是否点亮 → 拼 0x2ec 载荷写
///   <c>LightDeviceParamSetTrigger</c> → 依次写 ModuStatus / ChannelNEnable / ChannelNBrightness
///   （亮度越界返回 0xe000030e）。
/// 该模块执行期**不与光源控制器通信**：导入表只有 ModuleFrame / HSlog / CRT，
/// 控制器下发由光源控制侧消费 <c>LightDeviceParamSetTrigger</c>。
/// ModuRunTime 由执行引擎统一上报，模块不重复发布。
/// </summary>
public class LightModuleModule : SevModule
{
	public LightModuleModule(object param)
		: base(param, "LightModule")
	{
	}

	public override void ExecuteModule()
	{
		// LightDevice = index#moduleId#deviceType#guid（参数页 ReservedProperty 同格式）。
		bool deviceSelected = LightModuleAlgorithm.TryParseDevice(
			ReadString("LightDevice"), out int deviceIndex, out _, out int deviceType, out string guid);

		int outputType = ReadInt("OutputType", 1);
		string inputString = ReadOptionalInputString("InputString") ?? string.Empty;
		// 原厂：设备未选时跳过下发（struct[0] < 0）；只有 (OK 且 OutputType=1) 或 (NG 且 OutputType=2) 才下发。
		bool trigger = deviceSelected && LightModuleAlgorithm.ShouldTrigger(outputType, inputString);

		List<LightModuleAlgorithm.ChannelSettings> channels = ReadChannels(deviceType);

		if (trigger)
		{
			byte[] payload = LightModuleAlgorithm.BuildPayload(
				deviceIndex, deviceType, guid, ReadInt("TriggerTime", 500), channels);
			// 原厂 VM_M_SetBinayData(this+0x30, "LightDeviceParamSetTrigger", buf, 0x2ec)：
			// 写模块二进制数据供光源控制侧消费；本轮参数重建，属运行期数据，不标记方案已修改。
			SetRuntimeBinaryParamValue(LightModuleAlgorithm.PayloadKey, payload);
		}

		// 原厂输出顺序：ModuStatus 先写（1=已下发，0=未下发），随后 Enable、Brightness。
		// 亮度越界在中途抛出，此时 ModuStatus 已写入——与原厂 Process 同序。
		PublishInt("ModuStatus", trigger ? 1 : 0);
		for (int i = 0; i < channels.Count; i++)
		{
			PublishIntOrSkip(channels[i].Number, "Enable", channels[i].Enabled ? 1 : 0);
		}
		for (int i = 0; i < channels.Count; i++)
		{
			LightModuleAlgorithm.ValidateBrightness(channels[i].Number, channels[i].Brightness, deviceType);
			PublishIntOrSkip(channels[i].Number, "Brightness", channels[i].Brightness);
		}

		// 原厂仅在设备类型 ∈ [2,6] 时写 LightState/EdgeType/DurationTime（struct+4-2U < 5）。
		// 参数页存的是映射后的 101..114/201，正常编辑路径下该条件不成立——照原件保留。
		if (deviceType >= 2 && deviceType <= 6)
		{
			for (int i = 0; i < channels.Count; i++)
			{
				PublishIntOrSkip(channels[i].Number, "LightState", channels[i].LightState);
				PublishIntOrSkip(channels[i].Number, "EdgeType", channels[i].EdgeType);
				PublishIntOrSkip(channels[i].Number, "DurationTime", channels[i].DurationTime);
			}
		}
	}

	/// <summary>
	/// 组装 8 路通道参数：亮度先取参数、再用 InputChannelNBrightness 输入端口覆盖
	/// （原厂 GetInputInfor 0x180008fa0：取到输入值即覆盖参数值）。
	/// 5..8 路的 LightState/EdgeType/DurationTime 未在 Algorithm.xml 声明，取不到即 0
	/// （原厂 Init 只写通道号，其余 memset 清零）。
	/// </summary>
	private List<LightModuleAlgorithm.ChannelSettings> ReadChannels(int deviceType)
	{
		List<LightModuleAlgorithm.ChannelSettings> channels = new List<LightModuleAlgorithm.ChannelSettings>(LightModuleAlgorithm.ChannelCount);
		for (int number = 1; number <= LightModuleAlgorithm.ChannelCount; number++)
		{
			bool enabled = LightModuleAlgorithm.ParseFlag(ReadString("Channel" + number + "Enable"));
			int brightness = ReadOptionalInputInt("InputChannel" + number + "Brightness")
				?? ReadInt("Channel" + number + "Brightness", 0);
			int lightState = ReadInt("Channel" + number + "LightState", 0);
			int edgeType = ReadInt("Channel" + number + "EdgeType", 0);
			int durationTime = ReadInt("Channel" + number + "DurationTime", 0);
			channels.Add(new LightModuleAlgorithm.ChannelSettings(number, enabled, brightness, lightState, edgeType, durationTime));
		}
		return channels;
	}

	/// <summary>写 <c>Channel{n}{suffix}</c> 输出；声明只到 6 路，7/8 没有端口时跳过（值仍进载荷）。</summary>
	private void PublishIntOrSkip(int channel, string suffix, int value)
	{
		string portName = "Channel" + channel + suffix;
		SevIO port = Outputs[portName];
		if (port == null)
		{
			return;
		}
		PublishOutputValue(port, new object[] { value });
	}

	private void PublishInt(string portName, int value)
	{
		SevIO port = Outputs[portName] ?? throw new InvalidOperationException(
			$"光源模块缺少输出端口 {portName}（检查 LightModule.xml 声明）");
		PublishOutputValue(port, new object[] { value });
	}

	private string ReadString(string key)
	{
		if (!TryGetParam(key, out string value))
		{
			return string.Empty;
		}
		return value ?? string.Empty;
	}

	private int ReadInt(string key, int fallback)
	{
		if (!TryGetParam(key, out string text) || string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}
		if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			throw new InvalidOperationException($"光源模块参数 {key} 不是整数：{text}");
		}
		return value;
	}

	private string ReadOptionalInputString(string portName)
	{
		SevIO port = Inputs[portName];
		if (port == null)
		{
			return null;
		}
		object value = port.GetValue(ExecuteCount, 0);
		return value as string ?? value?.ToString();
	}

	private int? ReadOptionalInputInt(string portName)
	{
		SevIO port = Inputs[portName];
		if (port == null)
		{
			return null;
		}
		object value = port.GetValue(ExecuteCount, 0);
		if (value == null)
		{
			return null;
		}
		return (int)Math.Round(Convert.ToDouble(value, CultureInfo.InvariantCulture));
	}
}
