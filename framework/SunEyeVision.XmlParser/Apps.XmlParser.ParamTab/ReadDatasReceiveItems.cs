using System;
using System.Reflection;
using SunEyeVision.Data;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 读通信数据参数页的四个接收桥控件（原厂 ReadDatasModuleControl.dll 中
/// <c>QueueItemOut</c> / <c>GlobalVarItemOut</c> / <c>CommunicationItemReceive</c> /
/// <c>ModbusItemReceive</c> 均为 <c>BridgeItemBase</c> 空子类，见
/// artifacts/decompile/Communication-ReadDatasControl/ReadDatasModuleControl.decompiled.cs:42-53）。
///
/// 本文件只做加法：类名与绑定方式照原厂，供 BaseNode.LoadNodeListE 解析
/// modules/Communication/ReadDatasModule/ReadDatasModuleAlgorithmTab.xml:201-244 的节点。
/// </summary>
public class QueueItemOut : BridgeItemBase
{
}

public class GlobalVarItemOut : BridgeItemBase
{
}

public class CommunicationItemReceive : BridgeItemBase
{
}

public class ModbusItemReceive : BridgeItemBase
{
}

/// <summary>
/// PLC 接收桥（原厂 PLCItemReceive，ReadDatasModuleControl.decompiled.cs:54-63）。
/// 原厂在 OnInniterBusinessFinish 中把桥对象的 GetCommAddress 注册到
/// <see cref="FunctionCameraManager"/>("GetCommAddress")。
///
/// 桥对象类型 ReadDatasModuleDynamicIO 由原厂 ReadDatasModuleControl.dll 提供，本仓 XmlParser
/// 不引用该控件程序集，故此处用反射调用同名无参方法；桥对象不存在或没有该方法时保持原状，
/// 不伪造注册（缺契约情况已在交付报告登记）。
/// </summary>
public class PLCItemReceive : BridgeItemBase
{
	public override void OnInniterBusinessFinish()
	{
		base.OnInniterBusinessFinish();
		object bridge;
		try
		{
			bridge = BridgeObjA;
		}
		catch (Exception)
		{
			// 桥对象由原厂 ReadDatasModuleControl.dll 提供；缺该程序集时参数页仍可加载，
			// 仅不注册 PLC 地址刷新（缺契约已在交付报告登记）。
			return;
		}
		if (bridge == null)
		{
			return;
		}
		MethodInfo method = bridge.GetType().GetMethod("GetCommAddress", Type.EmptyTypes);
		if (method == null || method.ReturnType != typeof(void))
		{
			return;
		}
		FunctionCameraManager.Register("GetCommAddress", (Action)Delegate.CreateDelegate(typeof(Action), bridge, method));
	}
}
