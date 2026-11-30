using System;
using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 直线
/// </summary>
public class Line : IBaseData
{
	private byte[] m_ptLineCommon = new byte[128];

	/// <param name="StartPoint">起点</param>
	public PointF StartPoint { get; set; }

	/// <param name="EndPoint">终点</param>
	public PointF EndPoint { get; set; }

	/// <param name="Angle">角度</param>
	public float Angle { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_LINE;

	public Line()
	{
		StartPoint = new PointF();
		EndPoint = new PointF();
		Angle = 0f;
	}

	public Line(PointF startPoint, PointF endPoint, float angle)
	{
		StartPoint = startPoint;
		EndPoint = endPoint;
		Angle = angle;
	}

	public byte[] GetDataForMVDConvert()
	{
		MvdSdkResultCommon.LineCommon lineCommon = new MvdSdkResultCommon.LineCommon
		{
			StartPoint = 
			{
				X = StartPoint.X,
				Y = StartPoint.Y
			},
			EndPoint = 
			{
				X = EndPoint.X,
				Y = EndPoint.Y
			},
			Angle = Angle
		};
		List<byte> list = new List<byte>();
		int val = 0;
		int val2 = 1;
		int val3 = 11;
		list.AddRange(DataTransf.IntToByte(val));
		list.AddRange(DataTransf.IntToByte(val2));
		list.AddRange(DataTransf.IntToByte(val3));
		list.AddRange(DataTransf.FloatToByte(lineCommon.StartPoint.X));
		list.AddRange(DataTransf.FloatToByte(lineCommon.StartPoint.Y));
		list.AddRange(DataTransf.FloatToByte(lineCommon.EndPoint.X));
		list.AddRange(DataTransf.FloatToByte(lineCommon.EndPoint.Y));
		list.AddRange(DataTransf.FloatToByte(lineCommon.Angle));
		return list.ToArray();
	}

	public void SetDataForMVDConvert(byte[] inputLineCommon)
	{
		int num = 4;
		int num2 = BitConverter.ToInt32(inputLineCommon, 0);
		int num3 = BitConverter.ToInt32(inputLineCommon, num);
		int num4 = BitConverter.ToInt32(inputLineCommon, 2 * num);
		if (num2 == 0 && num3 == 0 && num4 == 11)
		{
			int num5 = 4;
			StartPoint.X = BitConverter.ToSingle(inputLineCommon, 3 * num5);
			StartPoint.Y = BitConverter.ToSingle(inputLineCommon, 4 * num5);
			EndPoint.X = BitConverter.ToSingle(inputLineCommon, 5 * num5);
			EndPoint.Y = BitConverter.ToSingle(inputLineCommon, 6 * num5);
			Angle = BitConverter.ToSingle(inputLineCommon, 7 * num5);
		}
	}
}
