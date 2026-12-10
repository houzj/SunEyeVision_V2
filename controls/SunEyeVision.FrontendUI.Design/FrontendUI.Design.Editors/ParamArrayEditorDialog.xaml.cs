using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Utility;
using Mvvm.Commands;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class ParamArrayEditorDialog : BaseWindow, IComponentConnector, IStyleConnector
{
	private const int MaxCounts = 10;

	private int index = 0;

	private ObservableCollection<ParamItem> _BindItemList;

	private ICommand _UpCommand = null;

	private ICommand _DownCommand = null;

	public ObservableCollection<ParamItem> BindItemList
	{
		get
		{
			return _BindItemList;
		}
		set
		{
			if (_BindItemList != value)
			{
				_BindItemList = value;
				OnPropertyChanged("BindItemList");
			}
		}
	}

	public ICommand UpCommand => _UpCommand ?? (_UpCommand = (ICommand)new DelegateCommand<object>((Action<object>)UpCommandExecute, (Func<object, bool>)CanUpCommandExecute, false));

	public ICommand DownCommand => _DownCommand ?? (_DownCommand = (ICommand)new DelegateCommand<object>((Action<object>)DownCommandExecute, (Func<object, bool>)CanDownCommandExecute, false));

	public ParamArrayEditorDialog()
	{
		InitializeComponent();
		BindItemList = new ObservableCollection<ParamItem>();
	}

	public ParamArrayEditorDialog(ExpandableCollection<ParamItem> paramList)
	{
		InitializeComponent();
		BindItemList = new ObservableCollection<ParamItem>(paramList);
	}

	private void AddItem_Click(object sender, RoutedEventArgs e)
	{
		int count = BindItemList.Count;
		if (count >= 10)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("添加") + AppLocalizationService.GetLang("超限") + ":" + 10, MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		if (index == 0)
		{
			index = BindItemList.Count;
		}
		ParamItem item = new ParamItem
		{
			ParamNames = "var" + index
		};
		BindItemList.Add(item);
		index++;
	}

	private void Apply_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void DeleteBtn_Click(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: not null, Tag: ParamItem tag } button)
		{
			BindItemList.Remove(tag);
			button.Tag = null;
		}
	}

	private bool CanUpCommandExecute(object data)
	{
		ParamItem item = data as ParamItem;
		return BindItemList.IndexOf(item) > 0;
	}

	private void UpCommandExecute(object data)
	{
		ParamItem item = data as ParamItem;
		int num = BindItemList.IndexOf(item);
		BindItemList.Remove(item);
		BindItemList.Insert(num - 1, item);
	}

	private bool CanDownCommandExecute(object data)
	{
		ParamItem item = data as ParamItem;
		return BindItemList.IndexOf(item) < BindItemList.Count - 1;
	}

	private void DownCommandExecute(object data)
	{
		ParamItem item = data as ParamItem;
		int num = BindItemList.IndexOf(item);
		BindItemList.Remove(item);
		BindItemList.Insert(num + 1, item);
	}
}
