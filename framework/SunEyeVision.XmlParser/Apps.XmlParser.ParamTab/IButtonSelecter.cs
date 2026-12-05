// 来源：原厂 DynamicObjectConfigControl/IButtonSelecter.cs（internal 接口，仅一个 Selecter 成员）。
// 原厂程序集 DynamicObjectConfigControl → 本方并入 SunEyeVision.XmlParser（被 CommonParam/VmIODecorate 同程序集使用）。
namespace SunEyeVision.XmlParser.ParamTab;

internal interface IButtonSelecter
{
	ButtonSelecter Selecter { get; }
}
