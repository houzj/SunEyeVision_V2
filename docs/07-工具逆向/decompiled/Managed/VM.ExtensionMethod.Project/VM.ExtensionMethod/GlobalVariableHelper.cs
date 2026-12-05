using System;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Apps.XmlParser.ParamTab;
using Apps.XmlParser.Variable;
using VM.Core;
using VM.PlatformSDKCS;
using VM.Utility.SingleInstance;
using VMControls.Interface;

namespace VM.ExtensionMethod;

public static class GlobalVariableHelper
{
	private static int GetBinaryData(uint moduleId, string paramName, ref byte[] data, uint recvTimeOut = 3000u)
	{
		ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO strValue = new ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(paramName, 256)
		};
		int num = ServerSDKAPI.IMVS_GetBinaryLength(CVmObjectBase.mhandle, moduleId, ref strValue, recvTimeOut);
		if (num != 0)
		{
			return num;
		}
		if (strValue.nBinaryLength == 0)
		{
			return 0;
		}
		ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue2 = new ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO
		{
			strName = StringUtil.UTF8GetFixLenBytes(paramName, 256),
			nBinaryDataMallocSize = strValue.nBinaryLength,
			nBinaryLength = strValue.nBinaryLength
		};
		data = new byte[strValue.nBinaryLength];
		GCHandle gCHandle = GCHandle.Alloc(data, GCHandleType.Pinned);
		try
		{
			strValue2.pBinaryData = gCHandle.AddrOfPinnedObject();
			if (!gCHandle.IsAllocated)
			{
				return -536870911;
			}
			num = ServerSDKAPI.IMVS_GetBinaryData(CVmObjectBase.mhandle, moduleId, ref strValue2, recvTimeOut);
			if (num != 0)
			{
				data = null;
				return num;
			}
			gCHandle.Free();
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
		}
		return 0;
	}

	private static void CheckValue(string varType, string varValue)
	{
		float result2;
		if (varType == "int")
		{
			if (!int.TryParse(varValue, out var _))
			{
				throw new VmException(-536870888);
			}
		}
		else if (varType == "float" && !float.TryParse(varValue, out result2))
		{
			throw new VmException(-536870888);
		}
	}

	public static VariableManager CheckGloblVarModule()
	{
		VmModule globalVarModule = VmModuleExtern.GetGlobalVarModule();
		if (globalVarModule == null)
		{
			string path = CurrentPathHelper.Instance.GetCurrentPath() + "module(sp)\\x64\\Global\\GlobalVariableModule\\GlobalVariableModuleCs.dll";
			Assembly assembly = Assembly.LoadFile(path);
			Type type = assembly.GetTypes().FirstOrDefault((Type p) => typeof(IVmModule).IsAssignableFrom(p));
			Activator.CreateInstance(type, VmSolution.Instance);
			globalVarModule = VmModuleExtern.GetGlobalVarModule();
		}
		if (globalVarModule == null)
		{
			throw new VmException(-536870142);
		}
		return new VariableManager(globalVarModule);
	}

	public static void AddVar(string varName, string varType, string varValue, string varRemark = "")
	{
		if (string.IsNullOrEmpty(varName) || string.IsNullOrEmpty(varType))
		{
			throw new VmException(-536870888);
		}
		CheckValue(varType, varValue);
		VariableManager variableManager = CheckGloblVarModule();
		variableManager?.AddVar(varName, varType, varValue);
		if (!string.IsNullOrEmpty(varRemark))
		{
			variableManager?.ModifyRemark(varName, varRemark);
		}
	}

	public static void DeleteVar(string varName)
	{
		if (string.IsNullOrEmpty(varName))
		{
			throw new VmException(-536870888);
		}
		CheckGloblVarModule()?.DeleteVar(varName, isFromUI: false);
	}

	public static void ReNameVar(string varName, string newVarName)
	{
		if (string.IsNullOrEmpty(varName) || string.IsNullOrEmpty(newVarName))
		{
			throw new VmException(-536870888);
		}
		CheckGloblVarModule()?.ModifyVarName(varName, newVarName);
	}

	public static string GetVarValue(string varName)
	{
		if (string.IsNullOrEmpty(varName))
		{
			throw new VmException(-536870888);
		}
		return CheckGloblVarModule()?.GetVarValueString(varName);
	}

	public static void SetVarValue(string varName, string varValue)
	{
		if (string.IsNullOrEmpty(varName))
		{
			throw new VmException(-536870888);
		}
		VariableManager variableManager = CheckGloblVarModule();
		int num = variableManager.SetVarValue(varName, varValue);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
	}

	public static void SetVarRemark(string varName, string varRemark)
	{
		if (string.IsNullOrEmpty(varName))
		{
			throw new VmException(-536870888);
		}
		CheckGloblVarModule()?.ModifyRemark(varName, varRemark);
	}

	public static void SetVar(string varName, string varType, string varValue)
	{
		if (string.IsNullOrEmpty(varName) || string.IsNullOrEmpty(varType))
		{
			throw new VmException(-536870888);
		}
		CheckValue(varType, varValue);
		VariableManager variableManager = CheckGloblVarModule();
		variableManager?.ModifyType(varName, varType, isFromUI: false);
		switch (varType)
		{
		case "int":
		{
			if (int.TryParse(varValue, out var result))
			{
				variableManager?.SetVarIntValue(varName, new int[1] { result });
			}
			break;
		}
		case "float":
		{
			if (float.TryParse(varValue, out var result2))
			{
				variableManager?.SetVarFloatValue(varName, new float[1] { result2 });
			}
			break;
		}
		case "string":
			variableManager?.SetVarStringValue(varName, new string[1] { varValue });
			break;
		}
	}

	public static void SetVar(string varName, string varType, string varValue, string varRemark)
	{
		if (string.IsNullOrEmpty(varName) || string.IsNullOrEmpty(varType))
		{
			throw new VmException(-536870888);
		}
		CheckValue(varType, varValue);
		VariableManager variableManager = CheckGloblVarModule();
		variableManager?.ModifyType(varName, varType, isFromUI: false);
		switch (varType)
		{
		case "int":
		{
			if (int.TryParse(varValue, out var result))
			{
				variableManager?.SetVarIntValue(varName, new int[1] { result });
			}
			break;
		}
		case "float":
		{
			if (float.TryParse(varValue, out var result2))
			{
				variableManager?.SetVarFloatValue(varName, new float[1] { result2 });
			}
			break;
		}
		case "string":
			variableManager?.SetVarStringValue(varName, new string[1] { varValue });
			break;
		}
		variableManager?.ModifyRemark(varName, varRemark);
	}
}
