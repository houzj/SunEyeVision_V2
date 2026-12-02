using System;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Lifetime;

public abstract class LifetimeManager
{
	public class InvalidValue
	{
		public override bool Equals(object obj)
		{
			return this == obj;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}

	public static readonly object NoValue = new InvalidValue();

	internal Delegate PipelineDelegate;

	public virtual bool InUse { get; set; }

	public virtual Func<ILifetimeContainer, object> TryGet { get; protected set; }

	public virtual Func<ILifetimeContainer, object> Get { get; protected set; }

	public virtual Action<object, ILifetimeContainer> Set { get; protected set; }

	public LifetimeManager()
	{
		Set = SetValue;
		Get = GetValue;
		TryGet = TryGetValue;
	}

	public virtual object TryGetValue(ILifetimeContainer container = null)
	{
		return GetValue(container);
	}

	public virtual object GetValue(ILifetimeContainer container = null)
	{
		return NoValue;
	}

	public virtual void SetValue(object newValue, ILifetimeContainer container = null)
	{
	}

	public virtual void RemoveValue(ILifetimeContainer container = null)
	{
	}

	public LifetimeManager CreateLifetimePolicy()
	{
		return OnCreateLifetimeManager();
	}

	protected abstract LifetimeManager OnCreateLifetimeManager();

	internal virtual object Pipeline<TContext>(ref TContext context) where TContext : IResolveContext
	{
		return ((ResolveDelegate<TContext>)PipelineDelegate)(ref context);
	}
}
