using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 分支路线一行（原厂 ListParamItem，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/BranchModule_STDControl/Apps.XmlParser.ParamTab/ListParamItem.cs）。
/// 字段：模块 ID（原厂 RouteMODU_STD）+ 条件输入值；按位索引模式下数值写占位符 "N"
/// （ListParamItem.cs:23-25、157：BitValue="Defaults"、BitValueN="N"）。
/// </summary>
public class BranchRouteItem : BaseNode, INotifyPropertyChanged
{
	private string _moduleId = string.Empty;

	private string _indexValue = "0";

	private string _displayIndex = string.Empty;

	private DelegateCommand _deleteCommand;

	private DelegateCommand _commitCommand;

	public string ModuleId
	{
		get => _moduleId;
		set
		{
			if (_moduleId != value)
			{
				_moduleId = value;
				OnPropertyChanged("ModuleId");
			}
		}
	}

	public string IndexValue
	{
		get => _indexValue;
		set
		{
			if (_indexValue != value)
			{
				_indexValue = value;
				OnPropertyChanged("IndexValue");
			}
		}
	}

	public string DisplayIndex
	{
		get => _displayIndex;
		set
		{
			if (_displayIndex != value)
			{
				_displayIndex = value;
				OnPropertyChanged("DisplayIndex");
			}
		}
	}

	public ICommand DeleteCommand => _deleteCommand ?? (_deleteCommand = new DelegateCommand(Delete));

	public ICommand CommitCommand => _commitCommand ?? (_commitCommand = new DelegateCommand(Commit));

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private void Delete()
	{
		(GetParentNode() as ListParam)?.RemoveRoute(this);
	}

	private void Commit()
	{
		(GetParentNode() as ListParam)?.SetParamUnit();
	}

	/// <summary>整表落库时使用："{模块ID}#{条件输入值}"（原厂 ListParam.List2Str）。</summary>
	internal string ToParamSegment()
	{
		string value = string.IsNullOrWhiteSpace(_indexValue) ? "0" : _indexValue;
		if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)
			&& value != "N" && value != "Defaults")
		{
			value = "0";
		}
		return _moduleId + "#" + value;
	}
}
