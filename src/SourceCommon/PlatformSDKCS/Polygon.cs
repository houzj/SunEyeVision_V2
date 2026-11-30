using System;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 多边形
/// </summary>
public class Polygon : IBaseData
{
	/// <param name="VertexNum">多边形点集</param>
	public PointF[] VertexPoints { get; set; }

	public IMVS_MODULE_BASE_DATA_TYPE BaseDataType => IMVS_MODULE_BASE_DATA_TYPE.IMVS_GRAP_TYPE_POLYGON;

	public Polygon()
	{
	}

	public Polygon(PointF[] vertexPoints)
	{
		VertexPoints = vertexPoints;
	}

	public byte[] GetDataForMVDConvert()
	{
		MvdSdkResultCommon.PolygonCommon polygonCommon = default;
		polygonCommon.PointNum = VertexPoints.Count();
		polygonCommon.VertexPoints = new MvdSdkResultCommon.PointFCommon[polygonCommon.PointNum];
		for (int i = 0; i < polygonCommon.PointNum; i++)
		{
			polygonCommon.VertexPoints[i] = default;
			polygonCommon.VertexPoints[i].X = VertexPoints[i].X;
			polygonCommon.VertexPoints[i].Y = VertexPoints[i].Y;
		}
		List<byte> list = new List<byte>();
		int val = 0;
		int val2 = 1;
		int val3 = 9;
		list.AddRange(DataTransf.IntToByte(val));
		list.AddRange(DataTransf.IntToByte(val2));
		list.AddRange(DataTransf.IntToByte(val3));
		list.AddRange(DataTransf.IntToByte(polygonCommon.PointNum));
		for (int j = 0; j < polygonCommon.PointNum; j++)
		{
			list.AddRange(DataTransf.FloatToByte(polygonCommon.VertexPoints[j].X));
			list.AddRange(DataTransf.FloatToByte(polygonCommon.VertexPoints[j].Y));
		}
		return list.ToArray();
	}

	public void SetDataForMVDConvert(byte[] inputPolygonCommon)
	{
		int num = 4;
		int num2 = BitConverter.ToInt32(inputPolygonCommon, 0);
		int num3 = BitConverter.ToInt32(inputPolygonCommon, num);
		int num4 = BitConverter.ToInt32(inputPolygonCommon, 2 * num);
		if (num2 == 0 && num3 == 0 && num4 == 9)
		{
			int num5 = 4;
			int num6 = BitConverter.ToInt32(inputPolygonCommon, 3 * num);
			int num7 = 3;
			VertexPoints = new PointF[num6];
			for (int i = 0; i < num6; i++)
			{
				VertexPoints[i] = new PointF();
				VertexPoints[i].X = BitConverter.ToSingle(inputPolygonCommon, ++num7 * num5);
				VertexPoints[i].Y = BitConverter.ToSingle(inputPolygonCommon, ++num7 * num5);
			}
		}
	}
}
