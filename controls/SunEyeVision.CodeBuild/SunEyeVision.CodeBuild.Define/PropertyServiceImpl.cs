using System;
using System.ComponentModel;

namespace SunEyeVision.CodeBuild.Define;

public class PropertyServiceImpl : IPropertyService, INotifyPropertyChanged
{
	private readonly Properties properties;

	public virtual DirectoryName ConfigDirectory
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual DirectoryName DataDirectory
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public Properties MainPropertiesContainer => properties;

	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			properties.PropertyChanged += value;
		}
		remove
		{
			properties.PropertyChanged -= value;
		}
	}

	public PropertyServiceImpl()
	{
		properties = new Properties();
	}

	public PropertyServiceImpl(Properties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		this.properties = properties;
	}

	public T Get<T>(string key, T defaultValue)
	{
		return properties.Get(key, defaultValue);
	}

	public Properties NestedProperties(string key)
	{
		return properties.NestedProperties(key);
	}

	public void Set<T>(string key, T value)
	{
		properties.Set(key, value);
	}

	public virtual void Save()
	{
	}

	public virtual Properties LoadExtraProperties(string key)
	{
		return new Properties();
	}

	public virtual void SaveExtraProperties(string key, Properties p)
	{
	}
}
