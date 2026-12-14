using System.Collections.Generic;
using SunEyeVision.Data;

namespace SunEyeVision.Tool.ImageAcquisition;

/// <summary>一次采集得到的图像与角度信息（对应 OutImage{i} 端口组）。</summary>
internal sealed class AcquiredImage
{
	public ImageData Image { get; set; }
	public double Distribution { get; set; }
	public double Irradiation { get; set; }
}

/// <summary>一次多图采集的结果（字段照搬 IVmImageAcquisition.h ImageAcquisitionResults）。</summary>
internal sealed class AcquisitionOutcome
{
	public int FrameNum { get; set; }
	public int LostFrameCount { get; set; }
	public int LostPacketCount { get; set; }
	public int CameraFailCount { get; set; }
	public int ImageCount => Images.Count;

	public List<AcquiredImage> Images { get; } = new List<AcquiredImage>();
}
