using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Windows;
using SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Extern;


namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public class ExtensionItemDecorator
{
	private struct ExtensionEntry2(Extension extension, ExtensionServer server)
	{
		internal readonly Extension Extension = extension;

		internal readonly ExtensionServer Server = server;
	}

	private FrameworkElement parent;

	private ExtensionServer[] _extensionServers;

	private bool[] _extensionServerIsApplied;

	private List<ExtensionEntry2> _extensions = new List<ExtensionEntry2>();

	private IExtensionItem ExtensionItem => parent as IExtensionItem;

	public ServiceContainer Services => parent.GetParent<IExtensionProvidePanel>()?.Services;

	public ExtensionItemDecorator(FrameworkElement uIElement)
	{
		parent = uIElement;
		parent.Loaded += DiagramItem_Loaded;
	}

	internal void SetExtensionServers(ExtensionManager extensionManager, ExtensionServer[] extensionServers)
	{
		_extensionServers = extensionServers;
		_extensionServerIsApplied = new bool[extensionServers.Length];
		for (int i = 0; i < _extensionServers.Length; i++)
		{
			bool flag = _extensionServers[i].ShouldApplyExtensions(ExtensionItem);
			if (flag != _extensionServerIsApplied[i])
			{
				_extensionServerIsApplied[i] = flag;
				ApplyUnapplyExtensionServer(extensionManager, flag, _extensionServers[i]);
			}
		}
	}

	private void DiagramItem_Loaded(object sender, RoutedEventArgs e)
	{
		if (_extensionServers == null)
		{
			IExtensionProvidePanel extensionProvidePanel = parent.GetParent<IExtensionProvidePanel>();
			if (extensionProvidePanel != null)
			{
				ExtensionManager extensionManager = extensionProvidePanel.Services.ExtensionManager();
				SetExtensionServers(extensionManager, extensionManager.GetExtensionServersForItem(ExtensionItem));
			}
		}
	}

	public void ReapplyExtensionServer(ExtensionServer server)
	{
		ExtensionManager extensionManager = Services.ExtensionManager();
		if (extensionManager == null)
		{
			return;
		}
		if (_extensionServers == null)
		{
			_extensionServers = extensionManager.GetExtensionServersForItem(ExtensionItem);
		}
		for (int i = 0; i < _extensionServers.Length; i++)
		{
			if (_extensionServers[i] == server)
			{
				bool flag = server.ShouldApplyExtensions(ExtensionItem);
				if ((server.ShouldBeReApplied() & flag) && flag == _extensionServerIsApplied[i])
				{
					_extensionServerIsApplied[i] = false;
					ApplyUnapplyExtensionServer(extensionManager, shouldApply: false, server);
				}
				if (flag != _extensionServerIsApplied[i])
				{
					_extensionServerIsApplied[i] = flag;
					ApplyUnapplyExtensionServer(extensionManager, flag, server);
				}
			}
		}
	}

	private void ApplyUnapplyExtensionServer(ExtensionManager extensionManager, bool shouldApply, ExtensionServer server)
	{
		if (shouldApply)
		{
			foreach (Extension item in extensionManager.CreateExtensions(server, ExtensionItem))
			{
				_extensions.Add(new ExtensionEntry2(item, server));
			}
			return;
		}
		_extensions.RemoveAll((ExtensionEntry2 entry) =>
		{
			if (entry.Server == server)
			{
				server.RemoveExtension(entry.Extension);
				return true;
			}
			return false;
		});
	}
}
