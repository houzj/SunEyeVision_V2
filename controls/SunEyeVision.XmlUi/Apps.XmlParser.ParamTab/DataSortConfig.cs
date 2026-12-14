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
/// 数据排序「排序设置」容器（原厂 DataSortConfig，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataSortModuleControl/Apps.XmlParser.ParamTab/DataSortConfig.cs）。
/// 规则行整表写回 SortText： "%{订阅路径}%:{排序类型}:{序号}:{类型名};"…（原厂 SetSortConfig）。
/// 规则类型：0=int、1=float、2=point（原厂 AddSortItemCmdExecute 的 SelectTypeIndex 映射）。
/// </summary>
public class DataSortConfig : NameValueItem
{
	private const int MaxRuleCount = 10;

	private static readonly string[] TypeNames = { "int", "float", "point" };

	private ObservableCollection<DataSortRule> _sortItems;

	private int _selectedSortTypeIndex;

	private DelegateCommand _addRuleCommand;

	public ObservableCollection<DataSortRule> SortItems
	{
		get
		{
			if (_sortItems == null)
			{
				_sortItems = new ObservableCollection<DataSortRule>();
			}
			return _sortItems;
		}
		set
		{
			if (_sortItems != value)
			{
				_sortItems = value;
				OnPropertyChanged("SortItems");
			}
		}
	}

	/// <summary>「添加规则」时选用的类型下标：0=int、1=float、2=point。</summary>
	public int SelectedSortTypeIndex
	{
		get => _selectedSortTypeIndex;
		set
		{
			if (_selectedSortTypeIndex != value)
			{
				_selectedSortTypeIndex = value;
				OnPropertyChanged("SelectedSortTypeIndex");
			}
		}
	}

	public ObservableCollection<string> SortTypeNames => new ObservableCollection<string>(TypeNames);

	public ICommand AddRuleCommand => _addRuleCommand ?? (_addRuleCommand = new DelegateCommand(AddRule));

	public override void InniterBusiness()
	{
		base.InniterBusiness();
		GetParamUnit();
	}

	/// <summary>从 SortText 还原规则行（原厂 DataSortParam.GetParamUnit 的解析部分；IsSaveTabXml=False 时必须靠参数还原）。</summary>
	public override int GetParamUnit()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			return 0;
		}
		string text = ModuleParamText.Read(module, "SortText");
		SortItems.Clear();
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		foreach (string entry in text.Split(';'))
		{
			if (string.IsNullOrWhiteSpace(entry))
			{
				continue;
			}
			string[] parts = entry.Split(':');
			if (parts.Length != 4)
			{
				continue;
			}
			string key = parts[0].Trim();
			if (key.Length >= 2 && key[0] == '%' && key[key.Length - 1] == '%')
			{
				key = key.Substring(1, key.Length - 2);
			}
			if (!int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int sortType)
				|| !int.TryParse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int ruleId))
			{
				continue;
			}
			DataSortRule rule = new DataSortRule
			{
				RuleId = ruleId,
				RuleName = "排序" + ruleId,
				SortTypeIndex = sortType,
				TypeName = parts[3].Trim()
			};
			rule.SetParentNode(this);
			SortItems.Add(rule);
			rule.SetKeySilently(key);
		}
		return 0;
	}

	/// <summary>整表写回 SortText（原厂 SetSortConfig；空表写空串）。</summary>
	public void WriteSortText()
	{
		SevModule module = GetSevModule();
		if (module == null)
		{
			return;
		}
		StringBuilder builder = new StringBuilder();
		foreach (DataSortRule rule in SortItems)
		{
			builder.Append('%').Append(rule.KeySelecter?.CurValueA ?? string.Empty).Append('%');
			builder.Append(':').Append(rule.SortTypeIndex);
			builder.Append(':').Append(rule.RuleId);
			builder.Append(':').Append(rule.TypeName);
			builder.Append(';');
		}
		ModuleParamText.Write(module, "SortText", builder.ToString());
	}

	private void AddRule()
	{
		if (SortItems.Count >= MaxRuleCount)
		{
			return;
		}
		int ruleId = 0;
		while (SortItems.Any(p => p.RuleId == ruleId))
		{
			ruleId++;
			if (ruleId >= MaxRuleCount)
			{
				return;
			}
		}
		DataSortRule rule = new DataSortRule
		{
			RuleId = ruleId,
			RuleName = "排序" + ruleId,
			SortTypeIndex = SelectedSortTypeIndex,
			TypeName = TypeNames[Math.Max(0, Math.Min(TypeNames.Length - 1, SelectedSortTypeIndex))]
		};
		rule.SetParentNode(this);
		SortItems.Add(rule);
		WriteSortText();
	}

	/// <summary>删除规则后整表重写（原厂 DeleteSortItemCommandExe）。</summary>
	internal void RemoveRule(DataSortRule rule)
	{
		SortItems.Remove(rule);
		WriteSortText();
	}
}
