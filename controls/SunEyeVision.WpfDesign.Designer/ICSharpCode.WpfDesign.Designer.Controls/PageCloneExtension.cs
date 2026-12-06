using System;
using System.Windows.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// A <see cref="T:ICSharpCode.WpfDesign.Extensions.CustomInstanceFactory" /> for <see cref="T:System.Windows.Controls.Page" />
/// (and derived classes, unless they specify their own <see cref="T:ICSharpCode.WpfDesign.Extensions.CustomInstanceFactory" />).
/// </summary>
[ExtensionFor(typeof(Page))]
public class PageCloneExtension : CustomInstanceFactory
{
	/// <summary>
	/// Used to create instances of <see cref="T:ICSharpCode.WpfDesign.Designer.Controls.PageClone" />.
	/// </summary>
	public override object CreateInstance(Type type, params object[] arguments)
	{
		return new PageClone();
	}
}
