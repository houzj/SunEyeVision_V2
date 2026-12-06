using System;
using System.Windows.Controls;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

/// <summary>
/// Instance factory used to create Panel instances.
/// Sets the panels Brush to a transparent brush, and modifies the panel's type descriptor so that
/// the property value is reported as null when the transparent brush is used, and
/// setting the Brush to null actually restores the transparent brush.
/// </summary>
[ExtensionFor(typeof(Panel))]
public sealed class PanelInstanceFactory : CustomInstanceFactory
{
	private Brush _transparentBrush = new SolidColorBrush(Colors.Transparent);

	/// <summary>
	/// Creates an instance of the specified type, passing the specified arguments to its constructor.
	/// </summary>
	public override object CreateInstance(Type type, params object[] arguments)
	{
		object obj = base.CreateInstance(type, arguments);
		if (obj is Panel { Background: null } panel)
		{
			panel.Background = _transparentBrush;
		}
		return obj;
	}
}
