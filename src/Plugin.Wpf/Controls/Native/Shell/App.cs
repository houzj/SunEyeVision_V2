using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTabControl;
using SunEyeVision.Plugin.Wpf.Native.Shell.Data;
using SunEyeVision.Plugin.Wpf.Native.Shell.Data.AppMainWindow;
using SunEyeVision.Plugin.Wpf.Native.Shell.User;
using SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide;
using SunEyeVision.Plugin.Wpf.Native.Shell.Views.Main;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.Plugin.Wpf.Native.Shell;

/// <summary>
/// 原厂 <c>VisionMaster.App</c>（<c>App.cs</c>）的整类翻译件。
///
/// 迁移约定：
/// 1. 类/方法/字段名与原厂一致（<c>OnStartup</c>、<c>ShowMainWindow</c>、<c>EnableTimerGC</c>、
///    <c>mWaitEvent</c>、<c>mWaitEventBefore</c>、<c>_subThreadException</c>），便于逐行对照；
/// 2. 启动顺序、线程模型、同步事件、加载页只创建不显示，全部保留原厂形态；
/// 3. 依赖替换：原厂 <c>Program.*</c> → 本方 <c>ProgramHostSeam.Program.*</c>，视图 → 本方迁移视图；
/// 4. 本方需要插入初始化（插件准入/HALCON/服务）时，override 三个虚方法，不在宿主里重写启动流程；
/// 5. 原厂不存在于本平台的依赖（<c>IsCancelClose</c>、<c>IsShowProgressMask</c> 绑定、授权提醒、
///    <c>IUnRedoService</c>、前端 UI）按"缺失即显式"处理：能跳过的记日志，语义必需的抛异常。
/// </summary>
public class AppBoot : IDisposable
{
    public string[] args = Array.Empty<string>();

    private static DispatcherTimer? dispatcherTimer;



    private Exception? _subThreadException;


    private readonly Application _app;

    public AppBoot(Application app)
    {
        _app = app;
        CultureInfo currentCulture = CultureInfo.CurrentCulture;
        LogHelper.Info($"CurrentSystemLanguage: {currentCulture.Name}");
        if (!currentCulture.Name.StartsWith("zh"))
        {
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
            LogHelper.Info($"The program's global culture environment is set to: {Thread.CurrentThread.CurrentCulture.Name}");
        }

        _app.DispatcherUnhandledException += App_DispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        EnableTimerGC();
    }

    /// <summary>原厂 <c>App.EnableTimerGC</c>。</summary>
    public static void EnableTimerGC()
    {
        try
        {
            if (!Convert.ToBoolean(ConfigurationHelper.GetConfig("IsStartTimerGC")))
            {
                return;
            }

            dispatcherTimer = new DispatcherTimer
            {
                Interval = new TimeSpan(0, 0, 0, 5, 0)
            };
            dispatcherTimer.Tick += (_, _) =>
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            };
            dispatcherTimer.Start();
        }
        catch (Exception ex)
        {
            LogHelper.Info("EnableTimerGC 失败：" + ex.Message);
        }
    }

    /// <summary>
    /// 原厂 <c>App.OnStartup</c>（<c>App.cs:92-231</c>）逐段翻译。
    /// 三个虚方法对应原厂的三处调用点，宿主在此注入本方初始化，不重写顺序。
    /// </summary>
    /// <summary>入口：等价原厂 <c>App.OnStartup</c>。宿主在自身 OnStartup 中调用。</summary>
    /// <summary>
    /// 启动入口：**全程同步**，按原厂 App.OnStartup 的先后顺序执行。
    ///
    /// 原厂用两个 AutoResetEvent + 两个后台线程把「闪屏显示」「BeforeStartPart」「主线程初始化」错开；
    /// 那套结构的窗口销毁依赖 WinForms 承载（原厂 WelcomeDialog 是 WindowsFormsHost + PictureBox）。
    /// 本平台的闪屏是纯 WPF 品牌窗、初始化也很快，跨线程反而引入竞态与残留，
    /// 因此改为同步顺序执行：顺序与原厂一致，线程时序问题不存在。
    /// </summary>
    public void Run(StartupEventArgs e)
    {
        Program.SetArguments(e.Args);

        // 1) 闪屏（原厂 App.cs:96-117）：ShowEnable 为真才显示。
        WelcomeDialog? splash = null;
        if (Convert.ToBoolean(ConfigurationHelper.GetConfig("ShowEnable")))
        {
            LogHelper.Info("WelcomeDialog----begin");
            splash = new WelcomeDialog();
            splash.Show();
            // 同步流程下让闪屏先完成一次渲染，否则会被后续同步步骤挡住而看不见。
            PumpDispatcher();
        }

        // 2) BeforeStartPart（原厂在后台线程；这里同步，顺序一致）。
        LogHelper.Info("BeforeStartPart-----begin");
        OnBeforeStartPart();
        LogHelper.Info("BeforeStartPart-----end");

        // 3) BeforeStartMian + 加载页（原厂 App.cs:145-158：加载页只创建，不显示）。
        LogHelper.Info("Main-----begin");
        OnBeforeStartMian();
        LogHelper.Info("PreLoadPage-----begin");
        PreLoadPage? preLoadPage = new PreLoadPage();
        LogHelper.Info("PreLoadPage-----end");
        LogHelper.Info("初始化完成");
        PumpDispatcher();

        // 4) 关闪屏（原厂 mWaitEvent.Set() 的位置）
        if (splash != null)
        {
            LogHelper.Info("关闭闪屏前：" + DumpWindows());
            splash.Close();
            splash = null;
            LogHelper.Info("关闭闪屏后：" + DumpWindows());
            // 窗口已关闭（无障碍树中不再存在），但它覆盖的桌面区域不会自动重绘，
            // 表现为「闪屏画面仍在」。强制刷新该区域。
            ForceRedraw();
        }
        else
        {
            Step("splash-was-null");
        }

        // 诊断：记录关闭后仍存在的窗口，用于区分「窗口没关」与「画面残留」。
        Step("windows-after-close: " + string.Join(" | ", _app.Windows.Cast<Window>()
            .Select(w => w.GetType().Name + ":visible=" + w.IsVisible)));

        // 5) AppAfterStart（原厂 App.cs:170，内含引导页模态）
        OnAppAfterStart();

        // 6) 主窗（原厂 App.cs:171-183）
        _ = preLoadPage;
        if (Convert.ToBoolean(ConfigurationHelper.GetConfig("FrontendFirst")))
        {
            ShowFrontendUI();
        }
        else
        {
            LogHelper.Info("ShowMainWindow------begin");
            ShowMainWindow();
            LogHelper.Info("ShowMainWindow------end");
        }

        LogHelper.Info("MainWindow----display---end");
        OnRestoreRecentSolution();
        OnLicenseRemind();
        LogHelper.Info("IUnRedoService 注入：本平台未提供实现（原厂 App.cs:213-217），跳过");
        ApplyWindowPresentation();
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);

    /// <summary>诊断：列出当前 Application 持有的全部窗口及其可见性/句柄。</summary>
    private string DumpWindows()
    {
        System.Text.StringBuilder builder = new();
        foreach (Window window in _app.Windows)
        {
            try
            {
                System.Windows.Interop.WindowInteropHelper helper = new(window);
                builder.Append(window.GetType().Name)
                    .Append("(visible=").Append(window.IsVisible)
                    .Append(",hwnd=").Append(helper.Handle)
                    .Append(") ");
            }
            catch (Exception ex)
            {
                builder.Append(window.GetType().Name).Append("(err=").Append(ex.Message).Append(") ");
            }
        }

        return builder.Length == 0 ? "empty" : builder.ToString();
    }

    /// <summary>强制重绘桌面，清除已关闭窗口留下的画面残留。</summary>
    private static void ForceRedraw()
    {
        const uint RDW_INVALIDATE = 0x0001;
        const uint RDW_ERASE = 0x0004;
        const uint RDW_ALLCHILDREN = 0x0080;
        const uint RDW_UPDATENOW = 0x0100;
        RedrawWindow(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero,
            RDW_INVALIDATE | RDW_ERASE | RDW_ALLCHILDREN | RDW_UPDATENOW);
    }

    /// <summary>让 Dispatcher 处理一轮排队操作（同步流程下用于让闪屏/加载页真正绘制出来）。</summary>
    private static void PumpDispatcher()
    {
        DispatcherFrame frame = new();
        Dispatcher.CurrentDispatcher.BeginInvoke(
            DispatcherPriority.Background,
            new Action(() => frame.Continue = false));
        Dispatcher.PushFrame(frame);
    }


    // ---------- 三处注入点（宿主 override，不重写顺序） ----------

    private static void Step(string text)
    {
        try
        {
            System.IO.File.AppendAllText(
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), "suneye-appboot2-steps.txt"),
                DateTime.Now.ToString("O") + " " + text + Environment.NewLine);
        }
        catch
        {
        }
    }

    /// <summary>原厂 <c>Program.BeforeStartPart()</c> 的注入点（后台最高优先级线程）。未注入时走原厂实现。</summary>
    public Action? BeforeStartPartHook { get; set; }

    /// <summary>原厂 <c>Program.BeforeStartMian()</c> 的注入点（主线程）。未注入时走原厂实现。</summary>
    public Action? BeforeStartMianHook { get; set; }

    /// <summary>原厂 <c>Program.AppAfterStart()</c> 的注入点。未注入时走原厂实现。</summary>
    public Action? AppAfterStartHook { get; set; }

    private void OnBeforeStartPart() => (BeforeStartPartHook ?? Program.BeforeStartPart)();

    private void OnBeforeStartMian() => (BeforeStartMianHook ?? Program.BeforeStartMian)();

    private void OnAppAfterStart() => (AppAfterStartHook ?? Program.AppAfterStart)();

    /// <summary>原厂 <c>App.cs:187-195</c>：最近方案恢复。</summary>
    protected virtual void OnRestoreRecentSolution()
    {
        LogHelper.Info("最近方案启动恢复：本平台由方案管理器流程处理（原厂 App.cs:187-195）");
    }

    /// <summary>原厂 <c>App.cs:196-212</c>：授权到期提醒。</summary>
    protected virtual void OnLicenseRemind()
    {
        LogHelper.Info("授权到期提醒：本平台授权为占位实现（原厂 App.cs:196-212）");
    }

    /// <summary>原厂 <c>App.ShowFrontendUI</c>（<c>App.cs:233-247</c>）：HMI 前端，本平台未迁移。</summary>
    protected virtual void ShowFrontendUI()
    {
        throw new NotSupportedException("FrontendFirst=True 需要前端 UI（原厂 FrontendUI），本平台尚未迁移该模块。");
    }

    /// <summary>
    /// 原厂 <c>App.ShowMainWindow</c>（<c>App.cs:354-366</c>）。
    ///
    /// 迁移适配：
    /// - 主窗由宿主通过 <see cref="Program.ShowMainWindowHandler"/> 提供（本方主窗创建在 UI 层）；
    /// - 原厂的主窗进度遮罩绑定（<c>IsShowProgressMask</c>/<c>MaskMessage</c>）在本方主窗上不存在，
    ///   本方以 <c>UpdateSolutionLoadingOverlay</c> 承担，故不绑定；
    /// - <c>ConfigZoomIndex</c>/<c>RecoverMainWindowState</c> 在本方位于 <c>MainWindowData</c>。
    /// </summary>
    internal void ShowMainWindow()
    {
        Program.ShowMainWindow();

        MainWindowData? data = Program.MainData;
        Window? window = _app.MainWindow;
        if (data == null || window == null)
        {
            return;
        }

        _ = data.ConfigZoomIndex;
        data.RecoverMainWindowState(window);
    }

    internal void RemoveMainWindowClosingHandle()
    {
        if (_app.MainWindow != null)
        {
            _app.MainWindow.Closing -= MainWindow_Closing;
        }
    }

    internal void AddMainWindowClosingHandle()
    {
        if (_app.MainWindow != null)
        {
            _app.MainWindow.Closing -= MainWindow_Closing;
            _app.MainWindow.Closing += MainWindow_Closing;
        }
    }

    /// <summary>原厂 <c>App.MainWindow_Closing</c>；<c>Program.IsCancelClose</c> 本平台无对应，按不拦截处理。</summary>
    private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        LogHelper.Info("Main Window close.");
        if (!e.Cancel)
        {
            LogHelper.Info("Window close process start.");
            Ioc.Get<IApplicationOperation>()?.Dispose();
            LogHelper.Info("Window close process end.");
        }
    }

    private void ApplyWindowPresentation()
    {
        Window? mainWindow = _app.MainWindow;
        if (mainWindow == null)
        {
            return;
        }

        if (Convert.ToBoolean(ConfigurationHelper.GetConfig("IsMaximizedForVM"))
            && mainWindow.WindowState != WindowState.Maximized)
        {
            mainWindow.WindowState = WindowState.Maximized;
        }

        if (Convert.ToBoolean(ConfigurationHelper.GetConfig("IsFullScreenForVM")))
        {
            mainWindow.Left = 0;
            mainWindow.Top = 0;
            mainWindow.Width = SystemParameters.PrimaryScreenWidth;
            mainWindow.Height = SystemParameters.PrimaryScreenHeight;
        }
    }

    /// <summary>原厂 <c>App.DoneException</c>：启动异常收尾。授权分支本平台无对应，直接记录并关闭。</summary>
    private void DoneException(Exception ex)
    {
        LogHelper.objLog?.Error("启动失败:" + ex.Message);
        LogHelper.Info("启动失败：" + ex);
        _app.Shutdown(-1);
    }

    /// <summary>原厂 <c>App.DeEventWait</c>：释放两个同步事件。</summary>
    public void Dispose()
    {
    }

    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        LogHelper.objLog?.Error("DispatcherUnhandledException:" + e.Exception);
    }

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        LogHelper.objLog?.Error("UnhandledException:" + e.ExceptionObject);
    }

    private void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        LogHelper.objLog?.Error("UnobservedTaskException:" + e.Exception);
    }
}
