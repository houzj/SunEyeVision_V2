using System.ComponentModel;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>筛选条件组（对应 GroupText 一行 "%组名%:组ID;"）。</summary>
public class DataFilterGroupItem : BaseNode, INotifyPropertyChanged
{
	private string _name;

	private string _groupId;

	private DelegateCommand _deleteCommand;

	private DelegateCommand _commitCommand;

	public string Name
	{
		get => _name;
		set
		{
			if (_name != value)
			{
				_name = value;
				OnPropertyChanged("Name");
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
		(GetParentNode() as DataFilterConfig)?.RemoveGroup(this);
	}

	private void Commit()
	{
		(GetParentNode() as DataFilterConfig)?.SetParamUnit();
	}
}
