using System;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.HikCostomDialog;
using SunEyeVision.SourceCommon.Shell.Shell.Interop;

namespace SunEyeVision.SourceCommon.Shell.Shell.Media.Imaging.Internal;

internal class ShellItemImageFactory
{
	private readonly IShellItemImageFactory shllItemImageFactoryInterface;

	public ShellItemImageSizeOptions SizeOption { get; set; }

	public ShellItemImageRetrievalOptions RetrievalOption { get; set; }

	public ShellItemImageFormatOptions FormatOption { get; set; }

	public ShellItemImageFactory(IShellItemImageFactory shllItemImageFactoryInterface)
	{
		this.shllItemImageFactoryInterface = shllItemImageFactoryInterface;
		SizeOption = ShellItemImageSizeOptions.ResizeToFit;
		RetrievalOption = ShellItemImageRetrievalOptions.Default;
		FormatOption = ShellItemImageFormatOptions.Default;
	}

	public IntPtr GetImageHandle(double width, double height)
	{
		SIZE size = new SIZE(width, height);
		SIIGBF flags = GetFlags();
		IntPtr phbm = IntPtr.Zero;
		HRESULT image = shllItemImageFactoryInterface.GetImage(size, flags, out phbm);
		if (HRESULT.Failed(image))
		{
			if (image == 2147791360u && FormatOption == ShellItemImageFormatOptions.ThumbnailOnly)
			{
				throw new InvalidOperationException(ErrorMessages.ShellThumbnailDoesNotHaveThumbnail, Marshal.GetExceptionForHR(image));
			}
			if (image == 2147746132u)
			{
				throw new NotSupportedException(ErrorMessages.ShellThumbnailNoHandler, Marshal.GetExceptionForHR(image));
			}
			throw ShellException.FromHRESULT(image);
		}
		return phbm;
	}

	private SIIGBF GetFlags()
	{
		SIIGBF sIIGBF = SIIGBF.SIIGBF_RESIZETOFIT;
		if (SizeOption == ShellItemImageSizeOptions.ResizeToFit)
		{
			sIIGBF |= SIIGBF.SIIGBF_RESIZETOFIT;
		}
		else if (SizeOption == ShellItemImageSizeOptions.BiggerSizeOk)
		{
			sIIGBF |= SIIGBF.SIIGBF_BIGGERSIZEOK;
		}
		if (RetrievalOption == ShellItemImageRetrievalOptions.CacheOnly)
		{
			sIIGBF |= SIIGBF.SIIGBF_INCACHEONLY;
		}
		else if (RetrievalOption == ShellItemImageRetrievalOptions.MemoryOnly)
		{
			sIIGBF |= SIIGBF.SIIGBF_MEMORYONLY;
		}
		if (FormatOption == ShellItemImageFormatOptions.IconOnly)
		{
			sIIGBF |= SIIGBF.SIIGBF_INCACHEONLY;
		}
		else if (FormatOption == ShellItemImageFormatOptions.ThumbnailOnly)
		{
			sIIGBF |= SIIGBF.SIIGBF_THUMBNAILONLY;
		}
		return sIIGBF;
	}
}
