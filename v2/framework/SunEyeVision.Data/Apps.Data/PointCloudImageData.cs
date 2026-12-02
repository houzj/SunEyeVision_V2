using System.Collections.Generic;

namespace SunEyeVision.Data;

public class PointCloudImageData : ImageData
{
	public List<ImageData> SubDatas { get; set; }

	public List<ImageData> NormalDatas { get; set; }
}
