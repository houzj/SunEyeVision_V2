using System;
using System.Collections.Generic;
using System.Diagnostics;
using SunEyeVision.Framework.Container.Policy;

namespace SunEyeVision.Framework.Container.Storage;

[DebuggerDisplay("LinkedRegistry ({_count}) ")]
internal class LinkedRegistry : LinkedNode<string, IPolicySet>, IRegistry<string, IPolicySet>
{
	private int _count;

	public const int ListToHashCutoverPoint = 8;

	public IPolicySet this[string key]
	{
		get
		{
			IPolicySet result = null;
			for (LinkedNode<string, IPolicySet> linkedNode = this; linkedNode != null; linkedNode = linkedNode.Next)
			{
				if (object.Equals(linkedNode.Key, key))
				{
					return linkedNode.Value;
				}
				if ((object)linkedNode.Key == "ALL")
				{
					result = linkedNode.Value;
				}
			}
			return result;
		}
		set
		{
			LinkedNode<string, IPolicySet> linkedNode = null;
			for (LinkedNode<string, IPolicySet> linkedNode2 = this; linkedNode2 != null; linkedNode2 = linkedNode2.Next)
			{
				if (object.Equals(linkedNode2.Key, key))
				{
					linkedNode2.Value = value;
					return;
				}
				linkedNode = linkedNode2;
			}
			linkedNode.Next = new LinkedNode<string, IPolicySet>
			{
				Key = key,
				Value = value
			};
			_count++;
		}
	}

	public bool RequireToGrow => 8 < _count;

	public IEnumerable<string> Keys
	{
		get
		{
			for (LinkedNode<string, IPolicySet> node = this; node != null; node = node.Next)
			{
				yield return node.Key;
			}
		}
	}

	public IEnumerable<IPolicySet> Values
	{
		get
		{
			for (LinkedNode<string, IPolicySet> node = this; node != null; node = node.Next)
			{
				yield return node.Value;
			}
		}
	}

	public LinkedRegistry(string key, IPolicySet value)
	{
		_count = 1;
		Key = key;
		Value = value;
	}

	public LinkedRegistry(HashRegistry registry)
	{
		throw new NotImplementedException();
	}

	public void Append(string name, IPolicySet value)
	{
		LinkedNode<string, IPolicySet> linkedNode = null;
		for (LinkedNode<string, IPolicySet> linkedNode2 = this; linkedNode2 != null; linkedNode2 = linkedNode2.Next)
		{
			if (name == linkedNode2.Key)
			{
				linkedNode2.Key = Guid.NewGuid().ToString();
			}
			linkedNode = linkedNode2;
		}
		linkedNode.Next = new LinkedNode<string, IPolicySet>
		{
			Key = name,
			Value = value
		};
		_count++;
	}

	public IPolicySet GetOrAdd(string name, Func<IPolicySet> factory)
	{
		LinkedNode<string, IPolicySet> linkedNode = null;
		for (LinkedNode<string, IPolicySet> linkedNode2 = this; linkedNode2 != null; linkedNode2 = linkedNode2.Next)
		{
			if (object.Equals(linkedNode2.Key, name))
			{
				if (linkedNode2.Value == null)
				{
					linkedNode2.Value = factory();
				}
				return linkedNode2.Value;
			}
			linkedNode = linkedNode2;
		}
		linkedNode.Next = new LinkedNode<string, IPolicySet>
		{
			Key = name,
			Value = factory()
		};
		_count++;
		return linkedNode.Next.Value;
	}

	public IPolicySet SetOrReplace(string name, IPolicySet value)
	{
		LinkedNode<string, IPolicySet> linkedNode = null;
		for (LinkedNode<string, IPolicySet> linkedNode2 = this; linkedNode2 != null; linkedNode2 = linkedNode2.Next)
		{
			if (object.Equals(linkedNode2.Key, name))
			{
				IPolicySet value2 = linkedNode2.Value;
				linkedNode2.Value = value;
				return value2;
			}
			linkedNode = linkedNode2;
		}
		linkedNode.Next = new LinkedNode<string, IPolicySet>
		{
			Key = name,
			Value = value
		};
		_count++;
		return null;
	}
}
