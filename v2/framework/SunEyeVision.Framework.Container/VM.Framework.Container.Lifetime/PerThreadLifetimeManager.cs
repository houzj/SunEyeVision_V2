using System;
using System.Collections.Generic;

namespace SunEyeVision.Framework.Container.Lifetime;

public class PerThreadLifetimeManager : LifetimeManager, IFactoryLifetimeManager, ITypeLifetimeManager
{
	[ThreadStatic]
	private static Dictionary<Guid, object> _values;

	private readonly Guid _key = Guid.NewGuid();

	public override object GetValue(ILifetimeContainer container = null)
	{
		if (_values == null)
		{
			return LifetimeManager.NoValue;
		}
		if (!_values.TryGetValue(_key, out var value))
		{
			return LifetimeManager.NoValue;
		}
		return value;
	}

	public override void SetValue(object newValue, ILifetimeContainer container = null)
	{
		if (_values == null)
		{
			_values = new Dictionary<Guid, object>();
		}
		_values[_key] = newValue;
	}

	protected override LifetimeManager OnCreateLifetimeManager()
	{
		return new PerThreadLifetimeManager();
	}

	public override string ToString()
	{
		return "Lifetime:PerThread";
	}
}
