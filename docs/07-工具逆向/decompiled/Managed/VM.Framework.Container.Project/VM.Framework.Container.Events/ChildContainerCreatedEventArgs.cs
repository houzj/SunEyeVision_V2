using System;
using VM.Framework.Container.Extension;

namespace VM.Framework.Container.Events;

public class ChildContainerCreatedEventArgs : EventArgs
{
	public IUnityContainer ChildContainer => ChildContext.Container;

	public ExtensionContext ChildContext { get; }

	public ChildContainerCreatedEventArgs(ExtensionContext childContext)
	{
		ChildContext = childContext;
	}
}
