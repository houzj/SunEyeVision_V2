using System;

namespace SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs.Interop;

[Flags]
internal enum CDCONTROLSTATEF
{
	CDCS_INACTIVE = 0,
	CDCS_ENABLED = 1,
	CDCS_VISIBLE = 2,
	CDCS_ENABLEDVISIBLE = CDCS_ENABLED | CDCS_VISIBLE
}
