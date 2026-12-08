using System;
using System.Collections.Generic;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 脚本模块参数页（原厂 ShellModuleControl/Apps.XmlParser.ParamTab/ButtonSelecter_Shell）。
///
/// 数据模板键 = AlgorithmTab 元素名 <c>ButtonSelecter_Shell</c>（见
/// controls/SunEyeVision.XmlUi/styles/ParamTemplates.Shell.xaml）。
/// 落库与端口语义见 <see cref="ShellScriptParamItemBase"/>；本类只声明 C# 侧变量类型白名单与缺能力文案。
/// </summary>
public class ButtonSelecter_Shell : ShellScriptParamItemBase
{
	/// <summary>原厂 ShellDynamicIO.IoSelectValueTypes：含 [] 数组形态（与 Python 脚本不同）。</summary>
	private static readonly string[] ShellValueTypes = new string[18]
	{
		"int", "int[]", "float", "float[]", "string", "string[]", "byte", "IMAGE", "ROIBOX", "ROIBOX[]",
		"ANNULUS", "POLYGON", "POINT", "LINE", "FIXTURE", "RECT", "ELLIPSE", "pointset"
	};

	/// <summary>
	/// 引用默认清单（原厂 ShellRun.xaml.cs:548-577）：mscorlib / System / System.Core /
	/// System.Windows.Forms（类型 0 系统程序集）+ Script.Methods.dll（类型 3 模块脚本）。
	/// 最后一项换成本产品的脚本 API 程序集（命名中立，原厂名在本产品不存在）。
	/// </summary>
	private static readonly (string Name, int TypeValue)[] ShellDefaultReferences = new[]
	{
		("mscorlib.dll", 0),
		("System.dll", 0),
		("System.Core.dll", 0),
		("System.Windows.Forms.dll", 0),
		// 原厂最后一项是 Script.Methods.dll；本产品对应脚本 API 程序集，
		// 名字取 Core 单一口径（工具工程 AssemblyName），避免写错名导致每次编译报未解析引用。
		(SunEyeVision.Core.SevScriptReferencePaths.ScriptModuleAssemblyFileName, 3)
	};

	public override IList<string> ValueTypes => ShellValueTypes;

	protected override IReadOnlyList<(string Name, int TypeValue)> DefaultReferences => ShellDefaultReferences;

	/// <summary>原厂 C# 脚本控件有「导出工程」（ShellRun.xaml:122），Python 控件没有。</summary>
	public override bool SupportsProjectExport => true;

	protected override string ScriptLanguageName => "C# ";

	protected override bool PadZeroBytes => true;
}
