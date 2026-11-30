using System;
using System.Collections.Generic;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public class ExtensionEntry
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
