using System;
using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 圆
/// </summary>
public class Circle : IBaseData
{
	private byte[] m_ptCircleCommon = new byte[128];

	/// <param name="CenterPoint">中心点</param>
	public PointF CenterPoint { get; set; }

	/// <param name="Radius">半径</param>
	public float Radius { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_CIRCLE;

	public Circle()
	{
		CenterPoint = new PointF();
		Radius = 0f;
	}

	public Circle(PointF centerPoint, float radius)
	{
		CenterPoint = centerPoint;
		Radius = radius;
	}

	public byte[] GetDataForMVDConvert()
	{
		MvdSdkResultCommon.CircleCommon circleCommon = new MvdSdkResultCommon.CircleCommon
		{
			CenterPoint = 
			{
				X = CenterPoint.X,
				Y = CenterPoint.Y
			},
			Radius = Radius
		};
		List<byte> list = new List<byte>();
		int val = 0;
		int val2 = 1;
		int val3 = 7;
		list.AddRange(DataTransf.IntToByte(val));
		list.AddRange(DataTransf.IntToByte(val2));
		list.AddRange(DataTransf.IntToByte(val3));
		list.AddRange(DataTransf.FloatToByte(circleCommon.CenterPoint.X));
		list.AddRange(DataTransf.FloatToByte(circleCommon.CenterPoint.Y));
		list.AddRange(DataTransf.FloatToByte(circleCommon.Radius));
		return list.ToArray();
	}

	public void SetDataForMVDConvert(byte[] inputCircleCommon)
	{
		int num = 4;
		int num2 = BitConverter.ToInt32(inputCircleCommon, 0);
		int num3 = BitConverter.ToInt32(inputCircleCommon, num);
		int num4 = BitConverter.ToInt32(inputCircleCommon, 2 * num);
		if (num2 == 0 && num3 == 0 && num4 == 7)
		{
			int num5 = 4;
			CenterPoint.X = BitConverter.ToSingle(inputCircleCommon, 3 * num5);
			CenterPoint.Y = BitConverter.ToSingle(inputCircleCommon, 4 * num5);
			Radius = BitConverter.ToSingle(inputCircleCommon, 5 * num5);
		}
	}
}
