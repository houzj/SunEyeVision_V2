using System;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// 属性转换校验通知（原厂 ICSharpCode.WpfDesign.XamlDom.PropertyTransValidateEventArgs）。
/// 缺口：本类型在原厂 3rdLib\ICSharpCode\ICSharpCode.WpfDesign.XamlDom.dll 中不存在（原厂运行界面对更新版程序集编译），
/// 无源码证据；本方按运行界面控件的调用点（XamlPropertyValidationFunc.OnPropertyTransValidate）重建最小实现。
/// </summary>
public class PropertyTransValidateEventArgs : EventArgs
{
	public string PropertyName { get; private set; }

	public PropertyTransValidateEventArgs(string propertyName)
	{
		PropertyName = propertyName;
	}
}

/// <summary>
/// 属性转换校验通知入口（原厂 ICSharpCode.WpfDesign.XamlDom.XamlPropertyValidationFunc）。
/// 运行界面控件在属性越界/转换失败时调用，转发给订阅者；无订阅者时不产生副作用。
/// </summary>
public static class XamlPropertyValidationFunc
{
	public static event EventHandler<PropertyTransValidateEventArgs> PropertyTransValidate;

	public static void OnPropertyTransValidate(object sender, PropertyTransValidateEventArgs e)
	{
		PropertyTransValidate?.Invoke(sender, e);
	}
}
