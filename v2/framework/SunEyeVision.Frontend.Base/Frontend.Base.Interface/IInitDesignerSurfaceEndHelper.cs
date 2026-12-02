using System;

namespace SunEyeVision.Frontend.Base.Interface;

public interface IInitDesignerSurfaceEndHelper
{
	event EventHandler InitDesignerSurfaceEndEvnetChangedCallBack;

	void OnInitDesignerSurfaceEndChanged();
}
