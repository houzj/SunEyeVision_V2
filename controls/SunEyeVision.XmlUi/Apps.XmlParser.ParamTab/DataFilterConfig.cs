using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.BaseInterface;

namespace SunEyeVision.XmlParser.ParamTab;

public class DataFilterConfig : NameValueItem
{
	public ObservableCollection<DataFilterConditionGroupItem> _ConditionGroups;

	private ICommand _AddConditionGroupCommand = null;

	public DataFilterConditionGroupItem _SelectedConditionGroupItem;

	public ObservableCollection<DataFilterConditionGroupItem> ConditionGroups
	{
		get
		{
			if (_ConditionGroups == null)
			{
				_ConditionGroups = new ObservableCollection<DataFilterConditionGroupItem>();
			}
			return _ConditionGroups;
		}
		set
		{
			if (_ConditionGroups != value)
			{
				_ConditionGroups = value;
				OnPropertyChanged("ConditionGroups");
			}
		}
	}

	public ICommand AddConditionGroupCommand
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			if (_AddConditionGroupCommand == null)
			{
				_AddConditionGroupCommand = (ICommand)new DelegateCommand((Action)AddConditionGroupCmdExecute);
			}
			return _AddConditionGroupCommand;
		}
	}

	public DataFilterConditionGroupItem SelectedConditionGroupItem
	{
		get
		{
			return _SelectedConditionGroupItem;
		}
		set
		{
			if (_SelectedConditionGroupItem != value)
			{
				_SelectedConditionGroupItem = value;
				OnPropertyChanged("SelectedConditionGroupItem");
			}
		}
	}

	public void AddConditionGroupCmdExecute()
	{
		if (Enumerable.Count(ConditionGroups) >= 10)
		{
			string strMsg = AppLocalizationService.GetLang("Lang_ConditionGroupCountLimitError") + $"【{10}】";
			SevMessageBox.Show(strMsg);
			return;
		}
		SevModule vmModule = (GetTopBaseNode() as AlgorithmTabRoot).Owner as SevModule;
		int i;
		for (i = 0; !CheckGroupName(i); i++)
		{
			if (i >= 10)
			{
				return;
			}
		}
		DataFilterConditionGroupItem conditionGroupItem = new DataFilterConditionGroupItem();
		conditionGroupItem.ConditionGroupID = i;
		conditionGroupItem.ConditionGroupName = AppLocalizationService.GetLang("RunParam_Conditioned") + i;
		conditionGroupItem.vmModule = vmModule;
		conditionGroupItem.owner = this;
		conditionGroupItem.SetParentNode(this);
		ConditionGroups.Add(conditionGroupItem);
		SetParamUnitGroup();
		SelectedConditionGroupItem = conditionGroupItem;
	}

	public bool CheckGroupName(int seq)
	{
		foreach (DataFilterConditionGroupItem conditionGroup in ConditionGroups)
		{
			if (conditionGroup.ConditionGroupID == seq)
			{
				return false;
			}
		}
		return true;
	}

	public void SetParamUnitInput()
	{
		try
		{
			string text = "";
			SevModule vmModule = GetSevModule();
			if (vmModule == null)
			{
				return;
			}
			DataFilterParam dataFilterParam = ((vmModule.Params.Data as AlgorithmTabRoot).Tabs[0] as Tab).Collection[0] as DataFilterParam;
			foreach (object item in dataFilterParam.ItemsA)
			{
				DataFilterVmIODecorate vmIODecorate = item as DataFilterVmIODecorate;
				string text2 = $"{vmIODecorate.Name}:{vmIODecorate.ValueType}:{vmIODecorate.FilterSelecter?.CurValue};";
				text += text2;
			}
			((IUserBytesData)vmModule.Params)["InputText"] = StringUtil.UTF8GetBytesPadZero(text);
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.ToString());
		}
	}

	public void SetParamUnitGroup()
	{
		try
		{
			string text = "";
			SevModule vmModule = GetSevModule();
			if (vmModule == null)
			{
				return;
			}
			foreach (DataFilterConditionGroupItem conditionGroup in ConditionGroups)
			{
				string text2 = $"%{conditionGroup.ConditionGroupName}%:{conditionGroup.ConditionGroupID};";
				text += text2;
			}
			((IUserBytesData)vmModule.Params)["GroupText"] = StringUtil.UTF8GetBytesPadZero(text);
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.ToString());
		}
	}

	public void SetParamUnitCondition()
	{
		try
		{
			string text = "";
			SevModule vmModule = GetSevModule();
			if (vmModule == null)
			{
				return;
			}
			foreach (DataFilterConditionGroupItem conditionGroup in ConditionGroups)
			{
				foreach (DataFilterConditionItem conditionItem in conditionGroup.ConditionItems)
				{
					string text2 = "0";
					string text3 = "0";
					if (conditionItem.TypeName == "int")
					{
						Integer integer = conditionItem.IntegerBettween.IntegersA[0] as Integer;
						Integer integer2 = conditionItem.IntegerBettween.IntegersA[1] as Integer;
						text2 = (integer.IsSubA ? integer.SubData.CurValue : integer.CurValue.ToString());
						text3 = (integer2.IsSubA ? integer2.SubData.CurValue : integer2.CurValue.ToString());
					}
					else
					{
						Float obj = conditionItem.FilterBettween.Floats[0] as Float;
						Float obj2 = conditionItem.FilterBettween.Floats[1] as Float;
						text2 = (obj.IsSubA ? obj.SubData.CurValue : obj.CurValue.ToString());
						text3 = (obj2.IsSubA ? obj2.SubData.CurValue : obj2.CurValue.ToString());
					}
					if (conditionItem?.FilterSelecter != null)
					{
						string text4 = $"%{conditionItem?.FilterSelecter?.Value}%:{conditionItem.TypeName}:{text2}:{text3}:{conditionItem.ConditionGroupID}:{conditionItem.ConditionID};";
						text += text4;
					}
				}
			}
			((IUserBytesData)vmModule.Params)["ConditionText"] = StringUtil.UTF8GetBytesPadZero(text);
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.ToString());
		}
	}

	// 以下两个成员仅为编译兼容本仓已退场的自研 DataFilterGroupItem / DataFilterConditionItem / DataFilterInputItem 而保留；
	// 原厂 DataFilter 界面只走 SetParamUnitInput / SetParamUnitGroup / SetParamUnitCondition 三段写回链，不影响新界面。
	/// <summary>兼容自研 DataFilterGroupItem.DeleteCommand：自研 Conditions 集合与原厂 ConditionGroups 不互通，仅触发参数重算。</summary>
	internal void RemoveGroup(DataFilterGroupItem item)
	{
		SetParamUnitGroup();
		SetParamUnitCondition();
	}
}
