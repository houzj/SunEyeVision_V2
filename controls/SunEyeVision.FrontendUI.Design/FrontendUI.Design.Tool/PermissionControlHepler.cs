using System;
using System.Windows;
using SunEyeVision.DesignerModifyDataSource;

namespace SunEyeVision.FrontendUI.Design.Tool;

public class PermissionControlHepler : SingletonBase<PermissionControlHepler>
{
	public event Action<FrameworkElement, string> PermissionControl;

	private PermissionControlHepler()
	{
	}

	public void OnPermissionControl(FrameworkElement control)
	{
		if (PermissionControl != null)
		{
			PermissionControl(control, "渲染视图_基础控件");
		}
	}

	public void OnPermissionCustomControl(FrameworkElement control, string strControlType)
	{
		if (PermissionControl != null)
		{
			PermissionControl(control, "渲染视图_" + strControlType);
		}
	}
}
