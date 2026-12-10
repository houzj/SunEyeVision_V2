using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Xaml;
using System.Xml;
using System.Xml.Linq;

namespace SunEyeVision.CodeBuild.Define;

public sealed class Properties : INotifyPropertyChanged, ICloneable
{
	public static readonly Version FileVersion = new Version(2, 0, 0);

	private object syncRoot;

	private Properties parent;

	private Dictionary<string, object> dict = new Dictionary<string, object>();

	private bool isDirty;

	public bool IsDirty
	{
		get
		{
			return isDirty;
		}
		set
		{
			lock (syncRoot)
			{
				if (value)
				{
					MakeDirty();
				}
				else
				{
					CleanDirty();
				}
			}
		}
	}

	public string this[string key]
	{
		get
		{
			lock (syncRoot)
			{
				dict.TryGetValue(key, out var value);
				return (value as string) ?? string.Empty;
			}
		}
		set
		{
			Set(key, value);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public Properties()
	{
		syncRoot = new object();
	}

	private Properties(Properties parent)
	{
		this.parent = parent;
		syncRoot = parent.syncRoot;
	}

	private void OnPropertyChanged(string key)
	{
	}

	private void MakeDirty()
	{
		if (!isDirty)
		{
			isDirty = true;
			if (parent != null)
			{
				parent.MakeDirty();
			}
		}
	}

	private void CleanDirty()
	{
		if (!isDirty)
		{
			return;
		}
		isDirty = false;
		foreach (Properties item in dict.Values.OfType<Properties>())
		{
			item.CleanDirty();
		}
	}

	public T Get<T>(string key, T defaultValue)
	{
		lock (syncRoot)
		{
			if (dict.TryGetValue(key, out var value))
			{
				try
				{
					return (T)Deserialize(value, typeof(T));
				}
				catch (SerializationException)
				{
					return defaultValue;
				}
			}
			return defaultValue;
		}
	}

	public void Set<T>(string key, T value)
	{
		object serializedValue = Serialize(value, typeof(T), key);
		SetSerializedValue(key, serializedValue);
	}

	private void SetSerializedValue(string key, object serializedValue)
	{
		if (serializedValue == null)
		{
			Remove(key);
			return;
		}
		lock (syncRoot)
		{
			if (dict.TryGetValue(key, out var value))
			{
				if (object.Equals(serializedValue, value))
				{
					return;
				}
				HandleOldValue(value);
			}
			dict[key] = serializedValue;
		}
		OnPropertyChanged(key);
	}

	public IReadOnlyList<T> GetList<T>(string key)
	{
		lock (syncRoot)
		{
			if (dict.TryGetValue(key, out var value) && value is object[] array)
			{
				try
				{
					T[] array2 = new T[array.Length];
					for (int i = 0; i < array2.Length; i++)
					{
						array2[i] = (T)Deserialize(array[i], typeof(T));
					}
					return array2;
				}
				catch (XamlObjectWriterException)
				{
				}
				catch (NotSupportedException)
				{
				}
			}
			return new T[0];
		}
	}

	public void SetList<T>(string key, IEnumerable<T> value)
	{
		if (value == null)
		{
			Remove(key);
			return;
		}
		T[] array = value.ToArray();
		if (array.Length == 0)
		{
			Remove(key);
			return;
		}
		object[] array2 = new object[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = Serialize(array[i], typeof(T), null);
		}
		SetSerializedValue(key, array2);
	}

	private object Serialize(object value, Type sourceType, string key)
	{
		if (value == null)
		{
			return null;
		}
		TypeConverter converter = TypeDescriptor.GetConverter(sourceType);
		if (converter != null && converter.CanConvertTo(typeof(string)) && converter.CanConvertFrom(typeof(string)))
		{
			return converter.ConvertToInvariantString(value);
		}
		XElement xElement = new XElement("SerializedObject");
		if (key != null)
		{
			xElement.Add(new XAttribute("key", key));
		}
		using XmlWriter writer = xElement.CreateWriter();
		XamlServices.Save(writer, value);
		return xElement;
	}

	private object Deserialize(object serializedVal, Type targetType)
	{
		if (serializedVal == null)
		{
			return null;
		}
		if (serializedVal is XElement xElement)
		{
			using XmlReader xmlReader = xElement.Elements().Single().CreateReader();
			return XamlServices.Load(xmlReader);
		}
		if (!(serializedVal is string text))
		{
			throw new InvalidOperationException("Cannot read a properties container as a single value");
		}
		return TypeDescriptor.GetConverter(targetType).ConvertFromInvariantString(text);
	}

	public bool Remove(string key)
	{
		bool flag = false;
		lock (syncRoot)
		{
			if (dict.TryGetValue(key, out var value))
			{
				flag = true;
				HandleOldValue(value);
				MakeDirty();
				dict.Remove(key);
			}
		}
		if (flag)
		{
			OnPropertyChanged(key);
		}
		return flag;
	}

	public Properties NestedProperties(string key)
	{
		bool flag = false;
		Properties properties;
		lock (syncRoot)
		{
			dict.TryGetValue(key, out var value);
			properties = value as Properties;
			if (properties == null)
			{
				properties = new Properties(this);
				dict[key] = properties;
				flag = true;
			}
		}
		if (flag)
		{
			OnPropertyChanged(key);
		}
		return properties;
	}

	private void HandleOldValue(object oldValue)
	{
		if (oldValue is Properties properties)
		{
			properties.parent = null;
		}
	}

	private void SetSyncRoot(object newSyncRoot)
	{
		syncRoot = newSyncRoot;
		foreach (Properties item in dict.Values.OfType<Properties>())
		{
			item.SetSyncRoot(newSyncRoot);
		}
	}

	public Properties Clone()
	{
		lock (syncRoot)
		{
			return CloneWithParent(null);
		}
	}

	private Properties CloneWithParent(Properties parent)
	{
		Properties properties = ((parent != null) ? new Properties(parent) : new Properties());
		foreach (KeyValuePair<string, object> item in dict)
		{
			if (item.Value is Properties properties2)
			{
				properties.dict.Add(item.Key, properties2.CloneWithParent(properties));
			}
			else
			{
				properties.dict.Add(item.Key, item.Value);
			}
		}
		return properties;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	internal static Properties ReadFromAttributes(XmlReader reader)
	{
		Properties properties = new Properties();
		if (reader.HasAttributes)
		{
			for (int i = 0; i < reader.AttributeCount; i++)
			{
				reader.MoveToAttribute(i);
				string value = reader.NameTable.Add(reader.Value);
				properties[reader.Name] = value;
			}
			reader.MoveToElement();
		}
		return properties;
	}

	public static Properties Load(FileName fileName)
	{
		return Load(XDocument.Load(fileName).Root);
	}

	public static Properties Load(XElement element)
	{
		Properties properties = new Properties();
		properties.LoadContents(element.Elements());
		return properties;
	}

	private void LoadContents(IEnumerable<XElement> elements)
	{
		foreach (XElement element in elements)
		{
			string text = (string)element.Attribute("key");
			if (text != null)
			{
				switch (element.Name.LocalName)
				{
				case "Property":
					dict[text] = element.Value;
					break;
				case "Array":
					dict[text] = LoadArray(element.Elements());
					break;
				case "SerializedObject":
					dict[text] = new XElement(element);
					break;
				case "Properties":
				{
					Properties properties = new Properties(this);
					properties.LoadContents(element.Elements());
					dict[text] = properties;
					break;
				}
				}
			}
		}
	}

	private static object[] LoadArray(IEnumerable<XElement> elements)
	{
		List<object> list = new List<object>();
		foreach (XElement element in elements)
		{
			switch (element.Name.LocalName)
			{
			case "Null":
				list.Add(null);
				break;
			case "Element":
				list.Add(element.Value);
				break;
			case "SerializedObject":
				list.Add(new XElement(element));
				break;
			}
		}
		return list.ToArray();
	}

	public void Save(FileName fileName)
	{
	}

	private IReadOnlyList<XElement> SaveContents()
	{
		List<XElement> list = new List<XElement>();
		foreach (KeyValuePair<string, object> item in dict)
		{
			XAttribute xAttribute = new XAttribute("key", item.Key);
			if (item.Value is Properties properties)
			{
				properties.SaveContents();
			}
			else if (item.Value is object[])
			{
				object[] array = (object[])item.Value;
				XElement[] array2 = new XElement[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] is XElement other)
					{
						array2[i] = new XElement(other);
					}
					else if (array[i] == null)
					{
						array2[i] = new XElement("Null");
					}
					else
					{
						array2[i] = new XElement("Element", (string)array[i]);
					}
				}
				list.Add(new XElement("Array", xAttribute, array2));
			}
			else if (item.Value is XElement)
			{
				list.Add(new XElement((XElement)item.Value));
			}
			else
			{
				list.Add(new XElement("Property", xAttribute, (string)item.Value));
			}
		}
		return list;
	}
}
