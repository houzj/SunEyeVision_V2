using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.CodeBuild;

public class SolutionSection : IReadOnlyDictionary<string, string>, IReadOnlyCollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable
{
	private static readonly char[] forbiddenChars = new char[4] { '\n', '\r', '\0', '=' };

	private string sectionName;

	private string sectionType;

	private List<KeyValuePair<string, string>> entries = new List<KeyValuePair<string, string>>();

	public string SectionName
	{
		get
		{
			return sectionName;
		}
		set
		{
			if (sectionName != value)
			{
				Validate(value, sectionType);
				sectionName = value;
				Changed(this, EventArgs.Empty);
			}
		}
	}

	public string SectionType
	{
		get
		{
			return sectionType;
		}
		set
		{
			if (sectionType != value)
			{
				Validate(sectionName, value);
				sectionType = value;
				Changed(this, EventArgs.Empty);
			}
		}
	}

	public int Count
	{
		get
		{
			lock (entries)
			{
				return entries.Count;
			}
		}
	}

	public string this[string key]
	{
		get
		{
			lock (entries)
			{
				for (int i = 0; i < entries.Count; i++)
				{
					if (entries[i].Key == key)
					{
						return entries[i].Value;
					}
				}
			}
			return null;
		}
		set
		{
			Validate(key, value);
			lock (entries)
			{
				bool flag = false;
				for (int i = 0; i < entries.Count; i++)
				{
					if (entries[i].Key == key)
					{
						entries[i] = new KeyValuePair<string, string>(key, value);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					entries.Add(new KeyValuePair<string, string>(key, value));
				}
			}
			Changed(this, EventArgs.Empty);
		}
	}

	public IEnumerable<string> Keys
	{
		get
		{
			lock (entries)
			{
				return entries.Select((KeyValuePair<string, string> e) => e.Key).ToArray();
			}
		}
	}

	public IEnumerable<string> Values
	{
		get
		{
			lock (entries)
			{
				return entries.Select((KeyValuePair<string, string> e) => e.Value).ToArray();
			}
		}
	}

	public event EventHandler Changed = delegate
	{
	};

	private static void Validate(string key, string value)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (key.IndexOfAny(forbiddenChars) >= 0)
		{
			throw new ArgumentException("key contains invalid characters", "key");
		}
		if (value.IndexOfAny(forbiddenChars) >= 0)
		{
			throw new ArgumentException("value contains invalid characters", "value");
		}
	}

	public SolutionSection(string sectionName, string sectionType)
	{
		Validate(sectionName, sectionType);
		this.sectionName = sectionName;
		this.sectionType = sectionType;
	}

	public void Add(string key, string value)
	{
		Validate(key, value);
		lock (entries)
		{
			entries.Add(new KeyValuePair<string, string>(key, value));
		}
		Changed(this, EventArgs.Empty);
	}

	public bool Remove(string key)
	{
		bool flag;
		lock (entries)
		{
			flag = entries.RemoveAll((KeyValuePair<string, string> e) => e.Key == key) > 0;
		}
		if (flag)
		{
			Changed(this, EventArgs.Empty);
		}
		return flag;
	}

	public void Clear()
	{
		lock (entries)
		{
			entries.Clear();
		}
		Changed(this, EventArgs.Empty);
	}

	public bool ContainsKey(string key)
	{
		lock (entries)
		{
			for (int i = 0; i < entries.Count; i++)
			{
				if (entries[i].Key == key)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool TryGetValue(string key, out string value)
	{
		lock (entries)
		{
			for (int i = 0; i < entries.Count; i++)
			{
				if (entries[i].Key == key)
				{
					value = entries[i].Value;
					return true;
				}
			}
		}
		value = null;
		return false;
	}

	public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
	{
		lock (entries)
		{
			return entries.ToList().GetEnumerator();
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
