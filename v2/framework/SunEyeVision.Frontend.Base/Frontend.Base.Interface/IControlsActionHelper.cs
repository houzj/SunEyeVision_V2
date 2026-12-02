using System;

namespace SunEyeVision.Frontend.Base.Interface;

public interface IControlsActionHelper
{
	event EventHandler ControlsActionEvnetChangedCallBack;

	void OnControlsActionChanged(string controlName, string paramName, string paramValue);
}
