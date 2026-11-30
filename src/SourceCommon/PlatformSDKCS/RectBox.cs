using System;
using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 矩形框
/// </summary>
public class RectBox : IBaseData
{
	private byte[] m_ptRectBoxCommon = new byte[128];

	/// <param name="CenterPoint">中心点</param>
	public PointF CenterPoint { get; set; }

	/// <param name="BoxWidth">宽</param>
	public float BoxWidth { get; set; }

	/// <param name="BoxHeight">高</param>
	public float BoxHeight { get; set; }

	/// <param name="Angle">角度</param>
	public float Angle { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_RECT_BOX;

	public RectBox()
	{
		CenterPoint = new PointF();
		BoxWidth = 0f;
		BoxHeight = 0f;
		Angle = 0f;
	}

	public RectBox(PointF centerPoint, float boxWidth, float boxHeight, float angle)
	{
		CenterPoint = centerPoint;
		BoxWidth = boxWidth;
		BoxHeight = boxHeight;
		Angle = angle;
	}

	public byte[] GetDataForMVDConvert()
	{
		MvdSdkResultCommon.RectBoxCommon rectBoxCommon = new MvdSdkResultCommon.RectBoxCommon
		{
			CenterPoint = 
			{
				X = CenterPoint.X,
				Y = CenterPoint.Y
			},
			BoxWidth = BoxWidth,
			BoxHeight = BoxHeight,
			Angle = Angle
		};
		List<byte> list = new List<byte>();
		int val = 0;
		int val2 = 1;
		int val3 = 6;
		list.AddRange(DataTransf.IntToByte(val));
		list.AddRange(DataTransf.IntToByte(val2));
		list.AddRange(DataTransf.IntToByte(val3));
		list.AddRange(DataTransf.FloatToByte(rectBoxCommon.CenterPoint.X));
		list.AddRange(DataTransf.FloatToByte(rectBoxCommon.CenterPoint.Y));
		list.AddRange(DataTransf.FloatToByte(rectBoxCommon.BoxWidth));
		list.AddRange(DataTransf.FloatToByte(rectBoxCommon.BoxHeight));
		list.AddRange(DataTransf.FloatToByte(rectBoxCommon.Angle));
		return list.ToArray();
	}

	public void SetDataForMVDConvert(byte[] inputRectBoxCommon)
	{
		int num = 4;
		int num2 = BitConverter.ToInt32(inputRectBoxCommon, 0);
		int num3 = BitConverter.ToInt32(inputRectBoxCommon, num);
		int num4 = BitConverter.ToInt32(inputRectBoxCommon, 2 * num);
		if (num2 == 0 && num3 == 0 && num4 == 6)
		{
			int num5 = 4;
			CenterPoint.X = BitConverter.ToSingle(inputRectBoxCommon, 3 * num5);
			CenterPoint.Y = BitConverter.ToSingle(inputRectBoxCommon, 4 * num5);
			BoxWidth = BitConverter.ToSingle(inputRectBoxCommon, 5 * num5);
			BoxHeight = BitConverter.ToSingle(inputRectBoxCommon, 6 * num5);
			Angle = BitConverter.ToSingle(inputRectBoxCommon, 7 * num5);
		}
	}
}
