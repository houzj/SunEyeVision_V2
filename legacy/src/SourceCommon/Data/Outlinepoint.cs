using SunEyeVision.SourceCommon.PlatformSDKCS;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.SourceCommon.Data.ShapeDefine;

public class Outlinepoint : Shape, IOutlinePoint, IShape, IShapeBase
{
	public ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX_Data OutLineInfo;

	private string ngColor;

	public string NgColorA
	{
		get
		{
			return ngColor;
		}
		set
		{
			if (ngColor != value)
			{
				ngColor = value;
				OnPropertyChanged("NgColorA");
			}
		}
	}

	public byte[] BinaryPointData { get; set; }

	public byte[] OutlineData => OutLineInfo?.GetData() ?? BinaryPointData;

	public string NgColor => NgColorA;
}
