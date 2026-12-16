namespace SunEyeVision.ModuleProxy;

/// <summary>
/// 原厂双回调槽的委托签名（函数指针 + 上下文，两参数随回调一起存于单例）。
/// 证据 03125_180085550_FUN_180085550.c:33-34（Server 回调）：
///   (**(code **)(param_1 + 0x198))(param_2, (longlong)param_3, *(undefined8 *)(param_1 + 0x1a0))
/// 证据 03126_180085650_FUN_180085650.c:33-34（SDK 回调）：
///   (**(code **)(param_1 + 0x1a8))(param_2, (longlong)param_3, *(undefined8 *)(param_1 + 0x1b0))
/// 即：回调 = f(data, size, context) -> int。
/// 原厂把「函数指针」与「上下文」分开存在单例两个槽（见 ReportFunc 传入的 context）。
/// 本委托把 context 显式作为第三参；上下文值通过 <see cref="VmCallBackSlot.Context"/> 承载，
/// 保持原厂「指针 + 上下文」双槽形态，不压平为闭包。
/// </summary>
/// <param name="data">对应原厂 param_2（结果数据指针）。</param>
/// <param name="size">对应原厂 (longlong)param_3（数据长度/个数）。</param>
/// <param name="context">对应原厂 *(param_1 + 0x1a0/0x1b0)（注册时传入的上下文）。</param>
/// <returns>原厂回调 int 返回码。</returns>
public delegate int VmCallBackFunc(nint data, long size, nint context);

/// <summary>
/// 单个回调槽 = 函数指针 + 上下文（对应原厂单例 +0x198/+0x1a0 或 +0x1a8/+0x1b0 两个 8 字节槽）。
/// SetServerCallBack(0x180084d00) / SetSDKCallBack(0x180084da0) 同时写这两个槽。
/// </summary>
public sealed class VmCallBackSlot
{
    public VmCallBackFunc? Func { get; set; }
    public nint Context { get; set; }

    /// <summary>是否为空槽（原厂以函数指针是否为 0 判定未设置，返回 0xe000001b）。</summary>
    public bool IsSet => Func is not null;
}
