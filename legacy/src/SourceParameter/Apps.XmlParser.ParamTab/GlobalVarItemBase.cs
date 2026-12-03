using System;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.SourceParameter.ParamTab;

public class GlobalVarItemBase : ButtonSelecter
{
	public bool IsAdded = false;

	public bool CanDelete = true;

	private DelegateCommand _DeleteCommand = null;

	public virtual bool IsAddedA
	{
		get
		{
			return IsAdded;
		}
		set
		{
			IsAdded = value;
			OnPropertyChanged("IsAddedA");
		}
	}

	public virtual bool CanDeleteA
	{
		get
		{
			return CanDelete;
		}
		set
		{
			CanDelete = value;
			OnPropertyChanged("CanDeleteA");
		}
	}

	public virtual ICommand DeleteCommand
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			if (_DeleteCommand == null)
			{
				_DeleteCommand = new DelegateCommand((Action)DeleteCommandCmdExecute);
			}
			return (ICommand)_DeleteCommand;
		}
	}

	public void ModifyDeleteBtnVisibility()
	{
		if (!(GetParentNode() is Category { ItemsA: var itemsA }))
		{
			return;
		}
		GlobalVarItemBase[] array = (from GlobalVarItemBase p in itemsA.Where((object p) => p is GlobalVarItemBase)
			where p.CustomVisibleA
			select p).ToArray();
		if (array.Length > 1)
		{
			for (int num = 0; num < array.Length; num++)
			{
				array[num].CanDeleteA = true;
			}
		}
		else if (array.Length == 1)
		{
			array[0].CanDeleteA = false;
		}
	}

	public virtual void DeleteCommandCmdExecute()
	{
		CustomVisibleA = false;
		IsAddedA = false;
		CurValueA = null;
	}
}
