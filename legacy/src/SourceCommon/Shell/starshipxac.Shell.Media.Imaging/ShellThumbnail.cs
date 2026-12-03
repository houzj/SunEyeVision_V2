using System;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.Media.Imaging;

public sealed class ShellThumbnail : IDisposable
{
	private bool disposed;

	internal IntPtr ImageHandle { get; private set; }

	public double OriginalWidth { get; private set; }

	public double OriginalHeight { get; private set; }

	internal int IconIndex { get; private set; }

	internal int OverlayIndex { get; private set; }

	internal ShellThumbnail(ShellItem shellItem, IntPtr imageHandle, double width, double height)
	{
		OriginalWidth = width;
		OriginalHeight = height;
		ImageHandle = imageHandle;
		SHFILEINFO psfi = default;
		ShellNativeMethods.SHGetFileInfo(shellItem.PIDL, 0u, ref psfi, 16712u);
		IconIndex = psfi.iIcon & 0xFFFFFF;
		OverlayIndex = (psfi.iIcon >> 24) & 0xFF;
	}

	~ShellThumbnail()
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
			Win32Api.DeleteObject(ImageHandle);
			ImageHandle = IntPtr.Zero;
			disposed = true;
		}
	}
}
