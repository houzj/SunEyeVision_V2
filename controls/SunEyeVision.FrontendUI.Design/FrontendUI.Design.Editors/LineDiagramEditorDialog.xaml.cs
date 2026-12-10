using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Utility;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class LineDiagramEditorDialog : BaseWindow, IComponentConnector, IStyleConnector
{
	private const int MaxCounts = 10;

	private int index = 0;

	private ObservableCollection<LineGraphItem> _BindItemList;

	public ObservableCollection<LineGraphItem> BindItemList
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

	public LineDiagramEditorDialog()
	{
		InitializeComponent();
		BindItemList = new ObservableCollection<LineGraphItem>();
	}

	public LineDiagramEditorDialog(ExpandableCollection<LineGraphItem> lineGraphList)
	{
		InitializeComponent();
		BindItemList = new ObservableCollection<LineGraphItem>(lineGraphList);
	}

	private void DeleteBtn_Click(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: not null, Tag: LineGraphItem tag } button)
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
		LineGraphItem item = new LineGraphItem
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
