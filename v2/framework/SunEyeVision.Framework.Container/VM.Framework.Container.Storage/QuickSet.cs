using System;
using System.Security;

namespace SunEyeVision.Framework.Container.Storage;

[SecuritySafeCritical]
public class QuickSet<TValue>
{
	private struct Entry
	{
		public int HashCode;

		public TValue Value;

		public int Next;
	}

	private int _prime;

	private int[] Buckets;

	private Entry[] Entries;

	public static readonly int[] Primes = new int[64]
	{
		11, 37, 71, 107, 131, 163, 197, 239, 293, 353,
		431, 521, 631, 761, 919, 1103, 1327, 1597, 1931, 2333,
		2801, 3371, 4049, 4861, 5839, 7013, 8419, 10103, 12143, 14591,
		17519, 21023, 25229, 30293, 36353, 43627, 52361, 62851, 75431, 90523,
		108631, 130363, 156437, 187751, 225307, 270371, 324449, 389357, 467237, 560689,
		672827, 807403, 968897, 1162687, 1395263, 1674319, 2009191, 2411033, 2893249, 3471899,
		4166287, 4999559, 5999471, 7199369
	};

	public int Count { get; private set; }

	public unsafe QuickSet()
	{
		int num = Primes[_prime];
		Buckets = new int[num];
		Entries = new Entry[num];
		fixed (int* buckets = Buckets)
		{
			int* ptr = buckets;
			int* ptr2 = buckets + Buckets.Length;
			while (ptr < ptr2)
			{
				*(ptr++) = -1;
			}
		}
	}

	public bool Add(int hashCode, TValue value)
	{
		int num = 0;
		int num2 = (hashCode & 0x7FFFFFFF) % Buckets.Length;
		int num3 = Buckets[num2];
		while (num3 >= 0)
		{
			ref Entry reference = ref Entries[num3];
			if (reference.HashCode != hashCode || !object.Equals(reference.Value, value))
			{
				num++;
				num3 = Entries[num3].Next;
				continue;
			}
			return false;
		}
		if (Count >= Entries.Length || 3 < num)
		{
			Expand();
			num2 = (hashCode & 0x7FFFFFFF) % Buckets.Length;
		}
		ref Entry reference2 = ref Entries[Count];
		reference2.HashCode = hashCode;
		reference2.Value = value;
		reference2.Next = Buckets[num2];
		Buckets[num2] = Count++;
		return true;
	}

	private unsafe void Expand()
	{
		Entry[] entries = Entries;
		_prime++;
		int num = Primes[_prime];
		Buckets = new int[num];
		Entries = new Entry[num];
		fixed (int* buckets = Buckets)
		{
			int* ptr = buckets;
			int* ptr2 = buckets + Buckets.Length;
			while (ptr < ptr2)
			{
				*(ptr++) = -1;
			}
		}
		Array.Copy(entries, 0, Entries, 0, Count);
		for (int i = 0; i < Count; i++)
		{
			int num2 = (Entries[i].HashCode & 0x7FFFFFFF) % Buckets.Length;
			Entries[i].Next = Buckets[num2];
			Buckets[num2] = i;
		}
	}
}
