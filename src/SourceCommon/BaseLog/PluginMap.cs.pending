using System;
using System.Collections;
using SunEyeVision.SourceCommon.BaseLog.Repository;

namespace SunEyeVision.SourceCommon.BaseLog.Plugin;

public sealed class PluginMap
{
	private readonly Hashtable m_mapName2Plugin = new Hashtable();

	private readonly ILoggerRepository m_repository;

	public IPlugin this[string name]
	{
		get
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			lock (this)
			{
				return (IPlugin)m_mapName2Plugin[name];
			}
		}
	}

	public PluginCollection AllPlugins
	{
		get
		{
			lock (this)
			{
				return new PluginCollection(m_mapName2Plugin.Values);
			}
		}
	}

	public PluginMap(ILoggerRepository repository)
	{
		m_repository = repository;
	}

	public void Add(IPlugin plugin)
	{
		if (plugin == null)
		{
			throw new ArgumentNullException("plugin");
		}
		IPlugin plugin2 = null;
		lock (this)
		{
			plugin2 = m_mapName2Plugin[plugin.Name] as IPlugin;
			m_mapName2Plugin[plugin.Name] = plugin;
		}
		plugin2?.Shutdown();
		plugin.Attach(m_repository);
	}

	public void Remove(IPlugin plugin)
	{
		if (plugin == null)
		{
			throw new ArgumentNullException("plugin");
		}
		lock (this)
		{
			m_mapName2Plugin.Remove(plugin.Name);
		}
	}
}
