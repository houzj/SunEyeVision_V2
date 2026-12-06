using System;
using System.IO;
using System.Windows.Controls;
using System.Xaml;

namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
///
/// </summary>
[ExtensionServer(typeof(NeverApplyExtensionsExtensionServer))]
public class XamlInstanceFactory : Extension
{
	/// <summary>
	/// Gets a default instance factory that uses Activator.CreateInstance to create instances.
	/// </summary>
	public static readonly XamlInstanceFactory DefaultInstanceFactory = new XamlInstanceFactory();

	/// <summary>
	/// Creates a new CustomInstanceFactory instance.
	/// </summary>
	protected XamlInstanceFactory()
	{
	}

	/// <summary>
	/// A Instance Factory that uses XAML to instanciate the Control!
	/// So you can add the 
	/// </summary>
	public virtual object CreateInstance(Type type, params object[] arguments)
	{
		string format = "<ContentControl xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">\n<ContentControl.ResourceDictionary>\n<ResourceDictionary>\n<ResourceDictionary.MergedDictionarys>\n</ResourceDictionary.MergedDictionarys>\n</ResourceDictionary>\n</ContentControl.ResourceDictionary>\n<a:{0} xmlns:a=\"clr-namespace:{1};assembly={2}\" /></ContentControl>";
		string s = string.Format(format, type.Name, type.Namespace, type.Assembly.GetName().Name);
		ContentControl contentControl = XamlServices.Load(new XamlXmlReader(new StringReader(s))) as ContentControl;
		return contentControl.Content;
	}
}
