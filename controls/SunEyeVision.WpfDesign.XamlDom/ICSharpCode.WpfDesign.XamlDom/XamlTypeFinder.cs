using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;
using System.Xaml;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// Allows finding types in a set of assemblies.
/// </summary>
public class XamlTypeFinder : ICloneable
{
	private sealed class AssemblyNamespaceMapping : IEquatable<AssemblyNamespaceMapping>
	{
		internal readonly Assembly Assembly;

		internal readonly string Namespace;

		internal AssemblyNamespaceMapping(Assembly assembly, string @namespace)
		{
			Assembly = assembly;
			Namespace = @namespace;
		}

		public override int GetHashCode()
		{
			return Assembly.GetHashCode() ^ Namespace.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as AssemblyNamespaceMapping);
		}

		public bool Equals(AssemblyNamespaceMapping other)
		{
			return other != null && other.Assembly == Assembly && other.Namespace == Namespace;
		}
	}

	private sealed class XamlNamespace
	{
		internal readonly string XmlNamespacePrefix;

		internal readonly string XmlNamespace;

		internal List<AssemblyNamespaceMapping> ClrNamespaces = new List<AssemblyNamespaceMapping>();

		internal XamlNamespace(string xmlNamespacePrefix, string xmlNamespace)
		{
			XmlNamespacePrefix = xmlNamespacePrefix;
			XmlNamespace = xmlNamespace;
		}

		internal XamlNamespace Clone()
		{
			XamlNamespace xamlNamespace = new XamlNamespace(XmlNamespacePrefix, XmlNamespace);
			xamlNamespace.ClrNamespaces.AddRange(ClrNamespaces);
			return xamlNamespace;
		}
	}

	private static class WpfTypeFinder
	{
		internal static readonly XamlTypeFinder Instance;

		static WpfTypeFinder()
		{
			Instance = new XamlTypeFinder();
			Instance.RegisterDesignerNamespaces();
			Instance.RegisterAssembly(typeof(Point).Assembly);
			Instance.RegisterAssembly(typeof(IAddChild).Assembly);
			Instance.RegisterAssembly(typeof(System.Windows.Markup.XamlReader).Assembly);
			Instance.RegisterAssembly(typeof(XamlType).Assembly);
			Instance.RegisterAssembly(typeof(Type).Assembly);
		}
	}

	private Dictionary<string, XamlNamespace> namespaces = new Dictionary<string, XamlNamespace>();

	private Dictionary<AssemblyNamespaceMapping, string> reverseDict = new Dictionary<AssemblyNamespaceMapping, string>();

	private Dictionary<AssemblyNamespaceMapping, List<string>> reverseDictList = new Dictionary<AssemblyNamespaceMapping, List<string>>();

	private List<Assembly> _registeredAssemblies;

	public ReadOnlyCollection<Assembly> RegisteredAssemblies => new ReadOnlyCollection<Assembly>(_registeredAssemblies);

	public XamlTypeFinder()
	{
		_registeredAssemblies = new List<Assembly>();
	}

	/// <summary>
	/// Gets a type referenced in XAML.
	/// </summary>
	/// <param name="xmlNamespace">The XML namespace to use to look up the type.
	/// This can be a registered namespace or a 'clr-namespace' value.</param>
	/// <param name="localName">The local name of the type to find.</param>
	/// <returns>
	/// The requested type, or null if it could not be found.
	/// </returns>
	public Type GetType(string xmlNamespace, string localName)
	{
		if (xmlNamespace == null)
		{
			throw new ArgumentNullException("xmlNamespace");
		}
		if (localName == null)
		{
			throw new ArgumentNullException("localName");
		}
		if (!namespaces.TryGetValue(xmlNamespace, out var value))
		{
			if (!xmlNamespace.StartsWith("clr-namespace:", StringComparison.Ordinal))
			{
				return null;
			}
			XamlNamespace xamlNamespace = (namespaces[xmlNamespace] = ParseNamespace(xmlNamespace));
			value = xamlNamespace;
		}
		foreach (AssemblyNamespaceMapping clrNamespace in value.ClrNamespaces)
		{
			Type type = clrNamespace.Assembly.GetType(clrNamespace.Namespace + "." + localName);
			if (type != null)
			{
				return type;
			}
		}
		return null;
	}

	/// <summary>
	/// Gets the XML namespace that can be used for the specified assembly/namespace combination.
	/// </summary>
	public string GetXmlNamespaceFor(Assembly assembly, string @namespace, bool getClrNamespace = false)
	{
		AssemblyNamespaceMapping assemblyNamespaceMapping = new AssemblyNamespaceMapping(assembly, @namespace);
		if (!getClrNamespace && reverseDict.TryGetValue(assemblyNamespaceMapping, out var value))
		{
			return value;
		}
		return "clr-namespace:" + assemblyNamespaceMapping.Namespace + ";assembly=" + assemblyNamespaceMapping.Assembly.GetName().Name;
	}

	/// <summary>
	/// Gets the XML namespaces that can be used for the specified assembly/namespace combination.
	/// </summary>
	public List<string> GetXmlNamespacesFor(Assembly assembly, string @namespace, bool getClrNamespace = false)
	{
		AssemblyNamespaceMapping assemblyNamespaceMapping = new AssemblyNamespaceMapping(assembly, @namespace);
		if (!getClrNamespace && reverseDictList.TryGetValue(assemblyNamespaceMapping, out var value))
		{
			return value;
		}
		return new List<string> { "clr-namespace:" + assemblyNamespaceMapping.Namespace + ";assembly=" + assemblyNamespaceMapping.Assembly.GetName().Name };
	}

	/// <summary>
	/// Gets the prefix to use for the specified XML namespace,
	/// or null if no suitable prefix could be found.
	/// </summary>
	public string GetPrefixForXmlNamespace(string xmlNamespace)
	{
		if (namespaces.TryGetValue(xmlNamespace, out var value))
		{
			return value.XmlNamespacePrefix;
		}
		return null;
	}

	private XamlNamespace ParseNamespace(string xmlNamespace)
	{
		string text = xmlNamespace;
		text = text.Substring("clr-namespace:".Length);
		int num = text.IndexOf(';');
		string text2;
		string text3;
		if (num < 0)
		{
			text2 = text;
			text3 = "";
		}
		else
		{
			text2 = text.Substring(0, num);
			text = text.Substring(num + 1).Trim();
			if (!text.StartsWith("assembly=", StringComparison.Ordinal))
			{
				throw new XamlLoadException("Expected: 'assembly='");
			}
			text3 = text.Substring("assembly=".Length);
		}
		XamlNamespace xamlNamespace = new XamlNamespace(null, xmlNamespace);
		Assembly assembly = LoadAssembly(text3);
		if (assembly == null && text3 == "mscorlib")
		{
			assembly = typeof(bool).Assembly;
		}
		if (assembly != null)
		{
			AddMappingToNamespace(xamlNamespace, new AssemblyNamespaceMapping(assembly, text2));
		}
		return xamlNamespace;
	}

	private void AddMappingToNamespace(XamlNamespace ns, AssemblyNamespaceMapping mapping)
	{
		ns.ClrNamespaces.Add(mapping);
		if (reverseDictList.TryGetValue(mapping, out var value))
		{
			if (!value.Contains(ns.XmlNamespace))
			{
				value.Add(ns.XmlNamespace);
			}
		}
		else
		{
			reverseDictList.Add(mapping, new List<string> { ns.XmlNamespace });
		}
		if (!reverseDict.TryGetValue(mapping, out var value2) || !(value2 == "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
		{
			reverseDict[mapping] = ns.XmlNamespace;
		}
	}

	/// <summary>
	/// Registers XAML namespaces defined in the <paramref name="assembly" /> for lookup.
	/// </summary>
	public void RegisterAssembly(Assembly assembly)
	{
		if (assembly == null)
		{
			throw new ArgumentNullException("assembly");
		}
		_registeredAssemblies.Add(assembly);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		object[] customAttributes = assembly.GetCustomAttributes(typeof(XmlnsPrefixAttribute), inherit: true);
		for (int i = 0; i < customAttributes.Length; i++)
		{
			XmlnsPrefixAttribute xmlnsPrefixAttribute = (XmlnsPrefixAttribute)customAttributes[i];
			dictionary.Add(xmlnsPrefixAttribute.XmlNamespace, xmlnsPrefixAttribute.Prefix);
		}
		object[] customAttributes2 = assembly.GetCustomAttributes(typeof(XmlnsDefinitionAttribute), inherit: true);
		for (int j = 0; j < customAttributes2.Length; j++)
		{
			XmlnsDefinitionAttribute xmlnsDefinitionAttribute = (XmlnsDefinitionAttribute)customAttributes2[j];
			if (!namespaces.TryGetValue(xmlnsDefinitionAttribute.XmlNamespace, out var value))
			{
				dictionary.TryGetValue(xmlnsDefinitionAttribute.XmlNamespace, out var value2);
				XamlNamespace xamlNamespace = (namespaces[xmlnsDefinitionAttribute.XmlNamespace] = new XamlNamespace(value2, xmlnsDefinitionAttribute.XmlNamespace));
				value = xamlNamespace;
			}
			if (string.IsNullOrEmpty(xmlnsDefinitionAttribute.AssemblyName))
			{
				AddMappingToNamespace(value, new AssemblyNamespaceMapping(assembly, xmlnsDefinitionAttribute.ClrNamespace));
				continue;
			}
			Assembly assembly2 = LoadAssembly(xmlnsDefinitionAttribute.AssemblyName);
			if (assembly2 != null)
			{
				AddMappingToNamespace(value, new AssemblyNamespaceMapping(assembly2, xmlnsDefinitionAttribute.ClrNamespace));
			}
		}
	}

	/// <summary>
	/// Register the Namspaces not found in any Assembly, but used by VS and Expression Blend
	/// </summary>
	public void RegisterDesignerNamespaces()
	{
		XamlNamespace xamlNamespace = (namespaces["http://schemas.microsoft.com/expression/blend/2008"] = new XamlNamespace("d", "http://schemas.microsoft.com/expression/blend/2008"));
		XamlNamespace ns = xamlNamespace;
		AddMappingToNamespace(ns, new AssemblyNamespaceMapping(typeof(DesignTimeProperties).Assembly, typeof(DesignTimeProperties).Namespace));
		xamlNamespace = (namespaces["http://schemas.openxmlformats.org/markup-compatibility/2006"] = new XamlNamespace("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006"));
		ns = xamlNamespace;
		AddMappingToNamespace(ns, new AssemblyNamespaceMapping(typeof(MarkupCompatibilityProperties).Assembly, typeof(MarkupCompatibilityProperties).Namespace));
	}

	/// <summary>
	/// Load the assembly with the specified name.
	/// You can override this method to implement custom assembly lookup.
	/// </summary>
	public virtual Assembly LoadAssembly(string name)
	{
		return Assembly.Load(name);
	}

	/// <summary>
	/// Clones this XamlTypeFinder.
	/// </summary>
	public virtual XamlTypeFinder Clone()
	{
		XamlTypeFinder xamlTypeFinder = new XamlTypeFinder();
		xamlTypeFinder.ImportFrom(this);
		return xamlTypeFinder;
	}

	/// <summary>
	/// Import information from another XamlTypeFinder.
	/// Use this if you override Clone().
	/// </summary>
	protected void ImportFrom(XamlTypeFinder source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		_registeredAssemblies.AddRange(source.RegisteredAssemblies);
		foreach (KeyValuePair<string, XamlNamespace> @namespace in source.namespaces)
		{
			namespaces.Add(@namespace.Key, @namespace.Value.Clone());
		}
		foreach (KeyValuePair<AssemblyNamespaceMapping, string> item in source.reverseDict)
		{
			reverseDict.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<AssemblyNamespaceMapping, List<string>> reverseDict in source.reverseDictList)
		{
			reverseDictList.Add(reverseDict.Key, reverseDict.Value.ToList());
		}
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	/// <summary>
	/// Creates a new XamlTypeFinder where the WPF namespaces are registered.
	/// </summary>
	public static XamlTypeFinder CreateWpfTypeFinder()
	{
		return WpfTypeFinder.Instance.Clone();
	}

	/// <summary>
	/// Converts the specified <see cref="T:System.Uri" /> to local.
	/// </summary>
	public virtual Uri ConvertUriToLocalUri(Uri uri)
	{
		return uri;
	}
}
