using System;

namespace VisionDesigner;

[Serializable]
public enum MvdRunStatus
{
	MvdRunSuccess = 1,
	MvdRunWarning,
	MvdRunError
}
