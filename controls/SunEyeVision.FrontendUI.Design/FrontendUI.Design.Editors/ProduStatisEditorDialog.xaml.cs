using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Utility;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class ProduStatisEditorDialog : BaseWindow, IComponentConnector, IStyleConnector
{
	private const int MaxCounts = 15;

	private const int MaxLen = 256;

	private int index = 0;

	private ObservableCollection<StatisticalItem> _BindItemList;

	public ObservableCollection<StatisticalItem> BindItemList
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

	public ProduStatisEditorDialog()
	{
		InitializeComponent();
		BindItemList = new ObservableCollection<StatisticalItem>();
	}

	public ProduStatisEditorDialog(ExpandableCollection<StatisticalItem> statisticalItem)
	{
		InitializeComponent();
		BindItemList = new ObservableCollection<StatisticalItem>(statisticalItem);
	}

	private void Apply_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void AddItem_Click(object sender, RoutedEventArgs e)
	{
		int count = BindItemList.Count;
		if (count >= 15)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("添加") + AppLocalizationService.GetLang("超限") + ":" + 15, MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		if (index == 0)
		{
			index = BindItemList.Count;
		}
		StatisticalItem item = new StatisticalItem
		{
			VarName = "var" + index
		};
		index++;
		AddNewItem(item);
	}

	private void AddNewItem(StatisticalItem item)
	{
		if (item != null)
		{
			BindItemList.Add(item);
		}
	}

	private void DeleteBtn_Click(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: not null, Tag: StatisticalItem tag } button)
		{
			BindItemList.Remove(tag);
			button.Tag = null;
		}
	}
}
