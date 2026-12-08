using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.AppInterface;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;
using SunEyeVision.Data;
using SunEyeVision.Localization;
using SunEyeVision.XmlParser.ItemInterface;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据筛选「筛选设置」页（原厂 DataFilterConfig，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataFilterModuleControl/Apps.XmlParser.ParamTab/DataFilterConfig.cs）。
///
/// 参数：GroupText = "%组名%:组ID;"；ConditionText = "%条件名%:类型:下限:上限:组ID:条件ID;"。
/// 组间为“或”，组内条件为“且”（手册 13.14.18；原生 SizeJudge 0x1800112a0）。
/// </summary>
public class DataFilterConfig : NameValueItem
{
	public const string GroupKey = "GroupText";
	public const string ConditionKey = "ConditionText";

	private ObservableCollection<DataFilterGroupItem> _groups;

	private ObservableCollection<DataFilterConditionItem> _conditions;

	private DelegateCommand _addGroupCommand;

	private DelegateCommand _addConditionCommand;

	public ObservableCollection<DataFilterGroupItem> Groups
	{
		get
		{
			if (_groups == null)
			{
				_groups = new ObservableCollection<DataFilterGroupItem>();
			}
			return _groups;
		}
		set
		{
			if (_groups != value)
			{
				_groups = value;
				OnPropertyChanged("Groups");
			}
		}
	}

	public ObservableCollection<DataFilterConditionItem> Conditions
	{
		get
		{
			if (_conditions == null)
			{
				_conditions = new ObservableCollection<DataFilterConditionItem>();
			}
			return _conditions;
		}
		set
		{
			if (_conditions != value)
			{
				_conditions = value;
				OnPropertyChanged("Conditions");
			}
		}
	}

	public ICommand AddGroupCommand => _addGroupCommand ?? (_addGroupCommand = new DelegateCommand(AddGroup));

	public ICommand AddConditionCommand => _addConditionCommand ?? (_addConditionCommand = new DelegateCommand(AddCondition));

	public override void InniterBusiness()
	{
		base.InniterBusiness();
		GetParam();
	}

	/// <summary>写回 GroupText / ConditionText（条件 ID 按组内顺序重排）。</summary>
	public override int SetParamUnit()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			return 0;
		}
		StringBuilder groupBuilder = new StringBuilder();
		foreach (DataFilterGroupItem group in Groups)
		{
			groupBuilder.Append('%');
			groupBuilder.Append(group.Name);
			groupBuilder.Append("%:");
			groupBuilder.Append(group.GroupId);
			groupBuilder.Append(';');
		}
		StringBuilder conditionBuilder = new StringBuilder();
		foreach (DataFilterGroupItem group in Groups)
		{
			int conditionId = 0;
			foreach (DataFilterConditionItem condition in Conditions.Where(p => p.GroupId == group.GroupId))
			{
				conditionBuilder.Append('%');
				conditionBuilder.Append(condition.Content);
				conditionBuilder.Append("%:");
				conditionBuilder.Append(condition.ValueType);
				conditionBuilder.Append(':');
				conditionBuilder.Append(condition.Low);
				conditionBuilder.Append(':');
				conditionBuilder.Append(condition.High);
				conditionBuilder.Append(':');
				conditionBuilder.Append(condition.GroupId);
				conditionBuilder.Append(':');
				conditionBuilder.Append(conditionId.ToString(CultureInfo.InvariantCulture));
				conditionBuilder.Append(';');
				conditionId++;
			}
		}
		((IUserBytesData)module.Params)[GroupKey] = ToBuffer(groupBuilder.ToString());
		((IUserBytesData)module.Params)[ConditionKey] = ToBuffer(conditionBuilder.ToString());
		MyItemState = ItemState.Normal;
		return 0;
	}

	public void GetParam()
	{
		Groups.Clear();
		Conditions.Clear();
		SevModule module = GetSevModule();
		if (module == null)
		{
			return;
		}
		string groupText = ReadText(module, GroupKey);
		foreach (string line in groupText.Split(';'))
		{
			if (line.Length == 0)
			{
				continue;
			}
			string[] parts = line.Split(':');
			if (parts.Length != 2)
			{
				continue;
			}
			DataFilterGroupItem group = new DataFilterGroupItem
			{
				Name = parts[0].Replace("%", string.Empty),
				GroupId = parts[1]
			};
			group.SetParentNode(this);
			Groups.Add(group);
		}
		string conditionText = ReadText(module, ConditionKey);
		foreach (string line in conditionText.Split(';'))
		{
			if (line.Length == 0)
			{
				continue;
			}
			string[] parts = line.Split(':');
			if (parts.Length != 6)
			{
				continue;
			}
			DataFilterConditionItem condition = new DataFilterConditionItem
			{
				Content = parts[0].Replace("%", string.Empty),
				ValueType = parts[1].Length == 0 ? "int" : parts[1],
				Low = parts[2],
				High = parts[3],
				GroupId = parts[4]
			};
			condition.SetParentNode(this);
			Conditions.Add(condition);
		}
		MyItemState = ItemState.Normal;
	}

	public void RemoveGroup(DataFilterGroupItem group)
	{
		if (group == null || !Groups.Remove(group))
		{
			return;
		}
		foreach (DataFilterConditionItem condition in Conditions.Where(p => p.GroupId == group.GroupId).ToList())
		{
			Conditions.Remove(condition);
		}
		SetParamUnit();
	}

	public void RemoveCondition(DataFilterConditionItem condition)
	{
		if (condition == null || !Conditions.Remove(condition))
		{
			return;
		}
		SetParamUnit();
	}

	private void AddGroup()
	{
		if (Groups.Count >= 10)
		{
			throw new InvalidOperationException("数据筛选最多 10 个条件组");
		}
		int id = 0;
		while (Groups.Any(p => p.GroupId == id.ToString(CultureInfo.InvariantCulture)))
		{
			id++;
		}
		DataFilterGroupItem group = new DataFilterGroupItem
		{
			Name = AppLocalizationService.GetLang("RunParam_Conditioned") + id.ToString(CultureInfo.InvariantCulture),
			GroupId = id.ToString(CultureInfo.InvariantCulture)
		};
		group.SetParentNode(this);
		Groups.Add(group);
		SetParamUnit();
	}

	private void AddCondition()
	{
		DataFilterConditionItem condition = new DataFilterConditionItem
		{
			Content = string.Empty,
			ValueType = "int",
			Low = "0",
			High = "0",
			GroupId = Groups.Count > 0 ? Groups[0].GroupId : "0"
		};
		condition.SetParentNode(this);
		Conditions.Add(condition);
		SetParamUnit();
	}

	private static string ReadText(SevModule module, string key)
	{
		byte[] raw;
		try
		{
			raw = ((IUserBytesData)module.Params)[key];
		}
		catch (Exception)
		{
			return string.Empty;
		}
		if (raw == null || raw.Length == 0)
		{
			return string.Empty;
		}
		string text = Encoding.UTF8.GetString(raw);
		int zero = text.IndexOf('\0');
		return zero >= 0 ? text.Substring(0, zero) : text;
	}

	private static byte[] ToBuffer(string text)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		byte[] buffer = new byte[bytes.Length + 1];
		Buffer.BlockCopy(bytes, 0, buffer, 0, bytes.Length);
		return buffer;
	}
}
