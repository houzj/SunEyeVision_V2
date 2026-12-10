using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using SunEyeVision.Controls;
using SunEyeVision.Localization;

namespace SunEyeVision.PcUi.ImageView;

/// <summary>
/// 图像文件读取（原厂 HikExternalCall.ImageProcess.ImageProcessManager 的图像加载部分，逐行迁移；
/// 仅保留本仓库调用到的「按文件对话框取 Mono8 图」链路，未调用的通道不搬）。
/// 底层为原件 myLibs/ImgProcLib.dll：导出 Opencv_GetGrayImage / Opencv_ReleaseImage。
/// .NET 平台差异：原件用相对路径 "myLibs/ImgProcLib.dll" 依赖工作目录，迁移后按程序集基准目录解析，
/// 并用 LoadLibrary + GetProcAddress 取入口，避免相对路径随 CWD 漂移。
/// </summary>
public static class ImageProcessManager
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

	/// <summary>弹出选择图像文件对话框，读入灰度图；读不到数据时弹「图像路径错误」并保留原 path 语义。</summary>
	public static void GetMono8ImageDataByFileDialog(ref int width, ref int height, ref byte[] imageBuffer, ref string path)
	{
		OpenFileDialog dialog = new OpenFileDialog
		{
			Filter = SevMessageBox.MsgFindResoure("图像文件") + "|*.bmp;*.jpg;*.jpeg;*.tif;*.png;*.BMP;*.JPG;*.JPEG;*.TIF;*.PNG",
			FilterIndex = 2,
			RestoreDirectory = false,
		};
		if (path != null && Directory.Exists(path))
		{
			dialog.InitialDirectory = path;
		}
		if (dialog.ShowDialog() != true)
		{
			return;
		}
		GetMono8ImageData(dialog.FileName, ref width, ref height, ref imageBuffer);
		if (imageBuffer == null)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_ImagePathError"), MessageIcons.Error);
		}
		path = dialog.FileName;
	}

	/// <summary>
	/// 按路径读入 Mono8 灰度图（原厂 HikExternalCall.ImageProcess.ImageProcessManager.GetMono8ImageData 是公开方法）。
	/// 模块面板（如 IMVSInspectModuControl 的 BatchTrainPage/OCRStatisticsTrainPage）直接按路径取图，
	/// 因此这里保持 public；读不到（无 ImgProcLib.dll / 解码失败）时 imageBuffer 保持原值。
	/// </summary>
	public static void GetMono8ImageData(string path, ref int width, ref int height, ref byte[] imageBuffer)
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
			IntPtr getGray = GetProcAddress(module, "Opencv_GetGrayImage");
			IntPtr release = GetProcAddress(module, "Opencv_ReleaseImage");
			if (getGray == IntPtr.Zero || release == IntPtr.Zero)
			{
				return;
			}
			OpenCVGetImage getImage = (OpenCVGetImage)Marshal.GetDelegateForFunctionPointer(getGray, typeof(OpenCVGetImage));
			OpenCVReleaseImage releaseImage = (OpenCVReleaseImage)Marshal.GetDelegateForFunctionPointer(release, typeof(OpenCVReleaseImage));
			if (getImage(path, ref image) != 0)
			{
				return;
			}
			width = (int)image.nWidth;
			height = (int)image.nHeight;
			byte[] buffer = new byte[image.nSize];
			Marshal.Copy(image.pData, buffer, 0, buffer.Length);
			imageBuffer = buffer;
			releaseImage(ref image);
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

	/// <summary>
	/// 多选图像文件对话框，仅返回所选路径（原厂
	/// HikExternalCall.ImageProcess.ImageProcessManager.GetMono8ImagePathByFileDialog 原样迁移，
	/// 仅 HikMessageBox→SevMessageBox 改名）。供 ImgStitchDialog「其它图像」导入使用。
	/// </summary>
	public static string[] GetMono8ImagePathByFileDialog(ref string path)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = SevMessageBox.MsgFindResoure("图像文件") + "|*.bmp;*.jpg;*.jpeg;*.tif;*.png;*.BMP;*.JPG;*.JPEG;*.TIF;*.PNG";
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
}
