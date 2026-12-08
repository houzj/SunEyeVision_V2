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
/// 数据分类数据行容器（原厂 DataClassificationParam + DataClassificationBaseParam 的行表部分）。
/// 行 = 模块自身输入端口（默认名 in，最多 10 行），整表写回 InputText：
///   "{行名}:{类型}:{订阅路径};"…（原厂 DataClassificationConfig.SetInputText）。
/// </summary>
public class DataClassificationModuleDynamicIO : DynamicIOContainer<DataClassificationField>
{
	private static readonly List<string> FieldTypeNames = new List<string>
	{
		"int", "float", "POINT", "ROIBOX", "LINE", "Rect", "ROIPOLYGON", "ELLIPSE", "ROIANNULUS"
	};

	private string _selectedTypeName = "int";

	private DelegateCommand _addRowCommand;

	public DataClassificationModuleDynamicIO()
	{
	}

	public DataClassificationModuleDynamicIO(string name, IOwner dataSource)
		: base(name, dataSource)
	{
	}

	public override string DefaultName => "in";

	public override int MaxItemCount => 10;

	public List<string> TypeNames => FieldTypeNames;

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

	public ICommand AddRowCommand => _addRowCommand ?? (_addRowCommand = new DelegateCommand(() => AddIO(null, SelectedTypeName)));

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

	/// <summary>整表写回 InputText（原厂同格式）。</summary>
	public void WriteInputText()
	{
		SevModule module = DataSource;
		if (module == null)
		{
			return;
		}
		StringBuilder builder = new StringBuilder();
		foreach (DataClassificationField row in ItemsA.OfType<DataClassificationField>().Where(p => p.CustomVisibleA))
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
}
