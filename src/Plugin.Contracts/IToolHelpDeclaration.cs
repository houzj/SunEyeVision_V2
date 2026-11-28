namespace SunEyeVision.Plugin.Contracts;

/// <summary>
/// 工具帮助说明的声明。原厂结果区「帮助」页签显示的是语言包里以模块类型名为前缀的键
/// （<c>ModuleDisplayDecorator.cs:556-572</c>：<c>HelperContent = VMModule.ModuleTypeName + "_HELP"</c>，
/// 界面用 <c>Lang:ResourceBinding</c> 解析），所以工具只需要给出这个键，不提供文案本身。
/// </summary>
public interface IToolHelpDeclaration
{
    /// <summary>帮助文案的语言资源键（原厂形态：<c>&lt;ModuleTypeName&gt;_HELP</c>）。</summary>
    string HelpKey { get; }
}
