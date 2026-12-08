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

	protected override NotSupportedException CreateEngineMissingException()
	{
		return new NotSupportedException(
			"脚本执行能力未具备：平台尚无模块级 C# 脚本宿主。"
			+ "原厂由 ScriptComponent / Script.Support 用 Roslyn 编译 Script.Support\\ShellCodeFile.cs，再反射调用 IProcessMethods.Init/Process 读写模块变量；"
			+ "本产品现有 Roslyn 编译只服务全局脚本（framework/SunEyeVision.GlobalScript/Host/RemoteLoader.cs:255，固定输出 GlobalUserScript.dll + IScriptMethods 契约），没有模块级变量绑定，不能直接复用。"
			+ "脚本正文与变量表已照常保存（ShellContent / AddInputParam / AddOutputParam），预编译与执行需主线补齐脚本宿主后再接通。");
	}
}
