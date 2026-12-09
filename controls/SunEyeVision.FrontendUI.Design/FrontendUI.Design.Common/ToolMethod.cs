using SunEyeVision.XmlUi;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Controls.Wpf;
using SunEyeVision.Controls.Wpf.GlobalUI;

namespace SunEyeVision.FrontendUI.Design.Common;

[ShowInDesignerAsDataSource("Lang_InterfaceLink", false, "", 0, true)]
public class ToolMethod : SingletonBase<ToolMethod>
{
	[ShowInDesignerAsDataSource("GlobalCameraModule", false, "", 0, true)]
	public void GlobalCameraManager()
	{
		ToolControl.CameraSet();
	}

	[ShowInDesignerAsDataSource("GlobalCommunication", false, "", 0, true)]
	public void GlobalCommunicationManager()
	{
		ToolControl.CommSetWithNoHide();
	}

	public void GlobalLightSourceManagement()
	{
		ToolControl.LightSet();
	}

	[ShowInDesignerAsDataSource("Lang_GlobalVariable", false, "", 0, true)]
	public void GlobalVariableManagement()
	{
		ToolControl.GlobalVariable();
	}

	[ShowInDesignerAsDataSource("界面日志", false, "", 0, true)]
	public void UILogManager()
	{
		UILogManager uILogManager = new UILogManager();
		uILogManager.ShowDialog();
	}

	[ShowInDesignerAsDataSource("Lang_ComprehensiveConfig", false, "", 0, true)]
	public void ComprehensiveConfig()
	{
		ComprehensiveConfigManager.ShowWindow();
	}
}
