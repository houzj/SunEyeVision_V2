using System;
using System.Collections.Generic;
using System.Text;

namespace SunEyeVision.Tool.LightModule;

/// <summary>
/// 光源模块的参数校验与下发载荷组装（纯逻辑，便于自测）。
///
/// 全部语义来自原生 <c>LightModule.dll</c>（x86_64，SHA256 9AD00658…A8043C3，导入表只有
/// ModuleFrame/HSlog/CRT——执行期不与光源控制器通信）：
///   入口/工厂      CreateModule 0x18000cc30 → Init 0x180009cf0
///   Process        0x18000a790（读参数结构 → 拼 0x2ec 载荷 → SetBinayData → 写输出）
///   GetParam       0x180009110（键与偏移）、SetParam 0x18000b510（写入与校验）
///   GetInputInfor  0x180008fa0（InputChannelNBrightness 覆盖参数亮度）
///   亮度范围       FUN_180008600（视觉控制器 0..100 / 光源控制器 0..255；类型 7、8 跳过上限）
///
/// 载荷布局（由 Init/SetParam/Process 三处偏移交叉确认，总长 0x2ec）：
///   +0x00 int  设备序号        +0x04 int  设备类型（映射后 101..114/201）
///   +0x08 16B  设备 GUID       +0x18 int  TriggerTime
///   +0x1c 起 8 个通道块，步长 0x2c：通道号(4) / 启用(1) / 亮度(4) / 光源状态(4) / 沿类型(4) / 持续时间(4) / 保留 20B
/// </summary>
public static class LightModuleAlgorithm
{
	/// <summary>下发载荷长度（原厂 Process 的 memcpy_s 长度 0x2ec）。</summary>
	public const int PayloadSize = 0x2EC;

	/// <summary>首个通道块偏移（通道 1）。</summary>
	public const int ChannelFirstOffset = 0x1C;

	/// <summary>通道块步长。</summary>
	public const int ChannelStride = 0x2C;

	/// <summary>通道数（声明只有 6 路输出，但参数与载荷都是 8 路）。</summary>
	public const int ChannelCount = 8;

	/// <summary>下发载荷写入的二进制键（原厂 0x180010680）。</summary>
	public const string PayloadKey = "LightDeviceParamSetTrigger";

	/// <summary>亮度越界错误码（原厂 SetParam/Process 返回 0xe000030e）。</summary>
	public const int BrightnessRangeErrorCode = unchecked((int)0xE000030E);

	/// <summary>设备类型为视觉控制器的集合（原厂 FUN_180008600 判 0 → 0..100）。</summary>
	private static readonly int[] VisionControllerTypes = { 103, 104, 105, 107, 109, 110, 114 };

	/// <summary>
	/// 布尔解析：原厂 SetParam 把输入与字面量 "False" 逐字节比较（6 字节），
	/// 只有正好是 "False" 才为假，其它（含 "0"、"false"、空串）都是真。
	/// </summary>
	public static bool ParseFlag(string text)
	{
		return !string.Equals(text, "False", StringComparison.Ordinal);
	}

	/// <summary>
	/// 解析 LightDevice 参数：参数页写 <c>index#moduleId#deviceType#guid</c>
	/// （参数页 <c>EnumerationLight.GetAllConnectedLightSourceDevices</c> 的 ReservedProperty 同格式）。
	/// 段数不足或序号非数字返回 false（视为未选设备）。
	/// </summary>
	public static bool TryParseDevice(string text, out int index, out int moduleId, out int deviceType, out string guid)
	{
		index = -1;
		moduleId = 0;
		deviceType = 0;
		guid = string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		string[] parts = text.Split('#');
		if (parts.Length < 4
			|| !int.TryParse(parts[0], out index)
			|| !int.TryParse(parts[1], out moduleId)
			|| !int.TryParse(parts[2], out deviceType))
		{
			return false;
		}
		guid = string.Join("#", parts, 3, parts.Length - 3);
		return true;
	}

	/// <summary>
	/// 设备类型的亮度上限：视觉控制器 0..100、光源控制器 0..255；
	/// 旧类型 7、8 原厂跳过 255 上限（代码里 <c>type-7 &lt; 2</c>），这里返回 <see cref="int.MaxValue"/>。
	/// </summary>
	public static int GetBrightnessUpperBound(int deviceType)
	{
		if (deviceType == 7 || deviceType == 8)
		{
			return int.MaxValue;
		}
		return Array.IndexOf(VisionControllerTypes, deviceType) >= 0 ? 100 : 255;
	}

	/// <summary>亮度必须落在 0..<see cref="GetBrightnessUpperBound"/>，否则抛带原厂错误码的异常。</summary>
	public static void ValidateBrightness(int channel, int brightness, int deviceType)
	{
		int upper = GetBrightnessUpperBound(deviceType);
		if (brightness < 0 || brightness > upper)
		{
			throw new InvalidOperationException(
				$"光源通道{channel}亮度越界：{brightness}（设备类型 {deviceType} 允许 0..{upper}，"
				+ $"错误码 0x{BrightnessRangeErrorCode:X8}）");
		}
	}

	/// <summary>
	/// 本次是否点亮：原厂在 Process 里把 InputString 与 "OK"/"NG" 比较，
	/// 只有 (OK 且 OutputType=1) 或 (NG 且 OutputType=2) 才下发，其它情况跳过下发、ModuStatus=0。
	/// </summary>
	public static bool ShouldTrigger(int outputType, string inputString)
	{
		if (string.Equals(inputString, "OK", StringComparison.Ordinal))
		{
			return outputType == 1;
		}
		if (string.Equals(inputString, "NG", StringComparison.Ordinal))
		{
			return outputType == 2;
		}
		return false;
	}

	/// <summary>单通道参数（对应原厂 0x2c 通道块的已声明字段）。</summary>
	public readonly struct ChannelSettings
	{
		public ChannelSettings(int number, bool enabled, int brightness, int lightState, int edgeType, int durationTime)
		{
			Number = number;
			Enabled = enabled;
			Brightness = brightness;
			LightState = lightState;
			EdgeType = edgeType;
			DurationTime = durationTime;
		}

		public int Number { get; }

		public bool Enabled { get; }

		public int Brightness { get; }

		public int LightState { get; }

		public int EdgeType { get; }

		public int DurationTime { get; }
	}

	/// <summary>
	/// 组装下发载荷：头 0x1c 字节 + 8 个 0x2c 通道块，其余保持 0
	/// （原厂载荷 0x168 之后未见写入，属未确认区，这里同样清零）。
	/// GUID 按 UTF-8 写入 16 字节，超长截断、不足补 0（原厂 memcpy_s 16 字节）。
	/// </summary>
	public static byte[] BuildPayload(int deviceIndex, int deviceType, string guid, int triggerTime, IReadOnlyList<ChannelSettings> channels)
	{
		if (channels == null)
		{
			throw new ArgumentNullException(nameof(channels));
		}
		if (channels.Count > ChannelCount)
		{
			throw new ArgumentException($"光源通道数不能超过 {ChannelCount}，实际 {channels.Count}", nameof(channels));
		}
		byte[] payload = new byte[PayloadSize];
		WriteInt32(payload, 0x00, deviceIndex);
		WriteInt32(payload, 0x04, deviceType);
		WriteGuid(payload, 0x08, guid);
		WriteInt32(payload, 0x18, triggerTime);
		for (int i = 0; i < channels.Count; i++)
		{
			ChannelSettings channel = channels[i];
			int baseOffset = ChannelFirstOffset + i * ChannelStride;
			WriteInt32(payload, baseOffset + 0x00, channel.Number);
			payload[baseOffset + 0x04] = channel.Enabled ? (byte)1 : (byte)0;
			WriteInt32(payload, baseOffset + 0x08, channel.Brightness);
			WriteInt32(payload, baseOffset + 0x0C, channel.LightState);
			WriteInt32(payload, baseOffset + 0x10, channel.EdgeType);
			WriteInt32(payload, baseOffset + 0x14, channel.DurationTime);
		}
		return payload;
	}

	private static void WriteInt32(byte[] buffer, int offset, int value)
	{
		buffer[offset] = (byte)value;
		buffer[offset + 1] = (byte)(value >> 8);
		buffer[offset + 2] = (byte)(value >> 16);
		buffer[offset + 3] = (byte)(value >> 24);
	}

	private static void WriteGuid(byte[] buffer, int offset, string guid)
	{
		if (string.IsNullOrEmpty(guid))
		{
			return;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(guid);
		int count = Math.Min(bytes.Length, 16);
		Array.Copy(bytes, 0, buffer, offset, count);
	}
}
