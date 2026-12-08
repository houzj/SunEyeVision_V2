using System;
using SunEyeVision.Data;
using SunEyeVision.Log;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 光源设备选择（LightModule 参数页专用）。
///
/// 原件：<c>ModuleControls/LightModuleControl/Apps.XmlParser.ParamTab/EnumerationLightForLight.cs:5-17</c>——
/// 显示模板沿用 <see cref="EnumerationLight"/>（同一模板键），只覆写“打开光源设置”：
/// 先走基类的光源设置入口，失败时退到通信管理。原件此处直接静态调用 WPF 层的
/// <c>ToolControl.CommSet()</c>；本方框架层不引用 WPF 程序集，故改走与基类同一接缝
/// <see cref="FunctionManager"/>（宿主的 <c>TitleMenueItemData</c> 注册同名键）。
/// 失败只记录错误、不向上抛：原件基类同处也是记录日志后返回 false。
/// </summary>
public class EnumerationLightForLight : EnumerationLight
{
	public override string DisplayType => "EnumerationLight";

	public override bool OpenGlobalLight()
	{
		if (!base.OpenGlobalLight())
		{
			try
			{
				FunctionManager.Execute("GlobalCommSet");
			}
			catch (Exception ex)
			{
				LogHelper.Error("function GlobalCommSet execute error:" + ex.ToString());
			}
		}
		return true;
	}
}
