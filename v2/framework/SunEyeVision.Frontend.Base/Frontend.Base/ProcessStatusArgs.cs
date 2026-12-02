using System;
using SunEyeVision.Data;

namespace SunEyeVision.Frontend.Base;

public class ProcessStatusArgs : EventArgs
{
	public WORKSTATUS Workstatus { get; private set; }

	public uint ProcessId { get; private set; }

	public ProcessStatusArgs(WORKSTATUS workstatus, uint pid)
	{
		Workstatus = workstatus;
		ProcessId = pid;
	}
}
