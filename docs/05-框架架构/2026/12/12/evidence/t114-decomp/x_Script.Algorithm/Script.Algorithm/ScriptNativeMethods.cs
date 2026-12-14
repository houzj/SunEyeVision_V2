using System;
using System.Runtime.InteropServices;
using System.Text;
using Apps.XmlParser.Variable;

namespace Script.Algorithm;

public class ScriptNativeMethods
{
	public static int SetIntValue(IntPtr output, string paramName, int index, int nValue)
	{
		return ScriptSDK.Shell_SetIntValue(output, paramName, index, nValue);
	}

	public static int SetFloatValue(IntPtr output, string paramName, int index, float fValue)
	{
		return ScriptSDK.Shell_SetFloatValue(output, paramName, index, fValue);
	}

	public static int SetStringValue(IntPtr output, string paramName, int index, string strValue)
	{
		if (strValue == null)
		{
			return -536870911;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(strValue);
		IntPtr intPtr = Marshal.AllocHGlobal(bytes.Length);
		Marshal.Copy(bytes, 0, intPtr, bytes.Length);
		int result = ScriptSDK.Shell_SetObjectValue(output, paramName, 2, index, intPtr, bytes.Length);
		Marshal.FreeHGlobal(intPtr);
		return result;
	}

	public static int SetBytesValue(IntPtr output, string paramName, int index, byte[] byteValue)
	{
		if (byteValue == null || byteValue.Length <= 0)
		{
			return -536870911;
		}
		IntPtr intPtr = Marshal.AllocHGlobal(byteValue.Length);
		Marshal.Copy(byteValue, 0, intPtr, byteValue.Length);
		int result = ScriptSDK.Shell_SetObjectValue(output, paramName, 3, index, intPtr, byteValue.Length);
		Marshal.FreeHGlobal(intPtr);
		return result;
	}

	public static int SetBytesValue(IntPtr output, string paramName, int index, IntPtr ptrByteValue, int nSize)
	{
		return ScriptSDK.Shell_SetObjectValue(output, paramName, 3, index, ptrByteValue, nSize);
	}

	public static int SetImageValue(IntPtr output, string paramName, int index, IntPtr ptrByteValue, int nSize)
	{
		return ScriptSDK.Shell_SetObjectValue(output, paramName, 4, index, ptrByteValue, nSize);
	}

	public static int SetImageValue(IntPtr output, string paramName, int index, byte[] byteValue)
	{
		if (byteValue == null || byteValue.Length <= 0)
		{
			return -536870911;
		}
		IntPtr intPtr = Marshal.AllocHGlobal(byteValue.Length);
		Marshal.Copy(byteValue, 0, intPtr, byteValue.Length);
		int result = ScriptSDK.Shell_SetObjectValue(output, paramName, 4, index, intPtr, byteValue.Length);
		Marshal.FreeHGlobal(intPtr);
		return result;
	}

	public static int SetImageValueEx(int moduleid, IntPtr output, string paramName, byte[] byteValue, int useMemoryCount)
	{
		if (byteValue == null)
		{
			return -536870911;
		}
		IntPtr intPtr = IntPtr.Zero;
		int result = -536870657;
		try
		{
			intPtr = Marshal.AllocHGlobal(byteValue.Length);
			Marshal.Copy(byteValue, 0, intPtr, byteValue.Length);
			result = ScriptSDK.Shell_SetImageValue(moduleid, output, paramName, intPtr, byteValue.Length, useMemoryCount);
		}
		catch (Exception ex)
		{
			LogHelper.Error("SetImageValueEx error:" + ex.ToString());
		}
		finally
		{
			if (IntPtr.Zero != intPtr)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
		}
		return result;
	}

	public static int SetImageValueOwnerMemory(int moduleid, IntPtr output, string paramName, byte[] byteValue, IntPtr pShareMaping, string shareNmae)
	{
		if (byteValue == null)
		{
			return -536870911;
		}
		IntPtr intPtr = IntPtr.Zero;
		int result = -536870657;
		try
		{
			intPtr = Marshal.AllocHGlobal(byteValue.Length);
			Marshal.Copy(byteValue, 0, intPtr, byteValue.Length);
			result = ScriptSDK.Shell_SetImageValueEx(moduleid, output, paramName, intPtr, byteValue.Length, pShareMaping, shareNmae);
		}
		catch (Exception ex)
		{
			LogHelper.Error("SetImageValueEx error:" + ex.ToString());
		}
		finally
		{
			if (IntPtr.Zero != intPtr)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
		}
		return result;
	}

	public static int ReleaseImageMemory(int moduleid)
	{
		return ScriptSDK.Shell_ReleaseImageMemory(moduleid);
	}

	public static int SetIntArrayValue(IntPtr output, string paramName, int[] intArray)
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
			result = ScriptSDK.Shell_SetBasicArrayValue(output, paramName, 0, intPtr, intArray.Length);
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

	public static int SetFloatArrayValue(IntPtr output, string paramName, float[] floatArray)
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
			result = ScriptSDK.Shell_SetBasicArrayValue(output, paramName, 1, intPtr, floatArray.Length);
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

	public static int GetIntValue(IntPtr input, string paramName, int index, ref int nValue, ref int nCount)
	{
		return ScriptSDK.Shell_GetIntValue(input, paramName, index, ref nCount, ref nValue);
	}

	public static int GetFloatValue(IntPtr input, string paramName, int index, ref float fValue, ref int nCount)
	{
		return ScriptSDK.Shell_GetFloatValue(input, paramName, index, ref nCount, ref fValue);
	}

	public static int GetIntArrayValue(IntPtr input, string paramName, int index, ref int[] iValue, ref int nCount)
	{
		int num = 2048;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		int nDataSize = 0;
		int num2 = ScriptSDK.Shell_GetObjectValue(input, paramName, 0, index, num, ref nCount, intPtr, ref nDataSize);
		if (num2 == -536870894 && nDataSize >= num)
		{
			Marshal.FreeHGlobal(intPtr);
			num = nDataSize;
			intPtr = Marshal.AllocHGlobal(num);
			num2 = ScriptSDK.Shell_GetObjectValue(input, paramName, 0, index, num, ref nCount, intPtr, ref nDataSize);
		}
		if (num2 == 0)
		{
			byte[] array = new byte[nDataSize];
			Marshal.Copy(intPtr, array, 0, nDataSize);
			iValue = new int[nCount];
			int num3 = 4;
			for (int i = 0; i < nDataSize / num3; i++)
			{
				iValue[i] = BitConverter.ToInt32(array, i * num3);
			}
		}
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return num2;
	}

	public static int GetFloatArrayValue(IntPtr input, string paramName, int index, ref float[] fValue, ref int nCount)
	{
		int num = 2048;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		int nDataSize = 0;
		int num2 = ScriptSDK.Shell_GetObjectValue(input, paramName, 1, index, num, ref nCount, intPtr, ref nDataSize);
		if (num2 == -536870894 && nDataSize >= num)
		{
			Marshal.FreeHGlobal(intPtr);
			num = nDataSize;
			intPtr = Marshal.AllocHGlobal(num);
			num2 = ScriptSDK.Shell_GetObjectValue(input, paramName, 1, index, num, ref nCount, intPtr, ref nDataSize);
		}
		if (num2 == 0)
		{
			byte[] array = new byte[nDataSize];
			Marshal.Copy(intPtr, array, 0, nDataSize);
			fValue = new float[nCount];
			int num3 = 4;
			for (int i = 0; i < nDataSize / num3; i++)
			{
				fValue[i] = BitConverter.ToSingle(array, i * num3);
			}
		}
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return num2;
	}

	public static int GetStringValue(IntPtr input, string paramName, int index, ref string strValue, ref int nCount)
	{
		byte[] arrayValue = null;
		int byteValue = GetByteValue(input, paramName, 2, index, ref arrayValue, ref nCount);
		if (arrayValue != null)
		{
			string text = Encoding.UTF8.GetString(arrayValue);
			char[] trimChars = new char[1];
			strValue = text.TrimEnd(trimChars);
		}
		return byteValue;
	}

	public static int GetBytesValue(IntPtr input, string paramName, int index, ref byte[] arrayValue, ref int nCount)
	{
		return GetByteValue(input, paramName, 3, index, ref arrayValue, ref nCount);
	}

	public static int GetImageValue(IntPtr input, string paramName, int index, ref byte[] arrayValue, ref int nCount)
	{
		return GetByteValue(input, paramName, 4, index, ref arrayValue, ref nCount);
	}

	private static int GetByteValue(IntPtr input, string paramName, int type, int index, ref byte[] arrayValue, ref int nCount)
	{
		int num = 1024;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		int nDataSize = 0;
		int num2 = ScriptSDK.Shell_GetObjectValue(input, paramName, type, index, num, ref nCount, intPtr, ref nDataSize);
		if (num2 == -536870894 && nDataSize >= num)
		{
			Marshal.FreeHGlobal(intPtr);
			num = nDataSize;
			intPtr = Marshal.AllocHGlobal(num);
			num2 = ScriptSDK.Shell_GetObjectValue(input, paramName, type, index, num, ref nCount, intPtr, ref nDataSize);
		}
		if (num2 == 0)
		{
			arrayValue = new byte[nDataSize];
			Marshal.Copy(intPtr, arrayValue, 0, nDataSize);
		}
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return num2;
	}

	public static int GetByteValueForModule(int nModuleID, int nSetModuleID, string paramName, int nIndex, ref byte[] arrayValue, ref int nCount, ref int nType)
	{
		int num = 1024;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		int nDataSize = 0;
		int num2 = ScriptSDK.Shell_GetObjectValueForModule(nModuleID, nSetModuleID, paramName, nIndex, num, ref nCount, intPtr, ref nDataSize, ref nType);
		if (num2 == -536870894 && nDataSize >= num)
		{
			Marshal.FreeHGlobal(intPtr);
			num = nDataSize;
			intPtr = Marshal.AllocHGlobal(num);
			num2 = ScriptSDK.Shell_GetObjectValueForModule(nModuleID, nSetModuleID, paramName, nIndex, num, ref nCount, intPtr, ref nDataSize, ref nType);
		}
		if (num2 == 0)
		{
			arrayValue = new byte[nDataSize];
			Marshal.Copy(intPtr, arrayValue, 0, nDataSize);
		}
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return num2;
	}

	public static int SetParamValueForModule(int nModuleID, int nSetModuleID, string paramName, string paramValue, int valuetype)
	{
		return ScriptSDK.Shell_SetObjectValueForModuleParams(nModuleID, nSetModuleID, valuetype, paramName, paramValue);
	}

	public static int GetModuleParamValue(int nModuleID, int nSetModuleID, string paramName, ref string paramValue)
	{
		int num = 1024;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		int nDataSize = 0;
		int num2 = ScriptSDK.Shell_GetModuleParamValue(nModuleID, nSetModuleID, paramName, num, intPtr, ref nDataSize);
		if (num2 == -536870894 && nDataSize >= num)
		{
			Marshal.FreeHGlobal(intPtr);
			num = nDataSize + 1;
			intPtr = Marshal.AllocHGlobal(num);
			num2 = ScriptSDK.Shell_GetModuleParamValue(nModuleID, nSetModuleID, paramName, num, intPtr, ref nDataSize);
		}
		if (num2 == 0)
		{
			byte[] array = new byte[nDataSize];
			Marshal.Copy(intPtr, array, 0, nDataSize);
			string text = Encoding.UTF8.GetString(array);
			char[] trimChars = new char[1];
			paramValue = text.TrimEnd(trimChars);
		}
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return num2;
	}

	public static int ReportData(int nModuleID, int nType, int nRet)
	{
		return ScriptSDK.Shell_ReportData(nModuleID, nType, nRet);
	}

	public static int GetBufferNum(ref int nNodeNum)
	{
		return ScriptSDK.Shell_GetNodeNum(ref nNodeNum);
	}

	public static int SetPointsetValue(IntPtr output, string paramName, byte[] arrayValue)
	{
		if (arrayValue == null || arrayValue.Length <= 0)
		{
			return -536870911;
		}
		int result = 0;
		IntPtr intPtr = Marshal.AllocHGlobal(arrayValue.Length);
		try
		{
			Marshal.Copy(arrayValue, 0, intPtr, arrayValue.Length);
			result = ScriptSDK.Shell_SetPointset(output, paramName, intPtr, arrayValue.Length);
		}
		catch (Exception ex)
		{
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
			result = -536870888;
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
		}
		return result;
	}

	public static int GetPointsetValue(IntPtr input, string paramName, ref byte[] arrayValue)
	{
		int num = 1024;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		int nDataLen = 0;
		int num2 = ScriptSDK.Shell_GetPointset(input, paramName, num, intPtr, ref nDataLen);
		if (num2 == -536870894 && nDataLen > num)
		{
			Marshal.FreeHGlobal(intPtr);
			num = nDataLen;
			intPtr = Marshal.AllocHGlobal(num);
			num2 = ScriptSDK.Shell_GetPointset(input, paramName, num, intPtr, ref nDataLen);
		}
		if (num2 == 0)
		{
			arrayValue = new byte[nDataLen];
			Marshal.Copy(intPtr, arrayValue, 0, nDataLen);
		}
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return num2;
	}

	public static int SetVarValue(int nVarModuleID, string varName, IntPtr pBuffer, int nDataLen, int nModuleID = -1)
	{
		return ScriptSDK.Shell_SetVarValue(nModuleID, nVarModuleID, DataUtil.RepairName(varName), pBuffer, nDataLen);
	}

	public static int SetVarValueWithNoType(int nVarModuleID, string varName, string strValue, int nModuleID = -1)
	{
		if (strValue == null)
		{
			return -536870911;
		}
		byte[] array = DataUtil.UTF8GetBytesPadZero(strValue);
		int num = array.Length;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		if (intPtr == IntPtr.Zero)
		{
			return -536870910;
		}
		int result = 0;
		try
		{
			Marshal.Copy(array, 0, intPtr, num);
			result = ScriptSDK.Shell_SetVarValueString(nModuleID, nVarModuleID, DataUtil.RepairName(varName), intPtr, num);
		}
		catch (Exception ex)
		{
			ScriptSDK.Shell_Logger(0, 0, ex.Message);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return result;
	}

	public static int GetVarValueWithNoType(int nVarModuleID, string varName, ref string stVarValue, int nModuleID = -1)
	{
		int num = 2048;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		int pDataLen = 0;
		int num2 = ScriptSDK.Shell_GetVarValueString(nModuleID, nVarModuleID, DataUtil.RepairName(varName), num, intPtr, ref pDataLen);
		while (num2 == -536870894 && pDataLen >= num)
		{
			Marshal.FreeHGlobal(intPtr);
			num = pDataLen;
			intPtr = Marshal.AllocHGlobal(num);
			num2 = ScriptSDK.Shell_GetVarValueString(nModuleID, nVarModuleID, DataUtil.RepairName(varName), num, intPtr, ref pDataLen);
		}
		if (num2 == 0)
		{
			byte[] array = new byte[pDataLen];
			Marshal.Copy(intPtr, array, 0, pDataLen);
			string text = Encoding.UTF8.GetString(array);
			char[] trimChars = new char[1];
			stVarValue = text.TrimEnd(trimChars);
		}
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return num2;
	}

	public static int GetVarSubIOInfo(int nVarModuleID, string varName, ref VariableManager.IMVS_SUB_VALUE[] stVarValue)
	{
		varName = DataUtil.RepairName(varName);
		int num = 2048;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		int pDataLen = 0;
		int num2 = ScriptSDK.Shell_GetVarSubIOInfo(nVarModuleID, varName, num, intPtr, ref pDataLen);
		if (num2 == -536870894 && pDataLen >= num)
		{
			Marshal.FreeHGlobal(intPtr);
			num = pDataLen;
			intPtr = Marshal.AllocHGlobal(num);
			num2 = ScriptSDK.Shell_GetVarSubIOInfo(nVarModuleID, varName, num, intPtr, ref pDataLen);
		}
		if (num2 == 0)
		{
			int num3 = Marshal.SizeOf(typeof(VariableManager.IMVS_SUB_VALUE));
			int num4 = pDataLen / num3;
			stVarValue = new VariableManager.IMVS_SUB_VALUE[num4];
			for (int i = 0; i < num4; i++)
			{
				ref VariableManager.IMVS_SUB_VALUE reference = ref stVarValue[i];
				reference = (VariableManager.IMVS_SUB_VALUE)Marshal.PtrToStructure(intPtr + i * num3, typeof(VariableManager.IMVS_SUB_VALUE));
			}
		}
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return num2;
	}

	public static int GetLocalVarIdByID(int nModuleID, ref int nLocalVarID)
	{
		return ScriptSDK.Shell_GetLocalVarModuleByID(nModuleID, ref nLocalVarID);
	}

	public static int GetVarIntValue(int nVarModuleID, int nModuleID, string varIoName, string varSubIoName, ref int[] iValue)
	{
		int num = 2048;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		int pDataLen = 0;
		int num2 = ScriptSDK.Shell_GetVarIOValue(nVarModuleID, nModuleID, varIoName, varSubIoName, num, intPtr, ref pDataLen);
		while (num2 == -536870894 && pDataLen >= num)
		{
			Marshal.FreeHGlobal(intPtr);
			num = pDataLen;
			intPtr = Marshal.AllocHGlobal(num);
			num2 = ScriptSDK.Shell_GetVarIOValue(nVarModuleID, nModuleID, varIoName, varSubIoName, num, intPtr, ref pDataLen);
		}
		if (num2 == 0)
		{
			byte[] array = new byte[pDataLen];
			Marshal.Copy(intPtr, array, 0, pDataLen);
			int num3 = pDataLen / Marshal.SizeOf(typeof(int));
			iValue = new int[num3];
			Buffer.BlockCopy(array, 0, iValue, 0, array.Length);
		}
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return num2;
	}

	public static int GetVarFloatValue(int nVarModuleID, int nModuleID, string varIoName, string varSubIoName, ref float[] fValue)
	{
		int num = 2048;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		int pDataLen = 0;
		int num2 = ScriptSDK.Shell_GetVarIOValue(nVarModuleID, nModuleID, varIoName, varSubIoName, num, intPtr, ref pDataLen);
		while (num2 == -536870894 && pDataLen >= num)
		{
			Marshal.FreeHGlobal(intPtr);
			num = pDataLen;
			intPtr = Marshal.AllocHGlobal(num);
			num2 = ScriptSDK.Shell_GetVarIOValue(nVarModuleID, nModuleID, varIoName, varSubIoName, num, intPtr, ref pDataLen);
		}
		if (num2 == 0)
		{
			byte[] array = new byte[pDataLen];
			Marshal.Copy(intPtr, array, 0, pDataLen);
			int num3 = pDataLen / Marshal.SizeOf(typeof(float));
			fValue = new float[num3];
			Buffer.BlockCopy(array, 0, fValue, 0, array.Length);
		}
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return num2;
	}

	public static int GetVarStringValue(int nVarModuleID, int nModuleID, string varIoName, string varSubIoName, ref string[] strValue)
	{
		int num = 2048;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		int pDataLen = 0;
		int num2 = ScriptSDK.Shell_GetVarIOValue(nVarModuleID, nModuleID, varIoName, varSubIoName, num, intPtr, ref pDataLen);
		while (num2 == -536870894 && pDataLen >= num)
		{
			Marshal.FreeHGlobal(intPtr);
			num = pDataLen;
			intPtr = Marshal.AllocHGlobal(num);
			num2 = ScriptSDK.Shell_GetVarIOValue(nVarModuleID, nModuleID, varIoName, varSubIoName, num, intPtr, ref pDataLen);
		}
		if (num2 == 0)
		{
			byte[] array = new byte[pDataLen];
			Marshal.Copy(intPtr, array, 0, pDataLen);
			string text = Encoding.UTF8.GetString(array);
			char[] trimChars = new char[1];
			string text2 = text.TrimEnd(trimChars);
			trimChars = new char[1];
			strValue = text2.Split(trimChars);
		}
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return num2;
	}

	public static int GetVarByteValue(int nVarModuleID, int nModuleID, string varIoName, string varSubIoName, ref byte[] byteValue)
	{
		int num = 2048;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		int pDataLen = 0;
		int num2 = ScriptSDK.Shell_GetVarIOValue(nVarModuleID, nModuleID, varIoName, varSubIoName, num, intPtr, ref pDataLen);
		while (num2 == -536870894 && pDataLen >= num)
		{
			Marshal.FreeHGlobal(intPtr);
			num = pDataLen;
			intPtr = Marshal.AllocHGlobal(num);
			num2 = ScriptSDK.Shell_GetVarIOValue(nVarModuleID, nModuleID, varIoName, varSubIoName, num, intPtr, ref pDataLen);
		}
		if (num2 == 0)
		{
			byteValue = new byte[pDataLen];
			Marshal.Copy(intPtr, byteValue, 0, pDataLen);
		}
		if (intPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
		return num2;
	}
}
