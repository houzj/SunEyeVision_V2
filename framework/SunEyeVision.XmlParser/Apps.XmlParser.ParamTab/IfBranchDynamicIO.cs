using System.Collections.Generic;
using System.Globalization;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 条件分支一行（原厂 IfBranchDynamicIO，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/IfBranchModuleControl/Apps.XmlParser.ParamTab/IfBranchDynamicIO.cs）。
/// 字段：有效值范围（下限/上限）+ 判断（OK=1 / NG=2）+ 执行模块 ID（-1 表示未选）。
/// 行名即动态输入端口名（条件名），执行侧按该名取订阅值。
/// </summary>
public class IfBranchDynamicIO : DynamicIO
{
	internal const int StateOk = 1;

	internal const int StateNg = 2;

	internal const string StateOkText = "OK";

	internal const string StateNgText = "NG";

	private string _min = "1";

	private string _max = "1000";

	private int _state = StateOk;

	private string _runModuleId = "-1";

	private string _displayIndex = string.Empty;

	public List<string> StateOptions => new List<string> { StateOkText, StateNgText };

	public string Min
	{
		get => _min;
		set
		{
			if (_min != value)
			{
				_min = value;
				OnPropertyChanged("Min");
				SetParamUnit();
			}
		}
	}

	public string Max
	{
		get => _max;
		set
		{
			if (_max != value)
			{
				_max = value;
				OnPropertyChanged("Max");
				SetParamUnit();
			}
		}
	}

	/// <summary>判断项：1=OK、2=NG（原厂 Enumeration State 枚举值，IfBranchDynamicIO.cs:95-109）。</summary>
	public int State
	{
		get => _state;
		set
		{
			int normalized = value == StateNg ? StateNg : StateOk;
			if (_state != normalized)
			{
				_state = normalized;
				OnPropertyChanged("State");
				OnPropertyChanged("StateText");
				SetParamUnit();
			}
		}
	}

	/// <summary>判断项文本绑定：OK / NG。</summary>
	public string StateText
	{
		get => _state == StateNg ? StateNgText : StateOkText;
		set => State = value == StateNgText ? StateNg : StateOk;
	}

	/// <summary>执行模块 ID；空/-1 表示未选择（原厂 RunModuleId=-1）。</summary>
	public string RunModuleId
	{
		get => _runModuleId;
		set
		{
			if (_runModuleId != value)
			{
				_runModuleId = value;
				OnPropertyChanged("RunModuleId");
				SetParamUnit();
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

	/// <summary>选择执行模块的候选 ID（本模块后置模块）。</summary>
	public List<string> RunModuleChoices
	{
		get
		{
			IfBranchModuleDynamicIO container = GetParentNode() as IfBranchModuleDynamicIO;
			return container == null ? new List<string>() : container.RunModuleChoices;
		}
	}

	public override int SetParamUnit()
	{
		(GetParentNode() as IfBranchModuleDynamicIO)?.WriteIfBranchText();
		return 0;
	}

	/// <summary>整表落库片段："{条件名}:{下限}:{上限}:{判断}:{执行模块ID}"（原厂 IfBranchDynamicIO.SetParamUnit）。</summary>
	internal string ToParamSegment()
	{
		string runModuleId = string.IsNullOrWhiteSpace(_runModuleId) ? "-1" : _runModuleId.Trim();
		if (!int.TryParse(runModuleId, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
		{
			runModuleId = "-1";
		}
		string min = string.IsNullOrWhiteSpace(_min) ? "0" : _min;
		string max = string.IsNullOrWhiteSpace(_max) ? "0" : _max;
		return NameA + ":" + min + ":" + max + ":" + _state.ToString(CultureInfo.InvariantCulture) + ":" + runModuleId;
	}
}
