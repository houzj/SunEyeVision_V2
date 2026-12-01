using System;
using System.Windows;
using Apps.Log;
using CustomEditor;
using FrontendUI.Design.Controls;
using HandyControl.Controls;
using PasswordWindowUI;

namespace FrontendUI.Design.Editors;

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
