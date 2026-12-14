// 来源：原厂 DynamicObjectConfigControl/DynamicObjectConfigControl/Picker.xaml.cs（50 行，逻辑逐行照搬）。
//   改名映射：DynamicObjectConfigControl→SunEyeVision.XmlParser.ParamTab；Apps.Localization→SunEyeVision.Localization；
//   VM.Controls→SunEyeVision.Controls；HikMessageBox→SevMessageBox；VM.Controls.DialogResult→SunEyeVision.Controls.DialogResult。
//   数据层适配：原厂 (DataContext as PickDataBase) 改为本仓等价数据对象 IOFilterPickData（成员同名同行为）。
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.Controls;

namespace SunEyeVision.XmlParser.ParamTab;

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
			IList checkedLeafNode = (DataContext as IOFilterPickData).GetCheckedLeafNode();
			if (checkedLeafNode != null && checkedLeafNode.Count > 0 && SevMessageBox.Show(AppLocalizationService.GetLang("是否放弃已勾选信息直接退出？"), MessageButtons.YesOrNo, MessageIcons.Question) != SunEyeVision.Controls.DialogResult.Yes)
			{
				e.Cancel = true;
			}
		}
	}

	private void Confirm_OnClick(object sender, RoutedEventArgs e)
	{
		CheckedLeafNodeList = (DataContext as IOFilterPickData).GetCheckedLeafNode();
		IsNeedIncludeModuleName = (DataContext as IOFilterPickData).IsNeedIncludeModuleName;
		DialogResult = true;
	}

	private void Canncel_OnClick(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}
}
