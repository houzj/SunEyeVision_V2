using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.Utility;

namespace SunEyeVision.Frontend.Base.Utility;

public static class DataSourceHelper
{
	private static readonly Dictionary<string, IDataSource> _cache = new Dictionary<string, IDataSource>();

	private static readonly object _cacheLock = new object();

	private static readonly Dictionary<string, IDataSource[]> _caches = new Dictionary<string, IDataSource[]>();

	private static readonly object __cachesLock = new object();

	private static readonly Dictionary<string, IDataSource> _gcache = new Dictionary<string, IDataSource>();

	private static readonly object _gcacheLock = new object();

	private static IDataSource p_FindDataSource(this string path, string valueType)
	{
		int num = path.LastIndexOf(" ", StringComparison.Ordinal);
		if (num < 1)
		{
			return null;
		}
		IDataSourceHost[] dataSources = ServerManager.Instance.GetDataSources();
		if (dataSources == null)
		{
			return null;
		}
		string modulename = path.Substring(0, num);
		return (from source in dataSources
			let mname = source.ToString().Split('_')[0]
			where modulename.StartsWith(mname)
			from filter in source.DataSources
			let full = mname + " " + FilterName(filter)
			where full == path && valueType == filter.Type
			select filter).FirstOrDefault();
	}

	public static string FilterName(this IDataSource filter)
	{
		string text = filter.ToString();
		int startIndex = text.IndexOf(' ', text.IndexOf(' ') + 1) + 1;
		return text.Substring(startIndex);
	}

	public static IDataSource FindDataSource(this string path, string valueType)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return null;
		}
		if (path.Contains("13000 " + ResourceHelper.FindResoure("GlobalVariableModule")))
		{
			valueType = GetGlovalvariableSelectedType(valueType);
		}
		IDataSource value;
		lock (_gcacheLock)
		{
			if (_gcache.TryGetValue(path + " " + valueType, out value))
			{
				return value;
			}
		}
		value = path.p_FindDataSource(valueType);
		if (value == null)
		{
			return null;
		}
		lock (_gcacheLock)
		{
			_gcache.Add(path + " " + valueType, value);
		}
		return value;
	}

	private static string GetGlovalvariableSelectedType(string valueType)
	{
		string result = string.Empty;
		switch (valueType)
		{
		case "integerparam":
		case "int":
			result = "int";
			break;
		case "floatparam":
		case "float":
			result = "float";
			break;
		case "string":
			result = "string";
			break;
		}
		return result;
	}

	public static IDataSource FindDataSource(this string path, IBinding pData)
	{
		return path.FindDataSource(pData.ValueType);
	}

	public static IDataSource FindDataSource(this string path)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(path))
			{
				return null;
			}
			IDataSource value;
			lock (_cacheLock)
			{
				if (_cache.TryGetValue(path, out value))
				{
					return value;
				}
			}
			string[] array = path.Split('+');
			if (array.Length != 3)
			{
				return null;
			}
			IDataSourceHost[] dataSources = ServerManager.Instance.GetDataSources();
			if (dataSources == null)
			{
				return null;
			}
			value = (from source in dataSources
				from filter in source.DataSources
				where filter.FilterName == array[2] && filter.strPubAddress == array[0]
				select filter).FirstOrDefault();
			if (value == null)
			{
				return null;
			}
			lock (_cacheLock)
			{
				if (!_cache.ContainsKey(path))
				{
					_cache.Add(path, value);
				}
			}
			return value;
		}
		catch
		{
			return null;
		}
	}

	public static IDataSource[] FindDataSourceByModuleAddress(this string address)
	{
		if (string.IsNullOrWhiteSpace(address))
		{
			return null;
		}
		IDataSource[] value;
		lock (__cachesLock)
		{
			if (_caches.TryGetValue(address, out value))
			{
				return value;
			}
		}
		IDataSourceHost[] dataSources = ServerManager.Instance.GetDataSources();
		if (dataSources == null)
		{
			return null;
		}
		value = (from source in dataSources
			from filter in source.DataSources
			where filter.strPubAddress == address
			select filter).ToArray();
		lock (__cachesLock)
		{
			_caches.Add(address, value);
		}
		return value;
	}

	public static void ClearCache()
	{
		lock (__cachesLock)
		{
			_caches.Clear();
		}
		lock (_cacheLock)
		{
			_cache.Clear();
		}
		lock (_gcacheLock)
		{
			_gcache.Clear();
		}
	}

	public static string Convert100SignValue(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		string result = value;
		if (value.StartsWith("%") && value.EndsWith("%") && value.Length > 2)
		{
			result = value.Substring(1, value.Length - 2);
		}
		return result;
	}

	public static string RemoveExternParentheses(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		string result = value;
		if (value.StartsWith("(") && value.EndsWith(")") && value.Length > 2)
		{
			result = value.Substring(1, value.Length - 2);
		}
		return result;
	}
}
