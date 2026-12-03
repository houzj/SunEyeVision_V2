using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Utility;

namespace SunEyeVision.Framework.Container.Storage;

[SecuritySafeCritical]
[DebuggerDisplay("HashRegistry ({Count}) ")]
internal class HashRegistry : IRegistry<string, IPolicySet>
{
	[DebuggerDisplay("Key='{Key}'   Value='{Value}'   Hash='{HashCode}'")]
	public struct Entry
	{
		public int HashCode;

		public int Next;

		public string Key;

		public IPolicySet Value;
	}

	private const float LoadFactor = 0.72f;

	public readonly int[] Buckets;

	public readonly Entry[] Entries;

	public int Count;

	public IPolicySet this[string key]
	{
		get
		{
			IPolicySet result = null;
			int num = ((key != null) ? (key.GetHashCode() & 0x7FFFFFFF) : 0);
			for (int num2 = Buckets[num % Buckets.Length]; num2 >= 0; num2 = Entries[num2].Next)
			{
				ref Entry reference = ref Entries[num2];
				if (reference.HashCode == num && object.Equals(reference.Key, key))
				{
					return reference.Value;
				}
				if ((object)reference.Key == "ALL")
				{
					result = reference.Value;
				}
			}
			return result;
		}
		set
		{
			int num = ((key != null) ? (key.GetHashCode() & 0x7FFFFFFF) : 0);
			int num2 = num % Buckets.Length;
			for (int num3 = Buckets[num2]; num3 >= 0; num3 = Entries[num3].Next)
			{
				if (Entries[num3].HashCode == num && object.Equals(Entries[num3].Key, key))
				{
					Entries[num3].Value = value;
					return;
				}
			}
			Entries[Count].HashCode = num;
			Entries[Count].Next = Buckets[num2];
			Entries[Count].Key = key;
			Entries[Count].Value = value;
			Buckets[num2] = Count;
			Count++;
		}
	}

	public bool RequireToGrow
	{
		get
		{
			if (Entries.Length - Count < 100)
			{
				return (float)Count / (float)Entries.Length > 0.72f;
			}
			return false;
		}
	}

	public IEnumerable<string> Keys
	{
		get
		{
			for (int i = 0; i < Count; i++)
			{
				yield return Entries[i].Key;
			}
		}
	}

	public IEnumerable<IPolicySet> Values
	{
		get
		{
			for (int i = 0; i < Count; i++)
			{
				yield return Entries[i].Value;
			}
		}
	}

	public unsafe HashRegistry(int capacity)
	{
		int prime = HashHelpers.GetPrime(capacity);
		Buckets = new int[prime];
		Entries = new Entry[prime];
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

	public HashRegistry(int capacity, LinkedNode<string, IPolicySet> head)
		: this(capacity)
	{
		for (LinkedNode<string, IPolicySet> linkedNode = head; linkedNode != null; linkedNode = linkedNode.Next)
		{
			this[linkedNode.Key] = linkedNode.Value;
		}
	}

	public HashRegistry(HashRegistry dictionary)
		: this(HashHelpers.GetPrime(dictionary.Entries.Length * 2))
	{
		Array.Copy(dictionary.Entries, 0, Entries, 0, dictionary.Count);
		for (int i = 0; i < dictionary.Count; i++)
		{
			int hashCode = Entries[i].HashCode;
			if (hashCode >= 0)
			{
				int num = hashCode % Buckets.Length;
				Entries[i].Next = Buckets[num];
				Buckets[num] = i;
			}
		}
		Count = dictionary.Count;
		dictionary.Count = 0;
	}

	public IPolicySet GetOrAdd(string key, Func<IPolicySet> factory)
	{
		int num = (key?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num2 = num % Buckets.Length;
		for (int num3 = Buckets[num2]; num3 >= 0; num3 = Entries[num3].Next)
		{
			ref Entry reference = ref Entries[num3];
			if (reference.HashCode == num && object.Equals(reference.Key, key))
			{
				return reference.Value;
			}
		}
		IPolicySet policySet = factory();
		ref Entry reference2 = ref Entries[Count];
		reference2.HashCode = num;
		reference2.Next = Buckets[num2];
		reference2.Key = key;
		reference2.Value = policySet;
		Buckets[num2] = Count++;
		return policySet;
	}

	public IPolicySet SetOrReplace(string key, IPolicySet value)
	{
		int num = (key?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num2 = num % Buckets.Length;
		for (int num3 = Buckets[num2]; num3 >= 0; num3 = Entries[num3].Next)
		{
			ref Entry reference = ref Entries[num3];
			if (reference.HashCode == num && object.Equals(reference.Key, key))
			{
				IPolicySet value2 = reference.Value;
				reference.Value = value;
				return value2;
			}
		}
		ref Entry reference2 = ref Entries[Count];
		reference2.HashCode = num;
		reference2.Next = Buckets[num2];
		reference2.Key = key;
		reference2.Value = value;
		Buckets[num2] = Count++;
		return null;
	}
}
