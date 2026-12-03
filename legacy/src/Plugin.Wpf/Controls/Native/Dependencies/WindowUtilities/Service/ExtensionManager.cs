using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public class ExtensionManager
{
	private readonly FrameworkElement _context;

	private HashSet<Assembly> _registeredAssemblies = new HashSet<Assembly>();

	private Dictionary<Type, List<ExtensionEntry>> _extensions = new Dictionary<Type, List<ExtensionEntry>>();

	private Dictionary<Type, ExtensionServer> _extensionServers = new Dictionary<Type, ExtensionServer>();

	private static readonly ExtensionEntry[] emptyExtensionEntryArray = new ExtensionEntry[0];

	public ExtensionManager(FrameworkElement context)
	{
		_context = context;
	}

	private void ReapplyExtensions(IEnumerable<IExtensionItem> items, ExtensionServer server)
	{
		foreach (IExtensionItem item in items)
		{
			item?.ExtensionDecorator.ReapplyExtensionServer(server);
		}
	}

	public void RegisterAssembly(Assembly assembly)
	{
		if (assembly == null)
		{
			throw new ArgumentNullException("assembly");
		}
		if (!_registeredAssemblies.Add(assembly))
		{
			return;
		}
		Type[] types = assembly.GetTypes();
		foreach (Type type in types)
		{
			object[] customAttributes = type.GetCustomAttributes(typeof(ExtensionForAttribute), inherit: false);
			if (customAttributes.Length != 0)
			{
				object[] array = customAttributes;
				for (int j = 0; j < array.Length; j++)
				{
					ExtensionForAttribute extensionForAttribute = (ExtensionForAttribute)array[j];
					ExtensionServer serverForExtension = GetServerForExtension(type);
					ExtensionAttribute extensionAttribute = type.GetCustomAttributes(typeof(ExtensionAttribute), inherit: false).FirstOrDefault() as ExtensionAttribute;
					AddExtensionEntry(extensionForAttribute.DesignedItemType, new ExtensionEntry(type, serverForExtension, extensionForAttribute.OverrideExtensions.ToList(), 0));
				}
			}
		}
	}

	private void AddExtensionEntry(Type extendedItemType, ExtensionEntry entry)
	{
		if (!_extensions.TryGetValue(extendedItemType, out var value))
		{
			List<ExtensionEntry> list = (_extensions[extendedItemType] = new List<ExtensionEntry>());
			value = list;
		}
		value.Add(entry);
	}

	private ExtensionServer GetServerForExtension(Type extensionType)
	{
		object[] customAttributes = extensionType.GetCustomAttributes(typeof(ExtensionServerAttribute), inherit: true);
		if (customAttributes.Length != 1)
		{
			throw new Exception("Extension types must have exactly one [ExtensionServer] attribute.");
		}
		return GetExtensionServer((ExtensionServerAttribute)customAttributes[0]);
	}

	public ExtensionServer GetExtensionServer(ExtensionServerAttribute attribute)
	{
		Type extensionServerType = attribute.ExtensionServerType;
		if (_extensionServers.TryGetValue(extensionServerType, out var value))
		{
			return value;
		}
		value = (ExtensionServer)Activator.CreateInstance(extensionServerType);
		value.InitializeExtensionServer(_context);
		_extensionServers[extensionServerType] = value;
		value.ShouldApplyExtensionsInvalidated += (object sender, ExtensionItemCollectionEventArgs e) =>
		{
			ReapplyExtensions(e.Items, (ExtensionServer)sender);
		};
		return value;
	}

	public IEnumerable<Extension> CreateExtensions(ExtensionServer server, IExtensionItem item, Type extensionType = null)
	{
		foreach (ExtensionEntry entry in GetExtensionEntries(item))
		{
			if (entry.Server == server && (extensionType == null || entry.ExtensionType == extensionType))
			{
				string disabledExtensions = Extension.GetDisabledExtensions(item as DependencyObject);
				if (string.IsNullOrEmpty(disabledExtensions) || !disabledExtensions.Split(';').Contains(entry.ExtensionType.Name))
				{
					yield return server.CreateExtension(entry.ExtensionType, item);
				}
			}
		}
	}

	private List<ExtensionEntry> GetExtensionEntries(Type extendedItemType)
	{
		List<ExtensionEntry> list = new List<ExtensionEntry>();
		List<Type> overriddenExtensions = new List<Type>();
		IEnumerable<ExtensionEntry> enumerable = _extensions.Where((KeyValuePair<Type, List<ExtensionEntry>> x) => x.Key.IsAssignableFrom(extendedItemType)).SelectMany((KeyValuePair<Type, List<ExtensionEntry>> x) => x.Value);
		foreach (ExtensionEntry item in enumerable)
		{
			if (!overriddenExtensions.Contains(item.ExtensionType))
			{
				overriddenExtensions.AddRange(item.OverriddenExtensionTypes);
				list.RemoveAll((ExtensionEntry x) => overriddenExtensions.Contains(x.ExtensionType));
				list.Add(item);
			}
		}
		return list.OrderBy((ExtensionEntry x) => x.Order).ToList();
	}

	private IEnumerable<ExtensionEntry> GetExtensionEntries(IExtensionItem extendedItem)
	{
		return GetExtensionEntries(extendedItem.GetType());
	}

	public ExtensionServer[] GetExtensionServersForItem(IExtensionItem item)
	{
		HashSet<ExtensionServer> hashSet = new HashSet<ExtensionServer>();
		foreach (ExtensionEntry extensionEntry in GetExtensionEntries(item))
		{
			hashSet.Add(extensionEntry.Server);
		}
		return hashSet.ToArray();
	}
}
