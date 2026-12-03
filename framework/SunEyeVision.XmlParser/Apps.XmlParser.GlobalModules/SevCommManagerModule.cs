using System;
using System.Collections.Generic;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.XmlParser.GlobalModules;

/// <summary>
/// 通信管理模块。
/// 来源：原厂 CommManagerModuleCs.dll（sha256 ddfd8cc84852ad86c489df1484b33445582584de321f67e5957b0e1cad367d9f）
/// 的 CommManagerModuleTool.cs，逐语句迁移并按中立口径改名（原厂异常类型→SevCoreException）。
/// 未迁移：原件 SetGlobalLightParam 依赖 LightControlCs.GlobalLightParam（光源域尚未接入），
/// 该方法与本批一起登记为 pending，函数体不保留空实现。
/// </summary>
public class SevCommManagerModule : SevModule
{
	public override bool IsGlobalModu => true;

	public SevCommManagerModule()
	{
	}

	public SevCommManagerModule(object param)
		: base(param, "CommManagerModule")
	{
	}

	public SevCommManagerModule(ISubjectModel proxyModule)
		: base(proxyModule)
	{
	}

	/// <summary>
	/// 设置字符串型数据
	/// </summary>
	public void SetString(int nDeviceId, string strValue, int nAddressId = -1)
	{
		string paramName = "WriteString-" + nDeviceId + "#" + nAddressId;
		int num = ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(ID, paramName, StringUtil.UTF8GetBytes(strValue));
		if (num != 0)
		{
			throw new SevCoreException(num);
		}
	}

	/// <summary>
	/// 设置整型数据
	/// </summary>
	public void SetInt(int nDeviceId, int[] nValue, int nAddressId = -1)
	{
		if (nValue != null)
		{
			if (nValue.Length != 0)
			{
				List<byte> list = new List<byte>();
				foreach (int val in nValue)
				{
					list.AddRange(DataTransf.IntToByte(val));
				}
				string paramName = "WriteInt-" + nDeviceId + "#" + nAddressId;
				int num = ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(ID, paramName, list.ToArray());
				if (num != 0)
				{
					throw new SevCoreException(num);
				}
				return;
			}
			throw new SevCoreException(-536870911);
		}
		throw new SevCoreException(-536870911);
	}

	/// <summary>
	/// 设置浮点型数据
	/// </summary>
	public void SetFloat(int nDeviceId, float[] fValue, int nAddressId = -1)
	{
		if (fValue != null)
		{
			if (fValue.Length != 0)
			{
				List<byte> list = new List<byte>();
				foreach (float val in fValue)
				{
					list.AddRange(DataTransf.FloatToByte(val));
				}
				string paramName = "WriteFloat-" + nDeviceId + "#" + nAddressId;
				int num = ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(ID, paramName, list.ToArray());
				if (num != 0)
				{
					throw new SevCoreException(num);
				}
				return;
			}
			throw new SevCoreException(-536870911);
		}
		throw new SevCoreException(-536870911);
	}

	/// <summary>
	/// 设置二进制型数据
	/// </summary>
	public void SetBytes(int nDeviceId, byte[] btValue, int nAddressId = -1)
	{
		if (btValue != null)
		{
			string paramName = "WriteBytes-" + nDeviceId + "#" + nAddressId;
			int num = ServerSDKManager.serverSDKManager.mModuleManager.SetBinaryData(ID, paramName, btValue);
			if (num != 0)
			{
				throw new SevCoreException(num);
			}
			return;
		}
		throw new SevCoreException(-536870911);
	}

	/// <summary>
	/// 获取读取数据
	/// </summary>
	public void GetReadData(int nDeviceId, ref byte[] pData, int nDataSize = 1024, int nAddressId = -1)
	{
		string paramName = "ReadData-" + nDeviceId + "#" + nAddressId;
		int binaryDataForDataqueue = ServerSDKManager.serverSDKManager.mModuleManager.GetBinaryDataForDataqueue(ID, nDataSize, paramName, ref pData);
		if (binaryDataForDataqueue != 0)
		{
			throw new SevCoreException(binaryDataForDataqueue);
		}
	}

	/// <summary>
	/// 通信设备是否处于连接状态
	/// </summary>
	public bool bIsDeviceConnect(int nDeviceId)
	{
		string strValue = "";
		try
		{
			string strName = nDeviceId + "#" + -1 + "#ConnectState";
			ServerSDKManager.serverSDKManager.mModuleManager.GetParamValue(ID, strName, ref strValue);
			if ("true" == strValue)
			{
				return true;
			}
		}
		catch (SevCoreException)
		{
		}
		return false;
	}

	/// <summary>
	/// 获取指定参数的参数值
	/// </summary>
	public string GetParamValue(int nDeviceId, string strParamName, int nAddressId = -1)
	{
		string strValue = "";
		string strName = nDeviceId + "#" + nAddressId + "#" + strParamName;
		ServerSDKManager.serverSDKManager.mModuleManager.GetParamValue(ID, strName, ref strValue);
		return strValue;
	}

	/// <summary>
	/// 设置指定参数的参数值
	/// </summary>
	public void SetParamValue(int nDeviceId, string strParamName, string strValue, int nAddressId = -1)
	{
		string strParamName2 = nDeviceId + "#" + nAddressId + "#" + strParamName;
		ServerSDKManager.serverSDKManager.mModuleManager.SetParamValue(ID, strParamName2, strValue);
	}
}
