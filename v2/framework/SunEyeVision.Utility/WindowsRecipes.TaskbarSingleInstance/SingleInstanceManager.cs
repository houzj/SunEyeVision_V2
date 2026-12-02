using System;
using System.Security.Principal;
using System.Threading;

namespace SunEyeVision.Utility.TaskbarSingleInstance;

public sealed class SingleInstanceManager : IDisposable
{
	private readonly string applicationId;

	private readonly Action<string[]> argumentsHandler;

	private readonly ArgumentsDeliveryStrategy strategy;

	private readonly Func<string, string[]> argumentsProvider;

	private readonly IArgumentsHandlerInvoker argumentsHandlerInvoker;

	private readonly InstanceNotificationOption instanceNotificationOption;

	private readonly Action<Exception> deliveryFailureNotification;

	private Mutex singleInstanceMutex;

	public static SingleInstanceManager Initialize(SingleInstanceManagerSetup setup)
	{
		if (setup == null)
		{
			throw new ArgumentNullException("setup");
		}
		DeliveryStrategyFactory deliveryStrategyFactory = setup.Factory;
		if (deliveryStrategyFactory == null)
		{
			throw new ArgumentException("必须通过 SingleInstanceManagerSetup.Factory 指定投递策略。原件默认的 Remoting 策略依赖 .NET Remoting，该技术在 .NET Core 起已移除。", "setup");
		}
		SingleInstanceManager singleInstanceManager = new SingleInstanceManager(GenerateUserLocalId(setup.ApplicationId), setup.ArgumentsHandler, deliveryStrategyFactory.CreateStrategy(), setup.ArgumentsProvider, setup.ArgumentsHandlerInvoker, setup.InstanceNotificationOption, setup.DelivaryFailureNotification);
		bool flag = false;
		try
		{
			flag = singleInstanceManager.TryEnsureFirstInstance();
		}
		catch
		{
			singleInstanceManager.Dispose();
			return null;
		}
		if (!flag)
		{
			singleInstanceManager.Dispose();
			singleInstanceManager = null;
			switch (setup.TerminationOption)
			{
			case TerminationOption.Exit:
				break;
			case TerminationOption.Throw:
				throw new ApplicationInstanceAlreadyExistsException();
			default:
				throw new Exception("Should never be here!");
			}
			Environment.Exit(setup.ExitCode);
		}
		return singleInstanceManager;
	}

	private SingleInstanceManager(string applicationId, Action<string[]> argumentsHandler, ArgumentsDeliveryStrategy strategy, Func<string, string[]> argumentsProvider, IArgumentsHandlerInvoker argumentsHandlerInvoker, InstanceNotificationOption instanceNotificationOption, Action<Exception> deliveryFailureNotification)
	{
		this.applicationId = applicationId;
		this.argumentsHandler = argumentsHandler;
		this.strategy = strategy;
		this.argumentsProvider = argumentsProvider ?? ((Func<string, string[]>)((string appId) => Environment.GetCommandLineArgs()));
		this.argumentsHandlerInvoker = argumentsHandlerInvoker ?? new ThreadPoolInvoker();
		this.instanceNotificationOption = instanceNotificationOption;
		this.deliveryFailureNotification = deliveryFailureNotification;
	}

	public void Dispose()
	{
		if (singleInstanceMutex != null)
		{
			singleInstanceMutex.Close();
			singleInstanceMutex = null;
		}
		strategy.Cleanup();
	}

	private static string GenerateUserLocalId(string applicationId)
	{
		return $"{Environment.UserName}:{applicationId}";
	}

	private bool TryEnsureFirstInstance()
	{
		if (IsFirstApplicationInstance())
		{
			strategy.InitializeFirstInstance(applicationId, NotifyArgumentsReceived);
			return true;
		}
		try
		{
			strategy.DeliverArgumentsToFirstInstance(applicationId, argumentsProvider(applicationId));
		}
		catch (Exception obj)
		{
			deliveryFailureNotification?.Invoke(obj);
		}
		return false;
	}

	private bool IsFirstApplicationInstance()
	{
		singleInstanceMutex = new Mutex(initiallyOwned: true, applicationId, out var createdNew);
		return createdNew;
	}

	private void NotifyArgumentsReceived(string[] args, bool remoteIsAdmin)
	{
		if (instanceNotificationOption == InstanceNotificationOption.NotifyOnlyIfAdmin && new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator) && !remoteIsAdmin)
		{
			throw new InvalidOperationException("The remote party should posses administrative rights to contact this application instance");
		}
		if (argumentsHandler != null)
		{
			argumentsHandlerInvoker.Invoke(argumentsHandler, args);
		}
	}
}
