using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.Data;

public class PointCloudImageData : ImageData
{
	public List<ImageData> SubDatas { get; set; }

	public List<ImageData> NormalDatas { get; set; }
}
