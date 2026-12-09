using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Editors;

public partial class ColorConditionEditorDialog : BaseWindow, IComponentConnector, IStyleConnector
{
	private int MaxCount = 10;

	private string InputValueType = "string";

	private ObservableCollection<ColorConditionInfo> _colorConditionList;

	public ObservableCollection<ColorConditionInfo> ColorConditionList
	{
		get
		{
			return _colorConditionList;
		}
		set
		{
			_colorConditionList = value;
			OnPropertyChanged("ColorConditionList");
		}
	}

	public ColorConditionEditorDialog()
	{
		InitializeComponent();
	}

	public ColorConditionEditorDialog(ObservableCollection<ColorConditionInfo> colorConditionList, string valueType)
	{
		InitializeComponent();
		ColorConditionList = colorConditionList;
		InputValueType = valueType;
	}

	private void Apply_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		if (ColorConditionList != null)
		{
			int count = ColorConditionList.Count;
			if (count >= MaxCount)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("添加") + AppLocalizationService.GetLang("超限") + ":" + MaxCount, MessageButtons.Normal, MessageIcons.Warning);
				return;
			}
			ColorConditionInfo item = new ColorConditionInfo
			{
				ColorValue = "#F0F8FF",
				CompareType = "==",
				CompareValue = "",
				ValueType = InputValueType
			};
			AddNewItem(item);
		}
	}

	private void AddNewItem(ColorConditionInfo item)
	{
		if (item != null)
		{
			ColorConditionList.Add(item);
		}
	}

	private void DeleteBtn_Click(object sender, RoutedEventArgs e)
	{
		if (sender != null && sender is Button { Tag: not null, Tag: ColorConditionInfo tag })
		{
			ColorConditionList.Remove(tag);
		}
	}
}
