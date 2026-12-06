using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SunEyeVision.PropertyGrid.Controls;

public class MultiCheckViewModel : INotifyPropertyChanged
{
	private const char SplitChar = ',';

	private List<CheckItem> _enumEntrysA;

	public List<CheckItem> EnumEntrysA
	{
		get
		{
			return _enumEntrysA;
		}
		set
		{
			_enumEntrysA = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string propName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	public bool SetFieldCallerMember<T>(ref T field, T value, [CallerMemberName] string propName = "")
	{
		bool result = false;
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			OnPropertyChanged(propName);
			result = true;
		}
		return result;
	}

	public MultiCheckViewModel(List<string> enumEntrysA, string strValue)
	{
		if (enumEntrysA == null)
		{
			EnumEntrysA = null;
			return;
		}
		string[] strs = parseValue(strValue);
		IEnumerable<CheckItem> source = from t in enumEntrysA
			where !string.IsNullOrEmpty(t)
			select new CheckItem(t, strs.Contains(t));
		EnumEntrysA = source.ToList();
	}

	public string GetResult()
	{
		string text = "";
		if (EnumEntrysA == null)
		{
			return text;
		}
		foreach (CheckItem item in EnumEntrysA)
		{
			if (item.IsSelectedA)
			{
				text = text + item.ToString() + ",";
			}
		}
		return text.TrimEnd(',');
	}

	public string[] parseValue(string strValue)
	{
		if (string.IsNullOrEmpty(strValue))
		{
			return new string[1] { strValue };
		}
		return strValue.Split(',');
	}
}
