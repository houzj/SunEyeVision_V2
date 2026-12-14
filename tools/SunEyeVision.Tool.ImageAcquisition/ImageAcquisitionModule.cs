using System;
using System.Diagnostics;
using System.Globalization;
using SunEyeVision.Core;

namespace SunEyeVision.Tool.ImageAcquisition;

/// <summary>
/// 多图采集模块（原厂 Collection/ImageAcquisitionModule）。
/// 职责：按图像源类型（本地图像 / 相机）采集 imageCount 张图 → 写入原厂 OutImage 输出端口
/// （OutImage0..OutImage7 + ImageCount + Distribution/Irradiation）与帧统计端口。
/// 参数/端口声明照搬 IVmImageAcquisition.h 与 ImageAcquisitionModule.xml；
/// 取图实现见 <see cref="ImageAcquisitionAlgorithm"/>（复用本仓 MVS SDK 现成适配，不自研采集算法）。
/// </summary>
public class ImageAcquisitionModule : SevModule
{
	private const int MaxOutputImages = 8;

	// 原厂模块契约：构造只接收 proInfo 单参。
	public ImageAcquisitionModule(object param)
		: base(param, "ImageAcquisitionModule")
	{
	}

	public override void ExecuteModule()
	{
		long started = Stopwatch.GetTimestamp();

		int sourceType = ParseInt("ImageSourceType");
		int imageCount = ParseInt("ImageCount");
		imageCount = Math.Clamp(imageCount, 3, 8); // IVmImageAcquisition.h:58 范围 [3,8]

		AcquisitionOutcome outcome;
		if (sourceType == (int)ImageSourceType.Camera)
		{
			int cameraId = ParseInt("CameraID");
			int interval = ParseInt("Interval");
			outcome = ImageAcquisitionAlgorithm.AcquireCamera(cameraId, imageCount, interval);
		}
		else if (sourceType == (int)ImageSourceType.LocalImage)
		{
			string imageDir = Params["ImageDir"] ?? string.Empty;
			outcome = ImageAcquisitionAlgorithm.AcquireLocal(imageDir, imageCount);
		}
		else
		{
			throw new InvalidOperationException($"未知图像源类型 {sourceType}（LocalImage=1 / Camera=2，IVmImageAcquisition.h:20-28）");
		}

		PublishResult(outcome, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
	}

	private void PublishResult(AcquisitionOutcome outcome, double runTime)
	{
		PublishOutputValue(Outputs["ModuRunTime"], new object[] { runTime });
		PublishOutputValue(Outputs["FrameNum"], new object[] { outcome.FrameNum });
		PublishOutputValue(Outputs["LostFrameCount"], new object[] { outcome.LostFrameCount });
		PublishOutputValue(Outputs["LostPacketCount"], new object[] { outcome.LostPacketCount });
		PublishOutputValue(Outputs["GetCameraFailCount"], new object[] { outcome.CameraFailCount });

		SevIO outImagePort = Outputs["OutImage"];
		if (outImagePort == null)
		{
			throw new InvalidOperationException("多图采集缺少输出端口 OutImage");
		}
		int count = Math.Min(outcome.Images.Count, MaxOutputImages);
		PublishOutputValue(outImagePort.Children["ImageCount"], new object[] { count });
		for (int i = 0; i < MaxOutputImages; i++)
		{
			SevIO imageGroup = outImagePort.Children[$"OutImage{i}"];
			SevIO distPort = outImagePort.Children[$"OutImage{i}Distribution"];
			SevIO irradPort = outImagePort.Children[$"OutImage{i}Irradiation"];
			if (i < count)
			{
				AcquiredImage acquired = outcome.Images[i];
				PublishOutputValue(imageGroup.Children[$"OutImage{i}Image"], new object[] { acquired.Image });
				PublishOutputValue(imageGroup.Children[$"OutImage{i}Width"], new object[] { acquired.Image.Width });
				PublishOutputValue(imageGroup.Children[$"OutImage{i}Height"], new object[] { acquired.Image.Height });
				PublishOutputValue(imageGroup.Children[$"OutImage{i}PixelFormat"], new object[] { (int)acquired.Image.DetailedPixelFormat });
				PublishOutputValue(distPort, new object[] { (float)acquired.Distribution });
				PublishOutputValue(irradPort, new object[] { (float)acquired.Irradiation });
			}
			else
			{
				PublishOutputValue(imageGroup.Children[$"OutImage{i}Image"], Array.Empty<object>());
				PublishOutputValue(imageGroup.Children[$"OutImage{i}Width"], Array.Empty<object>());
				PublishOutputValue(imageGroup.Children[$"OutImage{i}Height"], Array.Empty<object>());
				PublishOutputValue(imageGroup.Children[$"OutImage{i}PixelFormat"], Array.Empty<object>());
				PublishOutputValue(distPort, Array.Empty<object>());
				PublishOutputValue(irradPort, Array.Empty<object>());
			}
		}
	}

	private int ParseInt(string key)
	{
		string text = Params[key];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException($"多图采集缺少参数 {key}（检查 ImageAcquisitionModuleAlgorithm.xml 声明）");
		}
		return int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
	}
}
