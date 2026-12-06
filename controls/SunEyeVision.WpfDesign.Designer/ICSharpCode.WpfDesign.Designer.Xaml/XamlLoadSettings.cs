using System;
using System.Collections.Generic;
using System.Reflection;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Xaml;

/// <summary>
/// Settings used to load a XAML document.
/// </summary>
public sealed class XamlLoadSettings
{
	public readonly ICollection<Assembly> DesignerAssemblies = new List<Assembly>();

	public readonly List<Action<XamlDesignContext>> CustomServiceRegisterFunctions = new List<Action<XamlDesignContext>>();

	public Action<XamlErrorService> ReportErrors = (XamlErrorService errorService) =>
	{
	};

	private XamlTypeFinder typeFinder = XamlTypeFinder.CreateWpfTypeFinder();

	public XamlTypeFinder TypeFinder
	{
		get
		{
			return typeFinder;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			typeFinder = value;
		}
	}

	public string CurrentProjectAssemblyName { get; set; }

	public XamlLoadSettings()
	{
		DesignerAssemblies.Add(typeof(XamlDesignContext).Assembly);
	}
}
