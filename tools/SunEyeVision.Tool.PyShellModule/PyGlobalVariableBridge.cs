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
					$"脚本变量 {name} 的类型 {typeName} 尚未接通：原厂按 int/float/string/byte 及其数组分派，"
					+ "本侧已实现 int/float/string 标量；数组与 byte 缺原厂值表示证据，不按猜测转换。");
		}
	}
}
