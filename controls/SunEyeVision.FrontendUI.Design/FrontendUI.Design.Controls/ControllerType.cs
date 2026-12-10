using SunEyeVision.PropertyGrid.CustomAttribute;

namespace SunEyeVision.FrontendUI.Design.Controls;

public enum ControllerType
{
	[EnumDisplay("Lang_SigRun", true)]
	OnlyRunOnce,
	[EnumDisplay("Lang_MutiRun", true)]
	OnlyContinueAndStop,
	[EnumDisplay("Lang_BothDisplay", true)]
	Both
}
