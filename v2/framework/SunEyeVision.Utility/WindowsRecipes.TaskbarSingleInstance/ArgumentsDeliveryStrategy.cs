using System;

namespace SunEyeVision.Utility.TaskbarSingleInstance;

public abstract class ArgumentsDeliveryStrategy
{
	private Action<string[], bool> argsNotification;

	protected abstract void OnInitializeFirstInstance(string applicationId);

	protected abstract void OnDeliverArgumentsToFirstInstance(string applicationId, string[] args);

	protected virtual void OnCleanup()
	{
	}

	protected void NotifyArgumentsReceived(string[] args, bool remoteIsAdmin)
	{
		argsNotification?.Invoke(args, remoteIsAdmin);
	}

	internal void InitializeFirstInstance(string applicationId, Action<string[], bool> argsNotification)
	{
		this.argsNotification = argsNotification;
		OnInitializeFirstInstance(applicationId);
	}

	internal void DeliverArgumentsToFirstInstance(string applicationId, string[] args)
	{
		OnDeliverArgumentsToFirstInstance(applicationId, args);
	}

	internal void Cleanup()
	{
		OnCleanup();
		argsNotification = null;
	}
}
