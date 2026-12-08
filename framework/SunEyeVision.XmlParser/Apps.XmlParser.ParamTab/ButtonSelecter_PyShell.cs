using System;
using System.Collections.Generic;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// Python 脚本模块参数页（原厂 PyShellModuleControl/Apps.XmlParser.ParamTab/ButtonSelecter_PyShell）。
///
/// 数据模板键 = AlgorithmTab 元素名 <c>ButtonSelecter_PyShell</c>（见
/// controls/SunEyeVision.XmlUi/styles/ParamTemplates.Shell.xaml）。
/// 落库与端口语义见 <see cref="ShellScriptParamItemBase"/>；与 C# 脚本的差异：
/// 1) 变量类型只提供 14 个标量类型（原厂 PyShell ShellDynamicIO.IoSelectValueTypes 不含 []）；
/// 2) 变量表参数不补 0 字节（原厂 Encoding.UTF8.GetBytes，Shell 侧用 UTF8GetBytesPadZero）；
/// 3) 变量名拒绝 Python 关键字（原厂 ShellDefine.PYTHON_KEY_WORDS）。
/// </summary>
public class ButtonSelecter_PyShell : ShellScriptParamItemBase
{
	/// <summary>原厂 PyShell ShellDynamicIO.IoSelectValueTypes。</summary>
	private static readonly string[] PythonValueTypes = new string[14]
	{
		"int", "float", "string", "byte", "IMAGE", "ROIBOX", "ANNULUS", "POLYGON", "POINT", "LINE",
		"FIXTURE", "RECT", "ELLIPSE", "pointset"
	};

	public override IList<string> ValueTypes => PythonValueTypes;

	protected override string ScriptLanguageName => "Python ";

	/// <summary>原厂 PyShellModuleControl 的编辑器用 Python 高亮。</summary>
	public override string ScriptEditorLanguage => "Python";

	/// <summary>原厂 Python 侧不补 0 字节。</summary>
	protected override bool PadZeroBytes => false;

	protected override NotSupportedException CreateEngineMissingException()
	{
		return new NotSupportedException(
			"脚本执行能力未具备：平台尚无 Python 运行时。"
			+ "原厂由 libShTool.pyd（CPython）加载脚本并调用 Process(inHandle, outHandle)，ioHelper.IoHelper 负责读写模块/全局/局部变量；"
			+ "本产品全树无 IronPython / Python.Runtime / pythonnet / .pyd 依赖，也没有 IoHelper 的托管桥接。"
			+ "脚本正文与变量表已照常保存（ShellContent / AddInputParam / AddOutputParam），预编译与执行需主线补齐 Python 运行时后再接通。");
	}
}
