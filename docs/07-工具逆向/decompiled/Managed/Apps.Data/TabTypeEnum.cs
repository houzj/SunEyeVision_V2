// 原件出处：Apps.Data.dll（sha256 DBA74D10C1B4168E8A2E524B3C07148CC0E4CFF04E134D1BA874803E809A88AD）
// 用 ilspycmd 11.2.0（ICSharpCode.Decompiler 11.2.0）静态反编译，命令：
//   ilspycmd -t Apps.Data.TabTypeEnum "C:\Program Files\VisionMaster4.4.0\Applications\myLibs\Apps.Data.dll"
// 用途证据：参数页容器 ParamsTabControlPanal.xaml / ParamsTabUserControl.xaml 用它区分"列表页/面板页"两种页签形态。
// 注意：原枚举成员拼写就是 Panal（不是 Panel），迁移时保留原名以免与原厂 XML 取值对不上。

namespace Apps.Data;

public enum TabTypeEnum
{
	List,
	Panal
}
