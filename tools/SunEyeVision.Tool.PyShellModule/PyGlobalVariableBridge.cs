using System;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.PyShellModule;

/// <summary>
/// Python 脚本的全局/局部变量读取桥。
///
/// 证据（2026-12-09）：
/// 1. 原厂 <c>ioHelper.py:639-680</c> 按变量类型分派：<c>int/int[]/float/float[]/string/string[]/byte</c>
///    走 <c>_sop.GetGlobalSimpleVar(moduleId, keyName)</c>，组合类型各自走 <c>GetGlobalPointSet/ImageData/...</c>。
/// 2. <c>libShTool.pyd</c>（sha256 <c>52a6409b5e3ed4c61788a6985dc879844a87dc102890b9471c611d97a90ec6f6</c>）
///    <c>FUN_1800095d0</c>（GetGlobalSimpleVar）按变量对象类型号分四个分支：0 → <c>Py_BuildValue("i")</c>、
///    1 → <c>PyFloat_FromDouble</c>、2 → <c>Py_BuildValue("s#")</c>、3 → <c>Py_BuildValue("y#")</c>；
///    单个元素给标量、多个给 list、空给 None。
/// 3. 本侧变量表由 <c>GlobalVariableModule</c> 承载：类型串在 <c>GlobalValueList</c> 的
///    <c>IMVS_VARIABLE.chszValueType</c>，值在 <c>GlobalScipt-&lt;名&gt;</c> 通道
///    （<c>SevScriptVariableChannel</c>）。
/// </summary>
internal static class PyGlobalVariableBridge
{
	/// <summary>读简单变量值（int / float / string 标量）；不支持的类型显式报错，不返回字符串冒充。</summary>
	internal static object Read(int moduleId, string name)
	{
		if (moduleId <= 0)
		{
			throw new InvalidOperationException($"读取变量 {name} 的模块 ID 非法：{moduleId}");
		}
		uint varModuleId = (uint)moduleId;
		if (!SevScriptVariableChannel.TryReadTypeName(varModuleId, name, out string typeName))
		{
			throw new InvalidOperationException($"变量不存在或没有类型信息：{name}（模块 {moduleId}）");
		}
		int code = SevScriptVariableChannel.ReadValue(varModuleId, name, out string value);
		if (code != 0)
		{
			throw new InvalidOperationException($"读取变量失败：{name}（模块 {moduleId}，错误码 {code}）");
		}
		return ConvertSimple(typeName, value, name);
	}

	/// <summary>按变量声明类型把文本值转成脚本侧值（原厂 pyd 的类型分支同义）。</summary>
	internal static object ConvertSimple(string typeName, string value, string name)
	{
		switch (typeName)
		{
			case "int":
				return int.Parse(value ?? string.Empty, NumberStyles.Integer, CultureInfo.InvariantCulture);
			case "float":
				return float.Parse(value ?? string.Empty, NumberStyles.Float, CultureInfo.InvariantCulture);
			case "string":
				return value ?? string.Empty;
			default:
				throw new NotSupportedException(
					$"脚本变量 {name} 的类型 {typeName} 尚未接通简单值通道：原厂按 int/float/string/byte 及其数组分派；"
					+ "本侧已实现 int/float/string 标量。组合类型走字段通道：pointset 与 IMAGE 已接通"
					+ "（SevScriptVariableChannel.TryReadPointSet/TryReadImage），其余组合类型缺子值取值证据。");
		}
	}

	/// <summary>
	/// 写简单变量（标量）。
	///
	/// 原厂契约（<c>libShTool.pyd</c> <c>FUN_180009ab0</c> = SetGlobalSimpleVar）：
	/// 脚本侧 <c>_write_global</c> 把标量包成单元素列表后传入，pyd 按元素 Python 类型分类
	/// （long→int、float→float、str→string、bytes→bytes），再调 <c>Shell_SetObjectValueForModuleParams</c>；
	/// 平台调用失败只写日志（<c>HSlog_LogPrint</c> 级别 4），**返回 0**，脚本继续执行
	/// （<c>ioHelper.py:180-190</c> 的类型校验失败也只 <c>PrintMsg</c>，不中断）。
	/// 本侧对齐该可见性口径：类型不符、数组或写入失败记警告后跳过，不抛异常中断脚本。
	/// </summary>
	internal static void Write(int moduleId, string name, object value)
	{
		if (moduleId <= 0)
		{
			Warn($"写入变量 {name} 的模块 ID 非法：{moduleId}，已跳过");
			return;
		}
		uint varModuleId = (uint)moduleId;
		if (!SevScriptVariableChannel.TryReadTypeName(varModuleId, name, out string typeName))
		{
			Warn($"变量不存在或没有类型信息：{name}（模块 {moduleId}），已跳过写入");
			return;
		}
		if (value is System.Collections.IList or object[])
		{
			Warn($"变量 {name} 收到数组值（类型 {typeName}）：数组写入缺原厂值表示证据，已跳过");
			return;
		}
		string text = ToText(value, typeName);
		if (text == null)
		{
			Warn($"变量 {name} 的值类型与声明类型 {typeName} 不符，已跳过写入");
			return;
		}
		int code = SevScriptVariableChannel.WriteValue(varModuleId, name, text);
		if (code != 0)
		{
			Warn($"写入变量失败：{name}（模块 {moduleId}，错误码 {code}）");
		}
	}

	/// <summary>把脚本值按声明类型转成变量表文本；类型不符返回 null。</summary>
	internal static string ToText(object value, string typeName)
	{
		switch (typeName)
		{
			case "int":
				return value switch
				{
					int i => i.ToString(CultureInfo.InvariantCulture),
					long l => l.ToString(CultureInfo.InvariantCulture),
					_ => null
				};
			case "float":
				return value switch
				{
					float f => f.ToString("R", CultureInfo.InvariantCulture),
					double d => d.ToString("R", CultureInfo.InvariantCulture),
					_ => null
				};
			case "string":
				return value as string;
			default:
				return null;
		}
	}

	private static void Warn(string message)
	{
		SunEyeVision.Log.LogHelper.Error(message);
	}
}
