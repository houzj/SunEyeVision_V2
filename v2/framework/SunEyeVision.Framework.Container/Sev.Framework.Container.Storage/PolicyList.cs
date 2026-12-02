using System;
using System.Collections.Generic;
using SunEyeVision.Framework.Container.Policy;

namespace SunEyeVision.Framework.Container.Storage;

public class PolicyList : IPolicyList
{
	private struct PolicyKey(Type type, string name, Type policyType)
	{
		private readonly int _hash = (policyType?.GetHashCode() ?? 0) * 37 + (((object)"ALL" != name) ? ((type?.GetHashCode() ?? 37) ^ (name?.GetHashCode() ?? 17)) : (type?.GetHashCode() ?? 0));

		private readonly Type _type = type;

		private readonly string _name = ((!string.IsNullOrEmpty(name)) ? name : null);

		private readonly Type _policy = policyType;

		public override bool Equals(object obj)
		{
			if (obj is PolicyKey policyKey)
			{
				return this == policyKey;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return _hash;
		}

		public static bool operator ==(PolicyKey left, PolicyKey right)
		{
			if (left._policy == right._policy && left._type == right._type)
			{
				return object.Equals(left._name, right._name);
			}
			return false;
		}

		public static bool operator !=(PolicyKey left, PolicyKey right)
		{
			return !(left == right);
		}
	}

	private class PolicyKeyEqualityComparer : IEqualityComparer<PolicyKey>
	{
		public static readonly PolicyKeyEqualityComparer Default = new PolicyKeyEqualityComparer();

		public bool Equals(PolicyKey x, PolicyKey y)
		{
			return x == y;
		}

		public int GetHashCode(PolicyKey obj)
		{
			return obj.GetHashCode();
		}
	}

	private readonly object _sync = new object();

	private readonly IPolicyList _innerPolicyList;

	private IDictionary<PolicyKey, object> _policies;

	public int Count => _policies?.Count ?? 0;

	public PolicyList()
		: this(null)
	{
	}

	public PolicyList(IPolicyList innerPolicyList)
	{
		_innerPolicyList = innerPolicyList;
	}

	public void Clear(Type type, string name, Type policyInterface)
	{
		_policies?.Remove(new PolicyKey(type, name, policyInterface));
	}

	public void ClearDefault(Type policyInterface)
	{
		Clear(null, null, policyInterface);
	}

	public object Get(Type type, string name, Type policyInterface)
	{
		object value = null;
		IDictionary<PolicyKey, object> policies = _policies;
		if (policies != null && policies.TryGetValue(new PolicyKey(type, name, policyInterface), out value))
		{
			return value;
		}
		return _innerPolicyList?.Get(type, name, policyInterface);
	}

	public object Get(Type type, Type policyInterface)
	{
		object value = null;
		IDictionary<PolicyKey, object> policies = _policies;
		if (policies != null && policies.TryGetValue(new PolicyKey(type, "ALL", policyInterface), out value))
		{
			return value;
		}
		return _innerPolicyList?.Get(type, "ALL", policyInterface);
	}

	public void Set(Type type, Type policyInterface, object policy)
	{
		if (_policies == null)
		{
			_policies = new Dictionary<PolicyKey, object>(PolicyKeyEqualityComparer.Default);
		}
		_policies[new PolicyKey(type, "ALL", policyInterface)] = policy;
	}

	public void Set(Type type, string name, Type policyInterface, object policy)
	{
		if (_policies == null)
		{
			_policies = new Dictionary<PolicyKey, object>(PolicyKeyEqualityComparer.Default);
		}
		_policies[new PolicyKey(type, name, policyInterface)] = policy;
	}
}
