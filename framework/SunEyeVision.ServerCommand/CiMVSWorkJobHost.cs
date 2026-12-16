namespace SunEyeVision.ServerCommand;

/// <summary>
/// 原厂全局服务端对象宿主（对应 PlatformManager.dll 的全局实例 VA 0x1808F6AF0）。
///
/// 原厂形态证据：
/// - PF_M_Init(0x18069fc10) → FUN_180616650(0x1808f6af0, ...) 创建/初始化全局服务端对象；
/// - FUN_180616650:42 FUN_180624fb0(param_1) 构造期绑定虚表；
/// - FUN_180616650:56 _beginthreadex(..., FUN_180602c40, 0x1808f6af0) 启动工作线程；
/// - PF_M_MsgDeal(0x1806a0250) tail-call 该对象的 ClientMsgDeal(0x180602df0)。
///
/// 本类保留"构造期注入虚表 + 全局唯一实例 + Init 建宿主"的形态；
/// 虚表接口 ICiMVSWorkJob 由宿主注入，禁止空跑伪造成功。
/// </summary>
public sealed class CiMVSWorkJobHost
{
    private static readonly CiMVSWorkJobHost GlobalInstance = new CiMVSWorkJobHost();

    private ICiMVSWorkJob _job;
    private CommandDispatcher _dispatcher;
    private bool _initialized;

    /// <summary>全局服务端对象（对应 0x1808F6AF0）。</summary>
    public static CiMVSWorkJobHost Instance => GlobalInstance;

    private CiMVSWorkJobHost()
    {
    }

    /// <summary>
    /// 原厂 FUN_180616650 的构造期绑定：注入 CiMVSWorkJob 虚表与 FilterNodeManagerForSP 虚表。
    /// 未注入前 Init 不生效；PF_M_MsgDeal 调用会因虚表未绑定抛错（停手补证，不伪造成功）。
    /// </summary>
    public void Initialize(ICiMVSWorkJob job)
    {
        _job = job ?? throw new System.ArgumentNullException(nameof(job));
        _dispatcher = new CommandDispatcher(_job);
        _initialized = true;
    }

    /// <summary>
    /// 原厂 PF_M_MsgDeal 的转发目标：全局服务端对象的 ClientMsgDeal。
    /// 形态：SDK 侧取 +0x2398=PF_M_MsgDeal 函数指针 → 调本全局对象的消息分发。
    /// </summary>
    public int ClientMsgDeal(object hCtx, object param2, byte[] pData, int len, out byte[] response)
    {
        if (!_initialized || _dispatcher == null)
        {
            throw new System.InvalidOperationException(
                "全局服务端对象未初始化（原厂 PF_M_Init → FUN_180616650 构造期绑定），停手补证");
        }
        return _dispatcher.ClientMsgDeal(hCtx, param2, pData, len, out response);
    }

    /// <summary>是否已按原厂形态完成构造期虚表绑定。</summary>
    public bool IsInitialized => _initialized;
}
