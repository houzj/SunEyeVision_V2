using System;
using System.Windows;
using System.Windows.Markup;

namespace ICSharpCode.WpfDesign.Designer;

public class CallExtension : MarkupExtension
{
	private string methodName;

	public CallExtension(string methodName)
	{
		this.methodName = methodName;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		IProvideValueTarget provideValueTarget = (IProvideValueTarget)serviceProvider.GetService(typeof(IProvideValueTarget));
		if (provideValueTarget == null)
		{
			return null;
		}
		return new CallCommand(provideValueTarget.TargetObject as FrameworkElement, methodName);
	}
}
