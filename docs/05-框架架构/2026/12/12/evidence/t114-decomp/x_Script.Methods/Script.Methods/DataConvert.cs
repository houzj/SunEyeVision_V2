using System.Collections.Generic;
using Script.Algorithm;

namespace Script.Methods;

public class DataConvert
{
	public static PointArrayData PointDataToArray(PointData[] valueArray)
	{
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		for (int i = 0; i < valueArray.Length; i++)
		{
			list.Add(valueArray[i].PointX);
			list2.Add(valueArray[i].PointY);
		}
		PointArrayData pointArrayData = new PointArrayData();
		pointArrayData.Count = valueArray.Length;
		pointArrayData.PointXArray = list.ToArray();
		pointArrayData.PointYArray = list2.ToArray();
		return pointArrayData;
	}

	public static PointData[] PointArrayToData(PointArrayData valueArray)
	{
		PointData[] array = new PointData[valueArray.Count];
		for (int i = 0; i < valueArray.Count; i++)
		{
			array[i] = new PointData();
			array[i].PointX = valueArray.PointXArray[i];
			array[i].PointY = valueArray.PointYArray[i];
		}
		return array;
	}

	public static CircleArrayData CircleDataToArray(CircleData[] valueArray)
	{
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		for (int i = 0; i < valueArray.Length; i++)
		{
			list.Add(valueArray[i].Radius);
			list2.Add(valueArray[i].CenterX);
			list3.Add(valueArray[i].CenterY);
		}
		CircleArrayData circleArrayData = new CircleArrayData();
		circleArrayData.Count = valueArray.Length;
		circleArrayData.RadiusArray = list.ToArray();
		circleArrayData.CenterXArray = list2.ToArray();
		circleArrayData.CenterYArray = list3.ToArray();
		return circleArrayData;
	}

	public static CircleData[] CircleArrayToData(CircleArrayData valueArray)
	{
		CircleData[] array = new CircleData[valueArray.Count];
		for (int i = 0; i < valueArray.Count; i++)
		{
			array[i] = new CircleData();
			array[i].Radius = valueArray.RadiusArray[i];
			array[i].CenterX = valueArray.CenterXArray[i];
			array[i].CenterY = valueArray.CenterYArray[i];
		}
		return array;
	}

	public static LineArrayData LineDataToArray(LineData[] valueArray)
	{
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		for (int i = 0; i < valueArray.Length; i++)
		{
			list.Add(valueArray[i].StartPointX);
			list2.Add(valueArray[i].StartPointY);
			list3.Add(valueArray[i].EndPointX);
			list4.Add(valueArray[i].EndPointY);
		}
		LineArrayData lineArrayData = new LineArrayData();
		lineArrayData.Count = valueArray.Length;
		lineArrayData.StartPointXArray = list.ToArray();
		lineArrayData.StartPointYArray = list2.ToArray();
		lineArrayData.EndPointXArray = list3.ToArray();
		lineArrayData.EndPointYArray = list4.ToArray();
		return lineArrayData;
	}

	public static LineData[] LineArrayToData(LineArrayData valueArray)
	{
		LineData[] array = new LineData[valueArray.Count];
		for (int i = 0; i < valueArray.Count; i++)
		{
			array[i] = new LineData();
			array[i].StartPointX = valueArray.StartPointXArray[i];
			array[i].StartPointY = valueArray.StartPointYArray[i];
			array[i].EndPointX = valueArray.EndPointXArray[i];
			array[i].EndPointY = valueArray.EndPointYArray[i];
		}
		return array;
	}

	public static RectArrayData RectDataToArray(RectData[] valueArray)
	{
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		for (int i = 0; i < valueArray.Length; i++)
		{
			list.Add(valueArray[i].CenterX);
			list2.Add(valueArray[i].CenterY);
			list3.Add(valueArray[i].Width);
			list4.Add(valueArray[i].Height);
		}
		RectArrayData rectArrayData = new RectArrayData();
		rectArrayData.Count = valueArray.Length;
		rectArrayData.CenterXArray = list.ToArray();
		rectArrayData.CenterYArray = list2.ToArray();
		rectArrayData.WidthArray = list3.ToArray();
		rectArrayData.HeightArray = list4.ToArray();
		return rectArrayData;
	}

	public static RectData[] RectArrayToData(RectArrayData valueArray)
	{
		RectData[] array = new RectData[valueArray.Count];
		for (int i = 0; i < valueArray.Count; i++)
		{
			array[i] = new RectData();
			array[i].CenterX = valueArray.CenterXArray[i];
			array[i].CenterY = valueArray.CenterYArray[i];
			array[i].Width = valueArray.WidthArray[i];
			array[i].Height = valueArray.HeightArray[i];
		}
		return array;
	}

	public static EllipseArrayData EllipseDataToArray(EllipseData[] valueArray)
	{
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		List<float> list5 = new List<float>();
		for (int i = 0; i < valueArray.Length; i++)
		{
			list.Add(valueArray[i].CenterX);
			list2.Add(valueArray[i].CenterY);
			list3.Add(valueArray[i].MajorRadius);
			list4.Add(valueArray[i].MinorRadius);
			list5.Add(valueArray[i].Angle);
		}
		EllipseArrayData ellipseArrayData = new EllipseArrayData();
		ellipseArrayData.Count = valueArray.Length;
		ellipseArrayData.CenterXArray = list.ToArray();
		ellipseArrayData.CenterYArray = list2.ToArray();
		ellipseArrayData.MajorRadiusArray = list3.ToArray();
		ellipseArrayData.MinorRadiusArray = list4.ToArray();
		ellipseArrayData.AngleArray = list5.ToArray();
		return ellipseArrayData;
	}

	public static EllipseData[] EllipseArrayToData(EllipseArrayData valueArray)
	{
		EllipseData[] array = new EllipseData[valueArray.Count];
		for (int i = 0; i < valueArray.Count; i++)
		{
			array[i] = new EllipseData();
			array[i].CenterX = valueArray.CenterXArray[i];
			array[i].CenterY = valueArray.CenterYArray[i];
			array[i].MajorRadius = valueArray.MajorRadiusArray[i];
			array[i].MinorRadius = valueArray.MinorRadiusArray[i];
			array[i].Angle = valueArray.AngleArray[i];
		}
		return array;
	}

	public static RoiBoxArrayData RoiboxDataToArray(RoiboxData[] valueArray)
	{
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		List<float> list5 = new List<float>();
		for (int i = 0; i < valueArray.Length; i++)
		{
			list.Add(valueArray[i].CenterX);
			list2.Add(valueArray[i].CenterY);
			list3.Add(valueArray[i].Width);
			list4.Add(valueArray[i].Height);
			list5.Add(valueArray[i].Angle);
		}
		RoiBoxArrayData roiBoxArrayData = new RoiBoxArrayData();
		roiBoxArrayData.Count = valueArray.Length;
		roiBoxArrayData.CenterXArray = list.ToArray();
		roiBoxArrayData.CenterYArray = list2.ToArray();
		roiBoxArrayData.WidthArray = list3.ToArray();
		roiBoxArrayData.HeightArray = list4.ToArray();
		roiBoxArrayData.AngleArray = list5.ToArray();
		return roiBoxArrayData;
	}

	public static RoiboxData[] RoiboxArrayToData(RoiBoxArrayData valueArray)
	{
		RoiboxData[] array = new RoiboxData[valueArray.Count];
		for (int i = 0; i < valueArray.Count; i++)
		{
			array[i] = new RoiboxData();
			array[i].CenterX = valueArray.CenterXArray[i];
			array[i].CenterY = valueArray.CenterYArray[i];
			array[i].Width = valueArray.WidthArray[i];
			array[i].Height = valueArray.HeightArray[i];
			array[i].Angle = valueArray.AngleArray[i];
		}
		return array;
	}

	public static AnnulusArrayData AnnulusDataToArray(AnnulusData[] valueArray)
	{
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		List<float> list5 = new List<float>();
		List<float> list6 = new List<float>();
		for (int i = 0; i < valueArray.Length; i++)
		{
			list.Add(valueArray[i].CenterX);
			list2.Add(valueArray[i].CenterY);
			list3.Add(valueArray[i].InnerRadius);
			list4.Add(valueArray[i].OuterRadius);
			list5.Add(valueArray[i].StartAngle);
			list6.Add(valueArray[i].AngleExtend);
		}
		AnnulusArrayData annulusArrayData = new AnnulusArrayData();
		annulusArrayData.Count = valueArray.Length;
		annulusArrayData.CenterXArray = list.ToArray();
		annulusArrayData.CenterYArray = list2.ToArray();
		annulusArrayData.InnerRadiusArray = list3.ToArray();
		annulusArrayData.OuterRadiusArray = list4.ToArray();
		annulusArrayData.StartAngleArray = list5.ToArray();
		annulusArrayData.AngleExtendArray = list6.ToArray();
		return annulusArrayData;
	}

	public static AnnulusData[] AnnulusArrayToData(AnnulusArrayData valueArray)
	{
		AnnulusData[] array = new AnnulusData[valueArray.Count];
		for (int i = 0; i < valueArray.Count; i++)
		{
			array[i] = new AnnulusData();
			array[i].CenterX = valueArray.CenterXArray[i];
			array[i].CenterY = valueArray.CenterYArray[i];
			array[i].InnerRadius = valueArray.InnerRadiusArray[i];
			array[i].OuterRadius = valueArray.OuterRadiusArray[i];
			array[i].StartAngle = valueArray.StartAngleArray[i];
			array[i].AngleExtend = valueArray.AngleExtendArray[i];
		}
		return array;
	}

	public static int PolygonDataToArray(PolygonData[] valueArray, ref PolygonArrayData roiPolygonArray)
	{
		List<int> list = new List<int>();
		float[][] array = new float[valueArray.Length][];
		float[][] array2 = new float[valueArray.Length][];
		for (int i = 0; i < valueArray.Length; i++)
		{
			if (valueArray[i].PointXArray == null || valueArray[i].PointYArray == null || valueArray[i].PointXArray.Length != valueArray[i].PointNum || valueArray[i].PointYArray.Length != valueArray[i].PointNum)
			{
				return -536870911;
			}
			list.Add(valueArray[i].PointNum);
			array[i] = valueArray[i].PointXArray;
			array2[i] = valueArray[i].PointYArray;
		}
		roiPolygonArray = new PolygonArrayData();
		roiPolygonArray.Count = valueArray.Length;
		roiPolygonArray.PointNumArray = list.ToArray();
		roiPolygonArray.PointsXArray = array;
		roiPolygonArray.PointsYArray = array2;
		return 0;
	}

	public static PolygonData[] PolygonArrayToData(PolygonArrayData roiPolygonArray)
	{
		PolygonData[] array = new PolygonData[roiPolygonArray.Count];
		for (int i = 0; i < roiPolygonArray.Count; i++)
		{
			array[i] = new PolygonData();
			array[i].PointNum = roiPolygonArray.PointNumArray[i];
			array[i].PointXArray = roiPolygonArray.PointsXArray[i];
			array[i].PointYArray = roiPolygonArray.PointsYArray[i];
		}
		return array;
	}

	public static FixtureArrayData FixtureDataToArray(FixtureData[] valueArray)
	{
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		List<float> list5 = new List<float>();
		List<float> list6 = new List<float>();
		List<float> list7 = new List<float>();
		List<float> list8 = new List<float>();
		List<float> list9 = new List<float>();
		List<float> list10 = new List<float>();
		for (int i = 0; i < valueArray.Length; i++)
		{
			list.Add(valueArray[i].InitPointX);
			list2.Add(valueArray[i].InitPointY);
			list3.Add(valueArray[i].InitAngle);
			list4.Add(valueArray[i].InitScaleX);
			list5.Add(valueArray[i].InitScaleY);
			list6.Add(valueArray[i].RunPointX);
			list7.Add(valueArray[i].RunPointY);
			list8.Add(valueArray[i].RunAngle);
			list9.Add(valueArray[i].RunScaleX);
			list10.Add(valueArray[i].RunScaleY);
		}
		FixtureArrayData fixtureArrayData = new FixtureArrayData();
		fixtureArrayData.Count = valueArray.Length;
		fixtureArrayData.InitPointXArray = list.ToArray();
		fixtureArrayData.InitPointYArray = list2.ToArray();
		fixtureArrayData.InitAngleArray = list3.ToArray();
		fixtureArrayData.InitScaleXArray = list4.ToArray();
		fixtureArrayData.InitScaleYArray = list5.ToArray();
		fixtureArrayData.RunPointXArray = list6.ToArray();
		fixtureArrayData.RunPointYArray = list7.ToArray();
		fixtureArrayData.RunAngleArray = list8.ToArray();
		fixtureArrayData.RunScaleXArray = list9.ToArray();
		fixtureArrayData.RunScaleYArray = list10.ToArray();
		return fixtureArrayData;
	}

	public static FixtureData[] FixtureArrayToData(FixtureArrayData valueArray)
	{
		FixtureData[] array = new FixtureData[valueArray.Count];
		for (int i = 0; i < valueArray.Count; i++)
		{
			array[i] = new FixtureData();
			array[i].InitPointX = valueArray.InitPointXArray[i];
			array[i].InitPointY = valueArray.InitPointYArray[i];
			array[i].InitAngle = valueArray.InitAngleArray[i];
			array[i].InitScaleX = valueArray.InitScaleXArray[i];
			array[i].InitScaleY = valueArray.InitScaleYArray[i];
			array[i].RunPointX = valueArray.RunPointXArray[i];
			array[i].RunPointY = valueArray.RunPointYArray[i];
			array[i].RunAngle = valueArray.RunAngleArray[i];
			array[i].RunScaleX = valueArray.RunScaleXArray[i];
			array[i].RunScaleY = valueArray.RunScaleYArray[i];
		}
		return array;
	}
}
