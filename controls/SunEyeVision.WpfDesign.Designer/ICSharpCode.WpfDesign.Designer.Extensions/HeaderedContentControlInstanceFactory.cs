using System;
using System.Windows.Controls;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(HeaderedContentControl))]
public sealed class HeaderedContentControlInstanceFactory : CustomInstanceFactory
{
	private Brush _transparentBrush = new SolidColorBrush(Colors.Transparent);

	/// <summary>
	/// Creates an instance of the specified type, passing the specified arguments to its constructor.
	/// </summary>
	public override object CreateInstance(Type type, params object[] arguments)
	{
		object obj = base.CreateInstance(type, arguments);
		if (obj is Control { Background: null } control)
		{
			control.Background = _transparentBrush;
		}
		return obj;
	}
}
