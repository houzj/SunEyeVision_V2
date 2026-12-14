using System.Collections.Generic;
using System.Windows.Input;
using Mvvm.Commands;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据记录数据行（原厂 DataRecordDynamicIO，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataRecordModuleControl/Apps.XmlParser.ParamTab/DataRecordDynamicIO.cs）。
/// 每行 = 一个动态输出端口（名称 + int/float 类型 + 订阅源），行表落库 var{n} / type{n} / DataCount。
/// </summary>
public class DataRecordDynamicIO : DynamicIO
{
	private DelegateCommand _commitCommand;

	public List<string> SelectValueBasicTypes => new List<string> { "int", "float" };

	public ICommand CommitCommand => _commitCommand ?? (_commitCommand = new DelegateCommand(() => SetParamUnit()));

	public override int SetParamUnit()
	{
		(GetParentNode() as DataRecordModuleDynamicIO)?.WriteAndText();
		return 0;
	}
}
