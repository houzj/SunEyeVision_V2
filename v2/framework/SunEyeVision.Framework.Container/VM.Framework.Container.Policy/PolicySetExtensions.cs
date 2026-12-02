namespace SunEyeVision.Framework.Container.Policy;

public static class PolicySetExtensions
{
	public static T Get<T>(this IPolicySet policySet)
	{
		return (T)policySet.Get(typeof(T));
	}

	public static void Set<T>(this IPolicySet policySet, object policy)
	{
		policySet.Set(typeof(T), policy);
	}
}
