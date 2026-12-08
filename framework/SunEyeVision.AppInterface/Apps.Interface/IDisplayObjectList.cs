using System.Collections.Generic;

namespace SunEyeVision.AppInterface;

/// <summary>
/// 显示对象清单：模块 [Display] 参数根按 &lt;模块&gt;Display.xml 声明产出的对象列表。
///
/// 供不引用参数页框架（XmlParser）的消费方（如工具 Runtime）枚举与取值：
/// 每项实现 <see cref="IDisplayObject"/> 与 <see cref="IGetResultValue"/>，
/// 前者给出类型名与显示开关，后者按执行次数取当次图形/图像值。
/// </summary>
public interface IDisplayObjectList
{
	IList<object> GetDisplayList();
}
