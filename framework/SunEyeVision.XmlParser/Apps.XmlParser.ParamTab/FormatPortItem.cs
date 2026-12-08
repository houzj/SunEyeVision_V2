using System.Windows.Input;
using Mvvm.Commands;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 格式化输入端口订阅行（原厂 Format.cs 的订阅下拉，Format.cs:1684-1705 按 FilterList 顺序建 varN 端口）。
/// 本行包住已建的 varN 输入端口，选择器写回端口 RelateIO（SetFilterSourceOperation），补上原厂订阅源选择入口。
/// </summary>
public class FormatPortItem : DynamicIO
{
	private DelegateCommand _commitCommand;

	public ICommand CommitCommand => _commitCommand ?? (_commitCommand = new DelegateCommand(() => SetParamUnit()));

	public override int SetParamUnit()
	{
		(GetParentNode() as Format)?.SetParamUnit();
		return 0;
	}
}
