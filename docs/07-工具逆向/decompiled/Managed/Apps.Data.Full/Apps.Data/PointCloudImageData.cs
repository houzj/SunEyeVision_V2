using System.Collections.Generic;

namespace Apps.Data;

public class PointCloudImageData : ImageData
{
	public List<ImageData> SubDatas { get; set; }

	public List<ImageData> NormalDatas { get; set; }
}
