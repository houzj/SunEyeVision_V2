using System;
using System.Windows;
using SunEyeVision.FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace SunEyeVision.FrontendUI.Design.Extensions;

[ExtensionFor(typeof(Window))]
[Extension(Order = -10)]
public class FrontendWindowCloneExtension : CustomInstanceFactory
{
	public override object CreateInstance(Type type, params object[] arguments)
	{
		return new FrontendWindowClone();
	}
}
