using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Xaml;

public sealed class XamlComponentService : IComponentService, IDisposable
{
	private sealed class IdentityEqualityComparer : IEqualityComparer<object>
	{
		internal static readonly IdentityEqualityComparer Instance = new IdentityEqualityComparer();

		int IEqualityComparer<object>.GetHashCode(object obj)
		{
			return RuntimeHelpers.GetHashCode(obj);
		}

		bool IEqualityComparer<object>.Equals(object x, object y)
		{
			return x == y;
		}
	}

	private readonly XamlDesignContext _context;

	private Dictionary<object, XamlDesignItem> _sites = new Dictionary<object, XamlDesignItem>(IdentityEqualityComparer.Instance);

	private bool disposedValue = false;

	public event EventHandler<DesignItemPropertyChangedEventArgs> PropertyChanged;

	public event EventHandler<DesignItemEventArgs> ComponentRegisteredAndAddedToContainer;

	public event EventHandler<DesignItemEventArgs> ComponentRegistered;

	public event EventHandler<DesignItemEventArgs> ComponentRemoved;

	public XamlComponentService(XamlDesignContext context)
	{
		_context = context;
	}

	public DesignItem GetDesignItem(object component)
	{
		return GetDesignItem(component, findByView: false);
	}

	public List<DesignItem> GetAllDesignItems()
	{
		List<DesignItem> list = new List<DesignItem>();
		if (_context.RootItem != null)
		{
			getChildDesignItems(_context.RootItem, list);
		}
		return list;
	}

	private void getChildDesignItems(DesignItem di, List<DesignItem> diList)
	{
		diList.Add(di);
		if (di.ContentProperty?.Value != null)
		{
			getChildDesignItems(di.ContentProperty?.Value, diList);
		}
		DesignItemProperty contentProperty = di.ContentProperty;
		if (contentProperty == null || !contentProperty.IsCollection || di.ContentProperty.CollectionElements.Count == 0)
		{
			return;
		}
		foreach (DesignItem collectionElement in di.ContentProperty.CollectionElements)
		{
			getChildDesignItems(collectionElement, diList);
		}
	}

	public DesignItem GetDesignItem(object component, bool findByView)
	{
		if (component == null)
		{
			throw new ArgumentNullException("component");
		}
		_sites.TryGetValue(component, out var value);
		if (findByView)
		{
			return value ?? _sites.Values.FirstOrDefault((XamlDesignItem x) => object.Equals(x.View, component));
		}
		return value;
	}

	public void SetDefaultPropertyValues(DesignItem designItem)
	{
		Dictionary<DependencyProperty, object> defaultPropertyValues = Metadata.GetDefaultPropertyValues(designItem.ComponentType);
		if (defaultPropertyValues == null)
		{
			return;
		}
		foreach (KeyValuePair<DependencyProperty, object> item in defaultPropertyValues)
		{
			designItem.Properties[item.Key].SetValue(item.Value);
		}
	}

	public DesignItem RegisterComponentForDesigner(object component)
	{
		if (component == null)
		{
			component = new NullExtension();
		}
		else if (component is Type)
		{
			component = new TypeExtension((Type)component);
		}
		XamlDesignItem xamlDesignItem = new XamlDesignItem(_context.Document.CreateObject(component), _context);
		_context.Services.ExtensionManager.ApplyDesignItemInitializers(xamlDesignItem);
		if (!(component is string))
		{
			_sites.Add(component, xamlDesignItem);
		}
		if (ComponentRegistered != null)
		{
			ComponentRegistered(this, new DesignItemEventArgs(xamlDesignItem));
		}
		return xamlDesignItem;
	}

	public DesignItem RegisterComponentForDesignerRecursiveUsingXaml(object component)
	{
		string xaml = XamlWriter.Save(component);
		XamlObject obj = XamlParser.ParseSnippet(((XamlDesignItem)_context.RootItem).XamlObject, xaml, ((XamlDesignContext)_context.RootItem.Context).ParserSettings);
		return RegisterXamlComponentRecursive(obj);
	}

	/// <summary>
	/// registers components from an existing XAML tree
	/// </summary>
	internal void RaiseComponentRegisteredAndAddedToContainer(DesignItem obj)
	{
		if (ComponentRegisteredAndAddedToContainer != null)
		{
			ComponentRegisteredAndAddedToContainer(this, new DesignItemEventArgs(obj));
		}
	}

	/// <summary>
	/// registers components from an existing XAML tree
	/// </summary>
	internal XamlDesignItem RegisterXamlComponentRecursive(XamlObject obj)
	{
		if (obj == null)
		{
			return null;
		}
		foreach (XamlProperty property in obj.Properties)
		{
			RegisterXamlComponentRecursive(property.PropertyValue as XamlObject);
			foreach (XamlPropertyValue collectionElement in property.CollectionElements)
			{
				RegisterXamlComponentRecursive(collectionElement as XamlObject);
			}
		}
		XamlDesignItem xamlDesignItem = new XamlDesignItem(obj, _context);
		_context.Services.ExtensionManager.ApplyDesignItemInitializers(xamlDesignItem);
		_sites.Add(xamlDesignItem.Component, xamlDesignItem);
		if (ComponentRegistered != null)
		{
			ComponentRegistered(this, new DesignItemEventArgs(xamlDesignItem));
		}
		if (_context.RootItem != null && !string.IsNullOrEmpty(xamlDesignItem.Name))
		{
			INameScope nameScopeFromObject = NameScopeHelper.GetNameScopeFromObject(((XamlDesignItem)_context.RootItem).XamlObject);
			if (nameScopeFromObject != null)
			{
				NameScopeHelper.ClearNameScopeProperty(obj.Instance);
				string text = xamlDesignItem.Name;
				if (text != null && nameScopeFromObject.FindName(text) != null)
				{
					int num = text.LastIndexOf("_Copy", StringComparison.Ordinal);
					if (num < 0)
					{
						text += "_Copy";
					}
					else if (!text.EndsWith("_Copy", StringComparison.Ordinal))
					{
						string s = text.Substring(num + "_Copy".Length);
						text = ((!int.TryParse(s, out var _)) ? (text + "_Copy") : text.Remove(num + "_Copy".Length));
					}
					int num2 = 1;
					string text2 = text;
					while (nameScopeFromObject.FindName(text) != null)
					{
						text = text2 + num2++;
					}
					xamlDesignItem.Name = text;
				}
				nameScopeFromObject.RegisterName(text, obj.Instance);
			}
		}
		return xamlDesignItem;
	}

	/// <summary>
	/// raises the Property changed Events
	/// </summary>
	internal void RaisePropertyChanged(XamlModelProperty property)
	{
		PropertyChanged?.Invoke(this, new DesignItemPropertyChangedEventArgs(property.DesignItem, property));
	}

	/// <summary>
	/// raises the RaiseComponentRemoved Event
	/// </summary>
	internal void RaiseComponentRemoved(DesignItem item)
	{
		ComponentRemoved?.Invoke(this, new DesignItemEventArgs(item));
	}

	private void Dispose(bool disposing)
	{
		if (!disposedValue)
		{
			if (disposing)
			{
				_sites.Clear();
			}
			disposedValue = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}
}
