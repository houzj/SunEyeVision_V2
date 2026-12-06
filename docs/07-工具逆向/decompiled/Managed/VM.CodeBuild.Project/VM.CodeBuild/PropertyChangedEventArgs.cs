using System;

namespace VM.CodeBuild;

public class PropertyChangedEventArgs<T> : EventArgs
{
	private readonly T oldValue;

	private readonly T newValue;

	public PropertyChangedEventArgs(T oldValue, T newValue)
	{
		this.oldValue = oldValue;
		this.newValue = newValue;
	}
}
