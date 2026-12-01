using System;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.Plugin.Wpf.Native.Shell.Data.AppMainWindow;
using SunEyeVision.Plugin.Wpf.Native.Shell.Data.Project;
using SunEyeVision.Plugin.Wpf.Native.Shell.User;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.Plugin.Wpf.Native.Shell.Data;

/// <summary>
/// 原厂 <c>VisionMaster.Program</c> 的宿主接缝。
///
/// 原厂 Program 同时承担进程启动、单实例、命令行参数、授权、服务启动与主窗数据装配；
/// 本平台的对应职责分别归：宿主引导（src/UI）、加密/授权占位（PlatformKernel.Protection）、
/// 内核与插件加载。此处只保留主窗控制器层实际引用的成员，不重复实现宿主职责。
///
/// 未迁移范围：授权提醒、授权激活、CPU 配置、服务端启动等（主窗控制器层不引用，暂不提供）。
/// </summary>
internal static class Program
{
    /// <summary>主窗数据上下文（原厂 <c>Program.MainData</c>），由宿主在主窗装配时赋值。</summary>
    internal static MainWindowData MainData;

    /// <summary>品牌启动页提供者（原厂为 GuideWindow），由宿主注册；未注册时调用方直接失败。</summary>
    internal static Func<object> StartPageProvider;

    /// <summary>主窗显示入口（原厂 <c>App.ShowMainWindow</c>），由宿主注册。</summary>
    internal static Action ShowMainWindowHandler;

    /// <summary>原厂 <c>App.ShowMainWindow</c>：把主窗显示出来（宿主负责实例化与显示）。</summary>
    internal static void ShowMainWindow()
    {
        if (ShowMainWindowHandler == null)
        {
            throw new NotSupportedException("主窗显示未接入：宿主须先注册 Program.ShowMainWindowHandler。");
        }

        ShowMainWindowHandler();
    }

    private static string[] s_arguments = Array.Empty<string>();

    /// <summary>宿主传入的启动参数（原厂由 Main(string[] args) 保存）。</summary>
    internal static void SetArguments(string[] args)
    {
        s_arguments = args ?? Array.Empty<string>();
    }

    /// <summary>原厂 Program.IsSdkMode：命令行首参为 tcp:// 连接串时按 SDK 模式处理。</summary>
    internal static bool IsSdkMode()
    {
        return s_arguments.Length != 0 && s_arguments[0].Contains("tcp://", StringComparison.Ordinal);
    }

    /// <summary>
    /// 原厂 Program.SetAuthToolLanguage：设置独立授权工具的界面语言。
    /// 本平台授权走加密占位，无独立授权工具可设语言，此处只记录调用，不静默改行为。
    /// </summary>
    internal static void SetAuthToolLanguage(bool isChinese)
    {
        LogHelper.Info($"授权工具语言设置跳过：本平台无独立授权工具（isChinese={isChinese}）");
    }

    /// <summary>
    /// 原厂 <c>Program.WecPage</c>（<c>Program.cs:243-256</c>）：
    /// 创建 <c>GuideWindow</c>、数据上下文指向 <c>ProjectManager</c>、绑定最近方案与打开命令，然后以**模态**显示。
    /// </summary>
    internal static object WecPage()
    {
        SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide.GuideWindow window =
            new SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide.GuideWindow();
        window.DataContext = ProjectManager.GetInstance();
        window.SetBinding(
            SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide.GuideWindow.RecentlySolutionsProperty,
            new System.Windows.Data.Binding("RecentlySolutions") { Mode = System.Windows.Data.BindingMode.OneWay });
        window.SetBinding(
            SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide.GuideWindow.OpenSolutionCommandProperty,
            new System.Windows.Data.Binding("OpenSolutionCommand"));
        return window.ShowDialog();
    }

    /// <summary>
    /// 原厂 <c>Program.BeforeStartPart</c>（<c>Program.cs:111-133</c>，后台最高优先级线程执行）。
    ///
    /// 原厂顺序：SoftEncrypt → InitColor → TrialVersionInit → CPUConfig → 默认区域 → <c>LoadAccessInfo</c>
    /// → <c>VmSolution</c> 接管判断 → <c>Ioc.Set&lt;IApplicationOperation&gt;</c>。
    ///
    /// 本方对应：加密/授权占位在内核（<c>PlatformKernel.Protection</c>），主题色由应用级资源字典加载，
    /// CPU 亲和性无对应需求；此处只执行有实际语义的两步与 Ioc 注册，保持原厂顺序。
    /// 权限配置失败必须抛出（原厂 <c>Program.cs:124-129</c> 即为抛异常终止启动），不得静默跳过。
    /// </summary>
    internal static void BeforeStartPart()
    {
        LogHelper.Info("BeforeStartPart begin");

        // TODO(加密占位)：原厂 Program.cs:113 SoftEncrypt() —— 本平台加密为占位实现，不落地具体逻辑。
        // TODO(主题色)：原厂 Program.cs:114 InitColor() —— 由应用级主题资源字典承担，无需运行期初始化。
        // TODO(授权)：原厂 Program.cs:115 EncryptAPI.TrialVersionInit() —— 授权占位（PlatformKernel.Protection）。
        // TODO(CPU 亲和性)：原厂 Program.cs:116 CPUConfig() —— 本平台不设置进程亲和性。

        if (!AccessManagerHelper.LoadAccessInfo())
        {
            LogHelper.Error("权限配置文件异常");
            throw new InvalidOperationException("权限配置异常");
        }

        if (!SunEyeVision.SourceModel.Model.VmSolution.GetSolutionTakeState())
        {
            SunEyeVision.SourceModel.Model.VmSolution.StartNewInstance();
        }

        Ioc.Set<IApplicationOperation>(new ApplicationOperation());
        LogHelper.Info("BeforeStartPart end");
    }

    /// <summary>
    /// 原厂 <c>Program.BeforeStartMian</c> → <c>InitMainWindow</c>（<c>Program.cs:136-154</c>，主线程执行）。
    ///
    /// 原厂：<c>MainData = new MainWindowData(); MainData.PreLoad();
    /// ServerManager.Instance.InitServer(TitleMenueItemData.GetToolFunctionSources);</c>
    ///
    /// 本方没有 <c>ServerManager</c>（原厂用它启动服务端进程），执行由托管内核 <c>PlatformKernel</c> 承担且**惰性初始化**，
    /// 因此这里不伪造 <c>InitServer</c> 调用；内核在首次执行时自初始化。若将来引入显式初始化，在此处接入。
    /// </summary>
    internal static void BeforeStartMian()
    {
        // 复用 NativeShellBootstrap 的同一份主窗数据：原厂 Program.MainData 与 App 用的是同一个对象，
        // 这里若各建一份，菜单/工具箱与主窗绑定会分属两个实例。
        MainData = NativeShellBootstrap.EnsureMainData();

        // TODO(模块宿主初始化)：原厂 Program.cs:164
        //   ServerManager.Instance.InitServer(TitleMenueItemData.GetToolFunctionSources);
        // 本平台的模块宿主由托管内核 PlatformKernel 承担且为惰性初始化，尚无与之对应的显式入口；
        // 迁移 ServerManager 或给内核补显式初始化后，在此处按原厂位置接入。

        LogHelper.Info("BeforeStartMian end");
    }

    /// <summary>
    /// 原厂 <c>Program.AppAfterStart</c>（<c>Program.cs:179-...</c>）。
    /// 负责命令行方案参数与引导页判断；本平台命令行方案由宿主启动流程处理，这里只做引导页判定所需的登录态准备。
    /// </summary>
    internal static void AppAfterStart()
    {
        LogHelper.Info("AppAfterStart begin");
        var loginUser = CodeManager.GetInstance().GetLoginUser();

        // 原厂 Program.cs:206-216：非自动加载、非 SDK 模式、未接管、且非操作员时，弹出引导页（模态）。
        bool isSdkMode = IsSdkMode();
        bool isTakeOver = SunEyeVision.SourceModel.Model.VmSolution.GetSolutionTakeState();
        if (!isSdkMode
            && !isTakeOver
            && !SystemConfigManager.IsAutoLoad()
            && SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide.GuideHelper.IsGuideWindowShow()
            && (int)loginUser != 3)
        {
            LogHelper.Info("AppAfterStart-------GuideWindow---begin");
            WecPage();
            LogHelper.Info("AppAfterStart-------GuideWindow---end");
        }

        LogHelper.Info($"AppAfterStart end（loginUser={loginUser}）");
    }
}
