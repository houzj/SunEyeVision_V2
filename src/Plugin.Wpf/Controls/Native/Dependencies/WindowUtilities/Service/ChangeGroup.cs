using System;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public abstract class ChangeGroup : IDisposable
{
	private string title;

	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
		}
	}

	public abstract void Commit();

	public abstract void Abort();

	protected abstract void Dispose();

	void IDisposable.Dispose()
	{
		Dispose();
	}
}
