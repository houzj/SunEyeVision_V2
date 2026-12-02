using System.Globalization;
using SunEyeVision.ColorTheme;

namespace SunEyeVision.Host;

/// <summary>
/// 宿主启动三段，顺序照原厂 <c>ExeEntry/VisionMaster/Program.cs</c>：
/// <c>BeforeStartPart</c>（Program.cs:111）→ <c>BeforeStartMian</c>（:136）→ <c>AppAfterStart</c>（:179）。
/// 原厂这段还做授权校验、加密狗、CPU 配置、ZMQ 服务与单实例，本产品不建这些，
/// 因此对应步骤不实现；已具备的步骤逐条对齐并在注释里标出原件行号。
/// </summary>
internal static class StartupSequence
{
    /// <summary>原厂 Program.cs:111-134。在独立 STA 线程执行，与主窗口初始化并行。</summary>
    public static void BeforeStartPart()
    {
        // Program.cs:115 —— InitColor()：加载 <exe>/ColorCFG/ColorStyleSet.cfg 指定的配色字典。
        // 原厂此处 try/catch 静默忽略失败；本产品缺少配色配置即属部署错误，直接抛出。
        ColorThemesResourceDictionary.GetInstance();

        // Program.cs:120 —— 固定 en-US 文化，保证数字/日期格式与原件一致。
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
    }

    /// <summary>原厂 Program.cs:136-140（InitMainWindow，:159-166）。</summary>
    public static void BeforeStartMian()
    {
        // 原厂这里 new MainWindowData().PreLoad() 并启动 ServerManager。
        // 我方方案数据模型与服务端尚未迁移，本段暂无可执行步骤。
    }

    /// <summary>原厂 Program.cs:179-237。主窗口显示前完成运行期装配。</summary>
    public static void AppAfterStart()
    {
    }
}
