using System;

namespace SunEyeVision.Framework.Container.Extension;

public abstract class UnityContainerExtension : IUnityContainerExtensionConfigurator
{
	private IUnityContainer _container;

	private ExtensionContext _context;

	public IUnityContainer Container => _container;

	protected ExtensionContext Context => _context;

	public void InitializeExtension(ExtensionContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		_container = context.Container;
		_context = context;
		Initialize();
	}

	protected abstract void Initialize();

	public virtual void Remove()
	{
	}
}
