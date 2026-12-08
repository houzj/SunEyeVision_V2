using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 筛选判断条件（对应 ConditionText 一行 "%条件名%:类型:下限:上限:组ID:条件ID;"）。
/// 条件名即订阅内容（原厂 FilterSelecter.Value，如 "1.Blob分析1.面积[0]"），执行时按参数名匹配数据项。
/// </summary>
public class DataFilterConditionItem : BaseNode, INotifyPropertyChanged
{
	private string _content;

	private string _valueType = "int";

	private string _low = "0";

	private string _high = "0";

	private string _groupId = "0";

	private DelegateCommand _deleteCommand;

	private DelegateCommand _commitCommand;

	public List<string> SelectValueBasicTypes => new List<string> { "int", "float" };

	public string Content
	{
		get => _content;
		set
		{
			if (_content != value)
			{
				_content = value;
				OnPropertyChanged("Content");
			}
		}
	}

	public string ValueType
	{
		get => _valueType;
		set
		{
			if (_valueType != value)
			{
				_valueType = value;
				OnPropertyChanged("ValueType");
			}
		}
	}

	public string Low
	{
		get => _low;
		set
		{
			if (_low != value)
			{
				_low = value;
				OnPropertyChanged("Low");
			}
		}
	}

	public string High
	{
		get => _high;
		set
		{
			if (_high != value)
			{
				_high = value;
				OnPropertyChanged("High");
			}
		}
	}

	public string GroupId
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

	public ICommand DeleteCommand => _deleteCommand ?? (_deleteCommand = new DelegateCommand(Delete));

	public ICommand CommitCommand => _commitCommand ?? (_commitCommand = new DelegateCommand(Commit));

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string proName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(proName));
	}

	private void Delete()
	{
		(GetParentNode() as DataFilterConfig)?.RemoveCondition(this);
	}

	private void Commit()
	{
		(GetParentNode() as DataFilterConfig)?.SetParamUnit();
	}
}
