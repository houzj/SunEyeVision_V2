using System;
using System.Windows.Controls;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(ItemsControl))]
public sealed class TransparentControlsInstanceFactory : CustomInstanceFactory
{
	private Brush _transparentBrush = new SolidColorBrush(Colors.Transparent);

	/// <summary>
	/// Creates an instance of the specified type, passing the specified arguments to its constructor.
	/// </summary>
	public override object CreateInstance(Type type, params object[] arguments)
	{
		object obj = base.CreateInstance(type, arguments);
		if (obj is Control control && type == typeof(ItemsControl) && control.Background == null)
		{
			control.Background = _transparentBrush;
		}
		return obj;
	}
}
