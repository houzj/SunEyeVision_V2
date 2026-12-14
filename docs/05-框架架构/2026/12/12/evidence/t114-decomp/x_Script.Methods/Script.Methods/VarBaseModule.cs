using System;
using Script.Algorithm;

namespace Script.Methods;

public class VarBaseModule : ModuleBase
{
	private VarAlgorithm varAlgorithm;

	public VarBaseModule(int varModuleid, int nOwnerModuleID)
	{
		ModuleID = varModuleid;
		varAlgorithm = new VarAlgorithm
		{
			nVarModuleID = varModuleid,
			nShellModuleID = nOwnerModuleID
		};
	}

	public int SetVarValueString(string varName, string varValue)
	{
		return varAlgorithm.SetVarValueString(varName, varValue);
	}

	public int GetVarValueString(string varName, ref string varValue)
	{
		return varAlgorithm.GetVarValueString(varName, ref varValue);
	}

	public int SetVarInt(string varName, int[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarInt(varName, valueArray);
	}

	public int SetVarFloat(string varName, float[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarFloat(varName, valueArray);
	}

	public int SetVarString(string varName, string[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarString(varName, valueArray);
	}

	public int SetVarByte(string varName, byte[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarByte(varName, valueArray);
	}

	public int SetVarImage(string varName, ImageData stImageData)
	{
		if (varAlgorithm == null || stImageData == null)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarImage(varName, stImageData.Buffer, stImageData.Width, stImageData.Height, Convert.ToInt32(stImageData.PixelFormat));
	}

	public int SetVarPoint(string varName, PointData[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarPoint(varName, DataConvert.PointDataToArray(valueArray));
	}

	public int SetVarBox(string varName, RoiboxData[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarRoiBox(varName, DataConvert.RoiboxDataToArray(valueArray));
	}

	public int SetVarAnnulus(string varName, AnnulusData[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarAnnulus(varName, DataConvert.AnnulusDataToArray(valueArray));
	}

	public int SetVarCircle(string varName, CircleData[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarCircle(varName, DataConvert.CircleDataToArray(valueArray));
	}

	public int SetVarEllipse(string varName, EllipseData[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarEllipse(varName, DataConvert.EllipseDataToArray(valueArray));
	}

	public int SetVarLine(string varName, LineData[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarLine(varName, DataConvert.LineDataToArray(valueArray));
	}

	public int SetVarRect(string varName, RectData[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarRect(varName, DataConvert.RectDataToArray(valueArray));
	}

	public int SetVarPointset(string varName, byte[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarPointset(varName, valueArray);
	}

	public int SetVarFixture(string varName, FixtureData[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return varAlgorithm.SetVarFixture(varName, DataConvert.FixtureDataToArray(valueArray));
	}

	public int SetVarPolygon(string varName, PolygonData[] valueArray)
	{
		if (varAlgorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		PolygonArrayData roiPolygonArray = null;
		int num = DataConvert.PolygonDataToArray(valueArray, ref roiPolygonArray);
		if (num != 0)
		{
			return num;
		}
		return varAlgorithm.SetVarPolygon(varName, roiPolygonArray);
	}

	public int GetVarInt(string varName, ref int[] intArray)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		return varAlgorithm.GetVarInt(varName, ref intArray);
	}

	public int GetVarFloat(string varName, ref float[] floatArray)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		return varAlgorithm.GetVarFloat(varName, ref floatArray);
	}

	public int GetVarString(string varName, ref string[] stringArray)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		return varAlgorithm.GetVarString(varName, ref stringArray);
	}

	public int GetVarByte(string varName, ref byte[] bytesData)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		return varAlgorithm.GetVarByte(varName, ref bytesData);
	}

	public int GetVarImage(string varName, ref ImageData stImageData)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		byte[] imageBuffer = null;
		int nWidth = -1;
		int nHeight = -1;
		int nPxiFormat = -1;
		int varImage = varAlgorithm.GetVarImage(varName, ref imageBuffer, ref nWidth, ref nHeight, ref nPxiFormat);
		if (varImage != 0)
		{
			return varImage;
		}
		stImageData = new ImageData();
		stImageData.Buffer = imageBuffer;
		stImageData.Width = nWidth;
		stImageData.Height = nHeight;
		stImageData.PixelFormat = (ImagePixelFormate)nPxiFormat;
		return varImage;
	}

	public int GetVarPoint(string varName, ref PointData[] pointList)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		PointArrayData pointList2 = new PointArrayData();
		int varPoint = varAlgorithm.GetVarPoint(varName, ref pointList2);
		if (varPoint != 0)
		{
			return varPoint;
		}
		pointList = DataConvert.PointArrayToData(pointList2);
		return varPoint;
	}

	public int GetVarCircle(string varName, ref CircleData[] stCircle)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		CircleArrayData stCircle2 = new CircleArrayData();
		int varCircle = varAlgorithm.GetVarCircle(varName, ref stCircle2);
		if (varCircle != 0)
		{
			return varCircle;
		}
		stCircle = DataConvert.CircleArrayToData(stCircle2);
		return varCircle;
	}

	public int GetVarEllipse(string varName, ref EllipseData[] stEllipse)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		EllipseArrayData stEllipse2 = new EllipseArrayData();
		int varEllipse = varAlgorithm.GetVarEllipse(varName, ref stEllipse2);
		if (varEllipse != 0)
		{
			return varEllipse;
		}
		stEllipse = DataConvert.EllipseArrayToData(stEllipse2);
		return varEllipse;
	}

	public int GetVarLine(string varName, ref LineData[] stLine)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		LineArrayData stLine2 = new LineArrayData();
		int varLine = varAlgorithm.GetVarLine(varName, ref stLine2);
		if (varLine != 0)
		{
			return varLine;
		}
		stLine = DataConvert.LineArrayToData(stLine2);
		return varLine;
	}

	public int GetVarBox(string varName, ref RoiboxData[] stRoiBox)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		RoiBoxArrayData stRoiBox2 = new RoiBoxArrayData();
		int varRoiBox = varAlgorithm.GetVarRoiBox(varName, ref stRoiBox2);
		if (varRoiBox != 0)
		{
			return varRoiBox;
		}
		stRoiBox = DataConvert.RoiboxArrayToData(stRoiBox2);
		return varRoiBox;
	}

	public int GetVarRect(string varName, ref RectData[] stRect)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		RectArrayData stRectF = new RectArrayData();
		int varRect = varAlgorithm.GetVarRect(varName, ref stRectF);
		if (varRect != 0)
		{
			return varRect;
		}
		stRect = DataConvert.RectArrayToData(stRectF);
		return varRect;
	}

	public int GetVarAnnulus(string varName, ref AnnulusData[] stAnnulus)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		AnnulusArrayData stAnnulus2 = new AnnulusArrayData();
		int varAnnulus = varAlgorithm.GetVarAnnulus(varName, ref stAnnulus2);
		if (varAnnulus != 0)
		{
			return varAnnulus;
		}
		stAnnulus = DataConvert.AnnulusArrayToData(stAnnulus2);
		return varAnnulus;
	}

	public int GetVarPointset(string varName, ref byte[] byteArray)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		return varAlgorithm.GetVarPointset(varName, ref byteArray);
	}

	public int GetVarFixture(string varName, ref FixtureData[] stFixtureData)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		FixtureArrayData fixtureArray = new FixtureArrayData();
		int varFixture = varAlgorithm.GetVarFixture(varName, ref fixtureArray);
		if (varFixture != 0)
		{
			return varFixture;
		}
		stFixtureData = DataConvert.FixtureArrayToData(fixtureArray);
		return varFixture;
	}

	public int GetVarPolygon(string varName, ref PolygonData[] polygonData)
	{
		if (varAlgorithm == null)
		{
			return -536870911;
		}
		PolygonArrayData polygonArray = new PolygonArrayData();
		int varPolygon = varAlgorithm.GetVarPolygon(varName, ref polygonArray);
		if (varPolygon != 0)
		{
			return varPolygon;
		}
		polygonData = DataConvert.PolygonArrayToData(polygonArray);
		return varPolygon;
	}
}
