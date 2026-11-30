using System.Collections;

namespace Apps.BaseLog.Repository.Hierarchy;

internal sealed class ProvisionNode : ArrayList
{
	internal ProvisionNode(Logger log)
	{
		Add(log);
	}
}
