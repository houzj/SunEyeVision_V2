using System.Collections.Generic;
using System.Windows.Input;
using Mvvm.Commands;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据排序一行数据（原厂 SortDynamicVmIO + VmIODecorate 的行数据部分，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataSortModuleControl/Apps.XmlParser.ParamTab/）。
/// 名称可改、类型添加时确定、订阅源走 <see cref="DynamicIO.FilterSelecter"/>；
/// 任一改动都整表写回 InputText（原厂 SetSortParam）。
/// </summary>
public class DataSortField : DynamicIO
{
	private DelegateCommand _commitCommand;

	public override List<string> IoSelectValueTypes => new List<string>
	{
		"int", "float", "POINT", "ROIBOX", "LINE", "Rect", "ROIPOLYGON", "ELLIPSE", "ROIANNULUS"
	};

	public ICommand CommitCommand => _commitCommand ?? (_commitCommand = new DelegateCommand(() => SetParamUnit()));

	public override int SetParamUnit()
	{
		(GetParentNode() as DataSortModuleDynamicIO)?.WriteInputText();
		return 0;
	}
}
