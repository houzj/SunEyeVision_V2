using System;
using System.IO;
using System.Runtime.InteropServices;
using Apps.Localization;
using Microsoft.Win32;
using VM.Controls;

namespace HikExternalCall.ImageProcess;

public class ImageProcessManager
{
	private delegate int OpenCV_GetImage(string filePath, ref MVIMAGE image);

	private delegate int OpenCV_ReleaseImage(ref MVIMAGE image);

	public IntPtr m_ImageHandle = IntPtr.Zero;

	public const uint IMGPROC_OK = 0u;

	public const uint IMGPROC_E_HANDLE = 2147483648u;

	public const uint IMGPROC_E_SUPPORT = 2147483649u;

	public const uint IMGPROC_E_BUFOVER = 2147483650u;

	public const uint IMGPROC_E_CALLORDER = 2147483651u;

	public const uint IMGPROC_E_PARAMETER = 2147483652u;

	public const uint IMGPROC_E_RESOURCE = 2147483654u;

	public const uint IMGPROC_E_NETER = 2147483655u;

	public const uint IMGPROC_E_NODATA = 2147483656u;

	public const uint IMGPROC_E_PRECONDITION = 2147483657u;

	public const uint IMGPROC_E_UNKNOW = 2147483903u;

	private static object syncObj = new object();

	private static ImageProcessManager instance = null;

	public const int IMAGE_LEN_MAX = 524288;

	private static OpenCV_GetImage opencv_GetImage = null;

	private static OpenCV_ReleaseImage opencv_ReleaseImage = null;

	private ImageProcessManager()
	{
	}

	public static ImageProcessManager GetInstance()
	{
		lock (syncObj)
		{
			if (instance == null)
			{
				instance = new ImageProcessManager();
			}
		}
		return instance;
	}

	[DllImport("myLibs/ImgProcLib.dll")]
	private static extern int Opencv_GetGrayImage(string filePath, ref MVIMAGE image);

	[DllImport("myLibs/ImgProcLib.dll")]
	private static extern int Opencv_GetRgbImage(string filePath, ref MVIMAGE image);

	[DllImport("myLibs/ImgProcLib.dll")]
	private static extern int Opencv_ReleaseImage(ref MVIMAGE image);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "LoadLibraryA")]
	private static extern IntPtr LoadLibrary(string lpLibFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	private static extern int FreeLibrary(IntPtr hLibModule);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

	protected static bool GetEntryPoint(IntPtr libPtr, string method, Type type)
	{
		if (!libPtr.Equals(IntPtr.Zero))
		{
			IntPtr procAddress = GetProcAddress(libPtr, method);
			if (!procAddress.Equals(IntPtr.Zero))
			{
				if (type == typeof(OpenCV_GetImage))
				{
					opencv_GetImage = (OpenCV_GetImage)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(OpenCV_GetImage));
				}
				else if (type == typeof(OpenCV_ReleaseImage))
				{
					opencv_ReleaseImage = (OpenCV_ReleaseImage)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(OpenCV_ReleaseImage));
				}
				return true;
			}
		}
		return false;
	}

	public static void GetMono8ImageData(string path, ref int Width, ref int Height, ref byte[] ImageBuffer)
	{
		MVIMAGE image = default;
		if (File.Exists("myLibs/ImgProcLib.dll"))
		{
			if (Opencv_GetGrayImage(path, ref image) == 0)
			{
				Width = (int)image.nWidth;
				Height = (int)image.nHeight;
				byte[] array = new byte[image.nSize];
				if (array != null)
				{
					Marshal.Copy(image.pData, array, 0, array.Length);
					ImageBuffer = array;
				}
				Opencv_ReleaseImage(ref image);
			}
			return;
		}
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = LoadLibrary("ImgProcLib.dll");
			GetEntryPoint(intPtr, "Opencv_GetGrayImage", typeof(OpenCV_GetImage));
			if (opencv_GetImage != null && opencv_GetImage(path, ref image) == 0)
			{
				Width = (int)image.nWidth;
				Height = (int)image.nHeight;
				byte[] array = new byte[image.nSize];
				if (array != null)
				{
					Marshal.Copy(image.pData, array, 0, array.Length);
					ImageBuffer = array;
				}
				GetEntryPoint(intPtr, "Opencv_ReleaseImage", typeof(OpenCV_ReleaseImage));
				if (opencv_ReleaseImage != null)
				{
					opencv_ReleaseImage(ref image);
				}
			}
		}
		catch (Exception ex)
		{
			HikMessageBox.Show(ex.Message, MessageIcons.Error);
		}
		finally
		{
			opencv_GetImage = null;
			opencv_ReleaseImage = null;
			FreeLibrary(intPtr);
		}
	}

	public static void GetMono8ImageDataByFileDialog(ref int Width, ref int Height, ref byte[] ImageBuffer, ref string path)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = HikMessageBox.MsgFindResoure("图像文件") + "|*.bmp;*.jpg;*.jpeg;*.tif;*.png;*.BMP;*.JPG;*.JPEG;*.TIF;*.PNG";
		openFileDialog.FilterIndex = 2;
		openFileDialog.RestoreDirectory = false;
		if (path != null && Directory.Exists(path))
		{
			openFileDialog.InitialDirectory = path;
		}
		if (openFileDialog.ShowDialog() == true)
		{
			GetMono8ImageData(openFileDialog.FileName, ref Width, ref Height, ref ImageBuffer);
			if (ImageBuffer == null)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("Lang_ImagePathError"), MessageIcons.Error);
			}
			path = openFileDialog.FileName;
		}
	}

	public static string[] GetMono8ImagePathByFileDialog(ref string path)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = HikMessageBox.MsgFindResoure("图像文件") + "|*.bmp;*.jpg;*.jpeg;*.tif;*.png;*.BMP;*.JPG;*.JPEG;*.TIF;*.PNG";
		openFileDialog.FilterIndex = 2;
		openFileDialog.RestoreDirectory = false;
		openFileDialog.Multiselect = true;
		if (path != null)
		{
			openFileDialog.InitialDirectory = path;
		}
		if (openFileDialog.ShowDialog() == true)
		{
			path = openFileDialog.FileNames[0];
			return openFileDialog.FileNames;
		}
		return null;
	}

	public static void GetRgbC3ImageData(string path, ref int Width, ref int Height, ref int Size, ref byte[] ImageBuffer, ref int PixelFormat)
	{
		MVIMAGE image = default;
		if (File.Exists("myLibs/ImgProcLib.dll"))
		{
			if (Opencv_GetRgbImage(path, ref image) == 0)
			{
				Width = (int)image.nWidth;
				Height = (int)image.nHeight;
				PixelFormat = (int)image.nPixelFormat;
				Size = (int)image.nSize;
				byte[] array = new byte[image.nSize];
				if (array != null)
				{
					Marshal.Copy(image.pData, array, 0, array.Length);
					ImageBuffer = array;
				}
				Opencv_ReleaseImage(ref image);
			}
			return;
		}
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = LoadLibrary("ImgProcLib.dll");
			GetEntryPoint(intPtr, "Opencv_GetRgbImage", typeof(OpenCV_GetImage));
			if (opencv_GetImage != null && opencv_GetImage(path, ref image) == 0)
			{
				Width = (int)image.nWidth;
				Height = (int)image.nHeight;
				PixelFormat = (int)image.nPixelFormat;
				Size = (int)image.nSize;
				byte[] array = new byte[image.nSize];
				if (array != null)
				{
					Marshal.Copy(image.pData, array, 0, array.Length);
					ImageBuffer = array;
				}
				GetEntryPoint(intPtr, "Opencv_ReleaseImage", typeof(OpenCV_ReleaseImage));
				if (opencv_ReleaseImage != null)
				{
					opencv_ReleaseImage(ref image);
				}
			}
		}
		catch (Exception ex)
		{
			HikMessageBox.Show(ex.Message, MessageIcons.Error);
		}
		finally
		{
			opencv_GetImage = null;
			opencv_ReleaseImage = null;
			FreeLibrary(intPtr);
		}
	}

	public static void GetRgbC3ImageDataByFileDialog(ref int Width, ref int Height, ref int Size, ref byte[] ImageBuffer, ref int PixelFormat)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = HikMessageBox.MsgFindResoure("图像文件") + "|*.bmp;*.jpg;*.jpeg;*.tif;*.png;*.BMP;*.JPG;*.JPEG;*.TIF;*.PNG";
		openFileDialog.FilterIndex = 2;
		openFileDialog.RestoreDirectory = false;
		if (openFileDialog.ShowDialog() == true)
		{
			GetRgbC3ImageData(openFileDialog.FileName, ref Width, ref Height, ref Size, ref ImageBuffer, ref PixelFormat);
		}
	}

	public static void GetRgbC3ImageDataByFileDialog(ref int Width, ref int Height, ref int Size, ref byte[] ImageBuffer, ref int PixelFormat, ref string path)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = HikMessageBox.MsgFindResoure("图像文件") + "|*.bmp;*.jpg;*.jpeg;*.tif;*.png;*.BMP;*.JPG;*.JPEG;*.TIF;*.PNG";
		openFileDialog.FilterIndex = 2;
		openFileDialog.RestoreDirectory = false;
		if (path != null && Directory.Exists(path))
		{
			openFileDialog.InitialDirectory = path;
		}
		if (openFileDialog.ShowDialog() == true)
		{
			GetRgbC3ImageData(openFileDialog.FileName, ref Width, ref Height, ref Size, ref ImageBuffer, ref PixelFormat);
			if (ImageBuffer == null)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("Lang_ImagePathError"), MessageIcons.Error);
			}
			path = openFileDialog.FileName;
		}
	}
}
