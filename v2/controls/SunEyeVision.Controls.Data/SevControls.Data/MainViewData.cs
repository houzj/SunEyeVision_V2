using System;
using System.Windows.Input;
using SunEyeVision.Data;
using Mvvm.Commands;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.Controls.Data;

public class MainViewData : NotifyPropertyChangedBase
{
	private ISevModule selectedModule;

	private ISevModule selectedItem;

	private DelegateCommand<object> selectionChangedCommand = null;

	public ISevModule SelectedModule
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

	public ISevModule SelectedItem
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
		SelectedModule = module as ISevModule;
	}
}
