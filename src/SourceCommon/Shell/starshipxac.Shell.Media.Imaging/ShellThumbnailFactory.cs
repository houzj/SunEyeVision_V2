using System;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;
using SunEyeVision.SourceCommon.Shell.Shell.Media.Imaging.Internal;

namespace SunEyeVision.SourceCommon.Shell.Shell.Media.Imaging;

public class ShellThumbnailFactory
{
	private readonly ShellItem shellItem;

	private readonly ShellItemImageFactory imageFactory;

	public ShellThumbnailFactory(ShellItem shellItem)
	{
		this.shellItem = shellItem;
		imageFactory = new ShellItemImageFactory((IShellItemImageFactory)this.shellItem.ShellItemInterface);
	}

	public ShellThumbnail Create(ThumbnailMode thumbnailMode)
	{
		GetSize(thumbnailMode, out var width, out var height);
		IntPtr imageHandle = imageFactory.GetImageHandle(width, height);
		return Create(shellItem, imageHandle, width, height);
	}

	public ShellThumbnail Create(double width, double height)
	{
		IntPtr imageHandle = imageFactory.GetImageHandle(width, height);
		return Create(shellItem, imageHandle, width, height);
	}

	private static ShellThumbnail Create(ShellItem shellItem, IntPtr imageHandle, double width, double height)
	{
		return new ShellThumbnail(shellItem, imageHandle, width, height);
	}

	public static void GetSize(ThumbnailMode mode, out double width, out double height)
	{
		switch (mode)
		{
		case ThumbnailMode.PicturesView:
			width = 190.0;
			height = 190.0;
			break;
		case ThumbnailMode.VideosView:
			width = 190.0;
			height = 130.0;
			break;
		case ThumbnailMode.MusicView:
			width = 40.0;
			height = 40.0;
			break;
		case ThumbnailMode.DocumentsView:
			width = 40.0;
			height = 40.0;
			break;
		case ThumbnailMode.ListView:
			width = 40.0;
			height = 40.0;
			break;
		case ThumbnailMode.SingleItem:
			width = 256.0;
			height = 256.0;
			break;
		default:
			width = 40.0;
			height = 40.0;
			break;
		}
	}
}
