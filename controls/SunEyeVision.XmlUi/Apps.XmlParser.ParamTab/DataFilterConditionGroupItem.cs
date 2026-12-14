using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.Localization;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;

namespace SunEyeVision.XmlParser.ParamTab;

public class DataFilterConditionGroupItem : NameValueItem
{
	public int _ConditionGroupID;

	public string _ConditionGroupName;

	public ObservableCollection<DataFilterConditionItem> _ConditionItems;

	private ICommand _AddConditionItemCommand = null;

	private ICommand _DeleteConditionGroupCommand = null;

	public object owner { get; set; }

	public SevModule vmModule { get; set; }

	public int ConditionGroupID
	{
		get
		{
			return _ConditionGroupID;
		}
		set
		{
			if (_ConditionGroupID != value)
			{
				_ConditionGroupID = value;
				OnPropertyChanged("ConditionGroupID");
			}
		}
	}

	public string ConditionGroupName
	{
		get
		{
			return _ConditionGroupName;
		}
		set
		{
			if (_ConditionGroupName != value)
			{
				_ConditionGroupName = value;
				OnPropertyChanged("ConditionGroupName");
			}
		}
	}

	public int SelectTypeIndex { get; set; }

	public ObservableCollection<DataFilterConditionItem> ConditionItems
	{
		get
		{
			if (_ConditionItems == null)
			{
				_ConditionItems = new ObservableCollection<DataFilterConditionItem>();
			}
			return _ConditionItems;
		}
		set
		{
			if (_ConditionItems != value)
			{
				_ConditionItems = value;
				OnPropertyChanged("ConditionItems");
			}
		}
	}

	public ICommand AddConditionItemCommand
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			if (_AddConditionItemCommand == null)
			{
				_AddConditionItemCommand = (ICommand)new DelegateCommand((Action)AddConditionItemCmdExecute);
			}
			return _AddConditionItemCommand;
		}
	}

	public ICommand DeleteConditionGroupCommand
	{
		get
		{
			if (_DeleteConditionGroupCommand == null)
			{
				_DeleteConditionGroupCommand = (ICommand)new DelegateCommand<object>((Action<object>)DeleteConditionGroupCmdExecute);
			}
			return _DeleteConditionGroupCommand;
		}
	}

	public void AddConditionItemCmdExecute()
	{
		if (Enumerable.Count(ConditionItems) >= 10)
		{
			string strMsg = AppLocalizationService.GetLang("Lang_FilterConditionCountError") + $"【{10}】";
			SevMessageBox.Show(strMsg);
			return;
		}
		DataFilterConditionItem conditionItem = new DataFilterConditionItem();
		conditionItem.vmModule = vmModule;
		conditionItem.ConditionGroupName = ConditionGroupName;
		conditionItem.ConditionGroupID = ConditionGroupID;
		int i;
		for (i = 0; !CheckConditionName(i); i++)
		{
			if (i >= 10)
			{
				return;
			}
		}
		conditionItem.ConditionID = i;
		conditionItem.SetParentNode(this);
		conditionItem.owner = this;
		conditionItem.TypeName = ((SelectTypeIndex == 0) ? "int" : "float");
		ConditionItems.Add(conditionItem);
		(owner as DataFilterConfig).SetParamUnitCondition();
	}

	public bool CheckConditionName(int seq)
	{
		foreach (DataFilterConditionItem conditionItem in ConditionItems)
		{
			if (conditionItem.ConditionID == seq)
			{
				return false;
			}
		}
		return true;
	}

	public void DeleteConditionGroupCmdExecute(object data)
	{
		if (data is DataFilterConditionGroupItem { owner: DataFilterConfig dataFilterConfig } conditionGroupItem)
		{
			conditionGroupItem.ConditionItems.Clear();
			dataFilterConfig.ConditionGroups.Remove(conditionGroupItem);
		}
		(owner as DataFilterConfig).SetParamUnitGroup();
		(owner as DataFilterConfig).SetParamUnitCondition();
	}
}
