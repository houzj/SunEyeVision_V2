using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Utility;

namespace SunEyeVision.Framework.Container.Storage;

[SecuritySafeCritical]
[DebuggerDisplay("Registrations ({Count}) ")]
internal class Registrations : IRegistry<Type, IRegistry<string, IPolicySet>>
{
	[DebuggerDisplay("Type='{Key}'   Registrations='{Value}'   Hash='{HashCode}'")]
	public struct Entry
	{
		public int HashCode;

		public int Next;

		public Type Key;

		public IRegistry<string, IPolicySet> Value;
	}

	private const float LoadFactor = 0.72f;

	public readonly int[] Buckets;

	public readonly Entry[] Entries;

	public int Count;

	public IRegistry<string, IPolicySet> this[Type key]
	{
		get
		{
			int num = ((!(null == key)) ? (key.GetHashCode() & 0x7FFFFFFF) : 0);
			for (int num2 = Buckets[num % Buckets.Length]; num2 >= 0; num2 = Entries[num2].Next)
			{
				if (Entries[num2].HashCode == num && object.Equals(Entries[num2].Key, key))
				{
					return Entries[num2].Value;
				}
			}
			return null;
		}
		set
		{
			int num = ((!(null == key)) ? (key.GetHashCode() & 0x7FFFFFFF) : 0);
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

	public IEnumerable<Type> Keys
	{
		get
		{
			for (int i = 0; i < Count; i++)
			{
				yield return Entries[i].Key;
			}
		}
	}

	public IEnumerable<IRegistry<string, IPolicySet>> Values
	{
		get
		{
			for (int i = 0; i < Count; i++)
			{
				yield return Entries[i].Value;
			}
		}
	}

	public unsafe Registrations(int capacity)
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

	public Registrations(int capacity, LinkedNode<Type, IRegistry<string, IPolicySet>> head)
		: this(capacity)
	{
		for (LinkedNode<Type, IRegistry<string, IPolicySet>> linkedNode = head; linkedNode != null; linkedNode = linkedNode.Next)
		{
			this[linkedNode.Key] = linkedNode.Value;
		}
	}

	public Registrations(Registrations dictionary)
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

	public IRegistry<string, IPolicySet> GetOrAdd(Type key, Func<IRegistry<string, IPolicySet>> factory)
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
		IRegistry<string, IPolicySet> registry = factory();
		ref Entry reference2 = ref Entries[Count];
		reference2.HashCode = num;
		reference2.Next = Buckets[num2];
		reference2.Key = key;
		reference2.Value = registry;
		Buckets[num2] = Count++;
		return registry;
	}

	public IRegistry<string, IPolicySet> SetOrReplace(Type key, IRegistry<string, IPolicySet> value)
	{
		int num = (key?.GetHashCode() ?? 0) & 0x7FFFFFFF;
		int num2 = num % Buckets.Length;
		for (int num3 = Buckets[num2]; num3 >= 0; num3 = Entries[num3].Next)
		{
			ref Entry reference = ref Entries[num3];
			if (reference.HashCode == num && object.Equals(reference.Key, key))
			{
				IRegistry<string, IPolicySet> value2 = reference.Value;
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
