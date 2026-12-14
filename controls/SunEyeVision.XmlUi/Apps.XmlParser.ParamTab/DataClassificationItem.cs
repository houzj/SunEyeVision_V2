using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Mvvm.Commands;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据分类一个分类（原厂 ClassificationItem，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataClassificationModuleControl/Apps.XmlParser.ParamTab/ClassificationItem.cs）。
/// 分类内条件组之间为“或”；列表顺序即互斥时的优先级。
/// </summary>
public class DataClassificationItem : NameValueItem
{
	private const int MaxGroupCount = 10;

	private string _classificationName;

	private ObservableCollection<ClassificationConditionGroupItem> _conditionGroups;

	private DelegateCommand _addGroupCommand;

	private DelegateCommand _deleteCommand;

	public DataClassificationConfig Config { get; set; }

	public string ClassificationName
	{
		get => _classificationName;
		set
		{
			if (_classificationName != value)
			{
				_classificationName = value;
				OnPropertyChanged("ClassificationName");
				Config?.WriteAll();
			}
		}
	}

	public ObservableCollection<ClassificationConditionGroupItem> ConditionGroups
	{
		get
		{
			if (_conditionGroups == null)
			{
				_conditionGroups = new ObservableCollection<ClassificationConditionGroupItem>();
			}
			return _conditionGroups;
		}
		set
		{
			if (_conditionGroups != value)
			{
				_conditionGroups = value;
				OnPropertyChanged("ConditionGroups");
			}
		}
	}

	public ICommand AddGroupCommand => _addGroupCommand ?? (_addGroupCommand = new DelegateCommand(AddGroup));

	public ICommand DeleteCommand => _deleteCommand
		?? (_deleteCommand = new DelegateCommand(() => Config?.RemoveClassification(this)));

	internal void RemoveGroup(ClassificationConditionGroupItem group)
	{
		ConditionGroups.Remove(group);
		Config?.WriteAll();
	}

	private void AddGroup()
	{
		if (ConditionGroups.Count >= MaxGroupCount)
		{
			return;
		}
		int groupId = 0;
		while (ConditionGroups.Any(p => p.GroupId == groupId))
		{
			groupId++;
			if (groupId >= MaxGroupCount)
			{
				return;
			}
		}
		ClassificationConditionGroupItem group = new ClassificationConditionGroupItem
		{
			GroupId = groupId,
			GroupName = "条件" + groupId,
			Owner = this
		};
		group.SetParentNode(this);
		ConditionGroups.Add(group);
		Config?.WriteAll();
	}
}
