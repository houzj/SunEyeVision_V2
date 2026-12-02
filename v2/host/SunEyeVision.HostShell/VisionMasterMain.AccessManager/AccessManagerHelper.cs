using System;
using System.Windows;
using SunEyeVision.XmlUi;
using SunEyeVision.User;
using SunEyeVision.Controls.Interface;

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
		if (Application.Current.MainWindow is MainWindow)
		{
			throw new NotSupportedException("前端运行界面（FrontendUI.Design）尚未接入 v2 解决方案，操作员登录后的前端切换不可用。");
		}
		return true;
	}
}
