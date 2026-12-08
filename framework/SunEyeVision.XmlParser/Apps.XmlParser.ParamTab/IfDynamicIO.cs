namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 条件检测一行（原厂 IfDynamicIO，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/IfModuleControl/Apps.XmlParser.ParamTab/IfDynamicIO.cs）。
/// 字段：有效值范围（下限/上限）+ 注释；行名即动态输入端口名（条件名）。
/// 注释不可包含 ':' 或 ';'（IfDynamicIO.cs:287-291），否则行表切分歧义。
/// </summary>
public class IfDynamicIO : DynamicIO
{
	private string _min = "1";

	private string _max = "1000";

	private string _remark = string.Empty;

	private string _displayIndex = string.Empty;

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

	public string Remark
	{
		get => _remark;
		set
		{
			if (_remark == value)
			{
				return;
			}
			// 原厂限制：注释不接受 ':' / ';'（IfDynamicIO.RemarkInfo），超限不写入。
			if (value != null && (value.Contains(":") || value.Contains(";")))
			{
				return;
			}
			_remark = value ?? string.Empty;
			OnPropertyChanged("Remark");
			SetParamUnit();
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

	public override int SetParamUnit()
	{
		(GetParentNode() as IfModuleDynamicIO)?.WriteIfText();
		return 0;
	}

	/// <summary>整表落库片段："{条件名}:{下限}:{上限}:{注释}"（原厂 IfDynamicIO.SetParamUnit）。</summary>
	internal string ToParamSegment()
	{
		string min = string.IsNullOrWhiteSpace(_min) ? "0" : _min;
		string max = string.IsNullOrWhiteSpace(_max) ? "0" : _max;
		return NameA + ":" + min + ":" + max + ":" + _remark;
	}
}
