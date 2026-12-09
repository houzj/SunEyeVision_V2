using System;
using System.Windows;
using SunEyeVision.Log;
using SunEyeVision.PropertyGrid.CustomEditor;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PasswordWindowUI;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class SubWindowPasswordEditor : CustomEditorBase
{
	public override bool IsOnlyShowBtn => true;

	public override CustomEditorType CustomEditorTypeA => CustomEditorType.Popup;

	public override FrameworkElement CustomEditUI(PropertyItem pi)
	{
		if (PropertyItemA?.DataSourceObj is SubWindow subWindow)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(subWindow.SubWindowPassword))
				{
					PasswordSetWindow passwordSetWindow = new PasswordSetWindow();
					passwordSetWindow.ShowDialog();
					if (passwordSetWindow.IsPasswordOK)
					{
						UpdateNewValue(passwordSetWindow.Password);
					}
				}
				else
				{
					PasswordCheckWindow passwordCheckWindow = new PasswordCheckWindow();
					passwordCheckWindow.OriginalPassword = subWindow.SubWindowPassword;
					passwordCheckWindow.ShowDialog();
					if (passwordCheckWindow.IsPasswordOK)
					{
						UpdateNewValue(null);
					}
				}
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
		}
		return base.CustomEditUI(pi);
	}
}
