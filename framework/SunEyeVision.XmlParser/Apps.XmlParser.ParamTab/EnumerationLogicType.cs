using System.Collections.ObjectModel;
using System.Windows.Input;
using Mvvm.Commands;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 逻辑模式选择（原厂 EnumerationLogicType，反编译同目录）。
/// 元素名 LogicalMode，值 1 AND / 2 OR / 3 NAND / 4 NOR / 5 NOT（AndModuleAlgorithmTab.xml 枚举项）。
/// </summary>
public class EnumerationLogicType : NameValueItem
{
	public ObservableCollection<object> EnumEntrys;

	public int CurValue;

	public int DefaultValue;

	private DelegateCommand _selectedChangedCommand;

	public ObservableCollection<object> EnumEntrysA
	{
		get => EnumEntrys;
		set
		{
			if (EnumEntrys != value)
			{
				EnumEntrys = value;
			}
		}
	}

	public int CurValueA
	{
		get => CurValue;
		set
		{
			CurValue = value;
			OnPropertyChanged("CurValueA");
		}
	}

	public int DefaultValueA
	{
		get => DefaultValue;
		set => DefaultValue = value;
	}

	public override string Value
	{
		get => CurValueA.ToString();
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				value = CurValueA.ToString();
			}
			CurValueA = int.Parse(value);
			SetSelectedLogicType(CurValueA);
		}
	}

	public ICommand SelectedChangedCommand => _selectedChangedCommand ?? (_selectedChangedCommand = new DelegateCommand(SelectedChangedCmdExecute));

	public void SetSelectedLogicType(int selectIndex)
	{
		foreach (object entry in EnumEntrys)
		{
			if (entry is EnumEntry_LogicType logicEntry)
			{
				logicEntry.IsSelectedA = logicEntry.ValueA == selectIndex;
			}
		}
	}

	public object GetLogicType(string typeName)
	{
		foreach (object entry in EnumEntrys)
		{
			if (entry is EnumEntry_LogicType logicEntry && logicEntry.DisplayTitleA == typeName)
			{
				return logicEntry;
			}
		}
		return null;
	}

	public void SelectedChangedCmdExecute()
	{
		if (!IsUnConnect() && OldValue != Value)
		{
			int result = SetParamUnit();
			OldValue = Value;
			if (result >= 0)
			{
				PreExecuteRun();
			}
		}
	}
}
