using System;
using System.Windows.Input;
using SunEyeVision.Frontend.Controls;
using SunEyeVision.Frontend.Data;
using Mvvm.Commands;

namespace SunEyeVision.FrontendUI.Design.Editors.FrameEditor;

public abstract class SingleItemDataModel : NotifyPropertyChangedBaseNode
{
	private DelegateCommand _DropDownCommand = null;

	private DelegateCommand<ObjectEventArgs> _ClickCommand = null;

	private object _itemData;

	private DelegateCommand _DeleteCommand = null;

	private bool isDropDownOpen;

	private string curValueA = "";

	private string _curSelectedMethodType;

	private ModuleInfoModel _mothedModuleInfo;

	public ICommand DropDownCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = _DropDownCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)DropDownCommandCmdExecute);
				DelegateCommand val3 = val2;
				_DropDownCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public ICommand ClickCommand => (ICommand)(_ClickCommand ?? (_ClickCommand = new DelegateCommand<ObjectEventArgs>((Action<ObjectEventArgs>)ClickCommandCmdExecute)));

	public object ItemData
	{
		get
		{
			return _itemData;
		}
		set
		{
			_itemData = value;
			if (_itemData is MothodButtonFuncInfo mothodButtonFuncInfo)
			{
				MothedModuleInfo.ParentDataPathA = mothodButtonFuncInfo.DataPathA;
			}
		}
	}

	public ICommand DeleteCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = _DeleteCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)DeleteCommandCmdExecute);
				DelegateCommand val3 = val2;
				_DeleteCommand = val2;
				val = val3;
			}
			return (ICommand)val;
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

	public virtual string CurValueA
	{
		get
		{
			return curValueA;
		}
		set
		{
			if (!(curValueA == value))
			{
				curValueA = value;
				OnPropertyChanged("CurValueA");
			}
		}
	}

	public virtual bool ReadOnlyA => true;

	public virtual object EnumEntrysA => null;

	public virtual object MethodTypeSources => null;

	public virtual string CurSelectedMethodType
	{
		get
		{
			return _curSelectedMethodType;
		}
		set
		{
			if (_curSelectedMethodType != value)
			{
				_curSelectedMethodType = value;
				MothedModuleInfo.ParentCurMethodType = value;
			}
		}
	}

	public ModuleInfoModel MothedModuleInfo
	{
		get
		{
			if (_mothedModuleInfo == null)
			{
				_mothedModuleInfo = new ModuleInfoModel(this);
			}
			return _mothedModuleInfo;
		}
		set
		{
			if (_mothedModuleInfo != value)
			{
				_mothedModuleInfo = value;
				OnPropertyChanged("MothedModuleInfo");
			}
		}
	}

	private void DropDownCommandCmdExecute()
	{
		OnPropertyChanged("EnumEntrysA");
	}

	protected virtual void ClickCommandCmdExecute(ObjectEventArgs e)
	{
		IsDropDownOpen = false;
		ItemData = (e.Param as SubTreeNode).HolderTarget;
		CurValueA = ItemData?.ToString();
		if (!string.IsNullOrEmpty(MothedModuleInfo.CurSelectedModuleFullName))
		{
			MothedModuleInfo.CurSelectedModuleFullName = string.Empty;
			MothedModuleInfo.CurSelectedModuleCommand = string.Empty;
		}
	}

	private void DeleteCommandCmdExecute()
	{
		if (parentNode is ItemControlDataModel { SourceListA: not null } itemControlDataModel)
		{
			itemControlDataModel.SourceListA.Remove(this);
		}
	}
}
