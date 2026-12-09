using System;

namespace SunEyeVision.CodeBuild;

public class CompositeDisposable : IDisposable
{
	private IDisposable[] disposables;

	public CompositeDisposable(params IDisposable[] disposables)
	{
		if (disposables == null)
		{
			throw new ArgumentNullException("disposables");
		}
		this.disposables = disposables;
	}

	public void Dispose()
	{
		IDisposable[] array = disposables;
		for (int i = 0; i < array.Length; i++)
		{
			array[i]?.Dispose();
		}
	}
}
