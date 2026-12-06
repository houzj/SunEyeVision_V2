using System;
using System.Windows;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// A <see cref="T:ICSharpCode.WpfDesign.Extensions.CustomInstanceFactory" /> for <see cref="T:System.Windows.Window" />
/// (and derived classes, unless they specify their own <see cref="T:ICSharpCode.WpfDesign.Extensions.CustomInstanceFactory" />).
/// </summary>
[ExtensionFor(typeof(Window))]
public class WindowCloneExtension : CustomInstanceFactory
{
	/// <summary>
	/// Used to create instances of <see cref="T:ICSharpCode.WpfDesign.Designer.Controls.WindowClone" />.
	/// </summary>
	public override object CreateInstance(Type type, params object[] arguments)
	{
		return new WindowClone();
	}
}
