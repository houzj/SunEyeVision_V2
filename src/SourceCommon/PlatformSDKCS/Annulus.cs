using System;
using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 圆弧信息
/// </summary>
public class Annulus : IBaseData
{
	/// <param name="CenterPoint">中心点</param>
	public PointF CenterPoint { get; set; }

	/// <param name="InnerRadius">圆弧内径</param>
	public float InnerRadius { get; set; }

	/// <param name="OuterRadius">圆弧外径</param>
	public float OuterRadius { get; set; }

	/// <param name="StartAngle">起始角度</param>
	public float StartAngle { get; set; }

	/// <param name="AngleExtend">检测范围</param>
	public float AngleExtend { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_ANNULUS;

	public Annulus()
	{
		CenterPoint = new PointF();
		InnerRadius = 0f;
		OuterRadius = 0f;
		StartAngle = 0f;
		AngleExtend = 0f;
	}

	public Annulus(PointF centerPoint, float innerRadius, float outerRadius, float startAngle, float angleExtend)
	{
		CenterPoint = centerPoint;
		InnerRadius = innerRadius;
		OuterRadius = outerRadius;
		StartAngle = startAngle;
		AngleExtend = angleExtend;
	}

	public byte[] GetDataForMVDConvert()
	{
		MvdSdkResultCommon.AnnulusCommon annulusCommon = new MvdSdkResultCommon.AnnulusCommon
		{
			CenterPoint = 
			{
				X = CenterPoint.X,
				Y = CenterPoint.Y
			},
			InnerRadius = InnerRadius,
			OuterRadius = OuterRadius,
			StartAngle = StartAngle,
			AngleExtend = AngleExtend
		};
		List<byte> list = new List<byte>();
		int val = 0;
		int val2 = 1;
		int val3 = 8;
		list.AddRange(DataTransf.IntToByte(val));
		list.AddRange(DataTransf.IntToByte(val2));
		list.AddRange(DataTransf.IntToByte(val3));
		list.AddRange(DataTransf.FloatToByte(annulusCommon.CenterPoint.X));
		list.AddRange(DataTransf.FloatToByte(annulusCommon.CenterPoint.Y));
		list.AddRange(DataTransf.FloatToByte(annulusCommon.InnerRadius));
		list.AddRange(DataTransf.FloatToByte(annulusCommon.OuterRadius));
		list.AddRange(DataTransf.FloatToByte(annulusCommon.StartAngle));
		list.AddRange(DataTransf.FloatToByte(annulusCommon.AngleExtend));
		return list.ToArray();
	}

	public void SetDataForMVDConvert(byte[] inputAnnulusCommon)
	{
		int num = 4;
		int num2 = BitConverter.ToInt32(inputAnnulusCommon, 0);
		int num3 = BitConverter.ToInt32(inputAnnulusCommon, num);
		int num4 = BitConverter.ToInt32(inputAnnulusCommon, 2 * num);
		if (num2 == 0 && num3 == 0 && num4 == 8)
		{
			int num5 = 4;
			CenterPoint.X = BitConverter.ToSingle(inputAnnulusCommon, 3 * num5);
			CenterPoint.Y = BitConverter.ToSingle(inputAnnulusCommon, 4 * num5);
			InnerRadius = BitConverter.ToSingle(inputAnnulusCommon, 5 * num5);
			OuterRadius = BitConverter.ToSingle(inputAnnulusCommon, 6 * num5);
			StartAngle = BitConverter.ToSingle(inputAnnulusCommon, 7 * num5);
			AngleExtend = BitConverter.ToSingle(inputAnnulusCommon, 8 * num5);
		}
	}
}
