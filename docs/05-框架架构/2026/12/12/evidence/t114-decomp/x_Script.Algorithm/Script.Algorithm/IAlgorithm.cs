using System;

namespace Script.Algorithm;

public interface IAlgorithm
{
	int ModuleID { get; }

	void Dispose();

	void SetInOutputHandle(long input, long output);

	void SetData(string key, object obj);

	int GetObjectValue(string paramKey, int type, int index, ref object paramValue, ref int arrayCount, int moduleId = -1);

	int GetFloatArrayValue(string paramKey, ref float[] paramValue);

	int GetIntArrayValue(string paramKey, ref int[] paramValue);

	int GetObjectArrayValue(string paramKey, int type, ref string[] paramValue, int moduleId = -1);

	int SetObjectValue(int index, int type, string paramKey, object paramValue);

	int SetBasicArrayValue(int type, string paramKey, object paramValue);

	int SetImageData(string paramKey, int type, byte[] imageBuffer, int nWidth, int nHeight, int nPxiFormat);

	int GetImageData(string paramKey, int type, ref byte[] imageBuffer, ref int nWidth, ref int nHeight, ref int nPxiFormat);

	int SetRoiBoxData(string paramKey, int type, int index, float fCenterX, float fCenterY, float fWidth, float fHeight, float fAngle);

	int GetRoiBoxData(string paramKey, int type, ref float fCenterX, ref float fCenterY, ref float fWidth, ref float fHeight, ref float fAngle);

	int SetObjectValueForModule(int ModuleID, string paramName, string paramValue, int valuetype);

	int GetObjectArrayValueForModule(int moduleId, int index, string paramKey, ref int nType, ref Array paramValue);

	int GetModuleParamValue(int ModuleID, string paramName, ref string paramValue);

	int SetRoiBoxArrayData(string paramKey, RoiBoxArrayData roiBoxArray);

	int GetRoiBoxArrayData(string paramKey, ref RoiBoxArrayData roiBoxArray);

	int SetAnnulusArrayData(string paramKey, AnnulusArrayData annulusArray);

	int GetAnnulusArrayData(string paramKey, ref AnnulusArrayData annulusArray);

	int SetPolygonArrayData(string paramKey, PolygonArrayData polygonArray);

	int GetPolygonArrayData(string paramKey, ref PolygonArrayData polygonArray);

	int SetPointArrayData(string paramKey, PointArrayData pointArray);

	int GetPointArrayData(string paramKey, ref PointArrayData pointArray);

	int SetLineArrayData(string paramKey, LineArrayData lineArray);

	int GetLineArrayData(string paramKey, ref LineArrayData lineArray);

	int SetFixtureArrayData(string paramKey, FixtureArrayData fixtureArray);

	int GetFixtureArrayData(string paramKey, ref FixtureArrayData fixtureArray);

	int SetCircleArrayData(string paramKey, CircleArrayData circleArray);

	int GetCircleArrayData(string paramKey, ref CircleArrayData circleArray);

	int SetRectArrayData(string paramKey, RectArrayData rectArray);

	int GetRectArrayData(string paramKey, ref RectArrayData rectArray);

	int SetEllipseArrayData(string paramKey, EllipseArrayData ellipseArray);

	int GetEllipseArrayData(string paramKey, ref EllipseArrayData ellipseArray);

	int SetPointsetData(string paramKey, byte[] pointset);

	int GetPointsetData(string paramKey, ref byte[] pointset);

	int GetLocalVarModuleID(ref int nVarID);
}
