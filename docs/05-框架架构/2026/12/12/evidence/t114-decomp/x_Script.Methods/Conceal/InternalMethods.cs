using System.Collections.Generic;
using Script.Algorithm;
using Script.Methods;

namespace Conceal;

public class InternalMethods
{
	private IAlgorithm Algorithm;

	private Dictionary<string, int[]> _intDataDict = new Dictionary<string, int[]>();

	private Dictionary<string, float[]> _floatDataDict = new Dictionary<string, float[]>();

	private Dictionary<string, string[]> _stringDataDict = new Dictionary<string, string[]>();

	private Dictionary<string, RoiboxData[]> _roiBoxDataDict = new Dictionary<string, RoiboxData[]>();

	private Dictionary<string, AnnulusData[]> _annulusDataDict = new Dictionary<string, AnnulusData[]>();

	private Dictionary<string, PolygonData[]> _polygonDataDict = new Dictionary<string, PolygonData[]>();

	private Dictionary<string, PointData[]> _pointDataDict = new Dictionary<string, PointData[]>();

	private Dictionary<string, LineData[]> _lineDataDict = new Dictionary<string, LineData[]>();

	private Dictionary<string, FixtureData[]> _fixtureDataDict = new Dictionary<string, FixtureData[]>();

	private Dictionary<string, CircleData[]> _circleDataDict = new Dictionary<string, CircleData[]>();

	private Dictionary<string, RectData[]> _rectDataDict = new Dictionary<string, RectData[]>();

	private Dictionary<string, EllipseData[]> _ellipseDataDict = new Dictionary<string, EllipseData[]>();

	private Dictionary<string, byte[]> _contourPointDataDict = new Dictionary<string, byte[]>();

	public void SetAlgorithm(IAlgorithm algorithm)
	{
		Algorithm = algorithm;
	}

	public void Clear()
	{
		_intDataDict.Clear();
		_floatDataDict.Clear();
		_stringDataDict.Clear();
		_roiBoxDataDict.Clear();
		_annulusDataDict.Clear();
		_polygonDataDict.Clear();
		_pointDataDict.Clear();
		_lineDataDict.Clear();
		_fixtureDataDict.Clear();
		_circleDataDict.Clear();
		_rectDataDict.Clear();
		_ellipseDataDict.Clear();
		_contourPointDataDict.Clear();
	}

	public int SetIntArrayValue(string key, int[] valueArray)
	{
		if (Algorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return Algorithm.SetBasicArrayValue(0, RepairName(key), valueArray);
	}

	public int GetIntArrayValue(string paramName, ref int[] intData)
	{
		if (Algorithm == null)
		{
			return -536870911;
		}
		int result = 0;
		if (_intDataDict.ContainsKey(paramName) && _intDataDict[paramName] != null)
		{
			intData = _intDataDict[paramName];
		}
		else
		{
			result = Algorithm.GetIntArrayValue(RepairName(paramName), ref intData);
			_intDataDict[paramName] = intData;
		}
		return result;
	}

	public int SetFloatArrayValue(string key, float[] valueArray)
	{
		if (Algorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return Algorithm.SetBasicArrayValue(1, RepairName(key), valueArray);
	}

	public int GetFloatArrayValue(string paramName, ref float[] floatData)
	{
		if (Algorithm == null)
		{
			return -536870911;
		}
		int result = 0;
		if (_floatDataDict.ContainsKey(paramName) && _floatDataDict[paramName] != null)
		{
			floatData = _floatDataDict[paramName];
		}
		else
		{
			result = Algorithm.GetFloatArrayValue(RepairName(paramName), ref floatData);
			_floatDataDict[paramName] = floatData;
		}
		return result;
	}

	public int SetStringArrayValue(string key, string[] valueArray)
	{
		if (Algorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		int num = 0;
		for (int i = 0; i < valueArray.Length; i++)
		{
			num = Algorithm.SetObjectValue(i, 2, RepairName(key), valueArray[i]);
			if (num != 0)
			{
				break;
			}
		}
		return num;
	}

	public int GetStringArrayValue(string paramName, ref string[] stringData)
	{
		if (Algorithm == null)
		{
			return -536870911;
		}
		int result = 0;
		if (_stringDataDict.ContainsKey(paramName) && _stringDataDict[paramName] != null)
		{
			stringData = _stringDataDict[paramName];
		}
		else
		{
			result = Algorithm.GetObjectArrayValue(RepairName(paramName), 2, ref stringData);
			_stringDataDict[paramName] = stringData;
		}
		return result;
	}

	public int SetRoiBoxArrayValue(string key, RoiboxData[] valueArray)
	{
		if (Algorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return Algorithm.SetRoiBoxArrayData(RepairName(key), DataConvert.RoiboxDataToArray(valueArray));
	}

	public int GetRoiBoxArrayValue(string paramName, ref RoiboxData[] roiBoxData)
	{
		if (Algorithm == null)
		{
			return -536870911;
		}
		int num = 0;
		if (_roiBoxDataDict.ContainsKey(paramName) && _roiBoxDataDict[paramName] != null)
		{
			roiBoxData = _roiBoxDataDict[paramName];
		}
		else
		{
			RoiBoxArrayData roiBoxArray = new RoiBoxArrayData();
			num = Algorithm.GetRoiBoxArrayData(RepairName(paramName), ref roiBoxArray);
			if (num != 0)
			{
				return num;
			}
			roiBoxData = DataConvert.RoiboxArrayToData(roiBoxArray);
			_roiBoxDataDict[paramName] = roiBoxData;
		}
		return num;
	}

	public int SetAnnulusArrayValue(string key, AnnulusData[] valueArray)
	{
		if (Algorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return Algorithm.SetAnnulusArrayData(RepairName(key), DataConvert.AnnulusDataToArray(valueArray));
	}

	public int GetAnnulusArrayValue(string paramName, ref AnnulusData[] annulusData)
	{
		if (Algorithm == null)
		{
			return -536870911;
		}
		int num = 0;
		if (_annulusDataDict.ContainsKey(paramName) && _annulusDataDict[paramName] != null)
		{
			annulusData = _annulusDataDict[paramName];
		}
		else
		{
			AnnulusArrayData annulusArray = new AnnulusArrayData();
			num = Algorithm.GetAnnulusArrayData(RepairName(paramName), ref annulusArray);
			if (num != 0)
			{
				return num;
			}
			annulusData = DataConvert.AnnulusArrayToData(annulusArray);
			_annulusDataDict[paramName] = annulusData;
		}
		return num;
	}

	public int SetPolygonArrayValue(string key, PolygonData[] valueArray)
	{
		if (Algorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		PolygonArrayData roiPolygonArray = null;
		int num = DataConvert.PolygonDataToArray(valueArray, ref roiPolygonArray);
		if (num != 0)
		{
			return num;
		}
		return Algorithm.SetPolygonArrayData(RepairName(key), roiPolygonArray);
	}

	public int GetPolygonArrayValue(string paramName, ref PolygonData[] polygonData)
	{
		if (Algorithm == null)
		{
			return -536870911;
		}
		int num = 0;
		if (_polygonDataDict.ContainsKey(paramName) && _polygonDataDict[paramName] != null)
		{
			polygonData = _polygonDataDict[paramName];
		}
		else
		{
			PolygonArrayData polygonArray = new PolygonArrayData();
			num = Algorithm.GetPolygonArrayData(RepairName(paramName), ref polygonArray);
			if (num != 0)
			{
				return num;
			}
			polygonData = DataConvert.PolygonArrayToData(polygonArray);
			_polygonDataDict[paramName] = polygonData;
		}
		return num;
	}

	public int SetPointArrayValue(string key, PointData[] valueArray)
	{
		if (Algorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return Algorithm.SetPointArrayData(RepairName(key), DataConvert.PointDataToArray(valueArray));
	}

	public int GetPointArrayValue(string paramName, ref PointData[] pointData)
	{
		if (Algorithm == null)
		{
			return -536870911;
		}
		int num = 0;
		if (_pointDataDict.ContainsKey(paramName) && _pointDataDict[paramName] != null)
		{
			pointData = _pointDataDict[paramName];
		}
		else
		{
			PointArrayData pointArray = new PointArrayData();
			num = Algorithm.GetPointArrayData(RepairName(paramName), ref pointArray);
			if (num != 0)
			{
				return num;
			}
			pointData = DataConvert.PointArrayToData(pointArray);
			_pointDataDict[paramName] = pointData;
		}
		return num;
	}

	public int SetLineArrayValue(string key, LineData[] valueArray)
	{
		if (Algorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return Algorithm.SetLineArrayData(RepairName(key), DataConvert.LineDataToArray(valueArray));
	}

	public int GetLineArrayValue(string paramName, ref LineData[] lineData)
	{
		if (Algorithm == null)
		{
			return -536870911;
		}
		int num = 0;
		if (_lineDataDict.ContainsKey(paramName) && _lineDataDict[paramName] != null)
		{
			lineData = _lineDataDict[paramName];
		}
		else
		{
			LineArrayData lineArray = new LineArrayData();
			num = Algorithm.GetLineArrayData(RepairName(paramName), ref lineArray);
			if (num != 0)
			{
				return num;
			}
			lineData = DataConvert.LineArrayToData(lineArray);
			_lineDataDict[paramName] = lineData;
		}
		return num;
	}

	public int SetFixtureArrayValue(string key, FixtureData[] valueArray)
	{
		if (Algorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return Algorithm.SetFixtureArrayData(RepairName(key), DataConvert.FixtureDataToArray(valueArray));
	}

	public int GetFixtureArrayValue(string paramName, ref FixtureData[] fixtureData)
	{
		if (Algorithm == null)
		{
			return -536870911;
		}
		int num = 0;
		if (_fixtureDataDict.ContainsKey(paramName) && _fixtureDataDict[paramName] != null)
		{
			fixtureData = _fixtureDataDict[paramName];
		}
		else
		{
			FixtureArrayData fixtureArray = new FixtureArrayData();
			num = Algorithm.GetFixtureArrayData(RepairName(paramName), ref fixtureArray);
			if (num != 0)
			{
				return num;
			}
			fixtureData = DataConvert.FixtureArrayToData(fixtureArray);
			_fixtureDataDict[paramName] = fixtureData;
		}
		return num;
	}

	public int SetCircleArrayValue(string key, CircleData[] valueArray)
	{
		if (Algorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return Algorithm.SetCircleArrayData(RepairName(key), DataConvert.CircleDataToArray(valueArray));
	}

	public int GetCircleArrayValue(string paramName, ref CircleData[] circleData)
	{
		if (Algorithm == null)
		{
			return -536870911;
		}
		int num = 0;
		if (_circleDataDict.ContainsKey(paramName) && _circleDataDict[paramName] != null)
		{
			circleData = _circleDataDict[paramName];
		}
		else
		{
			CircleArrayData circleArray = new CircleArrayData();
			num = Algorithm.GetCircleArrayData(RepairName(paramName), ref circleArray);
			if (num != 0)
			{
				return num;
			}
			circleData = DataConvert.CircleArrayToData(circleArray);
			_circleDataDict[paramName] = circleData;
		}
		return num;
	}

	public int SetRectArrayValue(string key, RectData[] valueArray)
	{
		if (Algorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return Algorithm.SetRectArrayData(RepairName(key), DataConvert.RectDataToArray(valueArray));
	}

	public int GetRectArrayValue(string paramName, ref RectData[] rectData)
	{
		if (Algorithm == null)
		{
			return -536870911;
		}
		int num = 0;
		if (_rectDataDict.ContainsKey(paramName) && _rectDataDict[paramName] != null)
		{
			rectData = _rectDataDict[paramName];
		}
		else
		{
			RectArrayData rectArray = new RectArrayData();
			num = Algorithm.GetRectArrayData(RepairName(paramName), ref rectArray);
			if (num != 0)
			{
				return num;
			}
			rectData = DataConvert.RectArrayToData(rectArray);
			_rectDataDict[paramName] = rectData;
		}
		return num;
	}

	public int SetEllipseArrayValue(string key, EllipseData[] valueArray)
	{
		if (Algorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return Algorithm.SetEllipseArrayData(RepairName(key), DataConvert.EllipseDataToArray(valueArray));
	}

	public int GetEllipseArrayValue(string paramName, ref EllipseData[] ellipseData)
	{
		if (Algorithm == null)
		{
			return -536870911;
		}
		int num = 0;
		if (_ellipseDataDict.ContainsKey(paramName) && _ellipseDataDict[paramName] != null)
		{
			ellipseData = _ellipseDataDict[paramName];
		}
		else
		{
			EllipseArrayData ellipseArray = new EllipseArrayData();
			num = Algorithm.GetEllipseArrayData(RepairName(paramName), ref ellipseArray);
			if (num != 0)
			{
				return num;
			}
			ellipseData = DataConvert.EllipseArrayToData(ellipseArray);
			_ellipseDataDict[paramName] = ellipseData;
		}
		return num;
	}

	public int SetContourPointArrayValue(string key, byte[] valueArray)
	{
		if (Algorithm == null || valueArray == null || valueArray.Length == 0)
		{
			return -536870911;
		}
		return Algorithm.SetPointsetData(RepairName(key), valueArray);
	}

	public int GetContourPointArrayValue(string paramName, ref byte[] valueArray)
	{
		if (Algorithm == null)
		{
			return -536870911;
		}
		int num = 0;
		if (_contourPointDataDict.ContainsKey(paramName) && _contourPointDataDict[paramName] != null)
		{
			valueArray = _contourPointDataDict[paramName];
		}
		else
		{
			num = Algorithm.GetPointsetData(RepairName(paramName), ref valueArray);
			if (num == 0)
			{
				_contourPointDataDict[paramName] = valueArray;
			}
		}
		return num;
	}

	private static string RepairName(string paraName)
	{
		if (string.IsNullOrEmpty(paraName))
		{
			return paraName;
		}
		if (paraName.Length > 0 && paraName[0] != '%' && paraName[paraName.Length - 1] != '%')
		{
			paraName = "%" + paraName + "%";
		}
		return paraName;
	}
}
