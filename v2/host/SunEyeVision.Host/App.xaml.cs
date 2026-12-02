using System.Threading;
using System.Windows;
using SunEyeVision.Localization;

namespace SunEyeVision.Host;

/// <summary>
/// 宿主启动入口。顺序与线程模型照原厂 <c>ExeEntry/VisionMaster/App.cs:92-229</c>：
/// 闪屏线程与启动前线程并行，主线程完成主窗口侧初始化，两线程汇合后再装配并显示主窗口。
/// </summary>
public partial class App : Application
{
    private readonly ManualResetEventSlim _splashReleased = new(false);
    private readonly ManualResetEventSlim _startupPartDone = new(false);
    private Exception? _startupFailure;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 原厂 App.cs:100-119 —— 闪屏在独立 STA 线程显示，初始化完成后由主线程放行。
        var splashThread = new Thread(ShowSplash) { IsBackground = true, Name = "Splash" };
        splashThread.SetApartmentState(ApartmentState.STA);
        splashThread.Start();

        // 原厂 App.cs:120-143 —— 启动前工作在独立线程、最高优先级执行。
        var startupThread = new Thread(() =>
        {
            try
            {
                StartupSequence.BeforeStartPart();
            }
            catch (Exception error)
            {
                _startupFailure = error;
            }
            finally
            {
                _startupPartDone.Set();
            }
        })
        {
            IsBackground = true,
            Priority = ThreadPriority.Highest,
            Name = "StartupPart",
        };
        startupThread.SetApartmentState(ApartmentState.STA);
        startupThread.Start();

        // 原厂 App.cs:144-156 —— 主线程同步完成主窗口侧的初始化。
        try
        {
            StartupSequence.BeforeStartMian();
        }
        catch (Exception error)
        {
            _startupFailure ??= error;
        }

        // 原厂 App.cs:157-162 —— 两线程汇合；子线程异常统一回主线程处理。
        _startupPartDone.Wait();
        if (_startupFailure is not null)
        {
            _splashReleased.Set();
            MessageBox.Show(_startupFailure.ToString(), "启动失败", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        // 原厂 App.cs:163-166 —— 先关闪屏，再做运行期装配。
        _splashReleased.Set();
        StartupSequence.AppAfterStart();

        // 原厂 App.cs:167-185 —— 登录判定后显示主窗口；本产品暂无角色区分，直接显示。
        ShowMainWindow();
        ShutdownMode = ShutdownMode.OnMainWindowClose;
    }

    private void ShowSplash()
    {
        var splash = new SplashWindow();
        splash.Show();
        _splashReleased.Wait();
        splash.Dispatcher.InvokeShutdown();
    }

    private static void ShowMainWindow()
    {
        // 原厂 App.cs:354-367 —— 主窗口在启动流程末尾创建并登记为 Application.MainWindow。
        var window = new MainWindow();
        // 原厂 MainWindowData.cs:971 —— 语言字典合入窗口资源（数据来自 <exe>/Lang/*.xaml）。
        window.Resources.MergedDictionaries.Add(LocalizationResourceDictionary.Instance);
        Current.MainWindow = window;
        window.Show();
    }
}
