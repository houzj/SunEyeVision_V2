using System;
using System.Collections.Generic;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Data.Common;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.SourceCommon.Mvvm.Commands;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class RelationSelector : NotifyPropertyChangedBaseNode
{
	private const int MaxLength = 32;

	public string CurValue = "";

	private bool isDropDownOpen;

	private ParamObject paramObject;

	private bool ReadOnly;

	private ICommand _DropDownCommand;

	private DelegateCommand<ObjectEventArgs> _ClickCommand;

	public int LengthA => 32;

	public string CurValueA
	{
		get
		{
			return CurValue;
		}
		set
		{
			if (CurValue != value)
			{
				CurValue = value;
				OnPropertyChanged("CurValueA");
				CurrParamObject?.ValueChangeExecute();
			}
		}
	}

	public bool IsDropDownOpen
	{
		get
		{
			return isDropDownOpen;
		}
		set
		{
			if (isDropDownOpen != value)
			{
				isDropDownOpen = value;
				OnPropertyChanged("IsDropDownOpen");
			}
		}
	}

	public ParamObject CurrParamObject
	{
		get
		{
			if (paramObject == null)
			{
				paramObject = GetParentNode<ParamObject>();
			}
			return paramObject;
		}
	}

	public bool ReadOnlyA
	{
		get
		{
			return ReadOnly;
		}
		set
		{
			ReadOnly = value;
			OnPropertyChanged("ReadOnlyA");
		}
	}

	public object EnumEntrysA
	{
		get
		{
			List<SubTreeNode> list = new List<SubTreeNode>();
			SubTreeNode subTreeNode = new SubTreeNode();
			subTreeNode.DisplayNameA = AppLocalizationService.GetLang("RunParam_None");
			list.Add(subTreeNode);
			if (CurrParamObject != null)
			{
				foreach (ParamObject item in CurrParamObject.GetParentNode<EventDataItem>()?.InputParams)
				{
					if (item.ValueTypeA.Equals(CurrParamObject.ValueTypeA))
					{
						SubTreeNode subTreeNode2 = new SubTreeNode();
						subTreeNode2.DisplayNameA = AppLocalizationService.GetLang(item.NameA);
						subTreeNode2.HolderTarget = item;
						list.Add(subTreeNode2);
					}
				}
			}
			return list;
		}
	}

	public ICommand DropDownCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			ICommand command = _DropDownCommand;
			if (command == null)
			{
				DelegateCommand val = new DelegateCommand((Action)DropDownCommandCmdExecute);
				ICommand command2 = (ICommand)val;
				_DropDownCommand = (ICommand)val;
				command = command2;
			}
			return command;
		}
	}

	public ICommand ClickCommand => (ICommand)(_ClickCommand ?? (_ClickCommand = new DelegateCommand<ObjectEventArgs>((Action<ObjectEventArgs>)ClickCommandCmdExecute)));

	private void DropDownCommandCmdExecute()
	{
		OnPropertyChanged("EnumEntrysA");
	}

	private void ClickCommandCmdExecute(ObjectEventArgs e)
	{
		string displayNameA = (e.Param as SubTreeNode).DisplayNameA;
		if (displayNameA == "无" || displayNameA.ToLower() == "none" || displayNameA == "订阅通讯输入" || displayNameA == "Subscription communication input")
		{
			DeleteRelation();
			IsDropDownOpen = false;
			return;
		}
		if (!CurrParamObject.IsInput && (e.Param as SubTreeNode).HolderTarget is ParamObject paramObject)
		{
			CurrParamObject.CurEventDataItem.AddRelation(CurrParamObject.NameA, paramObject.NameA);
			CurValueA = paramObject.NameA;
		}
		IsDropDownOpen = false;
	}

	public void DeleteRelation()
	{
		CurrParamObject.CurEventDataItem.DeleteRelation(CurrParamObject.NameA);
		CurValueA = "";
	}
}
