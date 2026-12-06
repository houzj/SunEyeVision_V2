namespace CustomTabControl;

internal class ArithmeticHelper
{
	public static int[] DivideInt2Arr(int num, int count)
	{
		int[] array = new int[count];
		int num2 = num / count;
		int num3 = num % count;
		for (int i = 0; i < count; i++)
		{
			array[i] = num2;
		}
		for (int j = 0; j < num3; j++)
		{
			array[j]++;
		}
		return array;
	}
}
