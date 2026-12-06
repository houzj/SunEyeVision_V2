using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ICSharpCode.WpfDesign.PropertyGrid;

/// <summary>
/// Extends ObservableCollection{T} with an AddSorted method to insert items in a sorted collection.
/// </summary>
public class SortedObservableCollection<T, TKey> : ObservableCollection<T>
{
	private Func<T, TKey> keySelector;

	private IComparer<TKey> comparer;

	/// <summary>
	/// Creates a new SortedObservableCollection instance.
	/// </summary>
	/// <param name="keySelector">The function to select the sorting key.</param>
	public SortedObservableCollection(Func<T, TKey> keySelector)
	{
		this.keySelector = keySelector;
		comparer = Comparer<TKey>.Default;
	}

	/// <summary>
	/// Adds an item to a sorted collection.
	/// </summary>
	public void AddSorted(T item)
	{
		int num = 0;
		int num2 = Count - 1;
		while (num <= num2)
		{
			int num3 = (num + num2) / 2;
			int num4 = comparer.Compare(keySelector(item), keySelector(base[num3]));
			if (num4 == 0)
			{
				num = num3;
				break;
			}
			if (num4 > 0)
			{
				num = num3 + 1;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		Insert(num, item);
	}
}
