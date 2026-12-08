using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据分类「分类设置」容器（原厂 DataClassificationConfig，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataClassificationModuleControl/Apps.XmlParser.ParamTab/DataClassificationConfig.cs）。
///
/// 落库四组参数（与原厂 GetParamUnit 读回格式一致）：
///   ClassText     "{分类名}:{序号};"…
///   GroupText     "{组名}:{组号}:{分类名};"…
///   ConditionText "%{订阅路径}%:{类型}:{下限}:{上限}:{组号}:{条件号}:{分类名};"…
///   IsIncompatible "1"/"0"（开启互斥：数据只进第一个满足的分类）
/// </summary>
public class DataClassificationConfig : NameValueItem
{
	private const int MaxClassCount = 10;

	private ObservableCollection<DataClassificationItem> _classificationItems;

	private bool _isIncompatible;

	private DelegateCommand _addClassificationCommand;

	public ObservableCollection<DataClassificationItem> ClassificationItems
	{
		get
		{
			if (_classificationItems == null)
			{
				_classificationItems = new ObservableCollection<DataClassificationItem>();
			}
			return _classificationItems;
		}
		set
		{
			if (_classificationItems != value)
			{
				_classificationItems = value;
				OnPropertyChanged("ClassificationItems");
			}
		}
	}

	/// <summary>开启互斥：数据只加入第一个满足条件的分类（分类列表从上到下优先级降低）。</summary>
	public bool IsIncompatible
	{
		get => _isIncompatible;
		set
		{
			if (_isIncompatible != value)
			{
				_isIncompatible = value;
				OnPropertyChanged("IsIncompatible");
				WriteIsIncompatible();
			}
		}
	}

	public ICommand AddClassificationCommand => _addClassificationCommand
		?? (_addClassificationCommand = new DelegateCommand(AddClassification));

	public override void InniterBusiness()
	{
		base.InniterBusiness();
		GetParamUnit();
	}

	/// <summary>
	/// 从 ClassText / GroupText / ConditionText / IsIncompatible 还原分类树
	/// （原厂 DataClassificationParam.GetParamUnit 的解析部分；IsSaveTabXml=False 时必须靠参数还原）。
	/// </summary>
	public override int GetParamUnit()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			return 0;
		}
		ClassificationItems.Clear();
		_isIncompatible = ModuleParamText.Read(module, "IsIncompatible").Trim() == "1";
		OnPropertyChanged("IsIncompatible");
		ParseClassText(ModuleParamText.Read(module, "ClassText"));
		ParseGroupText(ModuleParamText.Read(module, "GroupText"));
		ParseConditionText(ModuleParamText.Read(module, "ConditionText"));
		return 0;
	}

	private void ParseClassText(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		foreach (string entry in text.Split(';'))
		{
			if (string.IsNullOrWhiteSpace(entry))
			{
				continue;
			}
			string[] parts = entry.Split(':');
			if (parts.Length != 2 || parts[0].Trim().Length == 0)
			{
				continue;
			}
			DataClassificationItem item = new DataClassificationItem
			{
				ClassificationName = parts[0].Trim(),
				Config = this
			};
			item.SetParentNode(this);
			ClassificationItems.Add(item);
		}
	}

	private void ParseGroupText(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		DataClassificationItem current = null;
		foreach (string entry in text.Split(';'))
		{
			if (string.IsNullOrWhiteSpace(entry))
			{
				continue;
			}
			string[] parts = entry.Split(':');
			if (parts.Length == 1)
			{
				current = FindClass(parts[0].Trim());
				continue;
			}
			if (parts.Length != 2 && parts.Length != 3)
			{
				continue;
			}
			if (parts.Length == 3)
			{
				current = FindClass(parts[2].Trim());
			}
			if (current == null
				|| !int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int groupId))
			{
				continue;
			}
			ClassificationConditionGroupItem group = new ClassificationConditionGroupItem
			{
				GroupId = groupId,
				GroupName = parts[0].Trim(),
				Owner = current
			};
			group.SetParentNode(current);
			current.ConditionGroups.Add(group);
		}
	}

	private void ParseConditionText(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		DataClassificationItem current = null;
		foreach (string entry in text.Split(';'))
		{
			if (string.IsNullOrWhiteSpace(entry))
			{
				continue;
			}
			string[] parts = entry.Split(':');
			if (parts.Length == 1)
			{
				current = FindClass(parts[0].Trim());
				continue;
			}
			if (parts.Length != 6 && parts.Length != 7)
			{
				continue;
			}
			if (parts.Length == 7)
			{
				current = FindClass(parts[6].Trim());
			}
			if (current == null
				|| !int.TryParse(parts[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int groupId)
				|| !int.TryParse(parts[5].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int conditionId)
				|| !double.TryParse(parts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double low)
				|| !double.TryParse(parts[3].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double high))
			{
				continue;
			}
			ClassificationConditionGroupItem group = null;
			foreach (ClassificationConditionGroupItem candidate in current.ConditionGroups)
			{
				if (candidate.GroupId == groupId)
				{
					group = candidate;
					break;
				}
			}
			if (group == null)
			{
				continue;
			}
			string key = parts[0].Trim();
			if (key.Length >= 2 && key[0] == '%' && key[key.Length - 1] == '%')
			{
				key = key.Substring(1, key.Length - 2);
			}
			ClassificationConditionItem condition = new ClassificationConditionItem
			{
				ConditionId = conditionId,
				TypeName = parts[1].Trim(),
				Low = low,
				High = high,
				Owner = group
			};
			condition.SetParentNode(group);
			group.Conditions.Add(condition);
			condition.SetKeySilently(key);
		}
	}

	private DataClassificationItem FindClass(string name)
	{
		foreach (DataClassificationItem item in ClassificationItems)
		{
			if (string.Equals(item.ClassificationName, name, StringComparison.Ordinal))
			{
				return item;
			}
		}
		return null;
	}

	/// <summary>整表写回 ClassText + GroupText + ConditionText（原厂 SetClassification 链）。</summary>
	public void WriteAll()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			return;
		}
		StringBuilder classText = new StringBuilder();
		StringBuilder groupText = new StringBuilder();
		StringBuilder conditionText = new StringBuilder();
		for (int i = 0; i < ClassificationItems.Count; i++)
		{
			DataClassificationItem item = ClassificationItems[i];
			classText.Append(item.ClassificationName).Append(':').Append(i).Append(';');
			foreach (ClassificationConditionGroupItem group in item.ConditionGroups)
			{
				groupText.Append(group.GroupName).Append(':').Append(group.GroupId).Append(':').Append(item.ClassificationName).Append(';');
				foreach (ClassificationConditionItem condition in group.Conditions)
				{
					conditionText.Append('%').Append(condition.KeySelecter?.CurValueA ?? string.Empty).Append('%');
					conditionText.Append(':').Append(condition.TypeName);
					conditionText.Append(':').Append(condition.Low.ToString("0.####", CultureInfo.InvariantCulture));
					conditionText.Append(':').Append(condition.High.ToString("0.####", CultureInfo.InvariantCulture));
					conditionText.Append(':').Append(group.GroupId);
					conditionText.Append(':').Append(condition.ConditionId);
					conditionText.Append(':').Append(item.ClassificationName);
					conditionText.Append(';');
				}
			}
		}
		ModuleParamText.Write(module, "ClassText", classText.ToString());
		ModuleParamText.Write(module, "GroupText", groupText.ToString());
		ModuleParamText.Write(module, "ConditionText", conditionText.ToString());
		WriteIsIncompatible();
	}

	public void WriteIsIncompatible()
	{
		SevModule module = GetSevModule();
		if (module != null)
		{
			ModuleParamText.Write(module, "IsIncompatible", _isIncompatible ? "1" : "0");
		}
	}

	internal void RemoveClassification(DataClassificationItem item)
	{
		ClassificationItems.Remove(item);
		WriteAll();
	}

	private void AddClassification()
	{
		if (ClassificationItems.Count >= MaxClassCount)
		{
			return;
		}
		int index = 0;
		while (ClassificationItems.Any(p => p.ClassificationName == "分类" + index))
		{
			index++;
			if (index >= MaxClassCount)
			{
				return;
			}
		}
		DataClassificationItem item = new DataClassificationItem
		{
			ClassificationName = "分类" + index,
			Config = this
		};
		item.SetParentNode(this);
		ClassificationItems.Add(item);
		WriteAll();
	}
}
