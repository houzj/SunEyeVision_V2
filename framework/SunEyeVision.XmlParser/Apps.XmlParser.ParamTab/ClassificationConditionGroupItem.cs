using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Mvvm.Commands;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据分类一个条件组（原厂 ConditionGroupItem，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataClassificationModuleControl/Apps.XmlParser.ParamTab/ConditionGroupItem.cs）。
/// 组内判断条件之间为“且”。
/// </summary>
public class ClassificationConditionGroupItem : NameValueItem
{
	private const int MaxConditionCount = 10;

	private int _groupId;

	private string _groupName;

	private ObservableCollection<ClassificationConditionItem> _conditions;

	private DelegateCommand _addConditionCommand;

	private DelegateCommand _deleteCommand;

	public DataClassificationItem Owner { get; set; }

	public int GroupId
	{
		get => _groupId;
		set
		{
			if (_groupId != value)
			{
				_groupId = value;
				OnPropertyChanged("GroupId");
			}
		}
	}

	public string GroupName
	{
		get => _groupName;
		set
		{
			if (_groupName != value)
			{
				_groupName = value;
				OnPropertyChanged("GroupName");
			}
		}
	}

	public ObservableCollection<ClassificationConditionItem> Conditions
	{
		get
		{
			if (_conditions == null)
			{
				_conditions = new ObservableCollection<ClassificationConditionItem>();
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

	public ICommand AddConditionCommand => _addConditionCommand
		?? (_addConditionCommand = new DelegateCommand(AddCondition));

	public ICommand DeleteCommand => _deleteCommand
		?? (_deleteCommand = new DelegateCommand(() => Owner?.RemoveGroup(this)));

	internal void RemoveCondition(ClassificationConditionItem condition)
	{
		Conditions.Remove(condition);
		Owner?.Config?.WriteAll();
	}

	private void AddCondition()
	{
		if (Conditions.Count >= MaxConditionCount)
		{
			return;
		}
		int conditionId = 0;
		while (Conditions.Any(p => p.ConditionId == conditionId))
		{
			conditionId++;
			if (conditionId >= MaxConditionCount)
			{
				return;
			}
		}
		ClassificationConditionItem condition = new ClassificationConditionItem
		{
			ConditionId = conditionId,
			TypeName = "int",
			Low = 1.0,
			High = 1000.0,
			Owner = this
		};
		condition.SetParentNode(this);
		Conditions.Add(condition);
		Owner?.Config?.WriteAll();
	}
}
