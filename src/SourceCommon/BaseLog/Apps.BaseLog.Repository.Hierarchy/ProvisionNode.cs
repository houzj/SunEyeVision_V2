using System.Collections;

namespace SunEyeVision.SourceCommon.BaseLog.Repository.Hierarchy;

internal sealed class ProvisionNode : ArrayList
{
	internal ProvisionNode(Logger log)
	{
		Add(log);
	}
}
