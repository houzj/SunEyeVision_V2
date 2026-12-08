using SunEyeVision.Controls.BaseInterface;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Localization;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 文本保存的一列（原厂 SaveTextItem，反编译
/// legacy/docs/07-工具逆向/decompiled/ModuleControls/SaveTextModuleControl/Apps.XmlParser.ParamTab/SaveTextItem.cs）。
///
/// 落库格式（SaveTextItem.SetParamUnit）：列名 + "#" + 是否启用 + "#" + 取值来源（1=订阅模块数据、0=时间），
/// 例如 "column1#True#1"；参数键即元素名 GlobalVarN（N=1..100，见 SaveTextModuleAlgorithmTab.xml）。
/// </summary>
public class SaveTextItem : GlobalVarItemBase
{
	public const int TYPE_CSV = 1;

	public string ColumnName;

	public Enumeration GlobalVarItemList;

	private DelegateCommand _SelectedChangedCommand;

	private DelegateCommand _DeleteCommand;

	public bool IfOthers = true;

	public string ColumnNameA
	{
		get => ColumnName;
		set
		{
			if (value != null && value.Contains("#"))
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_NameContainError") + " #", MessageIcons.Error, isTranslate: true);
			}
			else if (ColumnName != value)
			{
				ColumnName = value;
				OnPropertyChanged("ColumnNameA");
				SetParamUnit();
			}
		}
	}

	/// <summary>取值来源：0=时间（写时间戳）、1=其它（订阅的前序模块数据）。对应原厂 GlobalVarItemList。</summary>
	public Enumeration GlobalVarItemListA
	{
		get
		{
			if (GlobalVarItemList == null)
			{
				GlobalVarItemList = new Enumeration
				{
					Name = "GlobalVarItemList",
					AccessMode = "O",
					CurValue = 1,
					DefaultValue = 1
				};
				GlobalVarItemList.SetParentNode(this);
				GlobalVarItemList.EnumEntrysA = new ObservableCollection<object>
				{
					new EnumEntry
					{
						DisplayNameA = "Lang_Time",
						ValueA = 0
					},
					new EnumEntry
					{
						DisplayNameA = "RunParm_Other",
						ValueA = 1
					}
				};
			}
			GlobalVarItemList.SelectedChangedCommand = SelectedChangedCommand;
			return GlobalVarItemList;
		}
		set
		{
			GlobalVarItemList = value;
			OnPropertyChanged("GlobalVarItemListA");
		}
	}

	public ICommand SelectedChangedCommand => _SelectedChangedCommand ?? (_SelectedChangedCommand = new DelegateCommand(SelectedChangedCmdExecute));

	public bool IfOthersA
	{
		get => IfOthers;
		set
		{
			if (IfOthers != value)
			{
				IfOthers = value;
				GlobalVarItemListA.CurValueA = (IfOthers ? 1 : 0);
				OnPropertyChanged("IfOthersA");
				SetParamUnit();
			}
		}
	}

	public override bool IsAddedA
	{
		get => IsAdded;
		set
		{
			if (IsAdded != value)
			{
				IsAdded = value;
				OnPropertyChanged("IsAddedA");
				SetParamUnit();
			}
		}
	}

	public override ICommand DeleteCommand => _DeleteCommand ?? (_DeleteCommand = new DelegateCommand(DeleteCommandCmdExecute));

	private void SelectedChangedCmdExecute()
	{
		if (!(IfOthersA = GlobalVarItemList.Value == "1"))
		{
			CurValueA = null;
		}
	}

	public override int SetParamUnit()
	{
		string text = ColumnNameA + "#" + IsAddedA + "#" + (IfOthersA ? "1" : "0");
		if (string.IsNullOrWhiteSpace(text))
		{
			return -2;
		}
		IUserStringData moduleTagInfo = GetModuleTagInfo() as IUserStringData;
		if (moduleTagInfo != null)
		{
			try
			{
				moduleTagInfo[Name] = text;
			}
			catch (Exception)
			{
				OnSetValueCompleted(success: false);
				return -1;
			}
		}
		OldValue = text;
		OnSetValueCompleted(success: true);
		return 0;
	}

	public override int GetParamUnit()
	{
		IUserStringData moduleTagInfo = GetModuleTagInfo() as IUserStringData;
		if (moduleTagInfo == null)
		{
			return -1;
		}
		string text;
		try
		{
			text = moduleTagInfo[Name];
		}
		catch (Exception)
		{
			OnSetValueCompleted(success: false);
			return -1;
		}
		if (string.IsNullOrEmpty(text))
		{
			ColumnName = ColumnName ?? Name;
			return 0;
		}
		Check(text);
		if (ColumnNameA + "#" + IsAddedA + "#" + (IfOthersA ? "1" : "0") != text)
		{
			string[] parts = text.Split('#');
			OldValue = text;
			ColumnName = parts.Length > 0 ? parts[0] : Name;
			IsAdded = parts.Length > 1 && parts[1] == "True";
			if (IfOthers != (parts.Length > 2 && parts[2] == "1"))
			{
				IfOthers = parts.Length > 2 && parts[2] == "1";
				OnPropertyChanged("IfOthersA");
				GlobalVarItemListA.CurValueA = (IfOthers ? 1 : 0);
			}
			int num = -1;
			if (GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot
				&& algorithmTabRoot.FindBaseNodeByName("OutputType") is RadioSelecterEx2 outputType)
			{
				num = outputType.CurValueA;
			}
			// 原厂：仅 CSV 数据源显示已添加的列。
			CustomVisibleA = num == 1 && IsAdded;
		}
		return 0;
	}

	public override void DeleteCommandCmdExecute()
	{
		ResetItems();
	}

	/// <summary>删除后把后面的列前移一位（原厂 SaveTextItem.ResetItems）。</summary>
	public void ResetItems()
	{
		if (GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot
			&& algorithmTabRoot.FindBaseNodeByName("btnAddGlobalVar") is AddButton_SaveText addButton
			&& addButton.GlobalVarItemSource != null
			&& addButton.GlobalVarItemSource.Contains(this))
		{
			int index = addButton.GlobalVarItemSource.IndexOf(this);
			int curCount = addButton.GetCurCount();
			for (int i = index; i <= curCount - 2; i++)
			{
				addButton.GlobalVarItemSource[i].IsAddedA = addButton.GlobalVarItemSource[i + 1].IsAddedA;
				addButton.GlobalVarItemSource[i].IfOthersA = addButton.GlobalVarItemSource[i + 1].IfOthersA;
				addButton.GlobalVarItemSource[i].DropOpenSetterA.Value = addButton.GlobalVarItemSource[i + 1].DropOpenSetterA.Value;
				addButton.GlobalVarItemSource[i].CurValueA = addButton.GlobalVarItemSource[i + 1].CurValueA;
				addButton.GlobalVarItemSource[i].ColumnNameA = addButton.GlobalVarItemSource[i + 1].ColumnNameA;
			}
			addButton.GlobalVarItemSource[curCount - 1].CustomVisibleA = false;
			addButton.GlobalVarItemSource[curCount - 1].CurValueA = null;
			addButton.GlobalVarItemSource[curCount - 1].IsAddedA = false;
			addButton.GlobalVarItemSource[curCount - 1].ColumnNameA = "column" + curCount;
			addButton.GlobalVarItemSource[curCount - 1].IfOthersA = true;
		}
	}
}
