namespace SunEyeVision.Framework.Container.Interception.Utilities;

public class Pair<TFirst, TSecond>
{
	public TFirst First { get; }

	public TSecond Second { get; }

	public Pair(TFirst first, TSecond second)
	{
		First = first;
		Second = second;
	}
}
public static class Pair
{
	public static Pair<TFirstParameter, TSecondParameter> Make<TFirstParameter, TSecondParameter>(TFirstParameter first, TSecondParameter second)
	{
		return new Pair<TFirstParameter, TSecondParameter>(first, second);
	}
}
