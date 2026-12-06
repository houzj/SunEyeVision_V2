using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ICSharpCode.WpfDesign.Extensions;

/// <summary>
/// Manages extension creation for a design context.
/// </summary>
public sealed class ExtensionManager : IDisposable
{
	private sealed class ExtensionEntry
	{
		internal readonly Type ExtensionType;

		internal readonly ExtensionServer Server;

		internal readonly List<Type> OverriddenExtensionTypes = new List<Type>();

		internal readonly int Order;

		public ExtensionEntry(Type extensionType, ExtensionServer server, Type overriddenExtensionType, int order)
		{
			ExtensionType = extensionType;
			Server = server;
			OverriddenExtensionTypes.Add(overriddenExtensionType);
			Order = order;
		}

		public ExtensionEntry(Type extensionType, ExtensionServer server, List<Type> overriddenExtensionTypes, int order)
		{
			ExtensionType = extensionType;
			Server = server;
			OverriddenExtensionTypes = overriddenExtensionTypes;
			Order = order;
		}
	}

	private readonly DesignContext _context;

	private Dictionary<Type, List<ExtensionEntry>> _extensions = new Dictionary<Type, List<ExtensionEntry>>();

	private static readonly ExtensionEntry[] emptyExtensionEntryArray = new ExtensionEntry[0];

	private HashSet<Assembly> _registeredAssemblies = new HashSet<Assembly>();

	private Dictionary<Type, ExtensionServer> _extensionServers = new Dictionary<Type, ExtensionServer>();

	private static readonly object[] emptyObjectArray = new object[0];

	internal ExtensionManager(DesignContext context)
	{
		_context = context;
		context.Services.RunWhenAvailable((IComponentService componentService) =>
		{
			componentService.ComponentRegistered += OnComponentRegistered;
		});
	}

	private void OnComponentRegistered(object sender, DesignItemEventArgs e)
	{
		e.Item.SetExtensionServers(this, GetExtensionServersForItem(e.Item));
	}

	/// <summary>
	/// Re-applies extensions from the ExtensionServer to the specified design items.
	/// </summary>
	private void ReapplyExtensions(IEnumerable<DesignItem> items, ExtensionServer server)
	{
		foreach (DesignItem item in items)
		{
			item?.ReapplyExtensionServer(this, server);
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

	/// <summary>
	/// Remove a Extension form a Type, so it is not used!
	/// </summary>
	/// <param name="extendedItemType"></param>
	/// <param name="extensionType"></param>
	public void RemoveExtension(Type extendedItemType, Type extensionType)
	{
		if (!_extensions.TryGetValue(extendedItemType, out var value))
		{
			List<ExtensionEntry> list = (_extensions[extendedItemType] = new List<ExtensionEntry>());
			value = list;
		}
		value.RemoveAll((ExtensionEntry x) => x.ExtensionType == extensionType);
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

	/// <summary>
	/// Gets all the types of all extensions that are applied to the specified item type.
	/// </summary>
	public IEnumerable<Type> GetExtensionTypes(Type extendedItemType)
	{
		if (extendedItemType == null)
		{
			throw new ArgumentNullException("extendedItemType");
		}
		foreach (ExtensionEntry entry in GetExtensionEntries(extendedItemType))
		{
			yield return entry.ExtensionType;
		}
	}

	private IEnumerable<ExtensionEntry> GetExtensionEntries(DesignItem extendedItem)
	{
		if (extendedItem.Component == null)
		{
			return emptyExtensionEntryArray;
		}
		return GetExtensionEntries(extendedItem.ComponentType);
	}

	private ExtensionServer[] GetExtensionServersForItem(DesignItem item)
	{
		HashSet<ExtensionServer> hashSet = new HashSet<ExtensionServer>();
		foreach (ExtensionEntry extensionEntry in GetExtensionEntries(item))
		{
			hashSet.Add(extensionEntry.Server);
		}
		return hashSet.ToArray();
	}

	internal IEnumerable<Extension> CreateExtensions(ExtensionServer server, DesignItem item, Type extensionType = null)
	{
		foreach (ExtensionEntry entry in GetExtensionEntries(item))
		{
			if (entry.Server == server && (extensionType == null || entry.ExtensionType == extensionType))
			{
				string disabledExtensions = Extension.GetDisabledExtensions(item.View);
				if (string.IsNullOrEmpty(disabledExtensions) || !disabledExtensions.Split(';').Contains(entry.ExtensionType.Name))
				{
					yield return server.CreateExtension(entry.ExtensionType, item);
				}
			}
		}
	}

	/// <summary>
	/// Registers extensions from the specified assembly.
	/// </summary>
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
					AddExtensionEntry(extensionForAttribute.DesignedItemType, new ExtensionEntry(type, serverForExtension, extensionForAttribute.OverrideExtensions.ToList(), extensionAttribute?.Order ?? 0));
				}
			}
		}
	}

	private ExtensionServer GetServerForExtension(Type extensionType)
	{
		object[] customAttributes = extensionType.GetCustomAttributes(typeof(ExtensionServerAttribute), inherit: true);
		if (customAttributes.Length != 1)
		{
			throw new DesignerException("Extension types must have exactly one [ExtensionServer] attribute.");
		}
		return GetExtensionServer((ExtensionServerAttribute)customAttributes[0]);
	}

	/// <summary>
	/// Gets the extension server for the specified extension server attribute.
	/// </summary>
	public ExtensionServer GetExtensionServer(ExtensionServerAttribute attribute)
	{
		if (attribute == null)
		{
			throw new ArgumentNullException("attribute");
		}
		Type extensionServerType = attribute.ExtensionServerType;
		if (_extensionServers.TryGetValue(extensionServerType, out var value))
		{
			return value;
		}
		value = (ExtensionServer)Activator.CreateInstance(extensionServerType);
		value.InitializeExtensionServer(_context);
		_extensionServers[extensionServerType] = value;
		value.ShouldApplyExtensionsInvalidated += (object sender, DesignItemCollectionEventArgs e) =>
		{
			ReapplyExtensions(e.Items, (ExtensionServer)sender);
		};
		return value;
	}

	/// <summary>
	/// Create an instance of the specified type using the specified arguments.
	/// The instance is created using a CustomInstanceFactory registered for the type,
	/// or using reflection if no instance factory is found.
	/// </summary>
	public object CreateInstanceWithCustomInstanceFactory(Type instanceType, object[] arguments)
	{
		if (instanceType == null)
		{
			throw new ArgumentNullException("instanceType");
		}
		if (arguments == null)
		{
			arguments = emptyObjectArray;
		}
		foreach (Type extensionType in GetExtensionTypes(instanceType))
		{
			if (typeof(CustomInstanceFactory).IsAssignableFrom(extensionType))
			{
				CustomInstanceFactory customInstanceFactory = (CustomInstanceFactory)Activator.CreateInstance(extensionType);
				return customInstanceFactory.CreateInstance(instanceType, arguments);
			}
		}
		return CustomInstanceFactory.DefaultInstanceFactory.CreateInstance(instanceType, arguments);
	}

	/// <summary>
	/// Applies all DefaultInitializer extensions on the design item.
	/// </summary>
	public void ApplyDefaultInitializers(DesignItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		foreach (ExtensionEntry extensionEntry in GetExtensionEntries(item))
		{
			if (typeof(DefaultInitializer).IsAssignableFrom(extensionEntry.ExtensionType))
			{
				DefaultInitializer defaultInitializer = (DefaultInitializer)Activator.CreateInstance(extensionEntry.ExtensionType);
				defaultInitializer.InitializeDefaults(item);
			}
		}
	}

	/// <summary>
	/// Applies all DefaultInitializer extensions on the design item.
	/// </summary>
	public void ApplyDesignItemInitializers(DesignItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		foreach (ExtensionEntry extensionEntry in GetExtensionEntries(item))
		{
			if (typeof(DesignItemInitializer).IsAssignableFrom(extensionEntry.ExtensionType))
			{
				DesignItemInitializer designItemInitializer = (DesignItemInitializer)Activator.CreateInstance(extensionEntry.ExtensionType);
				designItemInitializer.InitializeDesignItem(item);
			}
		}
	}

	public void Dispose()
	{
		foreach (ExtensionServer value in _extensionServers.Values)
		{
			if (value is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}
}
