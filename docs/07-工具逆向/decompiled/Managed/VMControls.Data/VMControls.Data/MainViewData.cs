using System;
using System.Windows.Input;
using Apps.Data;
using Mvvm.Commands;
using VMControls.Interface;

namespace VMControls.Data;

public class MainViewData : NotifyPropertyChangedBase
{
	private IVmModule selectedModule;

	private IVmModule selectedItem;

	private DelegateCommand<object> selectionChangedCommand = null;

	public IVmModule SelectedModule
	{
		get
		{
			return selectedModule;
		}
		set
		{
			if (value != selectedModule)
			{
				selectedModule = value;
				OnPropertyChanged("SelectedModule");
			}
		}
	}

	public IVmModule SelectedItem
	{
		get
		{
			return selectedItem;
		}
		set
		{
			if (value != selectedItem)
			{
				selectedItem = value;
				OnPropertyChanged("SelectedItem");
			}
		}
	}

	public ICommand SelectionChangedCommand => (ICommand)(selectionChangedCommand ?? (selectionChangedCommand = new DelegateCommand<object>((Action<object>)SelectionChangedCommandExecute)));

	private void SelectionChangedCommandExecute(object module)
	{
		SelectedModule = module as IVmModule;
	}
}
