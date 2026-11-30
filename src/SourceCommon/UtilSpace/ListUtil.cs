using System.Collections;

namespace SunEyeVision.SourceCommon.UtilSpace;

public class ListUtil
{
	public static bool UpMove(IList items, int currentIndex)
	{
		if (currentIndex == 0)
		{
			return false;
		}
		object value = items[currentIndex];
		items.RemoveAt(currentIndex);
		items.Insert(currentIndex - 1, value);
		return true;
	}

	public static bool DownMove(IList items, int currentIndex)
	{
		if (currentIndex == items.Count - 1)
		{
			return false;
		}
		object value = items[currentIndex];
		items.RemoveAt(currentIndex);
		items.Insert(currentIndex + 1, value);
		return true;
	}

	public static void RemoveAll(IList items)
	{
		items.Clear();
	}

	public static bool RemoveAt(IList items, int index)
	{
		if (index < 0 || index >= items.Count)
		{
			return false;
		}
		items.RemoveAt(index);
		return true;
	}
}
