using SunEyeVision.Data;

namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 读通信数据参数页的五个接收桥控件，照搬原厂 ReadDatasModuleControl：
///   · QueueItemOut / GlobalVarItemOut / CommunicationItemReceive / ModbusItemReceive
///     原厂均为 BridgeItemBase 空子类（Apps.XmlParser.ParamTab/*.cs:1-6）；
///   · PLCItemReceive 原厂在 OnInniterBusinessFinish 中直接把
///     <see cref="ReadDatasModuleDynamicIO.GetCommAddress"/> 注册到 FunctionCameraManager。
/// 原厂类与容器/逐行过滤器同程序集；本仓对应程序集为 SunEyeVision.XmlUi。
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

public class PLCItemReceive : BridgeItemBase
{
	public override void OnInniterBusinessFinish()
	{
		base.OnInniterBusinessFinish();
		if (BridgeObjA is ReadDatasModuleDynamicIO readDatasModuleDynamicIO)
		{
			FunctionCameraManager.Register("GetCommAddress", readDatasModuleDynamicIO.GetCommAddress);
		}
	}
}
