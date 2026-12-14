using System;
using System.ComponentModel;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 计时项一行（原厂 TimeStatisticItem，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/TimeStatisticModuleControl/Apps.XmlParser.ParamTab/TimeStatisticItem.cs）。
/// 行内保存输出名与起始/结束模块 ID；参数 TimeStatisticText 按 "%名称%:起始ID:结束ID;" 落库。
/// </summary>
public class TimeStatisticItem : BaseNode, INotifyPropertyChanged
{
	private string _displayIndex;

	private string _timeName;

	private string _startModuleId = "-1";

	private string _endModuleId = "-1";

	private DelegateCommand _deleteCommand;

	private DelegateCommand _commitCommand;

	public string DisplayIndexA
	{
		get => _displayIndex;
		set
		{
			if (_displayIndex != value)
			{
				_displayIndex = value;
				OnPropertyChanged("DisplayIndexA");
			}
		}
	}

	public string TimeName
	{
		get => _timeName;
		set
		{
			if (_timeName != value)
			{
				_timeName = value;
				OnPropertyChanged("TimeName");
			}
		}
	}

	public string StartModuleId
	{
		get => _startModuleId;
		set
		{
			if (_startModuleId != value)
			{
				_startModuleId = value;
				OnPropertyChanged("StartModuleId");
			}
		}
	}

	public string EndModuleId
	{
		get => _endModuleId;
		set
		{
			if (_endModuleId != value)
			{
				_endModuleId = value;
				OnPropertyChanged("EndModuleId");
			}
		}
	}

	public ICommand DeleteCommand => _deleteCommand ?? (_deleteCommand = new DelegateCommand(Delete));

	/// <summary>编辑框失焦后整表回写（原厂在行变更后调用 SetTimeParam）。</summary>
	public ICommand CommitCommand => _commitCommand ?? (_commitCommand = new DelegateCommand(Commit));

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string proName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(proName));
	}

	private void Delete()
	{
		(GetParentNode() as TimeConfig)?.RemoveItem(this);
	}

	private void Commit()
	{
		(GetParentNode() as TimeConfig)?.SetParamUnit();
	}
}
