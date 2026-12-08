using SunEyeVision.AppInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 数据排序数据行容器（原厂 DataSortParam + DataSortBaseParam 的行表部分，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/DataSortModuleControl/Apps.XmlParser.ParamTab/）。
///
/// 行 = 模块自身输出端口（默认名 out，最多 10 行），整表写回参数 InputText：
///   "{行名}:{类型}:{订阅路径};"…（原厂 DataSortConfig.SetSortParam）。
/// 类型在添加时选定（原厂「添加后无法修改」）：组合类型（POINT/ROIBOX/…）的子端口由
/// <see cref="DynamicIOContainer{T}.AddIO"/> 按 Combination 模板一次建好。
/// </summary>
public class DataSortModuleDynamicIO : DynamicIOContainer<DataSortField>
{
	private static readonly List<string> FieldTypeNames = new List<string>
	{
		"int", "float", "POINT", "ROIBOX", "LINE", "Rect", "ROIPOLYGON", "ELLIPSE", "ROIANNULUS"
	};

	private string _selectedTypeName = "int";

	private DelegateCommand _addRowCommand;

	public DataSortModuleDynamicIO()
	{
	}

	public DataSortModuleDynamicIO(string name, IOwner dataSource)
		: base(name, dataSource)
	{
	}

	public override string DefaultName => "out";

	public override int MaxItemCount => 10;

	public List<string> TypeNames => FieldTypeNames;

	/// <summary>「添加」时选用的端口类型（原厂 DataSortParam.SelectedType 的简化：只保留单类型）。</summary>
	public string SelectedTypeName
	{
		get => _selectedTypeName;
		set
		{
			if (_selectedTypeName != value)
			{
				_selectedTypeName = value;
				OnPropertyChanged("SelectedTypeName");
			}
		}
	}

	public ICommand AddRowCommand => _addRowCommand ?? (_addRowCommand = new DelegateCommand(AddRow));

	public override object AddIO(string name = null, string type = null, int index = -1)
	{
		object added = base.AddIO(name, type, index);
		if (added == null)
		{
			return null;
		}
		WriteInputText();
		return added;
	}

	public override void RemoveIO(object dymaicIO)
	{
		base.RemoveIO(dymaicIO);
		WriteInputText();
	}

	/// <summary>整表写回 InputText：可见行逐个 "名称:类型:订阅路径;"（原厂同格式）。</summary>
	public void WriteInputText()
	{
		SevModule module = DataSource;
		if (module == null)
		{
			return;
		}
		StringBuilder builder = new StringBuilder();
		foreach (DataSortField row in ItemsA.OfType<DataSortField>().Where(p => p.CustomVisibleA))
		{
			builder.Append(row.NameA);
			builder.Append(':');
			builder.Append(row.ValueTypeA);
			builder.Append(':');
			builder.Append(row.FilterSelecter?.CurValueA ?? string.Empty);
			builder.Append(';');
		}
		ModuleParamText.Write(module, "InputText", builder.ToString());
	}

	private void AddRow()
	{
		AddIO(null, SelectedTypeName);
	}
}
