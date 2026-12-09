using System;
using System.Windows;
using SunEyeVision.XmlUi;
using SunEyeVision.User;
using SunEyeVision.Controls.Interface;
using SunEyeVision.FrontendUI.Design;

namespace SunEyeVision.HostShell.Main.AccessManager;

public class AccessManagerHelper
{
	public static bool SetLoginUser(AccessUser loginUser)
	{
		if (CodeManager.GetInstance().OnAccessEnableCallBack == null)
		{
			return false;
		}
		switch (loginUser)
		{
		case AccessUser.Admin:
			UILogManager.logCreate("信息", "管理员登录");
			break;
		case AccessUser.Operator:
			UILogManager.logCreate("信息", "操作员登录");
			break;
		case AccessUser.Tech:
			UILogManager.logCreate("信息", "技术员登录");
			break;
		}
		bool flag = loginUser == CodeManager.GetInstance()._accessCurUserInfo.curLoginUser;
		CodeManager.GetInstance()._accessCurUserInfo.curLoginUser = loginUser;
		CodeManager.GetInstance().IsAdmin = CodeManager.GetInstance().IsAllAccessUser();
		CodeManager.GetInstance().SaveAccessInfo();
		if (loginUser != AccessUser.None && CodeManager.GetInstance().OnAccessEnableCallBack != null)
		{
			CodeManager.GetInstance().OnAccessEnableCallBack(bEnable: true, loginUser);
		}
		if (CodeManager.GetInstance().OnAllAccessCallBack != null)
		{
			CodeManager.GetInstance().OnAllAccessCallBack(CodeManager.GetInstance().IsAdmin);
		}
		if (!flag)
		{
			CodeManager.GetInstance().OnPropertyChanged("LoginUser");
		}
		if (CodeManager.GetInstance().GetLoginUser() != AccessUser.Operator)
		{
			return true;
		}
		if (Application.Current.MainWindow is MainWindow mainWindow)
		{
			// 原件 HostShell/Main/VisionMasterMain.AccessManager/AccessManagerHelper.cs:57-70：
			// 操作员登录且当前主窗为 MainWindow 时，按设计数据构建运行窗口，
			// Show 后替换主窗，再清旧主窗 DataContext 并关闭；窗口为空则什么都不做。
			Window window = FrontendWindowData.Instance.InitRunWindowFromDesignData();
			if (window != null)
			{
				window.ShowInTaskbar = true;
				window.Show();
				Ioc.Get<IApplicationOperation>()?.ReplaceMainWindow(window);
				mainWindow.DataContext = null;
				mainWindow.Close();
			}
		}
		return true;
	}
}
