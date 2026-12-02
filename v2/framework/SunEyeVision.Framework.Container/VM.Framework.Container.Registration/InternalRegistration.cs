using System;
using System.Diagnostics;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Storage;
using SunEyeVision.Framework.Container.Strategies;

namespace SunEyeVision.Framework.Container.Registration;

[DebuggerDisplay("InternalRegistration")]
public class InternalRegistration : LinkedNode<Type, object>, IPolicySet
{
	public virtual BuilderStrategy[] BuildChain { get; set; }

	public InjectionMember[] InjectionMembers { get; set; }

	public bool BuildRequired { get; set; }

	public SunEyeVision.Framework.Container.Policy.Converter<Type, Type> Map { get; set; }

	public InternalRegistration()
	{
	}

	public InternalRegistration(Type policyInterface, object policy)
	{
		Key = policyInterface;
		Value = policy;
	}

	public virtual object Get(Type policyInterface)
	{
		for (LinkedNode<Type, object> linkedNode = this; linkedNode != null; linkedNode = linkedNode.Next)
		{
			if (linkedNode.Key == policyInterface)
			{
				return linkedNode.Value;
			}
		}
		return null;
	}

	public virtual void Set(Type policyInterface, object policy)
	{
		if (Value == null && null == Key)
		{
			Key = policyInterface;
			Value = policy;
			return;
		}
		for (LinkedNode<Type, object> linkedNode = this; linkedNode != null; linkedNode = linkedNode.Next)
		{
			if (linkedNode.Key == policyInterface)
			{
				linkedNode.Value = policy;
				return;
			}
		}
		Next = new LinkedNode<Type, object>
		{
			Key = policyInterface,
			Value = policy,
			Next = Next
		};
	}

	public virtual void Clear(Type policyInterface)
	{
		LinkedNode<Type, object> linkedNode = null;
		for (LinkedNode<Type, object> linkedNode2 = this; linkedNode2 != null; linkedNode2 = linkedNode2.Next)
		{
			if (linkedNode2.Key == policyInterface)
			{
				if (linkedNode == null)
				{
					Key = linkedNode2.Next?.Key;
					Value = linkedNode2.Next?.Value;
					Next = linkedNode2.Next?.Next;
				}
				else
				{
					linkedNode.Key = linkedNode2.Next?.Key;
					linkedNode.Value = linkedNode2.Next?.Value;
					linkedNode.Next = linkedNode2.Next?.Next;
				}
			}
			linkedNode = linkedNode2;
		}
	}
}
