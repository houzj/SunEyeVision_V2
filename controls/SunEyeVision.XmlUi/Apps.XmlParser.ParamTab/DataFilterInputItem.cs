using System.Collections.Generic;
using System.Windows.Input;
using Mvvm.Commands;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据筛选数据项（原厂 DataFilterBaseParam 的动态行，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataFilterModuleControl）。
/// 每行 = 一个 int/float 动态输出端口（名称 + 类型 + 订阅源），行表落库 InputText。
/// </summary>
public class DataFilterInputItem : DynamicIO
{
	private DelegateCommand _commitCommand;

	public List<string> SelectValueBasicTypes => new List<string> { "int", "float" };

	public ICommand CommitCommand => _commitCommand ?? (_commitCommand = new DelegateCommand(() => SetParamUnit()));

	public override int SetParamUnit()
	{
		(GetParentNode() as DataFilterParam)?.WriteInputText();
		return 0;
	}
}
