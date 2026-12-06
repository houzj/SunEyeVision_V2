using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows;

namespace ICSharpCode.WpfDesign.Designer.themes;

internal class VersionedAssemblyResourceDictionary : ResourceDictionary, ISupportInitialize
{
	private static readonly string _uriStart;

	private static readonly int _subLength;

	public string RelativePath { get; set; }

	static VersionedAssemblyResourceDictionary()
	{
		AssemblyName name = typeof(VersionedAssemblyResourceDictionary).Assembly.GetName();
		_uriStart = $"/{name.Name};v{name.Version};component/";
		_subLength = "ICSharpCode.WpfDesign.Designer.".Length;
	}

	void ISupportInitialize.EndInit()
	{
		Source = new Uri(_uriStart + RelativePath, UriKind.Relative);
		EndInit();
	}

	public static string GetXamlNameForType(Type t)
	{
		return _uriStart + t.FullName.Substring(_subLength).Replace(".", "/").ToLower() + ".xaml";
	}
}
