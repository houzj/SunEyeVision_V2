using System;
using System.IO;
using System.Runtime.InteropServices;
using SunEyeVision.Localization;
using SunEyeVision.Controls;
using SunEyeVision.PcUi.ImageView;

namespace IMVSColorRecognitionModuControl;

/// <summary>
/// 原厂 HikExternalCall.ImageProcess.ImageProcessManager.GetRgbC3ImageData 逐行照搬的兼容垫层。
/// 本仓controls/SunEyeVision.PcUi/SevPcUI.ImageView/ImageProcessManager.cs 只迁了 Mono8 读取链路，
/// ColorDstgshPanel/LabelMask 闭包调用的 RGB 三通道读取（原厂 ImageProcessManager.cs:198-253）缺失；
/// 为不越界改 PcUi 工程，按原厂方法体在此补齐（改名表 HikMessageBox→SevMessageBox、程序集基准目录解析 dll）。
/// </summary>
public static class ImageProcessManagerCompat
{
	private delegate int OpenCVGetImage(string filePath, ref MVIMAGE image);

	private delegate int OpenCVReleaseImage(ref MVIMAGE image);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "LoadLibraryA")]
	private static extern IntPtr LoadLibrary(string lpLibFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	private static extern int FreeLibrary(IntPtr hLibModule);

	private static string LibPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "myLibs", "ImgProcLib.dll");

	public static void GetRgbC3ImageData(string path, ref int width, ref int height, ref int size, ref byte[] imageBuffer, ref int pixelFormat)
	{
		string libPath = LibPath;
		if (!File.Exists(libPath))
		{
			return;
		}
		IntPtr module = IntPtr.Zero;
		MVIMAGE image = default;
		try
		{
			module = LoadLibrary(libPath);
			if (module == IntPtr.Zero)
			{
				return;
			}
			IntPtr getRgb = GetProcAddress(module, "Opencv_GetRgbImage");
			IntPtr release = GetProcAddress(module, "Opencv_ReleaseImage");
			if (getRgb == IntPtr.Zero)
			{
				return;
			}
			OpenCVGetImage getImage = (OpenCVGetImage)Marshal.GetDelegateForFunctionPointer(getRgb, typeof(OpenCVGetImage));
			if (getImage(path, ref image) != 0)
			{
				return;
			}
			width = (int)image.nWidth;
			height = (int)image.nHeight;
			pixelFormat = (int)image.nPixelFormat;
			size = (int)image.nSize;
			byte[] buffer = new byte[image.nSize];
			Marshal.Copy(image.pData, buffer, 0, buffer.Length);
			imageBuffer = buffer;
			if (release != IntPtr.Zero)
			{
				OpenCVReleaseImage releaseImage = (OpenCVReleaseImage)Marshal.GetDelegateForFunctionPointer(release, typeof(OpenCVReleaseImage));
				releaseImage(ref image);
			}
		}
		catch (Exception ex)
		{
			SevMessageBox.Show(ex.Message, MessageIcons.Error);
		}
		finally
		{
			if (module != IntPtr.Zero)
			{
				FreeLibrary(module);
			}
		}
	}
}
