using System.Collections.Generic;
using System.Windows.Input;
using Mvvm.Commands;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据集合数据行（原厂 DataSetDynamicIO，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataSetModuleControl/Apps.XmlParser.ParamTab/DataSetDynamicIO.cs）。
/// 每行 = 一个动态输出端口（名称 + int/float/string 类型 + 订阅源），
/// 行表落库到 var{n} / type{n} / DataCount。
/// </summary>
public class DataSetDynamicIO : DynamicIO
{
	private DelegateCommand _commitCommand;

	public List<string> SelectValueBasicTypes => new List<string> { "int", "float", "string" };

	public ICommand CommitCommand => _commitCommand ?? (_commitCommand = new DelegateCommand(() => SetParamUnit()));

	public override int SetParamUnit()
	{
		(GetParentNode() as DataSetModuleDynamicIO)?.WriteAndText();
		return 0;
	}
}
