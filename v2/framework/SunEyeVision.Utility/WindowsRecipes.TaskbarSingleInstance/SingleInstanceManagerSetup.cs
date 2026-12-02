using System;

namespace SunEyeVision.Utility.TaskbarSingleInstance;

public sealed class SingleInstanceManagerSetup
{
	private string applicationId;

	public string ApplicationId
	{
		get
		{
			return applicationId;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("applicationId");
			}
			if (value == string.Empty)
			{
				throw new ArgumentException("The application ID cannot be an empty string");
			}
			applicationId = value;
		}
	}

	public Action<string[]> ArgumentsHandler { get; set; }

	public TerminationOption TerminationOption { get; set; }

	public int ExitCode { get; set; }

	public Func<string, string[]> ArgumentsProvider { get; set; }

	public DeliveryStrategyFactory Factory { get; set; }

	public IArgumentsHandlerInvoker ArgumentsHandlerInvoker { get; set; }

	public InstanceNotificationOption InstanceNotificationOption { get; set; }

	public Action<Exception> DelivaryFailureNotification { get; set; }

	public SingleInstanceManagerSetup(string applicationId)
	{
		ApplicationId = applicationId;
		TerminationOption = TerminationOption.Exit;
		InstanceNotificationOption = InstanceNotificationOption.NotifyOnlyIfAdmin;
	}
}
