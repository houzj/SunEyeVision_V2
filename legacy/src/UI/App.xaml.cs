using SunEyeVision.Infrastructure.Persistence.ApplicationData;
using SunEyeVision.UI.Services.Startup;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Interop;
using System.IO;
using SunEyeVision.UI.Features.WorkflowUI.Canvas.Adapters;
using SunEyeVision.Plugin.Infrastructure.Managers.Plugin;
using System.Diagnostics;
using System.Windows.Threading;
using System.Windows.Data;
using System.Threading;
using System.Threading.Tasks;
using SunEyeVision.UI.Shell.Windows;
using SunEyeVision.UI.Shell.Controls.Common;
using SunEyeVision.UI.Features.Dialogs;
using System.Runtime.InteropServices;

using SunEyeVision.Plugin.Editing.Wpf.Models;
using SunEyeVision.UI.Services;
using SunEyeVision.UI.Services.Monitoring;
using SunEyeVision.Foundation.Logging;
using System.Windows.Media;
using SunEyeVision.UI.Core;
using SunEyeVision.UI.Services.Interaction;
using SunEyeVision.UI.Shell;
using SunEyeVision.UI.Core;
using SunEyeVision.UI.Shared;
using SunEyeVision.UI.Shared.Events;
using SunEyeVision.Plugin.Runtime;

using SunEyeVision.UI.Features.Dialogs;

using SunEyeVision.UI.Features.GlobalVariableManager;
using SunEyeVision.UI.Features.Camera;

namespace SunEyeVision.UI;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : System.Windows.Application
{
    private static readonly TimeSpan CameraRestoreTimeout = TimeSpan.FromSeconds(10);
    private readonly Stopwatch _startupStopwatch = Stopwatch.StartNew();
    private bool _releaseProbe;
    private bool _startupRejected;
    private bool _servicesReady;
    private PluginManager? _pluginManager;
    private IDisposable? _desktopDirectoryPin;
    private ApplicationDataPaths? _dataPaths;
    private string? _requestedSolutionPath;
    // VM 的启动顺序是先进入方案管理器，用户选择方案后才创建工作区并显示方案加载遮罩。
    public StartPageSettings StartPreferences { get; private set; } = new();
    private string StartPreferencesFile => _dataPaths!.ConfigFile;
    // Keep the named marker rooted through shutdown cleanup; the OS closes it at process exit.
    private static IDisposable? _runningApplicationRegistration;
    private static SingleInstanceCoordinator? _singleInstance;
    private bool _instanceClosing;
    private bool _startupActivationReady;
    private bool _activationInProgress;
    // RPC_S_SERVER_UNAVAILABLE = 0x000006BA = 1722
    private const int RPC_S_SERVER_UNAVAILABLE = 1722;
    private const int HRESULT_RPC_UNAVAILABLE = unchecked((int)0x800706BA);

    // 监控定时器
    private DispatcherTimer? _monitorTimer;
    private int _monitorReportInterval = 30; // 每30秒报告一次

    private MainWindow? _mainWindow;
    private LoadingWindow? _startupLoadingWindow;
    private readonly CancellationTokenSource _startupCancellation = new();
    private readonly CancellationTokenSource _startupWatchdogCancellation = new();
    private int _startupCancellationHandled;
    private int _startupWatchdogStopped;
    private static readonly TimeSpan StartupTimeout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan StartupCancellationTimeout = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan StartupDispatcherGrace = TimeSpan.FromSeconds(3);
    private static readonly string StartupTracePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SunEyeVision", "Logs", "startup-trace.txt");
    private string? _lastStartupStage;

    static App()
    {
        // 只记录警告和错误级别的绑定信息，避免性能问题
        PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Warning;
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        ResetStartupTrace();
        WriteStartupMarker("after-reset");
        // First-run directory dialogs may temporarily be the only window; do not exit when they close.
        // 参数页框架能力探针：--params-probe [模块类型名]
        // 验证：迁移过来的参数页控件能否用「VmModule 实例」作为参数宿主直接渲染。
        int paramsProbeIndex = Array.FindIndex(e.Args, a => string.Equals(a, "--params-probe", StringComparison.OrdinalIgnoreCase));
        if (paramsProbeIndex >= 0)
        {
            string moduleType = paramsProbeIndex + 1 < e.Args.Length ? e.Args[paramsProbeIndex + 1] : "ImageSourceModuleTool";
            var probeSteps = Path.Combine(Path.GetTempPath(), "suneye-params-probe.txt");
            void ProbeStep(string text) => File.AppendAllText(probeSteps, DateTime.Now.ToString("O") + " " + text + Environment.NewLine);
            try
            {
                ShutdownMode = ShutdownMode.OnExplicitShutdown;
                StopStartupWatchdog();
                _startupLoadingWindow?.Hide();

                string baseDir = AppContext.BaseDirectory;
                string[] candidates =
                {
                    Path.Combine(baseDir, "SunEyeVision.Tool.ImageSource.Runtime.dll"),
                    Path.Combine(baseDir, "SunEyeVision.Tool.BlobAnalysis.Runtime.dll")
                };

                Type? target = null;
                foreach (string file in candidates.Where(File.Exists))
                {
                    var asm = Assembly.LoadFrom(file);
                    target = asm.GetTypes().FirstOrDefault(t => t.Name == moduleType);
                    if (target != null)
                    {
                        break;
                    }
                }

                if (target == null)
                {
                    ProbeStep("type-not-found: " + moduleType);
                    Shutdown(2);
                    return;
                }

                ProbeStep("type=" + target.FullName);
                // 参数页靠 VmModule.ModuleDir 定位 AlgorithmTab.xml；
                // 无参构造不会设置模块名，这里优先用 (object) 构造（内部固定模块名 = ImageSourceModule）。
                object? instance;
                var namedCtor = target.GetConstructor(new[] { typeof(object) });
                if (namedCtor != null)
                {
                    instance = namedCtor.Invoke(new object?[] { null });
                    ProbeStep("ctor=named");
                }
                else
                {
                    instance = Activator.CreateInstance(target);
                    ProbeStep("ctor=default");
                }

                // 参数页靠 StrModuleName → ModuleDir → AlgorithmTab.xml；
                // 手工实例不带模块名，这里显式设置，让框架能按原厂目录定位声明。
                target.GetProperty("StrModuleName", BindingFlags.Public | BindingFlags.Instance)
                    ?.SetValue(instance, moduleType.Replace("ModuleTool", "Module"));

                string moduleName = instance?.GetType()
                    .GetProperty("StrModuleName", BindingFlags.Public | BindingFlags.Instance)
                    ?.GetValue(instance)?.ToString() ?? "(null)";
                string moduleDir = (instance as SunEyeVision.SourceContracts.IVmModule)?.ModuleDir ?? "(null)";
                ProbeStep($"instance={instance != null} moduleName={moduleName} moduleDir={moduleDir}");
                if (instance is not SunEyeVision.SourceContracts.IParamsConfig config)
                {
                    ProbeStep("not-IParamsConfig");
                    Shutdown(3);
                    return;
                }

                // 参数页渲染前会检查 IParamsConfig.XmlPath 是否存在（原厂 VmModule.cs:1819 在模块初始化时赋值）。
                string xmlPath = Path.Combine(moduleDir, moduleName + "AlgorithmTab.xml");
                config.XmlPath = xmlPath;
                ProbeStep("xmlPath=" + xmlPath + " exists=" + File.Exists(xmlPath));

                // 诊断：手工建参数树，打印节点实际类型与属性，用于比对模板绑定（VisibilityA/CurValueA）。
                var probeRoot = new SunEyeVision.SourceParameter.ParamTab.AlgorithmTabRoot(config);
                ProbeStep($"tabs={probeRoot.Tabs.Count}");
                object? firstTab = probeRoot.Tabs.Count > 0 ? probeRoot.Tabs[0] : null;
                ProbeStep("tab-type=" + firstTab?.GetType().FullName);
                if (firstTab != null)
                {
                    ProbeStep("tab-props=" + string.Join(",", firstTab.GetType().GetProperties().Select(pp => pp.Name).Take(20)));

                    var cats = firstTab.GetType().GetProperty("CategorysA")?.GetValue(firstTab) as System.Collections.IEnumerable;
                    object? firstCat = cats?.Cast<object>().FirstOrDefault();
                    ProbeStep("cat-type=" + firstCat?.GetType().FullName);
                    var items = firstCat?.GetType().GetProperty("Items")?.GetValue(firstCat) as System.Collections.IEnumerable;
                    object? firstItem = items?.Cast<object>().FirstOrDefault();
                    ProbeStep("item-type=" + firstItem?.GetType().FullName);
                    if (firstItem != null)
                    {
                        ProbeStep("item-props=" + string.Join(",", firstItem.GetType().GetProperties().Select(pp => pp.Name).Take(24)));
                    }
                }

                var window = new SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.ParamsConfigControlBase
                {
                    ParamsConfig = config,
                    Width = 960,
                    Height = 720
                };
                var host = new System.Windows.Window
                {
                    Title = "参数页探针 - " + moduleType,
                    Content = window,
                    Width = 980,
                    Height = 760
                };

                // 参数行是「隐式 DataTemplate（按 DataType 匹配）」：把迁移过来的参数页资源字典挂进作用域，
                // 字段才会渲染成下拉框/数值框等真实控件，而不是退化为文本。
                // 只加载完整原厂模板（3994 行），避免与管理器里的 309 行精简版互相覆盖 mydt/ParamObject。
                string[] dictionaries =
                {
                    "/SunEyeVision.Plugin.Wpf;component/Themes/Native/Composition/ParameterPresentation/styles/paramusercontroldatatemplate.xaml"
                };
                foreach (string dictionaryPath in dictionaries)
                {
                    try
                    {
                        host.Resources.MergedDictionaries.Add(new System.Windows.ResourceDictionary
                        {
                            Source = new Uri(dictionaryPath, UriKind.Relative)
                        });
                        ProbeStep("dict-ok: " + Path.GetFileName(dictionaryPath));
                    }
                    catch (Exception dictionaryError)
                    {
                        ProbeStep("dict-failed: " + Path.GetFileName(dictionaryPath) + " " + dictionaryError.Message);
                    }
                }
                System.Windows.Application.Current.MainWindow = host;
                host.Show();
                ProbeStep("shown");
            }
            catch (Exception probeError)
            {
                ProbeStep("FAILED " + probeError);
            }
            return;
        }

        BootStep("onstartup-enter");
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        // 与 VM 原件一致：工作目录固定为程序目录，保证从快捷方式、文件关联或任意目录启动时相对路径可用。
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);
        try
        {
            WriteStartupMarker("before-application-lifetime-gate");
            _runningApplicationRegistration = ApplicationLifetimeGate.TryRegister();
            if (_runningApplicationRegistration == null)
                throw new InvalidOperationException("SunEyeVision 正在卸载或维护，请等待操作结束后再启动。");
            WriteStartupMarker("after-application-lifetime-gate");
        }
        catch (Exception ex)
        {
            _startupRejected = true;
            if (e.Args.Length == 0 || (e.Args[0] != "--release-probe"&&e.Args[0]!="--toolbox-probe"))
                MessageBox.Show($"无法启动 SunEyeVision：{ex.Message}", "SunEyeVision", MessageBoxButton.OK, MessageBoxImage.Information);
            else if(e.Args.Length==2)
            {
                try{File.WriteAllText(e.Args[1],System.Text.Json.JsonSerializer.Serialize(new{status="Rejected",stage="startup-admission",error=ex.Message}));}
                catch { /* A rejected probe must still exit when its diagnostic path is unavailable. */ }
            }
            Shutdown(1);
            return;
        }
        // Release probe runs before device/service initialization, so it cannot connect hardware.
        if (e.Args.Length == 2 && (e.Args[0] == "--release-probe" || e.Args[0] == "--toolbox-probe"))
        {
            _releaseProbe = true;
            try
            {
                // Optional toolbox validation loads plugins and presentation metadata only.
                // It still exits before device/service/solution initialization.
                var inspectToolbox = e.Args[0] == "--toolbox-probe";
                var beforeAdmissionMs = _startupStopwatch.ElapsedMilliseconds;
                var probePluginManager=inspectToolbox?new PluginManager():null;
                if (inspectToolbox)
                    await probePluginManager!.LoadPluginsAsync();
                var admission = inspectToolbox ? probePluginManager!.DesktopAdmission ?? throw new InvalidOperationException("缺少已准入工具目录。") : null;
                var toolbox = admission is null ? null : new SunEyeVision.UI.Shell.Controls.Toolbox.ToolboxViewModel(admission);
                if(inspectToolbox)probePluginManager!.AssertCompleteReleaseToolSet();
                var info = new
                {
                    beforeAdmissionMs,
                    admissionStageMs = probePluginManager?.LastAdmissionStageMs,
                    admissionLoadSubstageMs = probePluginManager?.DesktopAdmission?.LastLoadSubstageMs,
                    probeTotalMs = _startupStopwatch.ElapsedMilliseconds,
                    releaseVersion = SunEyeVision.Foundation.Versioning.AppVersionInfo.Product,
                    channel = SunEyeVision.Foundation.Versioning.AppVersionInfo.Channel,
                    releaseDate = SunEyeVision.Foundation.Versioning.AppVersionInfo.ReleaseDate,
                    commit = SunEyeVision.Foundation.Versioning.AppVersionInfo.Commit,
                    toolContract = SunEyeVision.Plugin.Editing.Wpf.Core.ToolContract.Version,
                    startupWindowBackground = (TryFindResource(SunEyeVision.UI.Themes.Base.ThemeKeys.WindowBackgroundBrush) as SolidColorBrush)?.Color.ToString(),
                    toolboxCategories = toolbox?.Categories.Select(c => new { name = c.Name, icon = c.Icon, count = c.ToolCount }).ToArray(),
                    toolboxTools = toolbox?.AllTools.Select(t => new { id = t.ToolId, name = t.Name, category = t.Category, icon = t.Icon, iconSource=t.IconSource, available=t.IsAvailable }).ToArray(),
                    loadedDirectoryToolAssemblies = inspectToolbox ? AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetName().Name).Intersect(admission!.Directory.Tools.Select(t=>Path.GetFileNameWithoutExtension(t.AssemblyPath))).ToArray() : null,
                    toolComponents = inspectToolbox ? admission!.GetComponentMetadata() : null
                };
                File.WriteAllText(e.Args[1], System.Text.Json.JsonSerializer.Serialize(info));
                Shutdown(0);
            }
            catch(Exception ex)
            {
                try{File.WriteAllText(e.Args[1],System.Text.Json.JsonSerializer.Serialize(new{status="Rejected",stage="toolbox-admission",error=ex.Message}));}catch{ }
                Shutdown(1);
            }
            return;
        }
        try
        {
            WriteStartupMarker("before-argument-parse");
            StartupLaunchContext.Current = StartupLaunchContext.Parse(e.Args);
            _requestedSolutionPath = StartupLaunchContext.Current.SolutionPath;
            WriteStartupMarker("after-argument-parse");
        }
        catch (Exception ex)
        {
            _startupRejected = true;
            ThemeMessageDialog.Show(ex.Message, "启动参数无效", MessageBoxButton.OK, ThemeMessageDialog.MessageIcon.Error);
            Shutdown(1); return;
        }
        try
        {
            WriteStartupMarker("before-single-instance-register");
            _singleInstance = SingleInstanceCoordinator.TryStart(HandleInstanceActivationAsync, StartupLaunchContext.Current.InstanceIdentity);
            WriteStartupMarker(_singleInstance == null ? "after-single-instance-register-null" : "after-single-instance-register");
            if (_singleInstance == null)
            {
                _startupRejected = true;
                WriteStartupMarker("before-single-instance-forward");
                var activation = await SingleInstanceCoordinator.SendAsync(_requestedSolutionPath, identity: StartupLaunchContext.Current.InstanceIdentity);
                WriteStartupMarker($"after-single-instance-forward-accepted={activation.Accepted}");
                if (!activation.Accepted)
                    ThemeMessageDialog.Show(activation.Message, "SunEyeVision 已在运行",
                        MessageBoxButton.OK, ThemeMessageDialog.MessageIcon.Info);
                Shutdown(activation.Accepted ? 0 : 2);
                return;
            }
        }
        catch (Exception ex)
        {
            _startupRejected = true;
            ThemeMessageDialog.Show("无法建立单实例保护，启动已取消：" + ex.Message,
                "SunEyeVision", MessageBoxButton.OK, ThemeMessageDialog.MessageIcon.Error);
            Shutdown(1);
            return;
        }
        LogStartupStage("OnStartup.Enter", $"args={e.Args.Length}");
        // 设置控制台编码为UTF-8，解决中文乱码问题
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        LogStartupStage("OnStartup.Pre warm skipped", "对齐原厂的启动流程不做通用图像/线程池预热");

        // 添加FirstChanceException处理 - 捕获RPC异常避免调试器中断
        AppDomain.CurrentDomain.FirstChanceException += OnFirstChanceException;

        base.OnStartup(e);
        LogStartupStage("Application base OnStartup completed");

        // 先显示启动加载窗口，再完成运行环境初始化。原厂先完成启动阶段，
        // 方案管理器属于启动完成后的用户入口，不能反过来阻塞插件和服务初始化。
        try
        {
            _startupLoadingWindow = new LoadingWindow("正在准备运行环境");
            _startupLoadingWindow.CancelRequested += StartupLoadingWindow_CancelRequested;
            _startupLoadingWindow.Show();
            _ = MonitorStartupTimeoutAsync();
            InitializeDataPathsAndPreferences();
        BootStep("datapaths-ok");
        }
        catch (Exception ex)
        {
            LogStartupStage("Startup solution manager failed", ex.ToString());
            _startupRejected = true;
            ThemeMessageDialog.Show("无法打开方案管理器：" + ex.Message, "启动失败", MessageBoxButton.OK, ThemeMessageDialog.MessageIcon.Error);
            Shutdown(1);
            return;
        }

        // 界面版本一律经 AppVersionInfo（rule-022 单一真源），由宿主注册给框架层。
        SunEyeVision.Plugin.Wpf.Native.Shell.NativeShellBootstrap.VersionTextProvider =
            () => "V" + SunEyeVision.Foundation.Versioning.AppVersionInfo.Product;

        // S2 渲染验证入口：--guide-probe 单独显示启动引导页，用于核验本方品牌图标（不参与正常启动）。
        // 打包阶段入口（任务板 P0-2）：把本方工具翻译成原厂模块声明目录，写完即退出，不启动界面。
        var emitArgument = Array.Find(e.Args, argument => string.Equals(argument, "--emit-module-declarations", StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(emitArgument))
        {
            ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown;
            try
            {
                int emitted = SunEyeVision.Plugin.Wpf.Native.Shell.ToolModuleDeclarationEmitter.Emit(AppDomain.CurrentDomain.BaseDirectory);
                File.WriteAllText(Path.Combine(Path.GetTempPath(), "suneye-emit-result.txt"), "emitted=" + emitted);
            }
            catch (Exception emitError)
            {
                File.WriteAllText(Path.Combine(Path.GetTempPath(), "suneye-emit-result.txt"), "failed: " + emitError);
            }
            Shutdown();
            return;
        }

        var guideProbeArgument = Array.Find(e.Args, argument => string.Equals(argument, "--guide-probe", StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(guideProbeArgument))
        {
            ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown;
            _startupLoadingWindow?.Hide();
            var guideSteps = Path.Combine(Path.GetTempPath(), "suneye-guide-probe-steps.txt");
            void GuideStep(string text) => File.AppendAllText(guideSteps, DateTime.Now.ToString("O") + " " + text + Environment.NewLine);
            DispatcherUnhandledException += (_, args2) =>
            {
                File.AppendAllText(guideSteps, DateTime.Now.ToString("O") + " UNHANDLED " + args2.Exception + Environment.NewLine);
                args2.Handled = true;
            };
            try
            {
                GuideStep("before-EnsureMainData");
                var guideData = SunEyeVision.Plugin.Wpf.Native.Shell.NativeShellBootstrap.EnsureMainData();
                GuideStep("after-EnsureMainData");
                GuideStep("before-new-GuideWindow");
                var guideWindow = new SunEyeVision.Plugin.Wpf.Native.Shell.Views.Guide.GuideWindow
                {
                    DataContext = guideData
                };
                GuideStep("after-new-GuideWindow");
                System.Windows.Application.Current.MainWindow = guideWindow;
                guideWindow.Show();
                GuideStep("after-show");
            }
            catch (Exception guideError)
            {
                File.WriteAllText(Path.Combine(Path.GetTempPath(), "suneye-guide-probe-error.txt"), guideError.ToString());
                ThemeMessageDialog.Show("引导页验证失败：" + guideError.Message, "验证失败", MessageBoxButton.OK, ThemeMessageDialog.MessageIcon.Error);
            }
            StopStartupWatchdog();
            return;
        }

        // 原厂启动编排：--native-boot 走迁移件 AppBoot（对应原厂 App.cs 的 OnStartup 结构）。
        var nativeBootArgument = Array.Find(e.Args, argument => string.Equals(argument, "--native-boot", StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(nativeBootArgument))
        {
            ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown;
            // 原厂序列含模态引导页（WecPage → ShowDialog），会阻塞当前流程，看门狗须先停。
            StopStartupWatchdog();
            _startupLoadingWindow?.Hide();
            try
            {
                SunEyeVision.Plugin.Wpf.Native.Shell.NativeShellBootstrap.RegisterShowMainWindow(() =>
                {
                    var bootWindow = SunEyeVision.Plugin.Wpf.Native.Shell.NativeShellBootstrap.CreateMainWindow();
                    System.Windows.Application.Current.MainWindow = bootWindow;
                    bootWindow.Show();
                    SunEyeVision.Plugin.Wpf.Native.Shell.NativeShellBootstrap.WriteTemplateDiagnostics(bootWindow, "native-boot");
                });

                var boot = new SunEyeVision.Plugin.Wpf.Native.Shell.AppBoot(this) { args = e.Args };
                boot.Run(e);
            }
            catch (Exception bootError)
            {
                File.WriteAllText(Path.Combine(Path.GetTempPath(), "suneye-native-boot-error.txt"), bootError.ToString());
                ThemeMessageDialog.Show("启动失败：" + bootError.Message, "启动失败", MessageBoxButton.OK, ThemeMessageDialog.MessageIcon.Error);
            }
            return;
        }

        // B3 可行性验证入口：--native-shell 直接用原厂主窗（BaseWindow + TitleBar + 工作区）替换自研壳，
        // 不影响正常启动路径；跑通后再改默认分支。
        var nativeShellArgument = Array.Find(e.Args, argument => string.Equals(argument, "--native-shell", StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(nativeShellArgument))
        {
            var nativeSteps = Path.Combine(Path.GetTempPath(), "suneye-native-shell-steps.txt");
            void NativeStep(string text) => File.AppendAllText(nativeSteps, DateTime.Now.ToString("O") + " " + text + Environment.NewLine);
            ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown;
            DispatcherUnhandledException += (_, args) =>
            {
                File.AppendAllText(nativeSteps, DateTime.Now.ToString("O") + " UNHANDLED " + args.Exception + Environment.NewLine);
                args.Handled = true;
            };
            _startupLoadingWindow?.Hide();
            try
            {
                NativeStep("before-create-native-shell");
                // 资源来源开关：SUNEYE_OWN_RESOURCES=1 时强制走 exe 目录（等价原厂 StartClientMode=0），
                // 用于验证"运行期依赖全部来自本方发布目录"。默认不改变原行为。
                if (string.Equals(Environment.GetEnvironmentVariable("SUNEYE_OWN_RESOURCES"), "1", StringComparison.Ordinal))
                {
                    SunEyeVision.SourceCommon.Utility.SingleInstance.CurrentPathHelper.Instance.IsSDKMode = false;
                }

                SunEyeVision.Plugin.Wpf.Native.Shell.NativeShellBootstrap.RegisterShowMainWindow(() => { });
                var nativeShell = SunEyeVision.Plugin.Wpf.Native.Shell.NativeShellBootstrap.CreateMainWindow();
                NativeStep("after-create-native-shell");
                System.Windows.Application.Current.MainWindow = nativeShell;
                nativeShell.Show();
                SunEyeVision.Plugin.Wpf.Native.Shell.NativeShellBootstrap.WriteTemplateDiagnostics(nativeShell, "after-show");
                NativeStep("after-show-native-shell");
            }
            catch (Exception nativeShellError)
            {
                var report = Path.Combine(Path.GetTempPath(), "suneye-native-shell-error.txt");
                File.WriteAllText(report, nativeShellError.ToString());
                NativeStep("FAILED " + nativeShellError.Message);
                ThemeMessageDialog.Show("原厂主窗创建失败：" + nativeShellError.Message, "验证失败", MessageBoxButton.OK, ThemeMessageDialog.MessageIcon.Error);
            }
            StopStartupWatchdog();
            return;
        }

        // P2-D 接线前的可行性验证入口：--vmsol-probe=<方案路径> 直接打开原厂画布，不影响正常启动。
        var probeArgument = Array.Find(e.Args, argument => argument.StartsWith("--vmsol-probe=", StringComparison.OrdinalIgnoreCase));        if (!string.IsNullOrEmpty(probeArgument))
        {
            var steps = Path.Combine(Path.GetTempPath(), "suneye-vmsol-steps.txt");
            void Step(string text) => File.AppendAllText(steps, DateTime.Now.ToString("O") + " " + text + Environment.NewLine);
            // 先切到显式关闭：Hide 加载窗的瞬间没有可见窗口，默认 OnLastWindowClose 会直接结束应用。
            ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown;
            // 该分支早于全局异常处理器注册，先挂一个专用处理器，把崩溃原因写进步骤日志。
            DispatcherUnhandledException += (_, args) =>
            {
                File.AppendAllText(steps, DateTime.Now.ToString("O") + " UNHANDLED " + args.Exception + Environment.NewLine);
                args.Handled = true;
            };
            _startupLoadingWindow?.Hide();
            try
            {
                Step("before-new-window");
                var probeWindow = new VmSolutionProbeWindow();
                Step("after-new-window");
                probeWindow.LoadSolution(probeArgument.Substring("--vmsol-probe=".Length).Trim('"'));
                Step("after-load-solution");
                // 必须设为 MainWindow 持有强引用：否则局部变量被回收后窗口关闭，
                // OnLastWindowClose 会立刻结束整个应用（表现为“显示后秒退”）。
                System.Windows.Application.Current.MainWindow = probeWindow;
                probeWindow.Show();
                Step("after-show");
            }
            catch (Exception probeError)
            {
                // 该分支早于全局异常处理器注册，必须自己留痕，否则进程静默退出无从定位。
                var report = Path.Combine(Path.GetTempPath(), "suneye-vmsol-probe-error.txt");
                File.WriteAllText(report, probeError.ToString());
                ThemeMessageDialog.Show("原厂画布验证失败：" + probeError.Message, "验证失败", MessageBoxButton.OK, ThemeMessageDialog.MessageIcon.Error);
            }
            // 验证窗口已就绪，必须停掉启动看门狗，否则 30 秒后误报“启动超时”。
            StopStartupWatchdog();
            return;
        }

        // 单一启动路径：主窗口由原厂启动编排（AppBoot → NativeShellBootstrap.CreateMainWindow）创建，
        // 这里不再提前创建自研壳窗口，避免同时存在两套壳。

        // 本方服务注册：原厂对应 Program.InitMainWindow 内的服务初始化（模块宿主之外的部分）。
        BootStep("before-service-init");
        ServiceInitializer.InitializeServices();
        BootStep("after-service-init");

        // 原厂启动编排（App.cs 迁移件）：闪屏 → BeforeStartPart → BeforeStartMian → AppAfterStart → 引导页 → 主窗。
        // 主窗创建由宿主提供（原厂 App.ShowMainWindow 内部 new MainWindow）。
        SunEyeVision.Plugin.Wpf.Native.Shell.NativeShellBootstrap.RegisterShowMainWindow(() =>
        {
            var window = SunEyeVision.Plugin.Wpf.Native.Shell.NativeShellBootstrap.CreateMainWindow();
            System.Windows.Application.Current.MainWindow = window;
            window.Show();
            SunEyeVision.Plugin.Wpf.Native.Shell.NativeShellBootstrap.WriteTemplateDiagnostics(window, "appboot");
        });

        // 原厂启动序列包含模态引导页（WecPage → ShowDialog），会长时间阻塞；
        // 启动看门狗按 30s 超时判失败并触发取消，必须在此之前停掉。
        StopStartupWatchdog();
        _startupLoadingWindow?.Hide();

        BootStep("before-AppBoot");
        using (var boot = new SunEyeVision.Plugin.Wpf.Native.Shell.AppBoot(this) { args = e.Args })
        {
            boot.Run(e);
        }


    }

    // The execution chain is managed code, so the CLR compiles its methods the first time a
    // real run reaches them. That is the first-run penalty a natively compiled platform does
    // not have, and it is the only part HALCON platform admission cannot cover. Preparing the
    // methods on a below-normal background thread moves the compilation into the gap between
    // startup and the first user execution without touching tool state or solution resources.
    private void StartExecutionJitWarmup(DesktopToolAdmission admission)
    {
        var assemblies = admission.Runtime.RuntimeAssemblies
            .Concat(new[]
            {
                typeof(SunEyeVision.Application.DocumentSession).Assembly,
                typeof(SunEyeVision.Execution.WorkflowExecutionEngine).Assembly
            })
            .Distinct()
            .ToArray();
        var thread = new Thread(() =>
        {
            try { RuntimeMethodWarmup.Prepare("execution-chain", assemblies); }
            catch (Exception error) { LogStartupStage("Execution JIT warmup failed", error.Message); }
        })
        {
            IsBackground = true,
            Name = "SunEyeVision.ExecutionJitWarmup",
            Priority = ThreadPriority.BelowNormal
        };
        thread.Start();
    }

    private void StartupLoadingWindow_CancelRequested(object? sender, EventArgs e)
    {
        if (Interlocked.Exchange(ref _startupCancellationHandled, 1) != 0)
            return;
        _startupRejected = true;
        _startupCancellation.Cancel();
        _startupLoadingWindow?.ShowCancelling();
        LogStartupStage("Startup cancellation requested", "source=loading-window");
    }

    private async Task<bool> StopStartupIfRequestedAsync()
    {
        if (!_startupCancellation.IsCancellationRequested)
            return false;
        await CancelStartupAsync();
        return true;
    }

    private async Task CancelStartupAsync()
    {
        _startupRejected = true;
        _startupCancellation.Cancel();
        try
        {
            var drain = DrainPluginDirectoryAsync();
            if (await Task.WhenAny(drain, Task.Delay(StartupCancellationTimeout)) != drain)
            {
                LogStartupStage("Startup cancellation cleanup timeout",
                    $"timeoutMs={StartupCancellationTimeout.TotalMilliseconds:0}");
            }
            else
            {
                await drain;
            }
        }
        catch (Exception ex)
        {
            LogStartupStage("Startup cancellation cleanup failed", ex.ToString());
        }
        finally
        {
            _startupLoadingWindow?.CloseProgrammatically();
            _startupLoadingWindow = null;
            if (!Dispatcher.HasShutdownStarted)
                Shutdown(0);
        }
    }

    private async Task MonitorStartupTimeoutAsync()
    {
        try
        {
            await Task.Delay(StartupTimeout, _startupWatchdogCancellation.Token).ConfigureAwait(false);
            if (Volatile.Read(ref _startupWatchdogStopped) != 0 || _startupRejected || _startupActivationReady)
                return;
            LogStartupStage("Startup timeout", $"timeoutMs={StartupTimeout.TotalMilliseconds:0}");
            // UI 线程被同步阶段堵住时，InvokeAsync 会一直排队：先探测 Dispatcher
            // 是否还能处理消息；无响应则走硬中止，保证不会出现只能杀进程的卡死窗口。
            var dispatcher = Dispatcher;
            var ping = dispatcher.InvokeAsync(() => { }, DispatcherPriority.Send);
            var completed = await Task.WhenAny(ping.Task, Task.Delay(StartupDispatcherGrace)).ConfigureAwait(false);
            if (!ReferenceEquals(completed, ping.Task))
            {
                AbortHungStartup("启动超时且界面线程无响应");
                return;
            }
            try { await ping.Task.ConfigureAwait(false); } catch { }
            await dispatcher.InvokeAsync(async () => await FailStartupTimeoutAsync());
        }
        catch (OperationCanceledException) when (_startupWatchdogCancellation.IsCancellationRequested) { }
        catch (Exception error)
        {
            LogStartupStage("Startup watchdog failed", error.ToString());
        }
    }

    /// <summary>
    /// UI 线程无响应或清理阶段无法退出时的最后一道保障：写独立轨迹、用独立 STA 线程
    /// 显示失败原因，然后强制结束进程。不能依赖 Dispatcher，否则同样被堵死。
    /// </summary>
    private void AbortHungStartup(string reason)
    {
        var stage = _lastStartupStage ?? "unknown";
        try
        {
            LogStartupStage("Startup hard abort", reason);
            var directory = Path.GetDirectoryName(StartupTracePath);
            if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
            File.AppendAllText(StartupTracePath,
                $"{DateTime.Now:O} [StartupTrace] HARD-ABORT reason={reason}; lastStage={stage}{Environment.NewLine}");
        }
        catch { }
        var thread = new Thread(() =>
        {
            try
            {
                MessageBox.Show(
                    $"启动已超过 {StartupTimeout.TotalSeconds:0} 秒且界面无响应，程序将强制退出。\n\n" +
                    $"最后阶段：{stage}\n\n启动轨迹：{StartupTracePath}",
                    "SunEyeVision 启动失败",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch { }
            Environment.Exit(1);
        })
        {
            IsBackground = false,
            Name = "SunEyeVision.StartupAbort"
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
    }

    private async Task FailStartupTimeoutAsync()
    {
        if (_startupRejected || Dispatcher.HasShutdownStarted) return;
        _startupRejected = true;
        _startupCancellation.Cancel();
        _startupLoadingWindow?.ShowError("启动超时：运行环境未能在 30 秒内完成。正在退出，请检查 startup-trace.txt。");
        try
        {
            ThemeMessageDialog.Show(
                "启动超时：运行环境未能在 30 秒内完成。\n\n请查看 startup-trace.txt 或日志中的最后一个 StartupTrace 阶段。",
                "SunEyeVision 启动失败", MessageBoxButton.OK, ThemeMessageDialog.MessageIcon.Error);
        }
        finally
        {
            _startupLoadingWindow?.CloseProgrammatically();
            _startupLoadingWindow = null;
            if (!Dispatcher.HasShutdownStarted) Shutdown(1);
        }
        await Task.CompletedTask;
    }


    private static void BootStep(string text)
    {
        try
        {
            File.AppendAllText(
                Path.Combine(Path.GetTempPath(), "suneye-ui-boot-steps.txt"),
                DateTime.Now.ToString("O") + " " + text + Environment.NewLine);
        }
        catch
        {
        }
    }

    private void StopStartupWatchdog()
    {
        if (Interlocked.Exchange(ref _startupWatchdogStopped, 1) == 0)
            _startupWatchdogCancellation.Cancel();
    }

    /// <summary>
    /// 处理启动决策
    /// </summary>
    private async Task HandleStartupDecisionAsync(
        SunEyeVision.Plugin.Infrastructure.Managers.Plugin.DesktopToolAdmission desktopAdmission,
        MainWindow? existingWindow = null)
    {
        var mainWindow = existingWindow ?? new MainWindow();
        var workspaceClock = Stopwatch.StartNew();
        mainWindow.InitializeWorkspace(desktopAdmission);
        workspaceClock.Stop();
        LogStartupStage("MainWindow.WorkspaceInitialized", $"elapsedMs={workspaceClock.Elapsed.TotalMilliseconds:F1}");
        if (!ReferenceEquals(_mainWindow, mainWindow))
        {
            _mainWindow = mainWindow;
            AttachMainWindowDiagnostics(mainWindow);
            System.Windows.Application.Current.MainWindow = mainWindow;
        }
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        mainWindow.UpdateSolutionLoadingOverlay("正在准备工作区", "启动服务已准备完成");
        await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.Render);
        // 原厂 GuideWindow 时序：引导层出现时主界面保持隐藏，关闭引导后才显示工作区，
        // 避免“欢迎页浮在已可见主界面上”的双窗口观感。
        var showShellBeforeGuide = _requestedSolutionPath != null;
        if (showShellBeforeGuide && !mainWindow.IsVisible)
            ShowMainWindow(mainWindow, "workspace shell");

        var openedByRequest = false;
        if (_requestedSolutionPath != null)
        {
            // A file launch never routes through the browser/registration dialog.
            mainWindow.ShowSolutionLoadingOverlay("正在打开方案", "正在读取方案并准备工作区");
            string? failure = null;
            try
            {
                if (mainWindow.DataContext is MainWindowViewModel vm)
                {
                    if (await vm.OpenExternalSolutionAsync(_requestedSolutionPath)) openedByRequest = true;
                    else failure = vm.LastWorkspaceOpenResult?.Error;
                }
            }
            finally { mainWindow.HideSolutionLoadingOverlay(); }
            if (!openedByRequest)
            {
                // 打开失败绝不能停在空壳：先保证有可编辑工作区，再明确报错。
                await EnsureEditableWorkspaceAsync(mainWindow);
                ThemeMessageDialog.Show(
                    string.IsNullOrWhiteSpace(failure) ? "该方案未被接纳，已为你保留可编辑的空白工作区。" : failure!,
                    "方案打开失败", MessageBoxButton.OK, ThemeMessageDialog.MessageIcon.Error);
            }
        }
        else
        {
            // 未指定方案时先建立可编辑空白工作区：引导层关闭后才不会落到"无效方案"。
            await EnsureEditableWorkspaceAsync(mainWindow);
        }

        mainWindow.HideSolutionLoadingOverlay();
        // 回放上次引导页选择的工具箱优先分类：不显示引导层（已隐藏/直接开文件）时同样生效。
        ApplyToolboxPreset(mainWindow);
        if (!openedByRequest && !StartPreferences.HideStartPage)
            await ShowStartPageAsync(mainWindow);
        else if (!mainWindow.IsVisible)
            // 引导页被隐藏或直接打开方案失败时没有走 ShowStartPageAsync 的收尾，
            // 必须在这里显式显示工作区，否则进程持有单实例锁但没有任何可见窗口，
            // 后续启动会被单实例转发拒绝（exit=2）。
            ShowMainWindow(mainWindow, "start page hidden or solution request");
    }

    /// <summary>
    /// 应用引导页卡片选择的工具箱优先分类（原厂 ToolBoxType 语义：只影响工具箱显示，不建方案）。
    /// </summary>
    private void ApplyToolboxPreset(MainWindow mainWindow)
    {
        var category = StartPreferences.ToolboxPreset switch
        {
            "locate" or "Position" => "定位",
            "detect" or "Defect" => "缺陷检测",
            "identify" or "Recognition" => "识别",
            _ => null
        };
        if (mainWindow.DataContext is not MainWindowViewModel vm) return;
        try
        {
            // 原厂语义：按选定类型调整工具箱分类优先级（目标分类置顶；通用方案恢复默认排列）。
            vm.Toolbox.ApplyPriorityPreset(category);
            // 默认保持工具箱收起（图标条），不自动展开；仅在列表模式下把目标分类展开到可见位置。
            var target = category is null ? null : vm.Toolbox.Categories.FirstOrDefault(c => c.Name == category);
            if (target is not null && !vm.Toolbox.IsCompactMode)
            {
                foreach (var item in vm.Toolbox.Categories) item.IsExpanded = ReferenceEquals(item, target);
                target.IsExpanded = true;
            }
            LogStartupStage("StartPage.ToolboxPreset", $"preset={StartPreferences.ToolboxPreset ?? "-"}; category={category ?? "-"}; first={vm.Toolbox.Categories.FirstOrDefault()?.Name ?? "-"}");
        }
        catch (Exception ex) { LogStartupStage("StartPage.ToolboxPresetFailed", ex.Message); }
    }

    /// <summary>
    /// 确保当前存在可编辑工作区（无会话时创建空白方案）。引导层出现前后都以此为不变量。
    /// </summary>
    private async Task<bool> EnsureEditableWorkspaceAsync(MainWindow mainWindow)
    {
        if (ServiceInitializer.SolutionManager.CurrentSession is not null) return true;
        mainWindow.ShowSolutionLoadingOverlay("正在创建方案", "正在准备空白方案工作区");
        try
        {
            if (mainWindow.DataContext is MainWindowViewModel vm && await vm.NewEmptySolutionAsync()) return true;
            return false;
        }
        finally { mainWindow.HideSolutionLoadingOverlay(); }
    }

    /// <summary>
    /// 在插件准入之前显示方案管理器。这里仅收集用户选择，不创建工作区、工具箱
    /// 或节点编辑器；选择完成后 OnStartup 才创建 MainWindow 并进入加载覆盖层。
    /// </summary>
    /// <summary>
    /// 数据根和起始页偏好在方案管理器前准备一次。后续服务/方案管理器初始化
    /// 复用同一实例，避免重复读取配置和重新判定根目录。
    /// </summary>
    private void InitializeDataPathsAndPreferences()
    {
        if (_dataPaths is not null)
            return;

        var context = StartupLaunchContext.Current;
        _dataPaths = context.IsIsolated
            ? ApplicationDataPaths.Open(Path.Combine(context.IsolatedRoot!, "Data"), "隔离启动根")
            : ApplicationDataPaths.OpenConfigured();
        ServiceInitializer.ConfigureDataPaths(_dataPaths);
        try
        {
            StartPreferences = StartPageSettings.Load(StartPreferencesFile);
        }
        catch (Exception ex)
        {
            VisionLogger.Instance.Log(LogLevel.Warning, "起始页偏好无法读取，本次显示起始页：" + ex.Message, "App");
            StartPreferences = new();
        }
    }

    public void SetStartPageHidden(bool hidden)
    {
        bool previous = StartPreferences.HideStartPage;
        StartPreferences.HideStartPage = hidden;
        try { SaveShellPreferences(); }
        catch { StartPreferences.HideStartPage = previous; throw; }
    }

    public void RecordRecentSolution(SunEyeVision.Application.DocumentSession session)
    {
        var path = session.LastWrittenSnapshot?.TargetPath;
        if (string.IsNullOrEmpty(path)) return;
        StartPreferences.RecordOpened(path, session.Document.Name);
        try { SaveShellPreferences(); }
        catch (Exception ex) { VisionLogger.Instance.Log(LogLevel.Warning, "方案已打开；最近记录写入或目录登记未完整完成：" + ex.Message, "App"); }
    }

    internal void SaveShellPreferences()
    {
        var paths=_dataPaths??throw new InvalidOperationException("应用数据目录尚未初始化。");
        StartPreferences.Save(paths.ConfigFile);
    }
    internal void SaveWindowLayout(SunEyeVision.UI.Shared.LayoutConfig layout)
    {
        var previous=StartPreferences.WindowLayout;StartPreferences.WindowLayout=layout;
        try{SaveShellPreferences();}catch{StartPreferences.WindowLayout=previous;throw;}
    }

    private void RemoveRecentSolution(string path)
    {
        var files = StartPreferences.RecentFiles.ToList();
        var dismissed = StartPreferences.DismissedPaths.ToList();
        StartPreferences.RecentFiles.RemoveAll(x => string.Equals(x.Path, path, StringComparison.OrdinalIgnoreCase));
        if (!StartPreferences.DismissedPaths.Contains(path, StringComparer.OrdinalIgnoreCase))
            StartPreferences.DismissedPaths.Add(path);
        try { SaveShellPreferences(); }
        catch { StartPreferences.RecentFiles = files; StartPreferences.DismissedPaths = dismissed; throw; }
    }

    public async Task ShowStartPageAsync(MainWindow mainWindow)
    {
        if (mainWindow.DataContext is not MainWindowViewModel vm) return;
        bool wasVisible = mainWindow.IsVisible;
        while (true)
        {
            // Existing catalog entries are optional suggestions, not prerequisites for file opening.
            var recent = StartPreferences.BuildRecentFiles();
            var page = new StartPageWindow(StartPreferences.HideStartPage, recent, SetStartPageHidden, RemoveRecentSolution);
            if (wasVisible) page.Owner = mainWindow;
            page.ShowDialog();
            LogStartupStage("StartPage.Result", $"action={page.SelectedAction}; template={page.SelectedTemplate ?? "-"}");
            // 原厂语义：卡片只记录工具箱优先分类，关闭只收尾，两者都不创建方案。
            if (page.SelectedTemplate is { Length: > 0 } preset)
            {
                StartPreferences.ToolboxPreset = preset;
                try { SaveShellPreferences(); } catch (Exception ex) { LogStartupStage("StartPage.PresetSaveFailed", ex.Message); }
            }
            switch (page.SelectedAction)
            {
                case StartPageAction.OpenFile:
                    if (page.SelectedPath == null || !await vm.OpenExternalSolutionAsync(page.SelectedPath)) continue;
                    break;
                case StartPageAction.NewSolution:
                    // 工作区在引导层出现前已建立；这里只保证不变量成立。
                    if (!await EnsureEditableWorkspaceAsync(mainWindow)) continue;
                    break;
                default:
                    // 关闭引导层：直接进入已有可编辑工作区，不新建、不退出。
                    if (!await EnsureEditableWorkspaceAsync(mainWindow)) continue;
                    break;
            }
            ApplyToolboxPreset(mainWindow);
            if (!mainWindow.IsVisible) ShowMainWindow(mainWindow, "start page selection");
            return;
        }
    }

    private Task? _pendingWorkspaceDeviceRestore;
    internal bool HasPendingWorkspaceDeviceRestore => _pendingWorkspaceDeviceRestore is { IsCompleted: false };
    internal async Task CompleteOpenedWorkspaceAsync()
    {
        if (System.Windows.Application.Current.MainWindow is not MainWindow main) return;
        if (!main.IsVisible) ShowMainWindow(main, "solution committed");
        main.ShowSolutionLoadingOverlay("正在恢复设备", "方案已打开，正在恢复已配置相机连接");
        try
        {
            var expected = ServiceInitializer.SolutionManager.CurrentSession;
            if (expected != null)
            {
                if (main.DataContext is MainWindowViewModel viewModel) viewModel.BindCommunicationToCurrentSession();
                await ServiceInitializer.CommunicationService.VerifyWorkspaceReadyAsync(expected.Document);
            }
            await RestoreCameraConnectionsAsync(ServiceInitializer.SolutionManager, main.UpdateSolutionLoadingOverlay, reportFailure: true);
        }
        finally { main.HideSolutionLoadingOverlay(); }
    }

    /// <summary>Reject new handoffs before closing windows/device cleanup; retain ownership until process exit.</summary>
    internal void MarkInstanceClosing()
    {
        _instanceClosing = true;
        _singleInstance?.BeginClosing();
    }

    internal async Task DrainPluginDirectoryAsync()
    {
        var manager = _pluginManager;
        if (manager is null) return;
        _desktopDirectoryPin?.Dispose();
        _desktopDirectoryPin=null;
        await manager.UnloadPluginsAsync();
        if (ReferenceEquals(_pluginManager, manager)) _pluginManager = null;
    }
    internal string PluginDrainDiagnostics => _pluginManager?.RuntimeLeaseDiagnostics ?? "插件管理器不存在";

    private Task<InstanceActivationResult> HandleInstanceActivationAsync(InstanceActivationRequest request)
    {
        return Dispatcher.InvokeAsync(() =>
        {
            if (_instanceClosing || Dispatcher.HasShutdownStarted)
                return new InstanceActivationResult(false, "SunEyeVision 正在退出，请等待退出完成后再启动。");
            if (request.ExpiresAt < DateTimeOffset.UtcNow)
                return new InstanceActivationResult(false, "启动请求已超时，请重试。");
            var visible = Windows.OfType<Window>().LastOrDefault(window => window.IsVisible && window.IsActive)
                ?? Windows.OfType<Window>().LastOrDefault(window => window.IsVisible);
            if (visible != null)
            {
                if (visible.WindowState == WindowState.Minimized) visible.WindowState = WindowState.Normal;
                visible.Activate();
            }
            if (string.IsNullOrEmpty(request.SolutionPath))
                return visible == null
                    ? new InstanceActivationResult(false, "SunEyeVision 正在启动，请稍后重试。")
                    : InstanceActivationResult.Delivered;
            if (!_startupActivationReady || _activationInProgress ||
                MainWindow is not MainWindow main || !main.IsVisible || !main.IsEnabled ||
                main.DataContext is not MainWindowViewModel viewModel || !viewModel.CanAcceptExternalActivation)
                return new InstanceActivationResult(false, "SunEyeVision 正在启动、处理对话框或切换方案，请完成当前操作后重试。");
            string path;
            try
            {
                path = Path.GetFullPath(request.SolutionPath);
                if (!path.EndsWith(".Sev", StringComparison.OrdinalIgnoreCase) || !File.Exists(path))
                    return new InstanceActivationResult(false, "方案文件不存在或扩展名不正确。");
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            { return new InstanceActivationResult(false, "方案路径无效。"); }
            _activationInProgress = true;
            // Ack delivery promptly; save/stop dialogs stay in the existing instance.
            Dispatcher.BeginInvoke(new Action(async () =>
            {
                try
                {
                    if (!_instanceClosing && main.IsVisible)
                        await viewModel.OpenExternalSolutionAsync(path);
                }
                finally { _activationInProgress = false; }
            }));
            return InstanceActivationResult.Delivered;
        }).Task;
    }


    private void ShowMainWindow(MainWindow mainWindow, string reason)
    {
        LogStartupStage("MainWindow.Show begin", $"reason={reason}");
        // 始终使用显式关机：主窗口 OnClosed 里已显式调用 Shutdown()，退出行为不变；
        // 但不能用 OnMainWindowClose——Application.MainWindow 可能被欢迎页或工具参数窗口占用，
        // 那样关闭这些附属窗口会把整个应用一起关掉（缺陷 DEF-001）。
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        System.Windows.Application.Current.MainWindow = mainWindow;
        mainWindow.Show();
        LogMainWindowState(mainWindow, "after Show");

        mainWindow.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() =>
        {
            LogMainWindowState(mainWindow, "DispatcherPriority.ApplicationIdle");
        }));
    }

    private void AttachMainWindowDiagnostics(MainWindow mainWindow)
    {
        mainWindow.SourceInitialized += (_, _) => LogMainWindowState(mainWindow, "SourceInitialized");
        mainWindow.Loaded += (_, _) => LogMainWindowState(mainWindow, "Loaded");
        mainWindow.ContentRendered += (_, _) =>
        {
            LogMainWindowState(mainWindow, "ContentRendered");
        };
        mainWindow.Activated += (_, _) => LogMainWindowState(mainWindow, "Activated");
        mainWindow.StateChanged += (_, _) => LogMainWindowState(mainWindow, "StateChanged");
        mainWindow.Closed += (_, _) => LogMainWindowState(mainWindow, "Closed");
    }

    private void LogMainWindowState(Window window, string stage)
    {
        try
        {
            var handle = new WindowInteropHelper(window).Handle;
            LogStartupStage($"MainWindow.{stage}",
                $"handle=0x{handle.ToInt64():X}, visible={window.IsVisible}, visibility={window.Visibility}, " +
                $"state={window.WindowState}, left={window.Left:F0}, top={window.Top:F0}, " +
                $"width={window.ActualWidth:F0}, height={window.ActualHeight:F0}, " +
                $"showInTaskbar={window.ShowInTaskbar}, presentationSource={PresentationSource.FromVisual(window) != null}");
        }
        catch (Exception ex)
        {
            LogStartupStage($"MainWindow.{stage}.diagnostic failed", ex.Message);
        }
    }

    private void LogStartupStage(string stage, string? detail = null)
    {
        var message = $"[StartupTrace] +{_startupStopwatch.ElapsedMilliseconds}ms {stage}" +
            (string.IsNullOrWhiteSpace(detail) ? string.Empty : $" | {detail}");
        _lastStartupStage = string.IsNullOrWhiteSpace(detail) ? stage : $"{stage} | {detail}";
        try
        {
            VisionLogger.Instance.Log(
                LogLevel.Info,
                message,
                "App");
        }
        catch
        {
            // 启动早期日志系统可能尚未完成初始化，埋点不能阻断应用启动。
        }

        // 启动卡死时 UI 线程可能无法再写日志，因此无论是否隔离启动都同步落一份
        // 独立时间线；硬超时中止时据此报告最后阶段。
        try
        {
            var isolatedRoot = StartupLaunchContext.Current.IsolatedRoot;
            var path = string.IsNullOrWhiteSpace(isolatedRoot)
                ? StartupTracePath
                : Path.Combine(isolatedRoot, "startup-trace.txt");
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
            File.AppendAllText(path, $"{DateTime.Now:O} {message}{Environment.NewLine}");
        }
        catch
        {
            // 诊断文件失败不能改变启动语义。
        }
    }

    private static void ResetStartupTrace()
    {
        try
        {
            if (File.Exists(StartupTracePath)) File.Delete(StartupTracePath);
        }
        catch
        {
            // 删除失败时保留旧文件，后续追加仍可定位本次启动。
        }
    }

    /// <summary>
    /// 启动早期不能依赖 StartupLaunchContext 或日志服务；用固定路径留下最小路径证据。
    /// </summary>
    private static void WriteStartupMarker(string stage)
    {
        try
        {
            var directory = Path.GetDirectoryName(StartupTracePath);
            if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
            File.AppendAllText(StartupTracePath,
                $"{DateTime.Now:O} [StartupMarker] {stage}{Environment.NewLine}");
        }
        catch
        {
            // 启动标记只用于诊断，不能改变启动语义。
        }
    }

    private void LogRuntimeIdentity()
    {
        try
        {
            var assembly = typeof(App).Assembly;
            var processPath = Process.GetCurrentProcess().MainModule?.FileName
                ?? assembly.Location;
            var fileInfo = new FileInfo(processPath);
            var informationalVersion = assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion;
            var fileVersion = assembly
                .GetCustomAttribute<AssemblyFileVersionAttribute>()
                ?.Version;

            LogStartupStage(
                "RuntimeIdentity",
                $"pid={Environment.ProcessId}, assembly={assembly.GetName().Name}, " +
                $"assemblyLocation={assembly.Location}, processPath={processPath}, " +
                $"informationalVersion={informationalVersion ?? "<none>"}, " +
                $"fileVersion={fileVersion ?? "<none>"}, " +
                $"fileLastWriteUtc={fileInfo.LastWriteTimeUtc:O}, fileLength={fileInfo.Length}");
        }
        catch (Exception ex)
        {
            LogStartupStage("RuntimeIdentity failed", ex.Message);
        }
    }

    private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        Exception ex = e.ExceptionObject as Exception;

        if (ex?.InnerException != null)
        {
            if (ex.InnerException.InnerException != null)
            {
                // 第二层内部异常，不做处理
            }
        }

        // 记录到日志系统
        try
        {
            var logger = VisionLogger.Instance;
            logger.Log(LogLevel.Error, $"全局未处理异常: {ex?.Message}", "App", ex);
            logger.Log(LogLevel.Error, $"异常类型: {ex?.GetType().FullName}", "App");
            logger.Log(LogLevel.Error, $"堆栈跟踪:\n{ex?.StackTrace}", "App");
            if (ex?.InnerException != null)
            {
                logger.Log(LogLevel.Error, $"内部异常: {ex.InnerException.Message}", "App", ex.InnerException);
            }
        }
        catch { }

        MessageBox.Show($"应用程序发生未处理的异常:\n{ex?.Message}\n\n堆栈跟踪:\n{ex?.StackTrace}",
            "严重错误", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        // 记录到插件日志系统
        try
        {
            var logger = VisionLogger.Instance;
            logger.Log(LogLevel.Error, $"Dispatcher 未处理异常: {e.Exception.Message}", "App", e.Exception);
            logger.Log(LogLevel.Error, $"异常类型: {e.Exception.GetType().FullName}", "App");
            logger.Log(LogLevel.Error, $"堆栈跟踪: {e.Exception.StackTrace}", "App");
            // 完整异常链（含内层 XamlParseException 的行号/位置与逐帧堆栈），用于定位模板资源解析失败的具体 XAML。
            logger.Log(LogLevel.Error, $"完整异常链: {e.Exception}", "App");
            if (e.Exception.InnerException != null)
            {
                logger.Log(LogLevel.Error, $"内部异常: {e.Exception.InnerException.Message}", "App", e.Exception.InnerException);
            }
        }
        catch { }

        e.Handled = true; // 防止应用程序崩溃
        MessageBox.Show($"UI 线程发生异常:\n{e.Exception.Message}\n\n堆栈跟踪:\n{e.Exception.StackTrace}",
            "错误", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    /// <summary>
    /// FirstChanceException处理 - 在异常被抛出但未被捕获时触发
    /// 用于捕获并标记RPC异常，避免调试器中断
    /// </summary>
    private void OnFirstChanceException(object sender, System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs e)
    {
        // 只捕获RPC服务器不可用异常，标记为已知的非致命异常
        if (e.Exception is COMException comEx)
        {
            if (comEx.ErrorCode == HRESULT_RPC_UNAVAILABLE || (comEx.ErrorCode & 0xFFFF) == RPC_S_SERVER_UNAVAILABLE)
            {
                // 标记为已知的非致命RPC异常，异常会被解码器的降级逻辑处理
                // 不记录日志，避免性能问题
            }
        }
        // 捕获WIC相关的内部异常
        else if (e.Exception is System.Reflection.TargetInvocationException tie &&
                 tie.InnerException is COMException innerComEx)
        {
            if (innerComEx.ErrorCode == HRESULT_RPC_UNAVAILABLE || (innerComEx.ErrorCode & 0xFFFF) == RPC_S_SERVER_UNAVAILABLE)
            {
                // 标记为已知的非致命RPC内部异常
                // 不记录日志，避免性能问题
            }
        }
    }

    private async Task RestoreCameraConnectionsAsync(SunEyeVision.Application.DocumentSessionManager solutionManager, Action<string, string>? statusReporter = null, bool reportFailure = false)
    {
        try
        {
            LogStartupStage("Camera connection restore begin");
            statusReporter?.Invoke("正在恢复相机连接", "正在根据设备列表连接相机，最多等待 10 秒");
            var restoreTask = CameraManagerViewModel
                .RestoreConnectionsForCurrentSolutionAsync(solutionManager);
            _pendingWorkspaceDeviceRestore = restoreTask;
            var completed = await Task.WhenAny(restoreTask, Task.Delay(CameraRestoreTimeout));
            if (!ReferenceEquals(completed, restoreTask))
            {
                LogStartupStage("Camera connection restore timeout",
                    $"timeoutMs={CameraRestoreTimeout.TotalMilliseconds:0}");
                statusReporter?.Invoke("相机连接等待超时", "部分设备未在 10 秒内完成连接，软件将继续启动");
                _ = ObserveLateCameraRestoreAsync(restoreTask);
                if (reportFailure) throw new TimeoutException("相机恢复等待超时，方案已提交，设备状态尚未确认。");
                return;
            }

            await restoreTask;
            LogStartupStage("Camera connection restore completed");
            statusReporter?.Invoke("相机连接处理完成", "正在准备进入主界面");
        }
        catch (Exception ex)
        {
            VisionLogger.Instance.Log(
                LogLevel.Error,
                $"方案加载后的相机连接恢复失败: {ex}",
                "App",
                ex);
            LogStartupStage("Camera connection restore failed", ex.Message);
            statusReporter?.Invoke("相机连接处理失败", $"软件将继续启动：{ex.Message}");
            if (reportFailure) throw;
        }
    }

    private async Task ObserveLateCameraRestoreAsync(Task restoreTask)
    {
        try
        {
            await restoreTask.ConfigureAwait(false);
            LogStartupStage("Late camera connection restore completed");
        }
        catch (Exception ex)
        {
            VisionLogger.Instance.Log(LogLevel.Error,
                $"相机连接超时后后台恢复最终失败: {ex}", "App", ex);
            LogStartupStage("Late camera connection restore failed", ex.Message);
        }
    }

    /// <summary>
    /// 注册文件关联
    /// </summary>
    private void RegisterFileAssociation()
    {
#if DEBUG
        // Development runs must not replace the installed application's file association.
        return;
#else
        try
        {
            var fileAssociationService = new FileAssociationService();
            if (!FileAssociationService.IsInstalledLocation()) return;
            if (!fileAssociationService.IsRegistered())
            {
                fileAssociationService.RegisterFileAssociation();
            }
        }
        catch (Exception ex)
        {
            VisionLogger.Instance.Log(LogLevel.Warning, $"文件关联注册失败: {ex.Message}", "App");
        }
#endif
    }

    /// <summary>
    /// 初始化唯一主题：Theme/DarkTheme.xaml 已在 App.xaml 静态合并，这里只做语义键契约校验并固定标题栏。
    /// VM 原件只有一套固定主题，不提供运行时切换与用户偏好。
    /// </summary>
    private void InitializeFixedTheme()
    {
        var resources = System.Windows.Application.Current?.Resources
            ?? throw new InvalidOperationException("Application.Resources 为空，无法校验主题字典。");
        var theme = resources.MergedDictionaries.FirstOrDefault(dictionary =>
                dictionary.Source?.OriginalString.EndsWith("Themes/Dark/DarkTheme.xaml", StringComparison.OrdinalIgnoreCase) == true)
            ?? throw new InvalidOperationException("主题字典 Themes/Dark/DarkTheme.xaml 未合并到 Application.Resources。");
        SunEyeVision.UI.Themes.Base.ThemeContract.Validate(theme);
        Services.WindowTitleBarThemer.UpdateTheme(true);
        VisionLogger.Instance.Log(LogLevel.Info, "固定主题字典校验完成：" + theme.Source, "App");
    }

    /// <summary>
    /// 初始化监控
    /// </summary>
    private void InitializeMonitoring()
    {
        // 监控功能已禁用，避免性能问题
        // 如需调试，可手动启用
    }

    /// <summary>
    /// 应用程序退出时清理
    /// </summary>
    protected override void OnExit(ExitEventArgs e)
    {
        StopStartupWatchdog();
        _startupWatchdogCancellation.Dispose();
        _startupCancellation.Cancel();
        try { _startupLoadingWindow?.CloseProgrammatically(); } catch { }
        _startupLoadingWindow = null;
        MarkInstanceClosing();
        if (_releaseProbe || _startupRejected || !_servicesReady)
        {
            RuntimeLifecycleProbe.Log("application-exit");
            base.OnExit(e);
            return;
        }
        // 停止监控定时器
        _monitorTimer?.Stop();

        try
        {
            ServiceInitializer.DisposeCommunicationRuntimeAsync().AsTask().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            VisionLogger.Instance.Log(LogLevel.Warning, $"退出时释放通讯运行时失败: {ex.Message}", "App", ex);
        }

        try
        {
            ServiceInitializer.DisposeCameraRuntimeAsync().AsTask().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            VisionLogger.Instance.Log(LogLevel.Warning, $"退出时释放相机运行时失败: {ex.Message}", "App", ex);
        }

        try { ServiceInitializer.SolutionManager.Dispose(); }
        catch (Exception ex) { VisionLogger.Instance.Log(LogLevel.Warning, $"退出时关闭方案会话失败: {ex.Message}", "App", ex); }

        // 记录方案、插件和结果消费者释放后的最终资源计数。
        RuntimeLifecycleProbe.Log("application-exit");
        base.OnExit(e);
    }

}

