using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Utility;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class PieControlEditorDialog : BaseWindow, IComponentConnector, IStyleConnector
{
	private const int MaxCounts = 10;

	private int index = 0;

	private ObservableCollection<PieControl.LegendItem> _BindItemList;

	public ObservableCollection<PieControl.LegendItem> BindItemList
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

	public PieControlEditorDialog()
	{
		InitializeComponent();
		BindItemList = new ObservableCollection<PieControl.LegendItem>();
	}

	public PieControlEditorDialog(ExpandableCollection<PieControl.LegendItem> peiSource)
	{
		InitializeComponent();
		BindItemList = new ObservableCollection<PieControl.LegendItem>(peiSource);
	}

	private void DeleteBtn_Click(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: not null, Tag: PieControl.LegendItem tag } button)
		{
			BindItemList.Remove(tag);
			button.Tag = null;
		}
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
		PieControl.LegendItem item = new PieControl.LegendItem
		{
			VarName = "var" + index
		};
		BindItemList.Add(item);
		index++;
	}

	private void Apply_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}
}
