using System;
using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 椭圆
/// </summary>
public class Ellipse : IBaseData
{
	/// <param name="CenterPoint">中心点</param>
	public PointF CenterPoint { get; set; }

	/// <param name="MajorRadius">长半轴</param>
	public float MajorRadius { get; set; }

	/// <param name="MinorRadius">短半轴</param>
	public float MinorRadius { get; set; }

	/// <param name="Angle">角度</param>
	public float Angle { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_ELLIPSE;

	public Ellipse()
	{
		CenterPoint = new PointF();
		MajorRadius = 0f;
		MinorRadius = 0f;
		Angle = 0f;
	}

	public Ellipse(PointF centerPoint, float majorradius, float minorradius, float angle)
	{
		CenterPoint = centerPoint;
		MajorRadius = majorradius;
		MinorRadius = minorradius;
		Angle = angle;
	}

	public byte[] GetDataForMVDConvert()
	{
		MvdSdkResultCommon.EllipseCommon ellipseCommon = new MvdSdkResultCommon.EllipseCommon
		{
			CenterPoint = 
			{
				X = CenterPoint.X,
				Y = CenterPoint.Y
			},
			MajorRadius = MajorRadius,
			MinorRadius = MinorRadius,
			Angle = Angle
		};
		List<byte> list = new List<byte>();
		int val = 0;
		int val2 = 1;
		int val3 = 10;
		list.AddRange(DataTransf.IntToByte(val));
		list.AddRange(DataTransf.IntToByte(val2));
		list.AddRange(DataTransf.IntToByte(val3));
		list.AddRange(DataTransf.FloatToByte(ellipseCommon.CenterPoint.X));
		list.AddRange(DataTransf.FloatToByte(ellipseCommon.CenterPoint.Y));
		list.AddRange(DataTransf.FloatToByte(ellipseCommon.MajorRadius));
		list.AddRange(DataTransf.FloatToByte(ellipseCommon.MinorRadius));
		list.AddRange(DataTransf.FloatToByte(ellipseCommon.Angle));
		return list.ToArray();
	}

	public void SetDataForMVDConvert(byte[] inputEllipseCommon)
	{
		int num = 4;
		int num2 = BitConverter.ToInt32(inputEllipseCommon, 0);
		int num3 = BitConverter.ToInt32(inputEllipseCommon, num);
		int num4 = BitConverter.ToInt32(inputEllipseCommon, 2 * num);
		if (num2 == 0 && num3 == 0 && num4 == 10)
		{
			int num5 = 4;
			CenterPoint.X = BitConverter.ToSingle(inputEllipseCommon, 3 * num5);
			CenterPoint.Y = BitConverter.ToSingle(inputEllipseCommon, 4 * num5);
			MajorRadius = BitConverter.ToSingle(inputEllipseCommon, 5 * num5);
			MinorRadius = BitConverter.ToSingle(inputEllipseCommon, 6 * num5);
			Angle = BitConverter.ToSingle(inputEllipseCommon, 7 * num5);
		}
	}
}
