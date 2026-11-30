using System;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.Media.Imaging;

public sealed class ShellIcon : IDisposable
{
	private bool disposed;

	internal IntPtr Handle { get; private set; }

	internal ShellIcon(IntPtr hIcon)
	{
		Handle = hIcon;
	}

	~ShellIcon()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			Win32Api.DestroyIcon(Handle);
			Handle = IntPtr.Zero;
			disposed = true;
		}
	}
}
