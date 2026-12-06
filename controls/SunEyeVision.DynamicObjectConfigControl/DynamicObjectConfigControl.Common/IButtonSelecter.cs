// 来源：原厂 DynamicObjectConfigControl/IButtonSelecter.cs（internal 接口，仅一个 Selecter 成员）。
// 原厂程序集 DynamicObjectConfigControl → 本方新建同名职责程序集 SunEyeVision.DynamicObjectConfigControl；
// 命名空间沿用 SunEyeVision.XmlParser.ParamTab（与原厂 Apps.XmlParser.ParamTab 同形）。
namespace SunEyeVision.XmlParser.ParamTab;

internal interface IButtonSelecter
{
	ButtonSelecter Selecter { get; }
}
