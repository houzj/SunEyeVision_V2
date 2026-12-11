using System;
using System.Collections.Generic;
using SunEyeVision.Controls;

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
public class ButtonSelecter_PyShell : ShellScriptParamItemBase, IBottomCommand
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

	/// <summary>原厂 PyShellRun.xaml 没有「编辑引用程序集」入口（只有 Refrences 依赖属性），故不显示该按钮。</summary>
	public override bool SupportsReferenceEditing => false;

	/// <summary>原厂 Python 脚本页左栏是上下分栏（PyShellRun.xaml:54-65），不是输入/输出页签。</summary>
	public override bool UsesSplitVariablePane => true;

	// 预编译接口与原厂 Python 控件一致（ButtonSelecter_PyShell.cs:386-428）：
	// 正文参数 ShellContent 自身触发模块编译，轮询 3×100ms，首行不要求以 Warnings 结尾。
	protected override string CompileTriggerKey => null;

	protected override int CompilePollCount => 3;

	protected override int CompilePollIntervalMilliseconds => 100;

	protected override bool CompileRequiresWarningsSuffix => false;

	/// <summary>
	/// 原厂 <c>ButtonSelecter_PyShell.ExecuteFunction</c>（反编译 ButtonSelecter_PyShell.cs:445-464）逐行迁移。
	/// 底栏「预编译」<see cref="BottomCommand.CompileShellCode"/> 与「确定」<see cref="BottomCommand.SaveShellCode"/>
	/// 都经 <c>FindBaseNodeByName("ShellContent") as IBottomCommand</c> 调用本方法；缺此实现时
	/// 该强制转换结果为 null，<see cref="BottomCommand"/> 里随即抛 NullReferenceException 并被
	/// <see cref="Setter.Operate"/> 吞掉，表现为点按钮毫无反应。
	/// </summary>
	public object ExecuteFunction(object obj = null)
	{
		bool isCompileRetOK = false;
		if (obj == null)
		{
			CompileShellCode();
			isCompileRetOK = IsCompileResultOK(CompileResultA);
			return isCompileRetOK;
		}
		if ((bool)obj)
		{
			if (!CheckPasswordEnable())
			{
				SevMessageBox.Show("请输入密码！", MessageIcons.Error);
				return false;
			}
			CompileShellCode();
			isCompileRetOK = IsCompileResultOK(CompileResultA);
			return isCompileRetOK;
		}
		return false;
	}
}
