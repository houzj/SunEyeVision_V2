using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using SunEyeVision.Xml;

namespace SunEyeVision.Frontend.Data;

public class ValveBaseNode : BaseNode, INotifyPropertyChanged
{
	public string ValveNames = "";

	public virtual object ValveOwner { get; set; }

	public string ValveSource
	{
		get
		{
			return ValveNames;
		}
		set
		{
			if (ValveNames != value)
			{
				ValveNames = value;
				OnPropertyChanged("ValveSource");
			}
		}
	}

	public List<string> ValveList
	{
		get
		{
			if (!string.IsNullOrEmpty(ValveNames))
			{
				return ValveNames.Split(',').ToList();
			}
			return null;
		}
		set
		{
			SetSelfValveNames(value);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public virtual void SetValveNames(string valveNames)
	{
		ValveNames = valveNames;
	}

	public virtual void SetValveNamesSelfAndChildren(List<string> valveNames)
	{
		SetSelfValveNames(valveNames);
	}

	public virtual void RenameValveNamesSelfAndChildren(Dictionary<string, string> newVaveNames)
	{
		if (newVaveNames == null)
		{
			return;
		}
		List<string> list = new List<string>();
		if (ValveList == null)
		{
			foreach (string value in newVaveNames.Values)
			{
				list.Add(value);
			}
		}
		else
		{
			for (int i = 0; i < ValveList.Count; i++)
			{
				foreach (string key in newVaveNames.Keys)
				{
					if (ValveList[i].Contains(key))
					{
						list.Add(newVaveNames[key]);
						break;
					}
				}
			}
		}
		SetSelfValveNames(list);
	}

	public void SetSelfValveNames(List<string> valveNames)
	{
		if (valveNames != null && valveNames.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string valveName in valveNames)
			{
				stringBuilder.Append(valveName).Append(",");
			}
			ValveSource = stringBuilder.Remove(stringBuilder.Length - 1, 1).ToString();
		}
		else
		{
			ValveSource = null;
		}
	}
}
