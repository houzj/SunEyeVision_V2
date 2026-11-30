using System;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop.Library;

[Flags]
internal enum LIBRARYOPTIONFLAGS
{
	LOF_DEFAULT = 0,
	LOF_PINNEDTONAVPANE = 1,
	LOF_MASK_ALL = LOF_PINNEDTONAVPANE
}
