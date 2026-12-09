using System;
using SunEyeVision.Frontend.Base.Interface;

namespace SunEyeVision.FrontendUI.Design.Helper;

public class ControlsActionHelper : IControlsActionHelper
{
	private static ControlsActionHelper instance;

	public static ControlsActionHelper Instance => instance;

	private static event EventHandler ControlsActionEvnetChangedCallBackHelp;

	event EventHandler IControlsActionHelper.ControlsActionEvnetChangedCallBack
	{
		add
		{
			ControlsActionEvnetChangedCallBackHelp += value;
		}
		remove
		{
			ControlsActionEvnetChangedCallBackHelp -= value;
		}
	}

	static ControlsActionHelper()
	{
		instance = new ControlsActionHelper();
	}

	private ControlsActionHelper()
	{
	}

	void IControlsActionHelper.OnControlsActionChanged(string controlName, string paramName, string paramValue)
	{
		ControlsActionEvnetChangedCallBackHelp?.Invoke(this, new ControlActionEventArgs
		{
			ControlName = controlName,
			ParamName = paramName,
			ParamValue = paramValue
		});
	}
}
