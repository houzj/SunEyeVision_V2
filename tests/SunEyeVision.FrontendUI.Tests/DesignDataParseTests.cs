using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using System.Xml;
using Xunit;
using Xunit.Abstractions;

namespace SunEyeVision.FrontendUI.Tests
{
    /// <summary>
    /// 运行界面设计数据解析探针（不是产品代码，只用于验收）。
    ///
    /// 目的：本机桌面自动化工具不可用时，用 System.Windows.Markup.XamlReader 把
    /// Config/DefaultDesign.xaml（运行界面默认设计数据）真正解析成 Window 实例，
    /// 从而证明「设计数据 → 窗口对象树」这条链路能跑通，而不是只读文本猜格式。
    ///
    /// 全部用例都在显式 STA 线程里执行：XAML 解析会构造 Window / 依赖属性 / 资源字典，
    /// 必须在 STA 上运行，不能依赖 xunit 的线程池线程（MTA）。
    /// </summary>
    public sealed class DesignDataParseTests
    {
        private const string FrontendWindowTypeName = "SunEyeVision.FrontendUI.Design.Controls.FrontendWindow";
        private const string SubRootTypeName = "SunEyeVision.FrontendUI.Design.Controls.SubRoot";

        private readonly ITestOutputHelper _output;

        public DesignDataParseTests(ITestOutputHelper output)
        {
            _output = output;
        }

        /// <summary>UT1：运行界面默认设计数据必须能被解析成 FrontendWindow 窗口。</summary>
        [Fact]
        public void UT1_DefaultDesign_Parses_To_FrontendWindow()
        {
            NeutralizeRuntimeBootstrap();
            string xamlPath = ResolveConfigXaml("DefaultDesign.xaml");
            object root = RunOnSta(() => ParseXamlFile(xamlPath));

            string actualType = root == null ? "<null>" : root.GetType().FullName;
            // 对象树必须在 STA 线程上遍历：LogicalTreeHelper / VisualTreeHelper 有线程亲和性，
            // 在测试线程（MTA）上会因跨线程访问被 catch 掉，只剩根节点，误导诊断信息。
            string tree = RunOnSta(() => DescribeTree(root));

            Assert.True(
                root is Window,
                $"DefaultDesign.xaml 解析结果不是 Window。路径={xamlPath}，实际类型={actualType}，实际对象树={tree}");

            Assert.True(
                actualType == FrontendWindowTypeName,
                $"DefaultDesign.xaml 根元素类型不符合预期。路径={xamlPath}，期望={FrontendWindowTypeName}，实际={actualType}");

            _output.WriteLine($"UT1 路径={xamlPath}");
            _output.WriteLine($"UT1 解析根类型={actualType}");
            _output.WriteLine($"UT1 对象树={tree}");
        }

        /// <summary>UT2：子界面设计数据必须能被解析成 SubRoot（RootControl 家族）控件。</summary>
        [Fact]
        public void UT2_DefaultSubDesign_Parses_To_SubRoot()
        {
            string xamlPath = ResolveConfigXaml("DefaultSubDesign.xaml");
            object root = RunOnSta(() => ParseXamlFile(xamlPath));

            string actualType = root == null ? "<null>" : root.GetType().FullName;
            Assert.True(
                actualType == SubRootTypeName,
                $"DefaultSubDesign.xaml 根元素类型不符合预期。路径={xamlPath}，期望={SubRootTypeName}，实际={actualType}，实际对象树={RunOnSta(() => DescribeTree(root))}");

            // SubRoot -> Root -> RootControl：确认它确实落在 RootControl 家族，能被设计器/运行宿主当控件用。
            Assert.True(
                root is SunEyeVision.FrontendUI.Design.Controls.RootControl,
                $"DefaultSubDesign.xaml 根对象不是 RootControl 派生类型。实际类型={actualType}，基类链={DescribeBaseChain(root)}");

            _output.WriteLine($"UT2 路径={xamlPath}");
            _output.WriteLine($"UT2 解析根类型={actualType}");
            _output.WriteLine($"UT2 基类链={DescribeBaseChain(root)}");
        }

        /// <summary>UT3：解析后的窗口里必须真实存在 DockControl 与 FrontendTabControl 结构节点。</summary>
        [Fact]
        public void UT3_DefaultDesign_Contains_DockControl_And_FrontendTabControl()
        {
            NeutralizeRuntimeBootstrap();
            string xamlPath = ResolveConfigXaml("DefaultDesign.xaml");
            object root = RunOnSta(() => ParseXamlFile(xamlPath));

            Assert.True(root is Window, $"DefaultDesign.xaml 解析结果不是 Window，实际类型={(root == null ? "<null>" : root.GetType().FullName)}。");

            List<object> nodes = RunOnSta(() => CollectNodes(root));

            object dock = nodes.FirstOrDefault(n => n is SunEyeVision.FrontendUI.Design.Controls.DockControl);
            object tab = nodes.FirstOrDefault(n => n is SunEyeVision.FrontendUI.Design.Controls.FrontendTabControl);

            Assert.True(
                dock != null,
                $"解析后的窗口对象树里找不到 DockControl。路径={xamlPath}，遍历节点数={nodes.Count}，实际对象树={DescribeTreeNodes(nodes)}");

            Assert.True(
                tab != null,
                $"解析后的窗口对象树里找不到 FrontendTabControl。路径={xamlPath}，遍历节点数={nodes.Count}，实际对象树={DescribeTreeNodes(nodes)}");

            _output.WriteLine($"UT3 路径={xamlPath}");
            _output.WriteLine($"UT3 遍历节点数={nodes.Count}");
            _output.WriteLine($"UT3 DockControl 实际类型={dock.GetType().FullName}");
            _output.WriteLine($"UT3 FrontendTabControl 实际类型={tab.GetType().FullName}");
            _output.WriteLine($"UT3 对象树={DescribeTreeNodes(nodes)}");
        }

        /// <summary>
        /// 把「设计数据解析链路」与「产品运行时引导」隔离。
        ///
        /// 为什么需要：FrontendWindow 构造函数会读 FrontendWindowData.Instance；该单例构造函数
        /// 无条件执行 AddHandlerVM() → 触发 SevSolution / ActivatorWrap 静态构造，进而要求
        /// &lt;exe&gt;/Module(sp)/x64、ModulePathGenerate.txt、myLibs/Librarys.Config 等完整部署布局存在。
        /// 这些是产品宿主启动阶段的前置条件，与 XAML 解析无关；测试宿主输出目录没有部署布局，
        /// 不隔离就会把「缺部署目录」误报成「XAML 解析失败」。
        ///
        /// 做法：用 RuntimeHelpers.GetUninitializedObject 造一个只承载 DisplayMode=Editing 的
        /// FrontendWindowData 实例并塞进私有静态字段 _instance，让 FrontendWindow 构造函数跳过
        /// 与本探针无关的 Running 分支。只改测试进程内状态，不修改任何产品代码。
        /// </summary>
        private static void NeutralizeRuntimeBootstrap()
        {
            if (Interlocked.Exchange(ref _bootstrapNeutralized, 1) == 1)
            {
                return;
            }

            Type dataType = typeof(SunEyeVision.FrontendUI.Design.FrontendWindowData);
            object stub = System.Runtime.Serialization.FormatterServices.GetUninitializedObject(dataType);

            FieldInfo modeField = dataType.GetField("_displaymode", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.True(modeField != null, "FrontendWindowData._displaymode 字段不存在，探针隔离逻辑需要同步更新。");
            modeField.SetValue(stub, SunEyeVision.FrontendUI.Design.DisplayModeEnum.Editing);

            FieldInfo instanceField = dataType.GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.True(instanceField != null, "FrontendWindowData._instance 字段不存在，探针隔离逻辑需要同步更新。");
            instanceField.SetValue(null, stub);
        }

        private static int _bootstrapNeutralized;

        // ---------------------------------------------------------------- helpers

        private static readonly Lazy<StaDispatcherHost> UiThread =
            new Lazy<StaDispatcherHost>(() => new StaDispatcherHost(), LazyThreadSafetyMode.ExecutionAndPublication);

        /// <summary>
        /// 所有探针动作都在同一个常驻 STA 线程（模拟产品唯一 UI 线程）上串行执行。
        /// 不能每个用例各开一个 STA 线程：WPF 的默认 Style / WindowChrome 等 Freezable
        /// 是线程亲和的，跨线程复用会抛 "无法在线程之间访问可冻结的 ..."。
        /// </summary>
        private static T RunOnSta<T>(Func<T> action)
        {
            return UiThread.Value.Invoke(action);
        }

        private sealed class StaDispatcherHost
        {
            private readonly Dispatcher _dispatcher;

            public StaDispatcherHost()
            {
                Dispatcher dispatcher = null;
                using (ManualResetEvent ready = new ManualResetEvent(false))
                {
                    Thread thread = new Thread(() =>
                    {
                        dispatcher = Dispatcher.CurrentDispatcher;
                        ready.Set();
                        Dispatcher.Run();
                    });
                    thread.SetApartmentState(ApartmentState.STA);
                    thread.IsBackground = true;
                    thread.Name = "FrontendUI.Probe.STA";
                    thread.Start();

                    if (!ready.WaitOne(TimeSpan.FromSeconds(30)))
                    {
                        throw new TimeoutException("STA 探针线程 30 秒内未就绪。");
                    }
                }

                _dispatcher = dispatcher;
            }

            public T Invoke<T>(Func<T> action)
            {
                Task<T> task = _dispatcher.InvokeAsync(action, DispatcherPriority.Normal).Task;
                if (!task.Wait(TimeSpan.FromSeconds(120)))
                {
                    throw new TimeoutException("STA 探针动作 120 秒内未结束（疑似 XAML 解析死锁）。");
                }

                // GetAwaiter().GetResult() 会把 STA 线程上的原始异常（含类型/消息/堆栈首行）抛回调用者。
                return task.GetAwaiter().GetResult();
            }
        }

        /// <summary>用与产品一致的 XamlReader.Load(XmlReader) 解析设计数据文件。</summary>
        private static object ParseXamlFile(string xamlPath)
        {
            using (FileStream stream = File.OpenRead(xamlPath))
            using (XmlReader reader = XmlReader.Create(stream, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
            }))
            {
                return XamlReader.Load(reader);
            }
        }

        /// <summary>
        /// 定位 Config 下的设计数据文件：先看测试输出目录（若被复制），
        /// 再从测试输出目录向上找到仓库里的 controls/SunEyeVision.FrontendUI.Design/Config。
        /// </summary>
        private static string ResolveConfigXaml(string fileName)
        {
            List<string> probed = new List<string>();

            void Probe(string candidate)
            {
                if (string.IsNullOrEmpty(candidate)) return;
                probed.Add(candidate);
                if (File.Exists(candidate))
                {
                    throw new Found(candidate);
                }
            }

            try
            {
                string baseDir = AppContext.BaseDirectory;
                Probe(Path.Combine(baseDir, "Config", fileName));
                Probe(Path.Combine(baseDir, "myLibs", "Config", fileName));

                DirectoryInfo dir = new DirectoryInfo(baseDir);
                while (dir != null)
                {
                    Probe(Path.Combine(dir.FullName, "controls", "SunEyeVision.FrontendUI.Design", "Config", fileName));
                    dir = dir.Parent;
                }
            }
            catch (Found found)
            {
                return found.Path;
            }

            throw new FileNotFoundException(
                $"未找到设计数据文件 {fileName}。已探测：{string.Join(" | ", probed.Distinct())}。");
        }

        /// <summary>用于在探测循环里提前跳出，携带命中的路径。</summary>
        private sealed class Found : Exception
        {
            public Found(string path) : base(path)
            {
                Path = path;
            }

            public string Path { get; }
        }

        /// <summary>
        /// 递归收集对象树节点：逻辑树 + 常见内容属性 + 可视化树（未 Show 时可视化树可能为空，作补充）。
        /// 只跟白名单属性，避免反射扫到样式/模板/画刷导致对象图爆炸。
        /// </summary>
        private static List<object> CollectNodes(object root)
        {
            List<object> ordered = new List<object>();
            if (root == null) return ordered;

            HashSet<object> visited = new HashSet<object>(ReferenceEqualityComparer.Instance);
            Queue<object> queue = new Queue<object>();
            queue.Enqueue(root);
            visited.Add(root);

            while (queue.Count > 0 && ordered.Count < 20000)
            {
                object node = queue.Dequeue();
                ordered.Add(node);

                foreach (object child in GetChildren(node))
                {
                    if (child == null) continue;
                    if (!visited.Add(child)) continue;
                    queue.Enqueue(child);
                }
            }

            return ordered;
        }

        private static IEnumerable<object> GetChildren(object node)
        {
            // 1) 逻辑树（Content / Items / 面板 Children 等 WPF 已注册的边）
            IEnumerable logical = null;
            if (node is DependencyObject dependencyNode)
            {
                try
                {
                    logical = LogicalTreeHelper.GetChildren(dependencyNode);
                }
                catch
                {
                    // 非 FrameworkElement 节点没有逻辑子级
                }
            }

            if (logical != null)
            {
                foreach (object child in logical)
                {
                    if (child != null) yield return child;
                }
            }

            // 2) 白名单内容属性：DockControl.Content、TitleBar、LeftBar 等不在默认逻辑树边上的关系
            foreach (object child in GetWhitelistedPropertyChildren(node))
            {
                yield return child;
            }

            // 3) 可视化树：窗口未 Show 时通常为空，真实显示后会补齐
            if (node is Visual || node is System.Windows.Media.Media3D.Visual3D)
            {
                int count = 0;
                try
                {
                    count = VisualTreeHelper.GetChildrenCount((DependencyObject)node);
                }
                catch
                {
                    count = 0;
                }

                for (int i = 0; i < count; i++)
                {
                    DependencyObject child = null;
                    try
                    {
                        child = VisualTreeHelper.GetChild((DependencyObject)node, i);
                    }
                    catch
                    {
                        child = null;
                    }

                    if (child != null) yield return child;
                }
            }
        }

        private static readonly HashSet<string> ContentPropertyNames = new HashSet<string>(StringComparer.Ordinal)
        {
            "Content", "Child", "Children", "Items", "TitleBar", "LeftBar", "RightBar", "BottomBar",
        };

        private static readonly Dictionary<Type, PropertyInfo[]> PropertyCache = new Dictionary<Type, PropertyInfo[]>();

        private static IEnumerable<object> GetWhitelistedPropertyChildren(object node)
        {
            Type type = node.GetType();
            PropertyInfo[] properties;
            lock (PropertyCache)
            {
                if (!PropertyCache.TryGetValue(type, out properties))
                {
                    properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                        .Where(p => ContentPropertyNames.Contains(p.Name))
                        .ToArray();
                    PropertyCache[type] = properties;
                }
            }

            foreach (PropertyInfo property in properties)
            {
                object value;
                try
                {
                    value = property.GetValue(node);
                }
                catch
                {
                    continue;
                }

                if (value == null) continue;

                if (value is string) continue;
                if (value is DependencyObject)
                {
                    yield return value;
                }
                else if (value is IEnumerable enumerable)
                {
                    foreach (object item in enumerable)
                    {
                        if (item != null && !(item is string) && item is DependencyObject)
                        {
                            yield return item;
                        }
                    }
                }
            }
        }

        private static string DescribeTree(object root)
        {
            if (root == null) return "<null>";
            List<object> nodes = CollectNodes(root);
            return DescribeTreeNodes(nodes);
        }

        private static string DescribeTreeNodes(IEnumerable<object> nodes)
        {
            List<string> lines = new List<string>();
            int index = 0;
            foreach (object node in nodes)
            {
                lines.Add($"[{index++}] {node.GetType().FullName}");
                if (lines.Count >= 40)
                {
                    lines.Add("... (truncated)");
                    break;
                }
            }

            return lines.Count == 0 ? "<empty>" : string.Join(" -> ", lines);
        }

        private static string DescribeBaseChain(object node)
        {
            if (node == null) return "<null>";

            List<string> chain = new List<string>();
            for (Type t = node.GetType(); t != null && t != typeof(object); t = t.BaseType)
            {
                chain.Add(t.FullName);
            }

            return string.Join(" -> ", chain);
        }
    }
}
