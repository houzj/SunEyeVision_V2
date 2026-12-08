using System;
using System.Collections.Generic;
using System.Text;

namespace SunEyeVision.Core;

/// <summary>
/// 脚本变量属性代码生成（原厂 <c>Script.Support.GenerateUserPropertyCs</c> 的同义实现）。
///
/// 取证（<c>.testdata/decomp-script/support/Script.Support.decompiled.cs</c>）：
///   :662 <c>CodeTemplate</c> = <c>using System; using System.Text; using System.Windows.Forms;
///        using Script.Methods; using Conceal; public partial class UserScript:ScriptMethods,IProcessMethods</c>；
///   :734-790 类型映射：image→ImageData、roibox→RoiboxData（标量）、roibox[]→RoiboxData[]、
///        roiannulus→AnnulusData[]、roipolygon→PolygonData[]、point→PointData[]、line→LineData[]、
///        fixture→FixtureData[]、circle→CircleData[]、rect→RectData[]、ellipse→EllipseData[]、
///        pointset→byte[]、int/int[]/float/float[]/string/string[]/byte；
///   :664-670 getter/setter 内调 <c>Get{type}Value</c> / <c>Get{type}ArrayValue</c>。
/// 原厂只按 IO 名与类型串生成代码，属性可访问变量名即端口名。
///
/// 本侧落到 <c>ShellScriptVariableBridge.Get/Set</c>（脚本侧不需要接触内部方法，语义相同）。
/// 生成器放 Core：模块编译（服务端插件）与参数页「导出工程」（客户端）共用同一份属性代码，
/// 避免两处各写一套类型映射后漂移。
/// </summary>
public static class SevScriptPropertyCode
{
	/// <summary>
	/// 生成属性用到的完整文件（原厂 CodeTemplate 同形）：using + partial class + 属性。
	/// 用于「导出工程」写 UserProperty.cs；编译时由调用方把正文拼进同一编译单元。
	/// </summary>
	public static string FullFile(
		IReadOnlyList<(string Name, string ValueType)> inputs,
		IReadOnlyList<(string Name, string ValueType)> outputs)
	{
		StringBuilder builder = new StringBuilder();
		builder.AppendLine("using System;");
		builder.AppendLine("using System.Text;");
		builder.AppendLine("using System.Windows.Forms;");
		builder.AppendLine("using SunEyeVision.Tool.ShellModule;");
		builder.AppendLine("using SunEyeVision.Tool.ShellModule.Scripting;");
		builder.AppendLine();
		builder.Append(PartialClass(inputs, outputs));
		return builder.ToString();
	}

	/// <summary>生成 partial class 声明与全部属性（编译时追加在用户脚本正文之后）。</summary>
	public static string PartialClass(
		IReadOnlyList<(string Name, string ValueType)> inputs,
		IReadOnlyList<(string Name, string ValueType)> outputs)
	{
		StringBuilder builder = new StringBuilder();
		builder.AppendLine("public partial class UserScript");
		builder.AppendLine("{");
		if (inputs != null)
		{
			foreach ((string name, string valueType) in inputs)
			{
				builder.AppendLine(PropertyCode(name, valueType, isInput: true));
			}
		}
		if (outputs != null)
		{
			foreach ((string name, string valueType) in outputs)
			{
				builder.AppendLine(PropertyCode(name, valueType, isInput: false));
			}
		}
		builder.AppendLine("}");
		return builder.ToString();
	}

	/// <summary>单个变量的属性：输入只读、输出只写（原厂 InputTemplate / OutputTemplate）。</summary>
	public static string PropertyCode(string name, string valueType, bool isInput)
	{
		string type = ClrTypeOf(valueType, name);
		if (isInput)
		{
			return $"    public {type} {name} {{ get {{ return ShellScriptVariableBridge.Get<{type}>(\"{name}\"); }} }}";
		}
		return $"    public {type} {name} {{ set {{ ShellScriptVariableBridge.Set(\"{name}\", value); }} }}";
	}

	/// <summary>脚本变量类型串 → 脚本侧 C# 类型（原厂 GenerateUserPropertyCs 的映射表）。</summary>
	public static string ClrTypeOf(string valueType, string varName)
	{
		switch ((valueType ?? string.Empty).Trim().ToLowerInvariant())
		{
			case "int": return "int";
			case "int[]": return "int[]";
			case "float": return "float";
			case "float[]": return "float[]";
			case "string": return "string";
			case "string[]": return "string[]";
			case "byte": return "byte[]";
			// 原厂脚本侧图像类型是 Script.Methods.ImageData（Buffer/Width/Height/PixelFormat），
			// 不是平台渲染用的 Apps.Data.ImageData；两者在桥里互转。
			case "image": return "SunEyeVision.Tool.ShellModule.Scripting.ImageData";
			// roibox 是标量，其余 ROI 全是数组；pointset 属性是 byte[]（点集块）。
			case "roibox": return "RoiboxData";
			case "roibox[]": return "RoiboxData[]";
			case "annulus":
			case "roiannulus": return "AnnulusData[]";
			case "polygon":
			case "roipolygon": return "PolygonData[]";
			case "point": return "PointData[]";
			case "line": return "LineData[]";
			case "fixture": return "FixtureData[]";
			case "rect": return "RectData[]";
			case "ellipse": return "EllipseData[]";
			case "pointset": return "byte[]";
			default:
				throw new NotSupportedException(
					$"脚本变量 {varName} 的类型 {valueType} 未接入模块脚本宿主："
					+ "原厂 GenerateUserPropertyCs 只映射标量、数组、image、ROI 族与 pointset。");
		}
	}
}
