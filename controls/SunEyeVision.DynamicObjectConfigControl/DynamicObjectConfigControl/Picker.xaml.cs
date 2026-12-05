// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/Picker.xaml.cs:1-41
//   批量选择窗口：确认时把「全选且可见输出」的叶子节点交给调用方；未确认关闭且已有勾选时二次确认。
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Controls;

namespace SunEyeVision.DynamicObjectConfigControl;

public partial class Picker : BaseWindow, IComponentConnector
{
	public IList CheckedLeafNodeList { get; set; } = new List<object>();

	public bool IsNeedIncludeModuleName { get; set; }

	public Picker()
	{
		InitializeComponent();
		Closing += IOPick_Closing;
	}

	private void IOPick_Closing(object sender, CancelEventArgs e)
	{
		if (DialogResult != true)
		{
			IList checkedLeafNode = (DataContext as PickDataBase).GetCheckedLeafNode();
			if (checkedLeafNode != null && checkedLeafNode.Count > 0 && SevMessageBox.Show(AppLocalizationService.GetLang("是否放弃已勾选信息直接退出？"), MessageButtons.YesOrNo, MessageIcons.Question) != SunEyeVision.Controls.DialogResult.Yes)
			{
				e.Cancel = true;
			}
		}
	}

	private void Confirm_OnClick(object sender, RoutedEventArgs e)
	{
		CheckedLeafNodeList = (DataContext as PickDataBase).GetCheckedLeafNode();
		IsNeedIncludeModuleName = (DataContext as PickDataBase).IsNeedIncludeModuleName;
		DialogResult = true;
	}

	private void Canncel_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}
}
