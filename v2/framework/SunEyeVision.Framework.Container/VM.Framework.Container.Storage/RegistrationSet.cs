using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Registration;
using SunEyeVision.Framework.Container.Utility;

namespace SunEyeVision.Framework.Container.Storage;

[DebuggerDisplay("IEnumerable<IContainerRegistration> ({Count}) ")]
[DebuggerTypeProxy(typeof(RegistrationSetDebugProxy))]
public class RegistrationSet : IEnumerable<IContainerRegistration>, IEnumerable
{
	[DebuggerDisplay("RegisteredType={RegisteredType?.Name},    Name={Name},    MappedTo={RegisteredType == MappedToType ? string.Empty : MappedToType?.Name ?? string.Empty},    {LifetimeManager?.GetType()?.Name}")]
	[DebuggerTypeProxy(typeof(EntryDebugProxy))]
	public struct Entry : IContainerRegistration
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal int Next;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal int HashCode;

		internal InternalRegistration Registration;

		public Type RegisteredType { get; internal set; }

		public string Name { get; internal set; }

		public Type MappedToType
		{
			get
			{
				if (!(Registration is ContainerRegistration containerRegistration))
				{
					return null;
				}
				return containerRegistration.Type;
			}
		}

		public LifetimeManager LifetimeManager
		{
			get
			{
				if (!(Registration is ContainerRegistration containerRegistration))
				{
					return null;
				}
				return containerRegistration.LifetimeManager;
			}
		}
	}

	private class EntryDebugProxy
	{
		private readonly Entry _entry;

		public Type RegisteredType => _entry.RegisteredType;

		public string Name => _entry.Name;

		public Type MappedToType => _entry.MappedToType;

		public LifetimeManager LifetimeManager => _entry.LifetimeManager;

		public EntryDebugProxy(Entry entry)
		{
			_entry = entry;
		}
	}

	private class RegistrationSetDebugProxy
	{
		public IContainerRegistration[] Registrations { get; }

		public RegistrationSetDebugProxy(RegistrationSet set)
		{
			Registrations = set._entries.Cast<IContainerRegistration>().Take(set.Count).ToArray();
		}
	}

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private const int InitialCapacity = 71;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int[] _buckets;

	private Entry[] _entries;

	public ref Entry this[int index] => ref _entries[index];

	public int Count { get; private set; }

	public RegistrationSet()
	{
		_buckets = new int[71];
		_entries = new Entry[71];
	}

	public void Add(Type type, string name, InternalRegistration registration)
	{
		int num = (0x25 ^ (name?.GetHashCode() ?? 17)) & 0x7FFFFFFF;
		int num2 = num % _buckets.Length;
		int num3 = 0;
		int num4 = _buckets[num2];
		while (--num4 >= 0)
		{
			ref Entry reference = ref _entries[num4];
			if (reference.HashCode == num && reference.Name == name)
			{
				reference.RegisteredType = type;
				reference.Name = name;
				reference.Registration = registration;
				return;
			}
			num3++;
			num4 = _entries[num4].Next;
		}
		if (Count == _entries.Length || 6 < num3)
		{
			IncreaseCapacity();
			num2 = num % _buckets.Length;
		}
		ref Entry reference2 = ref _entries[Count++];
		reference2.HashCode = num;
		reference2.RegisteredType = type;
		reference2.Name = name;
		reference2.Registration = registration;
		reference2.Next = _buckets[num2];
		_buckets[num2] = Count;
	}

	private void IncreaseCapacity()
	{
		int num = HashHelpers.ExpandPrime(Count * 2);
		Entry[] array = new Entry[num];
		Array.Copy(_entries, array, Count);
		int[] array2 = new int[num];
		for (int i = 0; i < Count; i++)
		{
			int num2 = array[i].HashCode % num;
			array[i].Next = array2[num2];
			array2[num2] = i + 1;
		}
		_entries = array;
		_buckets = array2;
	}

	public IEnumerator<IContainerRegistration> GetEnumerator()
	{
		for (int i = 0; i < Count; i++)
		{
			yield return _entries[i];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
