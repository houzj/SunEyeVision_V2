using System;
using System.Collections.Generic;
using SunEyeVision.Controls;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 脚本模块参数页（原厂 ShellModuleControl/Apps.XmlParser.ParamTab/ButtonSelecter_Shell）。
///
/// 数据模板键 = AlgorithmTab 元素名 <c>ButtonSelecter_Shell</c>（见
/// controls/SunEyeVision.XmlUi/styles/ParamTemplates.Shell.xaml）。
/// 落库与端口语义见 <see cref="ShellScriptParamItemBase"/>；本类只声明 C# 侧变量类型白名单与缺能力文案。
///
/// 页签可见性：原厂同类声明 implements <c>ISpecialModuleParamTabVisible</c>
/// （反编译 ButtonSelecter_Shell.cs:21），宿主在 StrModuleName=="ShellModule" 时经该接口转发
/// SetParamTabVisible/GetParamTabNames（原厂 ParamsConfigControlBase.xaml.cs:290-362）。
/// 本侧宿主同名转发实现已存在，故这里补上同一接口声明（实现体在基类）。
/// </summary>
public class ButtonSelecter_Shell : ShellScriptParamItemBase, IBottomCommand, ISpecialModuleParamTabVisible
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

	/// <summary>
	/// 原厂 <c>ButtonSelecter_Shell.CompileShellCode(out bool isCompileRetOK)</c>
	/// （反编译 ButtonSelecter_Shell.cs:554）。迁移后的参数页 ShellRun.btnInportCode_Click
	/// （ShellRun.xaml.cs:1030-1037）逐行调用本重载；本仓预编译主流程已在本类基类
	/// <see cref="ShellScriptParamItemBase.CompileShellCode()"/> 内，返回值按同一判据
	/// <see cref="ShellScriptParamItemBase.IsCompileResultOK"/> 判定，不重复改编译逻辑。
	/// </summary>
	public void CompileShellCode(out bool isCompileRetOK)
	{
		CompileShellCode();
		isCompileRetOK = IsCompileResultOK(CompileResultA);
	}

	/// <summary>
	/// 原厂 <c>ButtonSelecter_Shell.ExecuteFunction</c>（反编译 ButtonSelecter_Shell.cs:623-645）逐行迁移。
	/// 底栏「预编译」<see cref="BottomCommand.CompileShellCode"/> 与「确定」<see cref="BottomCommand.SaveShellCode"/>
	/// 都是通过 <c>FindBaseNodeByName("ShellContent") as IBottomCommand</c> 调用本方法：
	/// obj == null → 预编译；obj == true → 先校验密码再预编译并落库；其余返回 false。
	/// </summary>
	public object ExecuteFunction(object obj = null)
	{
		bool isCompileRetOK = false;
		if (obj == null)
		{
			CompileShellCode(out isCompileRetOK);
			return isCompileRetOK;
		}
		if ((bool)obj)
		{
			if (!CheckPasswordEnable())
			{
				SevMessageBox.Show("请输入密码！", MessageIcons.Error);
				return false;
			}
			CompileShellCode(out isCompileRetOK);
			return isCompileRetOK;
		}
		return false;
	}

	protected override string ScriptLanguageName => "C# ";

	protected override bool PadZeroBytes => true;
}
