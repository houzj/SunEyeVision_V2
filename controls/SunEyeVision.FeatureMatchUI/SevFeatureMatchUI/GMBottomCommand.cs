namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 灰度匹配（非 VA）参数页底部「确认」按钮（原厂 <c>GMBottomCommand : HPBottomCommand</c>，
/// 证据：artifacts/decompile/Location-GrayMatchControl/Apps.XmlParser.ParamTab/GMBottomCommand.cs:1-6，
/// 只覆写面板项名 ItemName = "GrayMatchPat"；参数页声明见
/// modules/Location/IMVSGrayMatchModu/IMVSGrayMatchModuAlgorithmTab.xml:854-862 的 BottomExcuteButtons）。
///
/// 与 VA 版的 GMVABottomCommand 类同名不同类：非 VA 声明用的是 <c>GMBottomCommand</c> 元素名，
/// 缺这个类型时该节点会被「声明节点类型未登记，已跳过」丢弃，确认按钮不出现。
/// </summary>
public class GMBottomCommand : HPBottomCommand
{
	protected override string ItemName => "GrayMatchPat";
}
