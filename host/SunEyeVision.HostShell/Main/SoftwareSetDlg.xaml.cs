using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Log;
using SunEyeVision.Controls;
using SunEyeVision.Controls.Utility;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.Utility.SingleInstance;

namespace SunEyeVision.HostShell.Main;

public partial class SoftwareSetDlg : BaseWindow, IComponentConnector
{
	public AccessPage accessPage = new AccessPage();

	public SoftwarePage softwarepage = new SoftwarePage();

	public SolPage solpage = new SolPage();

	public ProcedureRunPage procedureRunPage = new ProcedureRunPage();

	public CollectionPage collectionPage = new CollectionPage();

	private DelegateCommand _openHelpCommand;

	public DelegateCommand OpenHelpCommand
	{
		get
		{
			if (_openHelpCommand == null)
			{
				_openHelpCommand = new DelegateCommand(ExecuteOpenHelp);
			}
			return _openHelpCommand;
		}
	}

	public event Func<bool> ApplyEventHander;

	private void ExecuteOpenHelp()
	{
		string toolItemInfoPath = $"{CurrentPathHelper.Instance.GetCurrentPath()}\\\\Resources\\Settings\\ToolItemInfo.xml";
		HelpDocumentUtil.OpenHelpDocument(toolItemInfoPath);
	}

	public SoftwareSetDlg()
	{
		InitializeComponent();
	}

	private bool Apply()
	{
		bool flag = true;
		try
		{
			ApplyEventHander?.Invoke();
		}
		catch (Exception ex)
		{
			SevCoreException sevException = SevSolution.GetSevException(ex);
			if (sevException != null)
			{
				SevMessageBox.Show(sevException.errorMessage, MessageIcons.Error);
				LogHelper.Error(sevException.errorCode + sevException.errorMessage);
			}
			else
			{
				SevMessageBox.Show(ex.Message, MessageIcons.Error);
			}
			LogHelper.Error(ex);
			flag = false;
		}
		return accessPage.AccessApply() & flag;
	}

	private void SetType_Click(object sender, RoutedEventArgs e)
	{
		// 注意：这里按控件 Name 匹配，必须与 SoftwareSetDlg.xaml 的 Name 一致。
		// 原件为 rbt_vmset；命名中立化后 XAML 已改为 rbt_sevset（软件设置），此处同步改名。
		switch ((sender as RadioButton).Name)
		{
		case "rbt_accessset":
			ChangePage(accessPage);
			break;
		case "rbt_sevset":
			ChangePage(softwarepage);
			break;
		case "rbt_solset":
			ChangePage(solpage);
			break;
		case "rbt_runstragety":
			ChangePage(procedureRunPage);
			break;
		case "rbt_collectionstragety":
			ChangePage(collectionPage);
			break;
		}
	}

	public void ChangePage(Page page)
	{
		if (page != null)
		{
			setpagechage.Content = new Frame
			{
				Content = page
			};
		}
	}

	public void ChangePageIsChecked(string strName)
	{
		switch (strName)
		{
		case "itemauth":
			rbt_accessset.IsChecked = true;
			break;
		case "itemvmset":
			rbt_sevset.IsChecked = true;
			break;
		case "itemsolset":
			rbt_solset.IsChecked = true;
			break;
		case "itemprocrunset":
			rbt_runstragety.IsChecked = true;
			break;
		case "itemcollectset":
			rbt_collectionstragety.IsChecked = true;
			break;
		}
	}

	public void Apply_OnClick(object sender, RoutedEventArgs e)
	{
		if (Apply())
		{
			Close();
		}
	}
}
