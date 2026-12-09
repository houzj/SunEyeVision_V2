namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 灰度匹配（VA）参数页底部「确认」按钮（原厂 <c>GMVABottomCommand : HPBottomCommand</c>，
/// 证据：artifacts/decompile/Location-GrayMatchModuVAControl/IMVSGrayMatchModuVAControl.decompiled.cs:44-47，
/// 只覆写面板项名 ItemName = "GrayMatchPat"；参数页声明见
/// modules/Location/IMVSGrayMatchModuVA/IMVSGrayMatchModuVAAlgorithmTab.xml 的 BottomExcuteButtons）。
/// </summary>
public class GMVABottomCommand : HPBottomCommand
{
	protected override string ItemName => "GrayMatchPat";
}
