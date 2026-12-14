using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using SunEyeVision.Data;

#if MVS_SDK_AVAILABLE
using MvCamCtrl.NET;
#endif

namespace SunEyeVision.Tool.ImageAcquisition;

/// <summary>
/// 多图采集的取图实现。
///
/// 本地图像源（ImageSourceType_LocalImage=0x1）：按 ImageDir 目录顺序读图（照搬本仓
/// ImageSourceModule 的 ImageData.GetImageDataFromFile / GetImageDataFromFileByWpf 口径）。
///
/// 相机源（ImageSourceType_Camera=0x2）：直接照搬 MVS SDK 现成适配链，不自研采集算法：
///   MyCamera.MV_CC_EnumDevices_NET → CreateDevice_NET → OpenDevice_NET →
///   StartGrabbing_NET → GetImageBuffer_NET（Form1.cs:368）→ ConvertPixelType_NET →
///   GenImage1Extern / GenImageInterleaved（Form1.cs:416/468）。
/// 与 legacy/src/DeviceDriver.Camera/Cameras/Industrial/IndustrialCameraAdapter.cs:16/75/78/131
/// 使用同一 MVS .NET 绑定 MvCameraControl.Net.dll；无 SDK 时显式抛错，不空跑。
/// 相机 API file:line 证据：MvCameraControl.h:169/349/408/538/649/673/755/2307；
/// .NET 签名见 MVS/Samples/C#/MvCameraControlNet/MVCameraSDK/Source/MVCamera.cs:224/281/323/394/442/452/1684。
/// </summary>
internal static class ImageAcquisitionAlgorithm
{
	// MVS 像元格式协议值（PixelType.h:41-63 / ImageData.IMVS_PIX_MONO8）。
	private const uint ImvsPixMono8 = ImageData.IMVS_PIX_MONO8;

	private static readonly string[] ImageExtensions = { ".bmp", ".dib", ".jpg", ".jpeg", ".jpe", ".png", ".tif", ".tiff" };

	/// <summary>本地图像源：按目录内文件名排序逐张读取。</summary>
	public static AcquisitionOutcome AcquireLocal(string imageDir, int imageCount)
	{
		var outcome = new AcquisitionOutcome();
		if (string.IsNullOrWhiteSpace(imageDir) || !Directory.Exists(imageDir))
		{
			throw new DirectoryNotFoundException($"本地图像路径无效：{imageDir}");
		}
		var files = new List<string>();
		foreach (string file in Directory.EnumerateFiles(imageDir))
		{
			if (Array.IndexOf(ImageExtensions, Path.GetExtension(file).ToLowerInvariant()) >= 0)
			{
				files.Add(file);
			}
		}
		files.Sort(StringComparer.OrdinalIgnoreCase);
		if (files.Count == 0)
		{
			throw new FileNotFoundException($"本地图像路径下没有图像文件：{imageDir}");
		}
		int count = Math.Min(imageCount, files.Count);
		for (int i = 0; i < count; i++)
		{
			ImageData image = ImageData.GetImageDataFromFile(files[i], 0, 0, false);
			outcome.Images.Add(new AcquiredImage { Image = image });
		}
		outcome.FrameNum = count;
		return outcome;
	}

	/// <summary>
	/// 相机源：照搬 MVS SDK 取图链。启动取流后连续采集 imageCount 帧，
	/// Mono8 直接拷 buffer；彩色（RGB/BGR Packed）走 ConvertPixelType_NET 转 Mono8。
	/// </summary>
	public static AcquisitionOutcome AcquireCamera(int cameraIndex, int imageCount, int intervalMs)
	{
#if MVS_SDK_AVAILABLE
		var outcome = new AcquisitionOutcome();
		MyCamera.MV_CC_DEVICE_INFO_LIST deviceList = new MyCamera.MV_CC_DEVICE_INFO_LIST();
		int ret = MyCamera.MV_CC_EnumDevices_NET(
			MyCamera.MV_GIGE_DEVICE | MyCamera.MV_USB_DEVICE, ref deviceList);
		if (ret != MyCamera.MV_OK)
		{
			throw new InvalidOperationException($"MVS 枚举设备失败: 0x{ret:X8}");
		}
		if (deviceList.nDeviceNum == 0)
		{
			throw new InvalidOperationException("MVS 未发现相机设备");
		}
		int deviceIndex = cameraIndex < 0 || cameraIndex >= deviceList.nDeviceNum ? 0 : cameraIndex;
		MyCamera.MV_CC_DEVICE_INFO deviceInfo = (MyCamera.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(
			deviceList.pDeviceInfo[deviceIndex], typeof(MyCamera.MV_CC_DEVICE_INFO));

		MyCamera camera = new MyCamera();
		ret = camera.MV_CC_CreateDevice_NET(ref deviceInfo);
		if (ret != MyCamera.MV_OK)
		{
			throw new InvalidOperationException($"MVS 创建设备句柄失败: 0x{ret:X8}");
		}
		try
		{
			ret = camera.MV_CC_OpenDevice_NET();
			if (ret != MyCamera.MV_OK)
			{
				throw new InvalidOperationException($"MVS 打开设备失败: 0x{ret:X8}");
			}
			try
			{
				ret = camera.MV_CC_StartGrabbing_NET();
				if (ret != MyCamera.MV_OK)
				{
					throw new InvalidOperationException($"MVS 开始取流失败: 0x{ret:X8}");
				}
				int timeout = intervalMs > 0 ? intervalMs : 1000;
				for (int i = 0; i < imageCount; i++)
				{
					MyCamera.MV_FRAME_OUT frame = new MyCamera.MV_FRAME_OUT { nReserved = new uint[16] };
					ret = camera.MV_CC_GetImageBuffer_NET(ref frame, timeout);
					if (ret != MyCamera.MV_OK)
					{
						outcome.CameraFailCount++;
						continue;
					}
					try
					{
						outcome.Images.Add(FrameToImage(camera, frame));
						outcome.FrameNum++;
					}
					finally
					{
						camera.MV_CC_FreeImageBuffer_NET(ref frame);
					}
				}
			}
			finally
			{
				camera.MV_CC_StopGrabbing_NET();
				camera.MV_CC_CloseDevice_NET();
			}
		}
		finally
		{
			camera.MV_CC_DestroyDevice_NET();
		}
		return outcome;
#else
		throw new NotSupportedException("未找到海康 MVS SDK，相机采集不可用（MVS_SDK_AVAILABLE 未定义）；本地图像源仍可用。");
#endif
	}

#if MVS_SDK_AVAILABLE
	private static AcquiredImage FrameToImage(MyCamera camera, MyCamera.MV_FRAME_OUT frame)
	{
		MyCamera.MV_FRAME_OUT_INFO_EX info = frame.stFrameInfo;
		int width = (int)info.nWidth;
		int height = (int)info.nHeight;
		int length = checked((int)info.nFrameLen);
		if (width <= 0 || height <= 0 || length <= 0 || frame.pBufAddr == IntPtr.Zero)
		{
			throw new InvalidOperationException("MVS 返回空图像缓冲区");
		}
		byte[] buffer = new byte[length];
		Marshal.Copy(frame.pBufAddr, buffer, 0, length);

		string pixelType = info.enPixelType.ToString();
		bool mono8 = pixelType.EndsWith("Mono8", StringComparison.OrdinalIgnoreCase) && length == width * height;
		byte[] gray;
		if (mono8)
		{
			gray = buffer;
		}
		else
		{
			// 彩色格式：照搬 MVS ConvertPixelType_NET 转 Mono8（MvCameraControl.h:2307）。
			int convertedLen = width * height;
			IntPtr dst = Marshal.AllocHGlobal(convertedLen);
			try
			{
				MyCamera.MV_PIXEL_CONVERT_PARAM convert = new MyCamera.MV_PIXEL_CONVERT_PARAM
				{
					nWidth = (ushort)width,
					nHeight = (ushort)height,
					pSrcData = frame.pBufAddr,
					nSrcDataLen = (uint)length,
					enSrcPixelType = info.enPixelType,
					enDstPixelType = MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono8,
					pDstBuffer = dst,
					nDstBufferSize = (uint)convertedLen
				};
				int ret = camera.MV_CC_ConvertPixelType_NET(ref convert);
				if (ret != MyCamera.MV_OK)
				{
					throw new InvalidOperationException($"MVS 像元格式转换失败: 0x{ret:X8}（{pixelType}）");
				}
				gray = new byte[convertedLen];
				Marshal.Copy(dst, gray, 0, convertedLen);
			}
			finally
			{
				Marshal.FreeHGlobal(dst);
			}
		}

		var image = new ImageData
		{
			ImageBuffer = gray,
			Size = gray.Length,
			Width = width,
			Height = height,
			PixelFormat = ImageData.GetPixelFormatByProtocol(ImvsPixMono8),
			DetailedPixelFormat = ImvsPixMono8
		};
		// 分布角 / 照射角为 3D/线激光相机专有量，本 MVS 2D 采图链不产生；
		// 原厂 GetDistributionAngle/GetIrradiationAngle 的算法体未取到，标“待补证”，贴 0 不冒充。
		return new AcquiredImage { Image = image, Distribution = 0d, Irradiation = 0d };
	}
#endif
}
