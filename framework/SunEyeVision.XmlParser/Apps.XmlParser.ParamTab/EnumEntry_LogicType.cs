using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Xml;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 逻辑模式按钮项（原厂 EnumEntry_LogicType，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/AndModuleControl/Apps.XmlParser.ParamTab/EnumEntry_LogicType.cs）。
/// 选中后写回 LogicalMode；选中 NOT 时禁止继续添加数据行。
/// </summary>
public class EnumEntry_LogicType : BaseNode, INotifyPropertyChanged
{
	public bool IsSelected;

	public bool IsEnable = true;

	public string DisplayTitle;

	public string Description;

	public string DisplayName;

	public int Value;

	public string StrValue;

	public string Name;

	public ObservableCollection<object> EnumEntrys;

	private DelegateCommand _checkedCommand;

	public string NameA
	{
		get => Name;
		set => Name = value;
	}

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

	public bool IsEnableA
	{
		get => IsEnable;
		set
		{
			if (IsEnable != value)
			{
				IsEnable = value;
				OnPropertyChanged("IsEnableA");
			}
		}
	}

	public bool IsSelectedA
	{
		get => IsSelected;
		set
		{
			if (IsSelected != value)
			{
				IsSelected = value;
				OnPropertyChanged("IsSelectedA");
			}
		}
	}

	public string DisplayTitleA
	{
		get => DisplayTitle;
		set => DisplayTitle = value;
	}

	public string DescriptionA
	{
		get => Description;
		set => Description = value;
	}

	public string DisplayNameA
	{
		get => DisplayName;
		set => DisplayName = value;
	}

	public int ValueA
	{
		get => Value;
		set => Value = value;
	}

	public ICommand CheckedCommand => _checkedCommand ?? (_checkedCommand = new DelegateCommand(CheckedCommandExecute));

	public event PropertyChangedEventHandler PropertyChanged;

	public override string ToString()
	{
		return DisplayName;
	}

	protected virtual void OnPropertyChanged(string proName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(proName));
	}

	/// <summary>原厂同方法：选中 NOT 时把行容器的添加按钮禁用。</summary>
	private void CheckedCommandExecute()
	{
		if ((GetParentNode(3u) as Tab)?.FindBaseNodeByName("LogicItemFields") is ButtonSelecter_LogicItem selector
			&& selector.BridgeObjA is AndModuleDynamicIO container)
		{
			container.IsAllowAdd = DisplayTitleA != "NOT";
		}
		if (GetParentNode() is EnumerationLogicType enumeration)
		{
			enumeration.Value = Value.ToString();
			enumeration.SelectedChangedCmdExecute();
		}
	}
}
