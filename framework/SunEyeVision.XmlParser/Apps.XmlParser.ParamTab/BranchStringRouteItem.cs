using System;
using System.ComponentModel;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 分支字符路线一行（原厂 ListParamItemStr，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/BranchStringCpmLControl/Apps.XmlParser.ParamTab/ListParamItemStr.cs）。
/// 字段：模块 ID + 条件字符 + 调试模式；条件字符长度 ≤ 30 且不含 '/'、'$'、'#'（ListParamItemStr.cs:45）。
/// </summary>
public class BranchStringRouteItem : BaseNode, INotifyPropertyChanged
{
	private string _moduleId = string.Empty;

	private string _inputValue = string.Empty;

	private bool _debugMode;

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

	public string InputValue
	{
		get => _inputValue;
		set
		{
			if (_inputValue == value)
			{
				return;
			}
			// 原厂限制：≤ 30 字符且不含分隔符（'#'/'$' 是行表与段分隔），超限不写入。
			if (value != null && (value.Length > 30 || value.Contains("#") || value.Contains("$")))
			{
				return;
			}
			_inputValue = value ?? string.Empty;
			OnPropertyChanged("InputValue");
		}
	}

	public bool DebugMode
	{
		get => _debugMode;
		set
		{
			if (_debugMode != value)
			{
				_debugMode = value;
				OnPropertyChanged("DebugMode");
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
		(GetParentNode() as ListParamStr)?.RemoveRoute(this);
	}

	private void Commit()
	{
		(GetParentNode() as ListParamStr)?.SetParamUnit();
	}

	/// <summary>整表落库片段："{模块ID}#{条件字符}#{调试模式0/1}"（原厂 ListParamStr.List2Str）。</summary>
	internal string ToParamSegment()
	{
		return _moduleId + "#" + _inputValue + "#" + (_debugMode ? "1" : "0");
	}
}
