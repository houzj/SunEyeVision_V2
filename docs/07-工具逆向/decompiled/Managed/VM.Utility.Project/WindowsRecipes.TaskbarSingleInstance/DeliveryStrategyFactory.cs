namespace WindowsRecipes.TaskbarSingleInstance;

public abstract class DeliveryStrategyFactory
{
	protected internal abstract ArgumentsDeliveryStrategy CreateStrategy();
}
