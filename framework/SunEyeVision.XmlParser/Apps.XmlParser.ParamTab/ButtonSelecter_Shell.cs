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

	public override IList<string> ValueTypes => ShellValueTypes;

	protected override string ScriptLanguageName => "C# ";

	protected override bool PadZeroBytes => true;
}
