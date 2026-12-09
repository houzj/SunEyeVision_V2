namespace SunEyeVision.XmlParser.ParamTab;

/// <summary>
/// 发送数据参数页里本仓未迁移实现、但必须能加载的节点（同名类，BridgeItemBase 形态：
/// 只承载界面绑定，不读写参数，不伪造行数据）。
///
/// 原厂这些类都是 <c>NameValueItem</c>，内部按设备 IO 口 / 发送事件 / 寄存器地址表动态建行
/// （artifacts/decompile/Communication-SendDatas/SendDatasModuleControl.decompiled.cs）：
///   · <c>IOSendData8</c> :5184-5488、<c>IOSendData7</c> :5489-5773、<c>IOSendData4</c> :5774-5997、
///     <c>IOSendData16</c> :5998-6462、<c>IOSendData20</c> :6463-7008
///     —— 需要视觉控制器 IO 点表（本仓无 IO 设备写通道）；
///   · <c>GateWaySendEventItem</c> :4911-5177 —— 需要发送事件参数表；
///   · <c>ModbusItemsSend</c> :3005-3524、<c>BasicItemsSend</c> :1021-1312
///     —— 需要 Modbus 寄存器/透传对象地址表。
/// 缺这些通道时参数值原样留在方案里（本类不覆盖参数），执行侧对相应 OutputType 显式失败。
/// </summary>
public class IOSendData8 : BridgeItemBase
{
}

public class IOSendData7 : BridgeItemBase
{
}

public class IOSendData4 : BridgeItemBase
{
}

public class IOSendData16 : BridgeItemBase
{
}

public class IOSendData20 : BridgeItemBase
{
}

public class GateWaySendEventItem : BridgeItemBase
{
}

public class ModbusItemsSend : BridgeItemBase
{
}

public class BasicItemsSend : BridgeItemBase
{
}
