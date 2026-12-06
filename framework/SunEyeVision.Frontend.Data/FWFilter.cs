using System;
using System.Collections;
using System.Collections.Generic;
using SunEyeVision.Frontend.Interface;

namespace SunEyeVision.Frontend.Data;

public class FWFilter : ICustomFilter, IFilter, IName, IValueType, IGetDataPath, IGetResultValue
{
	private IList _Value;

	public const string FWFilterBindingPathPrefix = "Processmanager.CustomModule.";

	IName IFilter.Owner { get; set; }

	public string ValueType { get; set; }

	string IName.Name { get; set; }

	IList IFilter.Value
	{
		get
		{
			return _Value;
		}
		set
		{
			if (_Value != value)
			{
				_Value = value;
				if (ValueChanged != null)
				{
					ValueChanged(this, null);
				}
			}
		}
	}

	public bool IsDisplay { get; set; }

	public event EventHandler ValueChanged;

	public override string ToString()
	{
		return ((IFilter)this).Owner?.Name + "." + ((IName)this).Name;
	}

	public static string GetNameByStr(string str)
	{
		if (str == null || str == "")
		{
			return null;
		}
		int num = str.IndexOf(".");
		if (num == -1)
		{
			return null;
		}
		return str.Substring(num + 1);
	}

	public static string GetNameByDataPath(string strDataPath)
	{
		if (strDataPath == null || strDataPath == "")
		{
			return null;
		}
		int num = strDataPath.LastIndexOf('_');
		if (num == -1)
		{
			return null;
		}
		return strDataPath.Substring(num + 1, strDataPath.Length - num - 1 - 1);
	}

	public static bool IsFWFilterBindingPath(string strBindingPath)
	{
		return strBindingPath.Contains("Processmanager.CustomModule.");
	}

	string IGetDataPath.GetDataPath()
	{
		string[] array = new string[5] { "Processmanager.CustomModule.[", null, null, null, null };
		int num = 1;
		array[num] = (((IFilter)this).Owner as IGUID)?.Guid;
		array[2] = "_";
		array[3] = ((IName)this).Name;
		array[4] = "]";
		return string.Concat(array);
	}

	object IGetResultValue.GetValue(uint excuteCount, int index = -1, Dictionary<string, string> customConfig = null)
	{
		if (index >= 0)
		{
			if (((IFilter)this).Value == null || ((IFilter)this).Value.Count == 0)
			{
				return null;
			}
			index = ((index < ((IFilter)this).Value.Count) ? index : 0);
			if (((IFilter)this).Value.Count == 1)
			{
				return ((IFilter)this).Value[0];
			}
			return ((IFilter)this).Value;
		}
		return null;
	}

	void IGetResultValue.RemoveOutputFilter()
	{
	}

	void IGetResultValue.SetOutputFilter()
	{
	}
}
