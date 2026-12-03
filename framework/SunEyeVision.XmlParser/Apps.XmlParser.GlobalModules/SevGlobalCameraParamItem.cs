using System;
using SunEyeVision.PlatformSDKCS;
using SdkParamItem = SunEyeVision.PlatformSDKCS.ParamItem;

namespace SunEyeVision.XmlParser.GlobalModules;

/// <summary>
/// 相机参数项：值里带「当前值$最小值$最大值」三元组。
/// 来源：原厂 GlobalCameraModuleCs.dll（sha256 ac55d46c07e4d7a2fab176bc52174f16c4bd1297e427a6c753e0f9550b449a90）
/// 的 GlobalCameraParamItem.cs，逐语句迁移并按中立口径改名（原厂异常类型→SevCoreException）。
/// 注意：本命名空间下另有 XmlParser 的 ParamItem（参数页节点），原件这里用的是 SDK 的 ParamItem，必须显式别名。
/// </summary>
public class SevGlobalCameraParamItem : SdkParamItem
{
	public SevGlobalCameraParamItem(CModuleParamBase moduParams, string paramName, double maxValue = 0.0, double minValue = 0.0)
		: base(moduParams, paramName, maxValue, minValue)
	{
	}

	/// <summary>
	/// 获取 int 类型参数
	/// </summary>
	public int GetGlobalCameraIntValue()
	{
		string[] array = Value.Split('$');
		if (array.Length > 2)
		{
			if (array[0] == "NULL")
			{
				throw new SevCoreException(-536869872);
			}
			MinValue = double.Parse(array[1]);
			MaxValue = double.Parse(array[2]);
			return int.Parse(array[0]);
		}
		if (array.Length == 1)
		{
			return int.Parse(Value);
		}
		throw new SevCoreException(-536870911);
	}

	/// <summary>
	/// 获取 double 类型参数
	/// </summary>
	public double GetGlobalCameraDoubleValue()
	{
		string[] array = Value.Split('$');
		if (array.Length > 2)
		{
			if (array[0] == "NULL")
			{
				throw new SevCoreException(-536869872);
			}
			MinValue = double.Parse(array[1]);
			MaxValue = double.Parse(array[2]);
			return double.Parse(array[0]);
		}
		if (array.Length == 1)
		{
			return double.Parse(Value);
		}
		throw new SevCoreException(-536870911);
	}

	/// <summary>
	/// 获取枚举参数：值串里全部取值都参与最小/最大范围计算
	/// </summary>
	public int GetGlobalCameraEnumValue()
	{
		string[] array = Value.Split('$');
		if (array.Length > 1)
		{
			if (array[0] == "NULL")
			{
				throw new SevCoreException(-536869872);
			}
			int num = int.Parse(array[0]);
			MinValue = num;
			MaxValue = num;
			foreach (string s in array)
			{
				num = int.Parse(s);
				if (MinValue > (double)num)
				{
					MinValue = num;
				}
				if (MaxValue < (double)num)
				{
					MaxValue = num;
				}
			}
			return int.Parse(array[0]);
		}
		if (array.Length == 1)
		{
			return int.Parse(Value);
		}
		throw new SevCoreException(-536870911);
	}
}
