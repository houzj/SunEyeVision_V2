using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SunEyeVision.Tool.CameraIO;

/// <summary>相机类型（原厂 CameraIOParam.CameraTypeEnum，CameraIOModuleCs.decompiled.cs:115-129）。</summary>
internal enum CameraTypeValue
{
	CommonCamera = 1,
	SmartCamera = 2,
	DalsaCamera = 3
}

/// <summary>输出类型（原厂 CameraIOParam.IOOutTypeEnum，CameraIOModuleCs.decompiled.cs:149-159）。</summary>
internal enum IOOutTypeValue
{
	Ok = 1,
	Ng = 2
}

/// <summary>有效电平（原厂已 [Obsolete]，CameraIOModuleCs.decompiled.cs:134-144、216-230）。</summary>
internal enum IOEnableElectricalLevelValue
{
	High = 1,
	Low = 2
}

/// <summary>相机IO通信的已解析参数（默认值来自 CameraIOModuleAlgorithm.xml:3-30）。</summary>
internal sealed class CameraIOParameters
{
	public CameraTypeValue CameraType { get; set; }

	public bool DurationTimeEnable { get; set; }

	public int IODurationTime { get; set; }

	public IOEnableElectricalLevelValue IOEnableElectricalLevel { get; set; }

	public IOOutTypeValue IOOutType { get; set; }

	public int CameraID { get; set; }
}

/// <summary>一条 IO 输出条件：输入端口名、订阅到的字符串、是否满足触发条件。</summary>
internal sealed class CameraIOCondition
{
	public string InputName { get; set; }

	public string Value { get; set; }

	public bool Invert { get; set; }
}

/// <summary>执行计划：全部条件、结果字符串、持续时间与每条线是否反转。</summary>
internal sealed class CameraIOPlan
{
	public IReadOnlyList<CameraIOCondition> Conditions { get; set; }

	public string StrResult { get; set; }

	public bool ResultOk { get; set; }

	public int DurationMilliseconds { get; set; }
}

/// <summary>
/// 相机IO通信的纯逻辑（不接触相机/网关，便于单测）。
///
/// 证据：
///   · 端口与参数声明：modules/Communication/CameraIOModule/CameraIOModule.xml:29-36（io1,io2,io0,io3,io4）、
///     CameraIOModuleAlgorithm.xml:3-30（IOOutType/DurationTimeEnable/IODurationTime/CameraType/CameraID）；
///   · 参数页显隐：CameraIOModuleAlgorithmTab.xml:8-152（五个 IO 条件）、181-244（相机类型触发器）、
///     245-284（持续时间）、285-307（已弃用电平）、308-329（输出类型）；
///   · 原生 Process：CameraIOModule.dll sha256 3c44541f…，CCameraIOModule::Process
///     （Ghidra 0x18000ae60）按相机类型循环 <c>sprintf("io%d")</c> 读订阅字符串：
///       普通相机从 io1 到 io2（2 路），智能相机从 io0 到 io2（3 路），线阵按手册 4 路取 io0..io3
///       （原生 io%d 循环实际覆盖 io0..io4 共 5 个条件槽，手册 .tools/vm-manual.txt:17102-17108 写 4 路，
///       差异见 DalsaCameraInputs 注释与交付报告）；
///       订阅串严格等于 "OK"/"NG" 才触发，且与 IOOutType（1=OK 时输出、2=NG 时输出）一致才反转；
///       否则该路不反转；
///   · 结果：手册 .tools/vm-manual.txt:17115-17118「所有条件项结果都为 OK 则为 OK，否则为 NG」。
/// </summary>
internal static class CameraIOLogic
{
	internal const string CameraTypeKey = "CameraType";

	internal const string DurationTimeEnableKey = "DurationTimeEnable";

	internal const string IODurationTimeKey = "IODurationTime";

	internal const string IOEnableElectricalLevelKey = "IOEnableElectricalLevel";

	internal const string IOOutTypeKey = "IOOutType";

	internal const string CameraIDKey = "CameraID";

	internal const string ResultOkText = "OK";

	internal const string ResultNgText = "NG";

	private static readonly string[] CommonCameraInputs = { "io1", "io2" };

	private static readonly string[] SmartCameraInputs = { "io0", "io1", "io2" };

	// 手册：线阵相机 4 个 IO 输出信号（.tools/vm-manual.txt:17102-17108）；原生 Process 的 io%d
	// 循环覆盖 io0..io4（5 个条件槽），与手册「4 路」不一致。本实现按任务要求/手册取 4 路
	// io0..io3，io4 条件槽保留声明但暂不参与求值；差异已记录在交付报告，待原机取证后再定。
	private static readonly string[] DalsaCameraInputs = { "io0", "io1", "io2", "io3" };

	/// <summary>按声明默认值解析参数；值非法时抛出配置错误，不静默回退。</summary>
	internal static CameraIOParameters Parse(Func<string, string> read)
	{
		if (read == null)
		{
			throw new ArgumentNullException(nameof(read));
		}
		int cameraTypeValue = ParseInt(read(CameraTypeKey), 1, CameraTypeKey);
		if (cameraTypeValue < (int)CameraTypeValue.CommonCamera || cameraTypeValue > (int)CameraTypeValue.DalsaCamera)
		{
			throw new InvalidOperationException(
				$"相机IO通信参数 CameraType={cameraTypeValue} 非法，取值只能是 1(普通)/2(智能)/3(线阵)");
		}
		int outTypeValue = ParseInt(read(IOOutTypeKey), 2, IOOutTypeKey);
		if (outTypeValue != (int)IOOutTypeValue.Ok && outTypeValue != (int)IOOutTypeValue.Ng)
		{
			throw new InvalidOperationException(
				$"相机IO通信参数 IOOutType={outTypeValue} 非法，取值只能是 1(OK 时输出)/2(NG 时输出)");
		}
		int levelValue = ParseInt(read(IOEnableElectricalLevelKey), 2, IOEnableElectricalLevelKey);
		if (levelValue != (int)IOEnableElectricalLevelValue.High && levelValue != (int)IOEnableElectricalLevelValue.Low)
		{
			throw new InvalidOperationException(
				$"相机IO通信参数 IOEnableElectricalLevel={levelValue} 非法，取值只能是 1(高)/2(低)");
		}
		int duration = ParseInt(read(IODurationTimeKey), 500, IODurationTimeKey);
		if (duration < 1 || duration > 10000)
		{
			throw new InvalidOperationException(
				$"相机IO通信参数 IODurationTime={duration} 超出范围 [1,10000]（CameraIOModuleAlgorithmTab.xml:281-282）");
		}
		return new CameraIOParameters
		{
			CameraType = (CameraTypeValue)cameraTypeValue,
			DurationTimeEnable = ParseBool(read(DurationTimeEnableKey), true, DurationTimeEnableKey),
			IODurationTime = duration,
			IOEnableElectricalLevel = (IOEnableElectricalLevelValue)levelValue,
			IOOutType = (IOOutTypeValue)outTypeValue,
			CameraID = ParseInt(read(CameraIDKey), -1, CameraIDKey)
		};
	}

	/// <summary>相机类型对应的条件输入端口（顺序与参数页显示一致）。</summary>
	internal static IReadOnlyList<string> GetConditionInputNames(CameraTypeValue cameraType)
	{
		return cameraType switch
		{
			CameraTypeValue.CommonCamera => CommonCameraInputs,
			CameraTypeValue.SmartCamera => SmartCameraInputs,
			CameraTypeValue.DalsaCamera => DalsaCameraInputs,
			_ => throw new InvalidOperationException($"未知相机类型:{(int)cameraType}")
		};
	}

	/// <summary>
	/// 单路是否反转：订阅字符串必须是精确的 "OK"/"NG"（区分大小写，原生 strcmp 口径），
	/// 且与 IOOutType 一致；不满足条件时该路电平不变。
	/// </summary>
	internal static bool ShouldInvert(string subscribed, IOOutTypeValue outType)
	{
		if (outType == IOOutTypeValue.Ok)
		{
			return string.Equals(subscribed, ResultOkText, StringComparison.Ordinal);
		}
		if (outType == IOOutTypeValue.Ng)
		{
			return string.Equals(subscribed, ResultNgText, StringComparison.Ordinal);
		}
		return false;
	}

	/// <summary>所有条件项都是 OK 才输出 OK，否则 NG。</summary>
	internal static string AggregateResult(IEnumerable<string> values)
	{
		if (values == null)
		{
			return ResultNgText;
		}
		bool any = false;
		foreach (string value in values)
		{
			any = true;
			if (!string.Equals(value, ResultOkText, StringComparison.Ordinal))
			{
				return ResultNgText;
			}
		}
		// 没有任何条件项时不按「空集合恒真」报 OK，避免缺配置被当成成功。
		return any ? ResultOkText : ResultNgText;
	}

	/// <summary>按相机类型读全部条件端口，生成执行计划（不写任何相机 IO）。</summary>
	internal static CameraIOPlan BuildPlan(CameraIOParameters parameters, Func<string, string> readInput)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException(nameof(parameters));
		}
		if (readInput == null)
		{
			throw new ArgumentNullException(nameof(readInput));
		}
		IReadOnlyList<string> inputNames = GetConditionInputNames(parameters.CameraType);
		List<CameraIOCondition> conditions = new List<CameraIOCondition>(inputNames.Count);
		foreach (string inputName in inputNames)
		{
			string value = readInput(inputName) ?? string.Empty;
			conditions.Add(new CameraIOCondition
			{
				InputName = inputName,
				Value = value,
				Invert = ShouldInvert(value, parameters.IOOutType)
			});
		}
		string strResult = AggregateResult(conditions.Select(p => p.Value));
		return new CameraIOPlan
		{
			Conditions = conditions,
			StrResult = strResult,
			ResultOk = string.Equals(strResult, ResultOkText, StringComparison.Ordinal),
			DurationMilliseconds = parameters.DurationTimeEnable ? parameters.IODurationTime : 0
		};
	}

	private static int ParseInt(string text, int defaultValue, string key)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return defaultValue;
		}
		if (int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
		{
			return value;
		}
		throw new InvalidOperationException($"相机IO通信参数 {key}={text} 不是整数");
	}

	private static bool ParseBool(string text, bool defaultValue, string key)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return defaultValue;
		}
		string value = text.Trim();
		if (string.Equals(value, "true", StringComparison.OrdinalIgnoreCase) || value == "1")
		{
			return true;
		}
		if (string.Equals(value, "false", StringComparison.OrdinalIgnoreCase) || value == "0")
		{
			return false;
		}
		throw new InvalidOperationException($"相机IO通信参数 {key}={text} 不是布尔值");
	}
}
