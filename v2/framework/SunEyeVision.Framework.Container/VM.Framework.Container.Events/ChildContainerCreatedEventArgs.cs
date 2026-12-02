using System;
using SunEyeVision.Framework.Container.Extension;

namespace SunEyeVision.Framework.Container.Events;

public class ChildContainerCreatedEventArgs : EventArgs
{
	public IUnityContainer ChildContainer => ChildContext.Container;

	public ExtensionContext ChildContext { get; }

	public ChildContainerCreatedEventArgs(ExtensionContext childContext)
	{
		ChildContext = childContext;
	}
}
