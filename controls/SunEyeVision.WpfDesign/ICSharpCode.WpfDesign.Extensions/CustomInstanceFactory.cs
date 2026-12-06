using System;
using System.ComponentModel;
using System.Windows;

namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// A special kind of extension that is used to create instances of objects when loading XAML inside
/// the designer.
/// </summary>
/// <remarks>
/// CustomInstanceFactory in Cider: http://blogs.msdn.com/jnak/archive/2006/04/10/572241.aspx
/// </remarks>
[ExtensionServer(typeof(NeverApplyExtensionsExtensionServer))]
public class CustomInstanceFactory : Extension
{
	/// <summary>
	/// Gets a default instance factory that uses Activator.CreateInstance to create instances.
	/// </summary>
	public static readonly CustomInstanceFactory DefaultInstanceFactory = new CustomInstanceFactory();

	/// <summary>
	/// Creates a new CustomInstanceFactory instance.
	/// </summary>
	protected CustomInstanceFactory()
	{
	}

	/// <summary>
	/// Creates an instance of the specified type, passing the specified arguments to its constructor.
	/// </summary>
	public virtual object CreateInstance(Type type, params object[] arguments)
	{
		object obj = Activator.CreateInstance(type, arguments);
		if (obj is UIElement element)
		{
			DesignerProperties.SetIsInDesignMode(element, value: true);
		}
		return obj;
	}
}
