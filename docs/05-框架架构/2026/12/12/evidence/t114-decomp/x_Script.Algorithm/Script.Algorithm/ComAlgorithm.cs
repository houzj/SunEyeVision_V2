using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Script.Algorithm;

public class ComAlgorithm : IAlgorithm
{
	private IntPtr InputPtr = IntPtr.Zero;

	private IntPtr OutputPtr = IntPtr.Zero;

	private SharedMemoryCfg objMemoryCfg = null;

	private Dictionary<string, ImageIoName> objImageDict = new Dictionary<string, ImageIoName>();

	private Dictionary<string, RoiBoxIoName> objRoiBoxDict = new Dictionary<string, RoiBoxIoName>();

	private Dictionary<string, AnnulusIoName> objAnnulusDict = new Dictionary<string, AnnulusIoName>();

	private Dictionary<string, PolygonIoName> objPolygonDict = new Dictionary<string, PolygonIoName>();

	private Dictionary<string, PointIoName> objPointDict = new Dictionary<string, PointIoName>();

	private Dictionary<string, LineIoName> objLineDict = new Dictionary<string, LineIoName>();

	private Dictionary<string, FixtureIoName> objFixtureDict = new Dictionary<string, FixtureIoName>();

	private Dictionary<string, CircleIoName> objCircleDict = new Dictionary<string, CircleIoName>();

	private Dictionary<string, RectIoName> objRectDict = new Dictionary<string, RectIoName>();

	private Dictionary<string, EllipseIoName> objEllipseDict = new Dictionary<string, EllipseIoName>();

	private Dictionary<string, int> objImageOutUseCount = new Dictionary<string, int>();

	private Dictionary<string, IntptrInfo> dictImagePtr = new Dictionary<string, IntptrInfo>();

	public int m_nModuleID { get; set; }

	public int ModuleID => m_nModuleID;

	public void SetInOutputHandle(long input, long output)
	{
		InputPtr = (IntPtr)input;
		OutputPtr = (IntPtr)output;
	}

	public void Dispose()
	{
		ClearMemory();
	}

	public void ClearMemory()
	{
		objImageDict.Clear();
		objRoiBoxDict.Clear();
		objAnnulusDict.Clear();
		objPolygonDict.Clear();
		objPointDict.Clear();
		objLineDict.Clear();
		objFixtureDict.Clear();
		objCircleDict.Clear();
		objRectDict.Clear();
		objEllipseDict.Clear();
		objImageOutUseCount.Clear();
		objMemoryCfg = null;
		foreach (KeyValuePair<string, IntptrInfo> item in dictImagePtr)
		{
			if (item.Value.dataInptr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(item.Value.dataInptr);
				item.Value.dataInptr = IntPtr.Zero;
			}
		}
	}

	public void SetMemoryCfgObj(SharedMemoryCfg memoryCfg)
	{
		objMemoryCfg = memoryCfg;
	}

	public void SetData(string key, object obj)
	{
		switch (key)
		{
		case "image":
			if (obj != null)
			{
				objImageDict = new Dictionary<string, ImageIoName>((Dictionary<string, ImageIoName>)obj);
			}
			objImageOutUseCount.Clear();
			break;
		case "roibox":
			if (obj != null)
			{
				objRoiBoxDict = new Dictionary<string, RoiBoxIoName>((Dictionary<string, RoiBoxIoName>)obj);
			}
			break;
		case "roiannulus":
			if (obj != null)
			{
				objAnnulusDict = new Dictionary<string, AnnulusIoName>((Dictionary<string, AnnulusIoName>)obj);
			}
			break;
		case "roipolygon":
			if (obj != null)
			{
				objPolygonDict = new Dictionary<string, PolygonIoName>((Dictionary<string, PolygonIoName>)obj);
			}
			break;
		case "point":
			if (obj != null)
			{
				objPointDict = new Dictionary<string, PointIoName>((Dictionary<string, PointIoName>)obj);
			}
			break;
		case "line":
			if (obj != null)
			{
				objLineDict = new Dictionary<string, LineIoName>((Dictionary<string, LineIoName>)obj);
			}
			break;
		case "fixture":
			if (obj != null)
			{
				objFixtureDict = new Dictionary<string, FixtureIoName>((Dictionary<string, FixtureIoName>)obj);
			}
			break;
		case "circle":
			if (obj != null)
			{
				objCircleDict = new Dictionary<string, CircleIoName>((Dictionary<string, CircleIoName>)obj);
			}
			break;
		case "rect":
			if (obj != null)
			{
				objRectDict = new Dictionary<string, RectIoName>((Dictionary<string, RectIoName>)obj);
			}
			break;
		case "ellipse":
			if (obj != null)
			{
				objEllipseDict = new Dictionary<string, EllipseIoName>((Dictionary<string, EllipseIoName>)obj);
			}
			break;
		}
	}

	public int GetObjectValue(string paramKey, int type, int index, ref object paramValue, ref int arrayCount, int moduleId = -1)
	{
		int num = 0;
		switch (type)
		{
		case 0:
		{
			int nValue = 0;
			num = ScriptNativeMethods.GetIntValue(InputPtr, paramKey, index, ref nValue, ref arrayCount);
			if (num == 0)
			{
				paramValue = nValue.ToString();
			}
			break;
		}
		case 1:
		{
			float fValue = 0f;
			num = ScriptNativeMethods.GetFloatValue(InputPtr, paramKey, index, ref fValue, ref arrayCount);
			if (num == 0)
			{
				paramValue = fValue.ToString();
			}
			break;
		}
		case 2:
		{
			string strValue = "";
			num = ScriptNativeMethods.GetStringValue(InputPtr, paramKey, index, ref strValue, ref arrayCount);
			if (num == 0)
			{
				paramValue = strValue;
			}
			break;
		}
		case 3:
		{
			byte[] arrayValue2 = new byte[0];
			num = ScriptNativeMethods.GetBytesValue(InputPtr, paramKey, index, ref arrayValue2, ref arrayCount);
			if (num == 0)
			{
				paramValue = arrayValue2;
			}
			break;
		}
		case 4:
		{
			byte[] arrayValue = new byte[0];
			num = ScriptNativeMethods.GetImageValue(InputPtr, paramKey, index, ref arrayValue, ref arrayCount);
			if (num == 0)
			{
				paramValue = arrayValue;
			}
			break;
		}
		}
		return num;
	}

	public int GetFloatArrayValue(string paramKey, ref float[] paramValue)
	{
		int index = 0;
		int nCount = 0;
		return ScriptNativeMethods.GetFloatArrayValue(InputPtr, paramKey, index, ref paramValue, ref nCount);
	}

	public int GetIntArrayValue(string paramKey, ref int[] paramValue)
	{
		int index = 0;
		int nCount = 0;
		return ScriptNativeMethods.GetIntArrayValue(InputPtr, paramKey, index, ref paramValue, ref nCount);
	}

	public int GetObjectArrayValue(string paramKey, int type, ref string[] paramValue, int moduleId = -1)
	{
		int num = 0;
		List<string> list = new List<string>();
		int num2 = 0;
		int nCount = 0;
		if (type == 2)
		{
			do
			{
				string strValue = "";
				num = ScriptNativeMethods.GetStringValue(InputPtr, paramKey, num2, ref strValue, ref nCount);
				if (num == 0)
				{
					list.Add(strValue);
					num2++;
					continue;
				}
				break;
			}
			while (num2 < nCount);
			paramValue = list.ToArray();
		}
		return num;
	}

	public int SetBasicArrayValue(int type, string paramKey, object paramValue)
	{
		int result = 0;
		if (paramValue == null)
		{
			return -536870911;
		}
		switch (type)
		{
		case 0:
			result = ScriptNativeMethods.SetIntArrayValue(OutputPtr, paramKey, (int[])paramValue);
			break;
		case 1:
			result = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, paramKey, (float[])paramValue);
			break;
		}
		return result;
	}

	public int SetObjectValue(int index, int type, string paramKey, object paramValue)
	{
		int result = 0;
		if (string.IsNullOrEmpty(paramKey) || paramValue == null)
		{
			LogHelper.Error("param is error");
			return -536870911;
		}
		switch (type)
		{
		case 0:
			result = ScriptNativeMethods.SetIntValue(OutputPtr, paramKey, index, int.Parse((string)paramValue));
			break;
		case 1:
			result = ScriptNativeMethods.SetFloatValue(OutputPtr, paramKey, index, float.Parse((string)paramValue));
			break;
		case 2:
			result = ScriptNativeMethods.SetStringValue(OutputPtr, paramKey, index, (string)paramValue);
			break;
		case 3:
		{
			IntPtr zero = IntPtr.Zero;
			byte[] byteValue = (byte[])paramValue;
			if (dictImagePtr.ContainsKey(paramKey))
			{
				IntptrInfo intptrInfo = dictImagePtr[paramKey];
				if (byteValue.Length > intptrInfo.nSize)
				{
					if (intptrInfo.dataInptr != IntPtr.Zero)
					{
						Marshal.FreeHGlobal(intptrInfo.dataInptr);
						intptrInfo.dataInptr = IntPtr.Zero;
					}
					intptrInfo.dataInptr = Marshal.AllocHGlobal(byteValue.Length);
					intptrInfo.nSize = byteValue.Length;
				}
				zero = intptrInfo.dataInptr;
			}
			else
			{
				IntptrInfo intptrInfo2 = new IntptrInfo();
				intptrInfo2.dataInptr = Marshal.AllocHGlobal(byteValue.Length);
				intptrInfo2.nSize = byteValue.Length;
				dictImagePtr.Add(paramKey, intptrInfo2);
				zero = intptrInfo2.dataInptr;
			}
			Marshal.Copy(byteValue, 0, zero, byteValue.Length);
			result = ScriptNativeMethods.SetBytesValue(OutputPtr, paramKey, index, zero, byteValue.Length);
			break;
		}
		case 4:
		{
			IntPtr zero = IntPtr.Zero;
			byte[] byteValue = (byte[])paramValue;
			result = ScriptNativeMethods.SetImageValueEx(m_nModuleID, OutputPtr, paramKey, byteValue, 0);
			break;
		}
		}
		return result;
	}

	public int SetImageBaseData(string paramKey, object paramValue, int nUseCount)
	{
		IntPtr zero = IntPtr.Zero;
		byte[] array = (byte[])paramValue;
		IntPtr ptrMemory = IntPtr.Zero;
		string strSharedName = "";
		if (objMemoryCfg != null)
		{
			int num = objMemoryCfg.AllocateSharedMemory(m_nModuleID, (uint)array.Length, ref ptrMemory, ref strSharedName, nUseCount);
			if (num == 0)
			{
				num = ScriptNativeMethods.SetImageValueOwnerMemory(m_nModuleID, OutputPtr, paramKey, array, ptrMemory, strSharedName);
			}
			return num;
		}
		LogHelper.Error("objMemoryCfg is null");
		return -536870910;
	}

	public int SetImageData(string paramKey, int type, byte[] imageBuffer, int nWidth, int nHeight, int nPxiFormat)
	{
		if (!objImageDict.ContainsKey(paramKey) || imageBuffer == null || imageBuffer.Length <= 0)
		{
			return -536870911;
		}
		int num = 0;
		if (!objImageOutUseCount.ContainsKey(paramKey))
		{
			objImageOutUseCount.Add(paramKey, objImageOutUseCount.Count);
		}
		num = SetImageBaseData(objImageDict[paramKey].ImageDataName, imageBuffer, objImageOutUseCount[paramKey]);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetIntValue(OutputPtr, objImageDict[paramKey].WidthName, 0, nWidth);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetIntValue(OutputPtr, objImageDict[paramKey].HeightName, 0, nHeight);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetIntValue(OutputPtr, objImageDict[paramKey].FormatName, 0, nPxiFormat);
		if (num != 0)
		{
			return num;
		}
		return num;
	}

	public int GetImageData(string paramKey, int type, ref byte[] imageBuffer, ref int nWidth, ref int nHeight, ref int nPxiFormat)
	{
		if (!objImageDict.ContainsKey(paramKey))
		{
			return -536870911;
		}
		int nCount = 0;
		object obj = new object();
		int num = 0;
		num = ScriptNativeMethods.GetImageValue(InputPtr, objImageDict[paramKey].ImageDataName, 0, ref imageBuffer, ref nCount);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.GetIntValue(InputPtr, objImageDict[paramKey].WidthName, 0, ref nWidth, ref nCount);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.GetIntValue(InputPtr, objImageDict[paramKey].HeightName, 0, ref nHeight, ref nCount);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.GetIntValue(InputPtr, objImageDict[paramKey].FormatName, 0, ref nPxiFormat, ref nCount);
		if (num != 0)
		{
			return num;
		}
		return 0;
	}

	public int SetRoiBoxData(string paramKey, int type, int index, float fCenterX, float fCenterY, float fWidth, float fHeight, float fAngle)
	{
		if (!objRoiBoxDict.ContainsKey(paramKey))
		{
			return -536870911;
		}
		int num = 0;
		num = ScriptNativeMethods.SetFloatValue(OutputPtr, objRoiBoxDict[paramKey].CenterXName, index, fCenterX);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatValue(OutputPtr, objRoiBoxDict[paramKey].CenterYName, index, fCenterY);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatValue(OutputPtr, objRoiBoxDict[paramKey].WidthName, index, fWidth);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatValue(OutputPtr, objRoiBoxDict[paramKey].HeightName, index, fHeight);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatValue(OutputPtr, objRoiBoxDict[paramKey].AngleName, index, fAngle);
		if (num != 0)
		{
			return num;
		}
		return num;
	}

	public int GetRoiBoxData(string paramKey, int type, ref float fCenterX, ref float fCenterY, ref float fWidth, ref float fHeight, ref float fAngle)
	{
		if (!objRoiBoxDict.ContainsKey(paramKey))
		{
			return -536870911;
		}
		int nCount = 0;
		object obj = new object();
		int num = 0;
		num = ScriptNativeMethods.GetFloatValue(InputPtr, objRoiBoxDict[paramKey].CenterXName, 0, ref fCenterX, ref nCount);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.GetFloatValue(InputPtr, objRoiBoxDict[paramKey].CenterYName, 0, ref fCenterY, ref nCount);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.GetFloatValue(InputPtr, objRoiBoxDict[paramKey].WidthName, 0, ref fWidth, ref nCount);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.GetFloatValue(InputPtr, objRoiBoxDict[paramKey].HeightName, 0, ref fHeight, ref nCount);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.GetFloatValue(InputPtr, objRoiBoxDict[paramKey].AngleName, 0, ref fAngle, ref nCount);
		if (num != 0)
		{
			return num;
		}
		return 0;
	}

	public int SetObjectValueForModule(int ModuleID, string paramName, string paramValue, int valuetype)
	{
		if (string.IsNullOrEmpty(paramName) || paramValue == null)
		{
			return -536870911;
		}
		return ScriptNativeMethods.SetParamValueForModule(m_nModuleID, ModuleID, paramName, paramValue, valuetype);
	}

	public int GetModuleParamValue(int ModuleID, string paramName, ref string paramValue)
	{
		if (string.IsNullOrEmpty(paramName))
		{
			return -536870911;
		}
		return ScriptNativeMethods.GetModuleParamValue(m_nModuleID, ModuleID, paramName, ref paramValue);
	}

	public int GetObjectArrayValueForModule(int moduleId, int index, string paramKey, ref int nType, ref Array paramValue)
	{
		bool flag = index == 1;
		int num = 0;
		int nCount = 0;
		int num2 = 0;
		do
		{
			byte[] arrayValue = null;
			num = ScriptNativeMethods.GetByteValueForModule(m_nModuleID, moduleId, paramKey, num2, ref arrayValue, ref nCount, ref nType);
			if (num != 0 || arrayValue == null || arrayValue.Length <= 0)
			{
				break;
			}
			switch (nType)
			{
			case 0:
			case 1:
			case 2:
				if (paramValue == null)
				{
					paramValue = new string[nCount];
				}
				paramValue.SetValue(Encoding.UTF8.GetString(arrayValue), num2);
				break;
			case 3:
			case 4:
				if (paramValue == null)
				{
					paramValue = new byte[nCount][];
				}
				paramValue.SetValue(arrayValue, num2);
				break;
			}
			num2++;
		}
		while (num2 < nCount && flag);
		return num;
	}

	public int SetRoiBoxArrayData(string paramKey, RoiBoxArrayData roiBoxArray)
	{
		if (!objRoiBoxDict.ContainsKey(paramKey) || roiBoxArray == null)
		{
			return -536870911;
		}
		int num = 0;
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objRoiBoxDict[paramKey].CenterXName, roiBoxArray.CenterXArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objRoiBoxDict[paramKey].CenterYName, roiBoxArray.CenterYArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objRoiBoxDict[paramKey].WidthName, roiBoxArray.WidthArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objRoiBoxDict[paramKey].HeightName, roiBoxArray.HeightArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objRoiBoxDict[paramKey].AngleName, roiBoxArray.AngleArray);
		if (num != 0)
		{
			return num;
		}
		return num;
	}

	public int GetRoiBoxArrayData(string paramKey, ref RoiBoxArrayData roiBoxArray)
	{
		if (!objRoiBoxDict.ContainsKey(paramKey))
		{
			return -536870911;
		}
		int num = 0;
		int num2 = 0;
		int nCount = 0;
		float fValue = 0f;
		float fValue2 = 0f;
		float fValue3 = 0f;
		float fValue4 = 0f;
		float fValue5 = 0f;
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		List<float> list5 = new List<float>();
		do
		{
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objRoiBoxDict[paramKey].CenterXName, num2, ref fValue, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objRoiBoxDict[paramKey].CenterYName, num2, ref fValue2, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objRoiBoxDict[paramKey].WidthName, num2, ref fValue3, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objRoiBoxDict[paramKey].HeightName, num2, ref fValue4, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objRoiBoxDict[paramKey].AngleName, num2, ref fValue5, ref nCount);
			if (num != 0)
			{
				break;
			}
			num2++;
			list.Add(fValue);
			list2.Add(fValue2);
			list3.Add(fValue3);
			list4.Add(fValue4);
			list5.Add(fValue5);
		}
		while (num2 < nCount);
		if (roiBoxArray == null)
		{
			roiBoxArray = new RoiBoxArrayData();
		}
		roiBoxArray.Count = nCount;
		roiBoxArray.CenterXArray = list.ToArray();
		roiBoxArray.CenterYArray = list2.ToArray();
		roiBoxArray.WidthArray = list3.ToArray();
		roiBoxArray.HeightArray = list4.ToArray();
		roiBoxArray.AngleArray = list5.ToArray();
		return num;
	}

	public int SetAnnulusArrayData(string paramKey, AnnulusArrayData annulusArray)
	{
		if (!objAnnulusDict.ContainsKey(paramKey) || annulusArray == null)
		{
			return -536870911;
		}
		int num = 0;
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objAnnulusDict[paramKey].CenterXName, annulusArray.CenterXArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objAnnulusDict[paramKey].CenterYName, annulusArray.CenterYArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objAnnulusDict[paramKey].InnerRadiusName, annulusArray.InnerRadiusArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objAnnulusDict[paramKey].OuterRadiusName, annulusArray.OuterRadiusArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objAnnulusDict[paramKey].StartAngleName, annulusArray.StartAngleArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objAnnulusDict[paramKey].AngleExtendName, annulusArray.AngleExtendArray);
		if (num != 0)
		{
			return num;
		}
		return num;
	}

	public int GetAnnulusArrayData(string paramKey, ref AnnulusArrayData annulusArray)
	{
		if (!objAnnulusDict.ContainsKey(paramKey))
		{
			return -536870911;
		}
		int num = 0;
		int num2 = 0;
		int nCount = 0;
		float fValue = 0f;
		float fValue2 = 0f;
		float fValue3 = 0f;
		float fValue4 = 0f;
		float fValue5 = 0f;
		float fValue6 = 0f;
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		List<float> list5 = new List<float>();
		List<float> list6 = new List<float>();
		do
		{
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objAnnulusDict[paramKey].CenterXName, num2, ref fValue, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objAnnulusDict[paramKey].CenterYName, num2, ref fValue2, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objAnnulusDict[paramKey].InnerRadiusName, num2, ref fValue3, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objAnnulusDict[paramKey].OuterRadiusName, num2, ref fValue4, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objAnnulusDict[paramKey].StartAngleName, num2, ref fValue5, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objAnnulusDict[paramKey].AngleExtendName, num2, ref fValue6, ref nCount);
			if (num != 0)
			{
				break;
			}
			num2++;
			list.Add(fValue);
			list2.Add(fValue2);
			list3.Add(fValue3);
			list4.Add(fValue4);
			list5.Add(fValue5);
			list6.Add(fValue6);
		}
		while (num2 < nCount);
		if (annulusArray == null)
		{
			annulusArray = new AnnulusArrayData();
		}
		annulusArray.Count = nCount;
		annulusArray.CenterXArray = list.ToArray();
		annulusArray.CenterYArray = list2.ToArray();
		annulusArray.InnerRadiusArray = list3.ToArray();
		annulusArray.OuterRadiusArray = list4.ToArray();
		annulusArray.StartAngleArray = list5.ToArray();
		annulusArray.AngleExtendArray = list6.ToArray();
		return num;
	}

	public int SetPolygonArrayData(string paramKey, PolygonArrayData polygonArray)
	{
		if (!objPolygonDict.ContainsKey(paramKey) || polygonArray == null || polygonArray.PointNumArray == null || polygonArray.PointsXArray == null || polygonArray.PointsYArray == null)
		{
			return -536870911;
		}
		if (polygonArray.PointNumArray.Length != polygonArray.Count || polygonArray.PointsXArray.Length != polygonArray.Count || polygonArray.PointsYArray.Length != polygonArray.Count)
		{
			return -536870911;
		}
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		for (int i = 0; i < polygonArray.Count; i++)
		{
			if (polygonArray.PointsXArray[i].Length != polygonArray.PointNumArray[i] || polygonArray.PointsYArray[i].Length != polygonArray.PointNumArray[i])
			{
				return -536870911;
			}
			list.AddRange(polygonArray.PointsXArray[i]);
			list2.AddRange(polygonArray.PointsYArray[i]);
		}
		int num = 0;
		num = ScriptNativeMethods.SetIntArrayValue(OutputPtr, objPolygonDict[paramKey].PointNumName, polygonArray.PointNumArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objPolygonDict[paramKey].PointsXName, list.ToArray());
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objPolygonDict[paramKey].PointsYName, list2.ToArray());
		if (num != 0)
		{
			return num;
		}
		return num;
	}

	public int GetPolygonArrayData(string paramKey, ref PolygonArrayData polygonArray)
	{
		if (!objPolygonDict.ContainsKey(paramKey))
		{
			return -536870911;
		}
		int num = 0;
		int num2 = 0;
		int nCount = 0;
		int num3 = 0;
		int nValue = 0;
		float fValue = 0f;
		float fValue2 = 0f;
		List<int> list = new List<int>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		do
		{
			num = ScriptNativeMethods.GetIntValue(InputPtr, objPolygonDict[paramKey].PointNumName, num2, ref nValue, ref nCount);
			if (num != 0)
			{
				break;
			}
			num2++;
			list.Add(nValue);
		}
		while (num2 < nCount);
		if (num != 0)
		{
			return num;
		}
		if (nCount <= 0)
		{
			return -536870888;
		}
		if (polygonArray == null)
		{
			polygonArray = new PolygonArrayData();
		}
		polygonArray.Count = nCount;
		polygonArray.PointNumArray = list.ToArray();
		polygonArray.PointsXArray = new float[nCount][];
		polygonArray.PointsYArray = new float[nCount][];
		num2 = 0;
		nCount = 0;
		do
		{
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objPolygonDict[paramKey].PointsXName, num2, ref fValue, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objPolygonDict[paramKey].PointsYName, num2, ref fValue2, ref nCount);
			if (num != 0)
			{
				break;
			}
			num2++;
			list2.Add(fValue);
			list3.Add(fValue2);
			if (list2.Count == polygonArray.PointNumArray[num3])
			{
				polygonArray.PointsXArray[num3] = list2.ToArray();
				polygonArray.PointsYArray[num3] = list3.ToArray();
				list2.Clear();
				list3.Clear();
				num3++;
			}
		}
		while (num2 < nCount && num3 < polygonArray.Count);
		return num;
	}

	public int SetPointArrayData(string paramKey, PointArrayData pointArray)
	{
		if (!objPointDict.ContainsKey(paramKey) || pointArray == null)
		{
			return -536870911;
		}
		int num = 0;
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objPointDict[paramKey].PointXName, pointArray.PointXArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objPointDict[paramKey].PointYName, pointArray.PointYArray);
		if (num != 0)
		{
			return num;
		}
		return num;
	}

	public int GetPointArrayData(string paramKey, ref PointArrayData pointArray)
	{
		if (!objPointDict.ContainsKey(paramKey))
		{
			return -536870911;
		}
		int num = 0;
		int num2 = 0;
		int nCount = 0;
		float fValue = 0f;
		float fValue2 = 0f;
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		do
		{
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objPointDict[paramKey].PointXName, num2, ref fValue, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objPointDict[paramKey].PointYName, num2, ref fValue2, ref nCount);
			if (num != 0)
			{
				break;
			}
			num2++;
			list.Add(fValue);
			list2.Add(fValue2);
		}
		while (num2 < nCount);
		if (pointArray == null)
		{
			pointArray = new PointArrayData();
		}
		pointArray.Count = nCount;
		pointArray.PointXArray = list.ToArray();
		pointArray.PointYArray = list2.ToArray();
		return num;
	}

	public int SetLineArrayData(string paramKey, LineArrayData lineArray)
	{
		if (!objLineDict.ContainsKey(paramKey) || lineArray == null)
		{
			return -536870911;
		}
		int num = 0;
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objLineDict[paramKey].StartPointXName, lineArray.StartPointXArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objLineDict[paramKey].StartPointYName, lineArray.StartPointYArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objLineDict[paramKey].EndPointXName, lineArray.EndPointXArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objLineDict[paramKey].EndPointYName, lineArray.EndPointYArray);
		if (num != 0)
		{
			return num;
		}
		return num;
	}

	public int GetLineArrayData(string paramKey, ref LineArrayData lineArray)
	{
		if (!objLineDict.ContainsKey(paramKey))
		{
			return -536870911;
		}
		int num = 0;
		int num2 = 0;
		int nCount = 0;
		float fValue = 0f;
		float fValue2 = 0f;
		float fValue3 = 0f;
		float fValue4 = 0f;
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		do
		{
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objLineDict[paramKey].StartPointXName, num2, ref fValue, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objLineDict[paramKey].StartPointYName, num2, ref fValue2, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objLineDict[paramKey].EndPointXName, num2, ref fValue3, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objLineDict[paramKey].EndPointYName, num2, ref fValue4, ref nCount);
			if (num != 0)
			{
				break;
			}
			num2++;
			list.Add(fValue);
			list2.Add(fValue2);
			list3.Add(fValue3);
			list4.Add(fValue4);
		}
		while (num2 < nCount);
		if (lineArray == null)
		{
			lineArray = new LineArrayData();
		}
		lineArray.Count = nCount;
		lineArray.StartPointXArray = list.ToArray();
		lineArray.StartPointYArray = list2.ToArray();
		lineArray.EndPointXArray = list3.ToArray();
		lineArray.EndPointYArray = list4.ToArray();
		return num;
	}

	public int SetFixtureArrayData(string paramKey, FixtureArrayData fixtureArray)
	{
		if (!objFixtureDict.ContainsKey(paramKey) || fixtureArray == null)
		{
			return -536870911;
		}
		int num = 0;
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objFixtureDict[paramKey].InitPointXName, fixtureArray.InitPointXArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objFixtureDict[paramKey].InitPointYName, fixtureArray.InitPointYArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objFixtureDict[paramKey].InitAngleName, fixtureArray.InitAngleArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objFixtureDict[paramKey].InitScaleXName, fixtureArray.InitScaleXArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objFixtureDict[paramKey].InitScaleYName, fixtureArray.InitScaleYArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objFixtureDict[paramKey].RunPointXName, fixtureArray.RunPointXArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objFixtureDict[paramKey].RunPointYName, fixtureArray.RunPointYArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objFixtureDict[paramKey].RunAngleName, fixtureArray.RunAngleArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objFixtureDict[paramKey].RunScaleXName, fixtureArray.RunScaleXArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objFixtureDict[paramKey].RunScaleYName, fixtureArray.RunScaleYArray);
		if (num != 0)
		{
			return num;
		}
		return num;
	}

	public int GetFixtureArrayData(string paramKey, ref FixtureArrayData fixtureArray)
	{
		if (!objFixtureDict.ContainsKey(paramKey))
		{
			return -536870911;
		}
		int num = 0;
		int num2 = 0;
		int nCount = 0;
		float fValue = 0f;
		float fValue2 = 0f;
		float fValue3 = 0f;
		float fValue4 = 0f;
		float fValue5 = 0f;
		float fValue6 = 0f;
		float fValue7 = 0f;
		float fValue8 = 0f;
		float fValue9 = 0f;
		float fValue10 = 0f;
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
		do
		{
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objFixtureDict[paramKey].InitPointXName, num2, ref fValue, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objFixtureDict[paramKey].InitPointYName, num2, ref fValue2, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objFixtureDict[paramKey].InitAngleName, num2, ref fValue3, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objFixtureDict[paramKey].InitScaleXName, num2, ref fValue4, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objFixtureDict[paramKey].InitScaleYName, num2, ref fValue5, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objFixtureDict[paramKey].RunPointXName, num2, ref fValue6, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objFixtureDict[paramKey].RunPointYName, num2, ref fValue7, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objFixtureDict[paramKey].RunAngleName, num2, ref fValue8, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objFixtureDict[paramKey].RunScaleXName, num2, ref fValue9, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objFixtureDict[paramKey].RunScaleYName, num2, ref fValue10, ref nCount);
			if (num != 0)
			{
				break;
			}
			num2++;
			list.Add(fValue);
			list2.Add(fValue2);
			list3.Add(fValue3);
			list4.Add(fValue4);
			list5.Add(fValue5);
			list6.Add(fValue6);
			list7.Add(fValue7);
			list8.Add(fValue8);
			list9.Add(fValue9);
			list10.Add(fValue10);
		}
		while (num2 < nCount);
		if (fixtureArray == null)
		{
			fixtureArray = new FixtureArrayData();
		}
		fixtureArray.Count = nCount;
		fixtureArray.InitPointXArray = list.ToArray();
		fixtureArray.InitPointYArray = list2.ToArray();
		fixtureArray.InitAngleArray = list3.ToArray();
		fixtureArray.InitScaleXArray = list4.ToArray();
		fixtureArray.InitScaleYArray = list5.ToArray();
		fixtureArray.RunPointXArray = list6.ToArray();
		fixtureArray.RunPointYArray = list7.ToArray();
		fixtureArray.RunAngleArray = list8.ToArray();
		fixtureArray.RunScaleXArray = list9.ToArray();
		fixtureArray.RunScaleYArray = list10.ToArray();
		return num;
	}

	public int SetCircleArrayData(string paramKey, CircleArrayData circleArray)
	{
		if (!objCircleDict.ContainsKey(paramKey) || circleArray == null)
		{
			return -536870911;
		}
		int num = 0;
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objCircleDict[paramKey].RadiusName, circleArray.RadiusArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objCircleDict[paramKey].CenterXName, circleArray.CenterXArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objCircleDict[paramKey].CenterYName, circleArray.CenterYArray);
		if (num != 0)
		{
			return num;
		}
		return num;
	}

	public int GetCircleArrayData(string paramKey, ref CircleArrayData circleArray)
	{
		if (!objCircleDict.ContainsKey(paramKey))
		{
			return -536870911;
		}
		int num = 0;
		int num2 = 0;
		int nCount = 0;
		float fValue = 0f;
		float fValue2 = 0f;
		float fValue3 = 0f;
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		do
		{
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objCircleDict[paramKey].RadiusName, num2, ref fValue, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objCircleDict[paramKey].CenterXName, num2, ref fValue2, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objCircleDict[paramKey].CenterYName, num2, ref fValue3, ref nCount);
			if (num != 0)
			{
				break;
			}
			num2++;
			list.Add(fValue);
			list2.Add(fValue2);
			list3.Add(fValue3);
		}
		while (num2 < nCount);
		if (circleArray == null)
		{
			circleArray = new CircleArrayData();
		}
		circleArray.Count = nCount;
		circleArray.RadiusArray = list.ToArray();
		circleArray.CenterXArray = list2.ToArray();
		circleArray.CenterYArray = list3.ToArray();
		return num;
	}

	public int SetRectArrayData(string paramKey, RectArrayData rectArray)
	{
		if (!objRectDict.ContainsKey(paramKey) || rectArray == null)
		{
			return -536870911;
		}
		int num = 0;
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objRectDict[paramKey].CenterXName, rectArray.CenterXArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objRectDict[paramKey].CenterYName, rectArray.CenterYArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objRectDict[paramKey].WidthName, rectArray.WidthArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objRectDict[paramKey].HeightName, rectArray.HeightArray);
		if (num != 0)
		{
			return num;
		}
		return num;
	}

	public int GetRectArrayData(string paramKey, ref RectArrayData rectArray)
	{
		if (!objRectDict.ContainsKey(paramKey))
		{
			return -536870911;
		}
		int num = 0;
		int num2 = 0;
		int nCount = 0;
		float fValue = 0f;
		float fValue2 = 0f;
		float fValue3 = 0f;
		float fValue4 = 0f;
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		do
		{
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objRectDict[paramKey].CenterXName, num2, ref fValue, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objRectDict[paramKey].CenterYName, num2, ref fValue2, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objRectDict[paramKey].WidthName, num2, ref fValue3, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objRectDict[paramKey].HeightName, num2, ref fValue4, ref nCount);
			if (num != 0)
			{
				break;
			}
			num2++;
			list.Add(fValue);
			list2.Add(fValue2);
			list3.Add(fValue3);
			list4.Add(fValue4);
		}
		while (num2 < nCount);
		if (rectArray == null)
		{
			rectArray = new RectArrayData();
		}
		rectArray.Count = nCount;
		rectArray.CenterXArray = list.ToArray();
		rectArray.CenterYArray = list2.ToArray();
		rectArray.WidthArray = list3.ToArray();
		rectArray.HeightArray = list4.ToArray();
		return num;
	}

	public int SetEllipseArrayData(string paramKey, EllipseArrayData ellipseArray)
	{
		if (!objEllipseDict.ContainsKey(paramKey) || ellipseArray == null)
		{
			return -536870911;
		}
		int num = 0;
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objEllipseDict[paramKey].CenterXName, ellipseArray.CenterXArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objEllipseDict[paramKey].CenterYName, ellipseArray.CenterYArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objEllipseDict[paramKey].MajorRadiusName, ellipseArray.MajorRadiusArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objEllipseDict[paramKey].MinorRadiusName, ellipseArray.MinorRadiusArray);
		if (num != 0)
		{
			return num;
		}
		num = ScriptNativeMethods.SetFloatArrayValue(OutputPtr, objEllipseDict[paramKey].AngleName, ellipseArray.AngleArray);
		if (num != 0)
		{
			return num;
		}
		return num;
	}

	public int GetEllipseArrayData(string paramKey, ref EllipseArrayData ellipseArray)
	{
		if (!objEllipseDict.ContainsKey(paramKey))
		{
			return -536870911;
		}
		int num = 0;
		int num2 = 0;
		int nCount = 0;
		float fValue = 0f;
		float fValue2 = 0f;
		float fValue3 = 0f;
		float fValue4 = 0f;
		float fValue5 = 0f;
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		List<float> list3 = new List<float>();
		List<float> list4 = new List<float>();
		List<float> list5 = new List<float>();
		do
		{
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objEllipseDict[paramKey].CenterXName, num2, ref fValue, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objEllipseDict[paramKey].CenterYName, num2, ref fValue2, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objEllipseDict[paramKey].MajorRadiusName, num2, ref fValue3, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objEllipseDict[paramKey].MinorRadiusName, num2, ref fValue4, ref nCount);
			if (num != 0)
			{
				break;
			}
			num = ScriptNativeMethods.GetFloatValue(InputPtr, objEllipseDict[paramKey].AngleName, num2, ref fValue5, ref nCount);
			if (num != 0)
			{
				break;
			}
			num2++;
			list.Add(fValue);
			list2.Add(fValue2);
			list3.Add(fValue3);
			list4.Add(fValue4);
			list5.Add(fValue5);
		}
		while (num2 < nCount);
		if (ellipseArray == null)
		{
			ellipseArray = new EllipseArrayData();
		}
		ellipseArray.Count = nCount;
		ellipseArray.CenterXArray = list.ToArray();
		ellipseArray.CenterYArray = list2.ToArray();
		ellipseArray.MajorRadiusArray = list3.ToArray();
		ellipseArray.MinorRadiusArray = list4.ToArray();
		ellipseArray.AngleArray = list5.ToArray();
		return num;
	}

	public int SetPointsetData(string paramKey, byte[] arrayValue)
	{
		return ScriptNativeMethods.SetPointsetValue(OutputPtr, paramKey, arrayValue);
	}

	public int GetPointsetData(string paramKey, ref byte[] arrayValue)
	{
		return ScriptNativeMethods.GetPointsetValue(InputPtr, paramKey, ref arrayValue);
	}

	public int GetLocalVarModuleID(ref int nVarID)
	{
		return ScriptNativeMethods.GetLocalVarIdByID(m_nModuleID, ref nVarID);
	}
}
