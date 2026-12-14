using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Apps.XmlParser.Variable;

namespace Script.Algorithm;

public class VarAlgorithm
{
	private const int PIXEL_FORMAT_MONO8 = 17301505;

	private const int PIXEL_FORMAT_RGB24 = 35127316;

	public int nVarModuleID { get; set; }

	public int nShellModuleID { get; set; }

	private Dictionary<string, VariableManager.IO_VALUE_TYPE> GetVarIOInfo(string varName)
	{
		VariableManager.IMVS_SUB_VALUE[] stVarValue = null;
		if (ScriptNativeMethods.GetVarSubIOInfo(nVarModuleID, varName, ref stVarValue) == 0 && stVarValue != null)
		{
			Dictionary<string, VariableManager.IO_VALUE_TYPE> dictTmp = new Dictionary<string, VariableManager.IO_VALUE_TYPE>();
			Array.ForEach(stVarValue, (VariableManager.IMVS_SUB_VALUE x) =>
			{
				dictTmp.Add(DataUtil.UTF8GetString(x.chszValueName), x.emValueType);
			});
			return dictTmp;
		}
		return null;
	}

	public int SetVarValueString(string varName, string varValue)
	{
		if (string.IsNullOrEmpty(varName) || varValue == null)
		{
			return -536870911;
		}
		return ScriptNativeMethods.SetVarValueWithNoType(nVarModuleID, varName, varValue);
	}

	public int GetVarValueString(string varName, ref string varValue)
	{
		if (string.IsNullOrEmpty(varName))
		{
			return -536870911;
		}
		return ScriptNativeMethods.GetVarValueWithNoType(nVarModuleID, varName, ref varValue);
	}

	public int SetVarInt(string varName, int[] intArray)
	{
		if (intArray == null || intArray.Length <= 0)
		{
			return -536870911;
		}
		int cb = intArray.Length * 4;
		int result = 0;
		IntPtr intPtr = Marshal.AllocHGlobal(cb);
		try
		{
			Marshal.Copy(intArray, 0, intPtr, intArray.Length);
			result = ScriptNativeMethods.SetVarValue(nVarModuleID, varName, intPtr, intArray.Length);
		}
		catch (Exception ex)
		{
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		finally
		{
			bool flag = 1 == 0;
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return result;
	}

	public int SetVarFloat(string varName, float[] floatArray)
	{
		if (floatArray == null || floatArray.Length <= 0)
		{
			return -536870911;
		}
		int cb = floatArray.Length * 4;
		int result = 0;
		IntPtr intPtr = Marshal.AllocHGlobal(cb);
		try
		{
			Marshal.Copy(floatArray, 0, intPtr, floatArray.Length);
			result = ScriptNativeMethods.SetVarValue(nVarModuleID, varName, intPtr, floatArray.Length);
		}
		catch (Exception ex)
		{
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		finally
		{
			bool flag = 1 == 0;
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return result;
	}

	public int SetVarString(string varName, string[] stringArray)
	{
		if (stringArray == null || stringArray.Length <= 0)
		{
			return -536870911;
		}
		int result = 0;
		IntPtr zero = IntPtr.Zero;
		VariableManager.ByteDataArray[] array = new VariableManager.ByteDataArray[stringArray.Length];
		for (int i = 0; i < stringArray.Length; i++)
		{
			byte[] array2 = DataUtil.UTF8GetBytesPadZero(stringArray[i]);
			array[i].pData = Marshal.AllocHGlobal(array2.Length);
			array[i].nDataLen = (uint)array2.Length;
			Marshal.Copy(array2, 0, array[i].pData, array2.Length);
		}
		List<byte> list = new List<byte>();
		VariableManager.ByteDataArray[] array3 = array;
		foreach (VariableManager.ByteDataArray byteDataArray in array3)
		{
			list.AddRange(DataUtil.Structure2Bytes(byteDataArray));
		}
		zero = Marshal.AllocHGlobal(stringArray.Length * Marshal.SizeOf(typeof(VariableManager.ByteDataArray)));
		Marshal.Copy(list.ToArray(), 0, zero, list.Count);
		try
		{
			result = ScriptNativeMethods.SetVarValue(nVarModuleID, varName, zero, array.Length);
		}
		catch (Exception ex)
		{
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		finally
		{
			for (int i = 0; i < array.Length; i++)
			{
				Marshal.FreeHGlobal(array[i].pData);
				array[i].pData = IntPtr.Zero;
			}
			bool flag = 1 == 0;
			Marshal.FreeHGlobal(zero);
			zero = IntPtr.Zero;
		}
		return result;
	}

	public int SetVarByte(string varName, byte[] stBytesData)
	{
		if (stBytesData == null || stBytesData.Length <= 0)
		{
			return -536870911;
		}
		int result = 0;
		IntPtr zero = IntPtr.Zero;
		zero = Marshal.AllocHGlobal(stBytesData.Length);
		Marshal.Copy(stBytesData, 0, zero, stBytesData.Length);
		try
		{
			result = ScriptNativeMethods.SetVarValue(nVarModuleID, varName, zero, stBytesData.Length);
		}
		catch (Exception ex)
		{
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		finally
		{
			bool flag = 1 == 0;
			Marshal.FreeHGlobal(zero);
			zero = IntPtr.Zero;
		}
		return result;
	}

	public int SetVarImage(string varName, byte[] imageBuffer, int nWidth, int nHeight, int nPxiFormat)
	{
		if (imageBuffer == null || imageBuffer.Length <= 0)
		{
			return -536870911;
		}
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			List<int[]> list = new List<int[]>();
			list.Add(new int[1] { nWidth });
			list.Add(new int[1] { nHeight });
			list.Add(new int[1] { nPxiFormat });
			Dictionary<string, VariableManager.IO_VALUE_TYPE> dictionary = varIOInfo.Where((KeyValuePair<string, VariableManager.IO_VALUE_TYPE> x) => x.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_INT).ToDictionary((KeyValuePair<string, VariableManager.IO_VALUE_TYPE> k) => k.Key, (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> k) => k.Value);
			if (dictionary == null)
			{
				num = -536870888;
				return num;
			}
			num = VariableManager.AssemblySubIOValue(list, dictionary, (IntPtr ptrData, int nlen) => ScriptNativeMethods.SetVarValue(nVarModuleID, varName, ptrData, nlen, nShellModuleID));
			if (num != 0)
			{
				return num;
			}
			Dictionary<string, VariableManager.IO_VALUE_TYPE> dictionary2 = varIOInfo.Where((KeyValuePair<string, VariableManager.IO_VALUE_TYPE> x) => x.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_IMAGE).ToDictionary((KeyValuePair<string, VariableManager.IO_VALUE_TYPE> k) => k.Key, (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> k) => k.Value);
			if (dictionary2 == null)
			{
				num = -536870888;
				return num;
			}
			intPtr = Marshal.AllocHGlobal(imageBuffer.Length);
			if (intPtr == IntPtr.Zero)
			{
				return -536870888;
			}
			Marshal.Copy(imageBuffer, 0, intPtr, imageBuffer.Length);
			List<IntPtrData[]> list2 = new List<IntPtrData[]>();
			list2.Add(new IntPtrData[1]
			{
				new IntPtrData
				{
					ptrData = intPtr,
					nDataLen = (uint)imageBuffer.Length
				}
			});
			num = VariableManager.AssemblySubIOValue(list2, dictionary2, (IntPtr ptrData, int nlen) => ScriptNativeMethods.SetVarValue(nVarModuleID, varName, ptrData, nlen, nShellModuleID));
		}
		catch (Exception ex)
		{
			num = -536870657;
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
		}
		return num;
	}

	public int SetVarPoint(string varName, PointArrayData pointList)
	{
		if (pointList == null)
		{
			return -536870911;
		}
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		try
		{
			List<float[]> list = new List<float[]>();
			list.Add(pointList.PointXArray);
			list.Add(pointList.PointYArray);
			num = VariableManager.AssemblySubIOValue(list, varIOInfo, (IntPtr ptrData, int nlen) => ScriptNativeMethods.SetVarValue(nVarModuleID, varName, ptrData, nlen));
			if (num != 0)
			{
				return num;
			}
		}
		catch (Exception ex)
		{
			num = -536870657;
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		return num;
	}

	public int SetVarRoiBox(string varName, RoiBoxArrayData stRoiBox)
	{
		if (stRoiBox == null)
		{
			return -536870911;
		}
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		try
		{
			List<float[]> list = new List<float[]>();
			list.Add(stRoiBox.CenterXArray);
			list.Add(stRoiBox.CenterYArray);
			list.Add(stRoiBox.WidthArray);
			list.Add(stRoiBox.HeightArray);
			list.Add(stRoiBox.AngleArray);
			num = VariableManager.AssemblySubIOValue(list, varIOInfo, (IntPtr ptrData, int nlen) => ScriptNativeMethods.SetVarValue(nVarModuleID, varName, ptrData, nlen));
			if (num != 0)
			{
				return num;
			}
		}
		catch (Exception ex)
		{
			num = -536870657;
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		return num;
	}

	public int SetVarAnnulus(string varName, AnnulusArrayData stAnnulus)
	{
		if (stAnnulus == null)
		{
			return -536870911;
		}
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		try
		{
			List<float[]> list = new List<float[]>();
			list.Add(stAnnulus.CenterXArray);
			list.Add(stAnnulus.CenterYArray);
			list.Add(stAnnulus.InnerRadiusArray);
			list.Add(stAnnulus.OuterRadiusArray);
			list.Add(stAnnulus.StartAngleArray);
			list.Add(stAnnulus.AngleExtendArray);
			num = VariableManager.AssemblySubIOValue(list, varIOInfo, (IntPtr ptrData, int nlen) => ScriptNativeMethods.SetVarValue(nVarModuleID, varName, ptrData, nlen));
			if (num != 0)
			{
				return num;
			}
		}
		catch (Exception ex)
		{
			num = -536870657;
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		return num;
	}

	public int SetVarCircle(string varName, CircleArrayData stCircle)
	{
		if (stCircle == null)
		{
			return -536870911;
		}
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		try
		{
			List<float[]> list = new List<float[]>();
			list.Add(stCircle.CenterXArray);
			list.Add(stCircle.CenterYArray);
			list.Add(stCircle.RadiusArray);
			num = VariableManager.AssemblySubIOValue(list, varIOInfo, (IntPtr ptrData, int nlen) => ScriptNativeMethods.SetVarValue(nVarModuleID, varName, ptrData, nlen));
			if (num != 0)
			{
				return num;
			}
		}
		catch (Exception ex)
		{
			num = -536870657;
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		return num;
	}

	public int SetVarEllipse(string varName, EllipseArrayData stEllipse)
	{
		if (stEllipse == null)
		{
			return -536870911;
		}
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		try
		{
			List<float[]> list = new List<float[]>();
			list.Add(stEllipse.CenterXArray);
			list.Add(stEllipse.CenterYArray);
			list.Add(stEllipse.MajorRadiusArray);
			list.Add(stEllipse.MinorRadiusArray);
			list.Add(stEllipse.AngleArray);
			num = VariableManager.AssemblySubIOValue(list, varIOInfo, (IntPtr ptrData, int nlen) => ScriptNativeMethods.SetVarValue(nVarModuleID, varName, ptrData, nlen));
			if (num != 0)
			{
				return num;
			}
		}
		catch (Exception ex)
		{
			num = -536870657;
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		return num;
	}

	public int SetVarLine(string varName, LineArrayData stLine)
	{
		if (stLine == null)
		{
			return -536870911;
		}
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		try
		{
			List<float[]> list = new List<float[]>();
			list.Add(stLine.StartPointXArray);
			list.Add(stLine.StartPointYArray);
			list.Add(stLine.EndPointXArray);
			list.Add(stLine.EndPointYArray);
			num = VariableManager.AssemblySubIOValue(list, varIOInfo, (IntPtr ptrData, int nlen) => ScriptNativeMethods.SetVarValue(nVarModuleID, varName, ptrData, nlen));
			if (num != 0)
			{
				return num;
			}
		}
		catch (Exception ex)
		{
			num = -536870657;
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		return num;
	}

	public int SetVarRect(string varName, RectArrayData stRectF)
	{
		if (stRectF == null)
		{
			return -536870911;
		}
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		try
		{
			List<float[]> list = new List<float[]>();
			list.Add(stRectF.CenterXArray);
			list.Add(stRectF.CenterYArray);
			list.Add(stRectF.WidthArray);
			list.Add(stRectF.HeightArray);
			num = VariableManager.AssemblySubIOValue(list, varIOInfo, (IntPtr ptrData, int nlen) => ScriptNativeMethods.SetVarValue(nVarModuleID, varName, ptrData, nlen));
			if (num != 0)
			{
				return num;
			}
		}
		catch (Exception ex)
		{
			num = -536870657;
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		return num;
	}

	public int SetVarPointset(string varName, byte[] arrayValue)
	{
		if (arrayValue == null || arrayValue.Length == 0)
		{
			return -536870911;
		}
		int result = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		GCHandle gCHandle = GCHandle.Alloc(arrayValue, GCHandleType.Pinned);
		try
		{
			IntPtr ptrData = gCHandle.AddrOfPinnedObject();
			List<IntPtrData[]> list = new List<IntPtrData[]>();
			list.Add(new IntPtrData[1]
			{
				new IntPtrData
				{
					ptrData = ptrData,
					nDataLen = (uint)arrayValue.Length
				}
			});
			result = VariableManager.AssemblySubIOValue(list, varIOInfo, (IntPtr pBuffer, int nlen) => ScriptNativeMethods.SetVarValue(nVarModuleID, varName, pBuffer, nlen));
		}
		catch (Exception ex)
		{
			result = -536870657;
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
		}
		return result;
	}

	public int SetVarFixture(string varName, FixtureArrayData fixtureArray)
	{
		if (fixtureArray == null)
		{
			return -536870911;
		}
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		try
		{
			List<float[]> list = new List<float[]>();
			list.Add(fixtureArray.InitPointXArray);
			list.Add(fixtureArray.InitPointYArray);
			list.Add(fixtureArray.InitAngleArray);
			list.Add(fixtureArray.InitScaleXArray);
			list.Add(fixtureArray.InitScaleYArray);
			list.Add(fixtureArray.RunPointXArray);
			list.Add(fixtureArray.RunPointYArray);
			list.Add(fixtureArray.RunAngleArray);
			list.Add(fixtureArray.RunScaleXArray);
			list.Add(fixtureArray.RunScaleYArray);
			num = VariableManager.AssemblySubIOValue(list, varIOInfo, (IntPtr ptrData, int nlen) => ScriptNativeMethods.SetVarValue(nVarModuleID, varName, ptrData, nlen));
			if (num != 0)
			{
				return num;
			}
		}
		catch (Exception ex)
		{
			num = -536870657;
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		return num;
	}

	public int SetVarPolygon(string varName, PolygonArrayData polygonArray)
	{
		if (polygonArray == null)
		{
			return -536870911;
		}
		int num = 0;
		if (polygonArray.PointNumArray.Length != polygonArray.Count || polygonArray.PointsXArray.Length != polygonArray.Count || polygonArray.PointsYArray.Length != polygonArray.Count)
		{
			return -536870911;
		}
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		try
		{
			List<float[]> list = new List<float[]>();
			List<float> list2 = new List<float>();
			List<float> list3 = new List<float>();
			for (int i = 0; i < polygonArray.Count; i++)
			{
				if (polygonArray.PointsXArray[i].Length != polygonArray.PointNumArray[i] || polygonArray.PointsYArray[i].Length != polygonArray.PointNumArray[i])
				{
					return -536870911;
				}
				list2.AddRange(polygonArray.PointsXArray[i]);
				list3.AddRange(polygonArray.PointsYArray[i]);
			}
			list.Add(list2.ToArray());
			list.Add(list3.ToArray());
			Dictionary<string, VariableManager.IO_VALUE_TYPE> dictionary = varIOInfo.Where((KeyValuePair<string, VariableManager.IO_VALUE_TYPE> x) => x.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_INT).ToDictionary((KeyValuePair<string, VariableManager.IO_VALUE_TYPE> k) => k.Key, (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> k) => k.Value);
			if (dictionary == null)
			{
				return -536870888;
			}
			List<int[]> list4 = new List<int[]>();
			list4.Add(polygonArray.PointNumArray);
			num = VariableManager.AssemblySubIOValue(list4, dictionary, (IntPtr ptrData, int nlen) => ScriptNativeMethods.SetVarValue(nVarModuleID, varName, ptrData, nlen));
			Dictionary<string, VariableManager.IO_VALUE_TYPE> dictionary2 = varIOInfo.Where((KeyValuePair<string, VariableManager.IO_VALUE_TYPE> x) => x.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_FLOAT).ToDictionary((KeyValuePair<string, VariableManager.IO_VALUE_TYPE> k) => k.Key, (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> k) => k.Value);
			if (dictionary2 == null)
			{
				return -536870888;
			}
			num = VariableManager.AssemblySubIOValue(list, dictionary2, (IntPtr ptrData, int nlen) => ScriptNativeMethods.SetVarValue(nVarModuleID, varName, ptrData, nlen));
			if (num != 0)
			{
				return num;
			}
		}
		catch (Exception ex)
		{
			num = -536870657;
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		return num;
	}

	public int GetVarInt(string varName, ref int[] intList)
	{
		return ScriptNativeMethods.GetVarIntValue(nVarModuleID, nShellModuleID, varName, "", ref intList);
	}

	public int GetVarFloat(string varName, ref float[] floatList)
	{
		return ScriptNativeMethods.GetVarFloatValue(nVarModuleID, nShellModuleID, varName, "", ref floatList);
	}

	public int GetVarString(string varName, ref string[] stringList)
	{
		return ScriptNativeMethods.GetVarStringValue(nVarModuleID, nShellModuleID, varName, "", ref stringList);
	}

	public int GetVarByte(string varName, ref byte[] stBytesData)
	{
		return ScriptNativeMethods.GetVarByteValue(nVarModuleID, nShellModuleID, varName, "", ref stBytesData);
	}

	public int GetVarImage(string varName, ref byte[] imageBuffer, ref int nWidth, ref int nHeight, ref int nPxiFormat)
	{
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		foreach (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> item in varIOInfo)
		{
			string key = item.Key;
			if (item.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_INT)
			{
				int[] iValue = null;
				num = ScriptNativeMethods.GetVarIntValue(nVarModuleID, nShellModuleID, varName, key, ref iValue);
				if (num != 0)
				{
					return num;
				}
				if (iValue != null && iValue.Length > 0)
				{
					if (key.ToLower().Contains("width"))
					{
						nWidth = iValue[0];
					}
					else if (key.ToLower().Contains("height"))
					{
						nHeight = iValue[0];
					}
					else if (key.ToLower().Contains("format"))
					{
						nPxiFormat = iValue[0];
					}
				}
			}
			else if (item.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_IMAGE)
			{
				byte[] byteValue = null;
				num = ScriptNativeMethods.GetVarByteValue(nVarModuleID, nShellModuleID, varName, key, ref byteValue);
				if (num != 0)
				{
					return num;
				}
				if (byteValue == null || byteValue.Length == 0)
				{
					return -536870888;
				}
				imageBuffer = byteValue;
			}
		}
		if (num == 0)
		{
			if (nPxiFormat == 17301505)
			{
				return (nWidth * nHeight != imageBuffer.Length) ? (-536870888) : 0;
			}
			if (nPxiFormat == 35127316)
			{
				return (nWidth * nHeight * 3 != imageBuffer.Length) ? (-536870888) : 0;
			}
		}
		return num;
	}

	public int GetVarPoint(string varName, ref PointArrayData pointList)
	{
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		List<float[]> list = new List<float[]>();
		int num2 = 0;
		foreach (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> item in varIOInfo)
		{
			string key = item.Key;
			if (item.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_FLOAT)
			{
				float[] fValue = null;
				num = ScriptNativeMethods.GetVarFloatValue(nVarModuleID, nShellModuleID, varName, key, ref fValue);
				if (num != 0)
				{
					return num;
				}
				if (fValue == null || fValue.Length <= 0)
				{
					return -536870888;
				}
				if (num2 > 0 && num2 != fValue.Length)
				{
					return -536870888;
				}
				num2 = fValue.Length;
				list.Add(fValue);
			}
		}
		if (list.Count < 2)
		{
			return -536870888;
		}
		pointList = new PointArrayData();
		pointList.Count = num2;
		pointList.PointXArray = list[0];
		pointList.PointYArray = list[1];
		return num;
	}

	public int GetVarCircle(string varName, ref CircleArrayData stCircle)
	{
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		List<float[]> list = new List<float[]>();
		int num2 = 0;
		foreach (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> item in varIOInfo)
		{
			string key = item.Key;
			if (item.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_FLOAT)
			{
				float[] fValue = null;
				num = ScriptNativeMethods.GetVarFloatValue(nVarModuleID, nShellModuleID, varName, key, ref fValue);
				if (num != 0)
				{
					return num;
				}
				if (fValue == null || fValue.Length <= 0)
				{
					return -536870888;
				}
				if (num2 > 0 && num2 != fValue.Length)
				{
					return -536870888;
				}
				num2 = fValue.Length;
				list.Add(fValue);
			}
		}
		if (list.Count < 3)
		{
			return -536870888;
		}
		stCircle = new CircleArrayData();
		stCircle.Count = num2;
		stCircle.CenterXArray = list[0];
		stCircle.CenterYArray = list[1];
		stCircle.RadiusArray = list[2];
		return num;
	}

	public int GetVarEllipse(string varName, ref EllipseArrayData stEllipse)
	{
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		List<float[]> list = new List<float[]>();
		int num2 = 0;
		foreach (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> item in varIOInfo)
		{
			string key = item.Key;
			if (item.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_FLOAT)
			{
				float[] fValue = null;
				num = ScriptNativeMethods.GetVarFloatValue(nVarModuleID, nShellModuleID, varName, key, ref fValue);
				if (num != 0)
				{
					return num;
				}
				if (fValue == null || fValue.Length <= 0)
				{
					return -536870888;
				}
				if (num2 > 0 && num2 != fValue.Length)
				{
					return -536870888;
				}
				num2 = fValue.Length;
				list.Add(fValue);
			}
		}
		if (list.Count < 5)
		{
			return -536870888;
		}
		stEllipse = new EllipseArrayData();
		stEllipse.Count = num2;
		stEllipse.CenterXArray = list[0];
		stEllipse.CenterYArray = list[1];
		stEllipse.MajorRadiusArray = list[2];
		stEllipse.MinorRadiusArray = list[3];
		stEllipse.AngleArray = list[4];
		return num;
	}

	public int GetVarLine(string varName, ref LineArrayData stLine)
	{
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		List<float[]> list = new List<float[]>();
		int num2 = 0;
		foreach (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> item in varIOInfo)
		{
			string key = item.Key;
			if (item.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_FLOAT)
			{
				float[] fValue = null;
				num = ScriptNativeMethods.GetVarFloatValue(nVarModuleID, nShellModuleID, varName, key, ref fValue);
				if (num != 0)
				{
					return num;
				}
				if (fValue == null || fValue.Length <= 0)
				{
					return -536870888;
				}
				if (num2 > 0 && num2 != fValue.Length)
				{
					return -536870888;
				}
				num2 = fValue.Length;
				list.Add(fValue);
			}
		}
		if (list.Count < 4)
		{
			return -536870888;
		}
		stLine = new LineArrayData();
		stLine.Count = num2;
		stLine.StartPointXArray = list[0];
		stLine.StartPointYArray = list[1];
		stLine.EndPointXArray = list[2];
		stLine.EndPointYArray = list[3];
		return num;
	}

	public int GetVarRoiBox(string varName, ref RoiBoxArrayData stRoiBox)
	{
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		List<float[]> list = new List<float[]>();
		int num2 = 0;
		foreach (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> item in varIOInfo)
		{
			string key = item.Key;
			if (item.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_FLOAT)
			{
				float[] fValue = null;
				num = ScriptNativeMethods.GetVarFloatValue(nVarModuleID, nShellModuleID, varName, key, ref fValue);
				if (num != 0)
				{
					return num;
				}
				if (fValue == null || fValue.Length <= 0)
				{
					return -536870888;
				}
				if (num2 > 0 && num2 != fValue.Length)
				{
					return -536870888;
				}
				num2 = fValue.Length;
				list.Add(fValue);
			}
		}
		if (list.Count < 5)
		{
			return -536870888;
		}
		stRoiBox = new RoiBoxArrayData();
		stRoiBox.Count = num2;
		stRoiBox.CenterXArray = list[0];
		stRoiBox.CenterYArray = list[1];
		stRoiBox.WidthArray = list[2];
		stRoiBox.HeightArray = list[3];
		stRoiBox.AngleArray = list[4];
		return num;
	}

	public int GetVarRect(string varName, ref RectArrayData stRectF)
	{
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		List<float[]> list = new List<float[]>();
		int num2 = 0;
		foreach (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> item in varIOInfo)
		{
			string key = item.Key;
			if (item.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_FLOAT)
			{
				float[] fValue = null;
				num = ScriptNativeMethods.GetVarFloatValue(nVarModuleID, nShellModuleID, varName, key, ref fValue);
				if (num != 0)
				{
					return num;
				}
				if (fValue == null || fValue.Length <= 0)
				{
					return -536870888;
				}
				if (num2 > 0 && num2 != fValue.Length)
				{
					return -536870888;
				}
				num2 = fValue.Length;
				list.Add(fValue);
			}
		}
		if (list.Count < 4)
		{
			return -536870888;
		}
		stRectF = new RectArrayData();
		stRectF.Count = num2;
		stRectF.CenterXArray = list[0];
		stRectF.CenterYArray = list[1];
		stRectF.WidthArray = list[2];
		stRectF.HeightArray = list[3];
		return num;
	}

	public int GetVarAnnulus(string varName, ref AnnulusArrayData stAnnulus)
	{
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		List<float[]> list = new List<float[]>();
		int num2 = 0;
		foreach (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> item in varIOInfo)
		{
			string key = item.Key;
			if (item.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_FLOAT)
			{
				float[] fValue = null;
				num = ScriptNativeMethods.GetVarFloatValue(nVarModuleID, nShellModuleID, varName, key, ref fValue);
				if (num != 0)
				{
					return num;
				}
				if (fValue == null || fValue.Length <= 0)
				{
					return -536870888;
				}
				if (num2 > 0 && num2 != fValue.Length)
				{
					return -536870888;
				}
				num2 = fValue.Length;
				list.Add(fValue);
			}
		}
		if (list.Count < 6)
		{
			return -536870888;
		}
		stAnnulus = new AnnulusArrayData();
		stAnnulus.Count = num2;
		stAnnulus.CenterXArray = list[0];
		stAnnulus.CenterYArray = list[1];
		stAnnulus.InnerRadiusArray = list[2];
		stAnnulus.OuterRadiusArray = list[3];
		stAnnulus.StartAngleArray = list[4];
		stAnnulus.AngleExtendArray = list[5];
		return num;
	}

	public int GetVarPointset(string varName, ref byte[] arrayValue)
	{
		return ScriptNativeMethods.GetVarByteValue(nVarModuleID, nShellModuleID, varName, "", ref arrayValue);
	}

	public int GetVarFixture(string varName, ref FixtureArrayData fixtureArray)
	{
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		List<float[]> list = new List<float[]>();
		int num2 = 0;
		foreach (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> item in varIOInfo)
		{
			string key = item.Key;
			if (item.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_FLOAT)
			{
				float[] fValue = null;
				num = ScriptNativeMethods.GetVarFloatValue(nVarModuleID, nShellModuleID, varName, key, ref fValue);
				if (num != 0)
				{
					return num;
				}
				if (fValue == null || fValue.Length <= 0)
				{
					return -536870888;
				}
				if (num2 > 0 && num2 != fValue.Length)
				{
					return -536870888;
				}
				num2 = fValue.Length;
				list.Add(fValue);
			}
		}
		if (list.Count < 10)
		{
			return -536870888;
		}
		fixtureArray = new FixtureArrayData();
		fixtureArray.Count = num2;
		fixtureArray.InitPointXArray = list[0];
		fixtureArray.InitPointYArray = list[1];
		fixtureArray.InitAngleArray = list[2];
		fixtureArray.InitScaleXArray = list[3];
		fixtureArray.InitScaleYArray = list[4];
		fixtureArray.RunPointXArray = list[5];
		fixtureArray.RunPointYArray = list[6];
		fixtureArray.RunAngleArray = list[7];
		fixtureArray.RunScaleXArray = list[8];
		fixtureArray.RunScaleYArray = list[9];
		return num;
	}

	public int GetVarPolygon(string varName, ref PolygonArrayData polygonArray)
	{
		int num = 0;
		Dictionary<string, VariableManager.IO_VALUE_TYPE> varIOInfo = GetVarIOInfo(varName);
		if (varIOInfo == null)
		{
			return -536870888;
		}
		List<float[]> list = new List<float[]>();
		int[] array = new int[0];
		int num2 = 0;
		foreach (KeyValuePair<string, VariableManager.IO_VALUE_TYPE> item in varIOInfo)
		{
			string key = item.Key;
			if (item.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_FLOAT)
			{
				float[] fValue = null;
				num = ScriptNativeMethods.GetVarFloatValue(nVarModuleID, nShellModuleID, varName, key, ref fValue);
				if (num != 0)
				{
					return num;
				}
				if (fValue == null || fValue.Length <= 0)
				{
					return -536870888;
				}
				if (num2 > 0 && num2 != fValue.Length)
				{
					return -536870888;
				}
				num2 = fValue.Length;
				list.Add(fValue);
			}
			else if (item.Value == VariableManager.IO_VALUE_TYPE.IO_VALUE_TYPE_INT)
			{
				int[] iValue = null;
				num = ScriptNativeMethods.GetVarIntValue(nVarModuleID, nShellModuleID, varName, key, ref iValue);
				if (iValue == null || iValue.Length <= 0)
				{
					return -536870888;
				}
				array = iValue;
			}
		}
		int nTotalCount = 0;
		Array.ForEach(array, (int x) =>
		{
			nTotalCount += x;
		});
		if (list.Count < 2 || nTotalCount != num2)
		{
			return -536870888;
		}
		polygonArray = new PolygonArrayData();
		polygonArray.Count = array.Length;
		polygonArray.PointNumArray = array;
		polygonArray.PointsXArray = new float[array.Length][];
		polygonArray.PointsYArray = new float[array.Length][];
		int num3 = 0;
		for (int num4 = 0; num4 < array.Length; num4++)
		{
			polygonArray.PointsXArray[num4] = new float[array[num4]];
			polygonArray.PointsYArray[num4] = new float[array[num4]];
			Array.Copy(list[0], num3, polygonArray.PointsXArray[num4], 0, array[num4]);
			Array.Copy(list[1], num3, polygonArray.PointsYArray[num4], 0, array[num4]);
			num3 += array[num4];
		}
		return num;
	}
}
