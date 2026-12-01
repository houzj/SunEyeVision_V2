using DelegateCommand = SunEyeVision.SourceCommon.Mvvm.Commands.DelegateCommand;
using System;
using System.Windows.Input;
using SunEyeVision.SourceCommon.Data;
using SunEyeVision.SourceCommon.Mvvm.Commands;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.ControlsData;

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
