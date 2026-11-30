using System;
using System.Collections;

namespace Apps.BaseLog.Repository;

public class ConfigurationChangedEventArgs : EventArgs
{
	private readonly ICollection configurationMessages;

	public ICollection ConfigurationMessages => configurationMessages;

	public ConfigurationChangedEventArgs(ICollection configurationMessages)
	{
		this.configurationMessages = configurationMessages;
	}
}
