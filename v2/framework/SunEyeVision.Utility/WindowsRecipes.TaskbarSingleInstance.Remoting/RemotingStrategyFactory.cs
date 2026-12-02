namespace SunEyeVision.Utility.TaskbarSingleInstance.Remoting;

public class RemotingStrategyFactory : DeliveryStrategyFactory
{
	protected internal override ArgumentsDeliveryStrategy CreateStrategy()
	{
		return new RemotingStrategy();
	}
}
