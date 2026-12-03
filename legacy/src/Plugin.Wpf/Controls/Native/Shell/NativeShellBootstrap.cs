using System;
using System.Windows;
using SunEyeVision.Plugin.Wpf.Native.Shell.Data;
using SunEyeVision.Plugin.Wpf.Native.Shell.Views.Main;

namespace SunEyeVision.Plugin.Wpf.Native.Shell;

/// <summary>
/// 原厂主界面的唯一宿主入口：创建数据根（<see cref="MainWindowData"/>）、完成菜单/工具箱预加载，
/// 并把数据根挂到原厂主窗（BaseWindow + TitleBar + VmMainViewConfigControl）。
///
/// 这是"宿主接缝"而不是框架逻辑：宿主（SunEyeVision.UI）负责调用时机、单实例、启动页与方案生命周期；
/// 本类只按原厂装配顺序把数据根与主窗接起来。
/// </summary>
public static class NativeShellBootstrap
{
    private static MainWindowData s_mainData;

    /// <summary>
    /// 界面版本文本提供者，由宿主注册（版本单一真源在 version.json，界面只能经 AppVersionInfo 读取，rule-022）。
    /// 未注册时回退到入口程序集的 InformationalVersion —— 那是同一真源，不另造版本字符串。
    /// </summary>
    public static Func<string> VersionTextProvider { get; set; }

    /// <summary>取界面要显示的版本文本（"V" + 产品版本，不含提交后缀）。</summary>
    public static string GetVersionText()
    {
        string provided = VersionTextProvider?.Invoke();
        if (!string.IsNullOrWhiteSpace(provided))
        {
            return provided;
        }

        System.Reflection.Assembly entry = System.Reflection.Assembly.GetEntryAssembly();
        string informational = entry?.GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false)
            is object[] attributes && attributes.Length > 0
            && attributes[0] is System.Reflection.AssemblyInformationalVersionAttribute version
                ? version.InformationalVersion
                : null;
        if (string.IsNullOrWhiteSpace(informational))
        {
            return string.Empty;
        }

        int plus = informational.IndexOf('+');
        return "V" + (plus > 0 ? informational.Substring(0, plus) : informational);
    }

    /// <summary>
    /// 原厂 <c>Program.BeforeStartPart</c>（后台初始化：权限 → 解决方案接管 → Ioc 注册）。
    /// 宿主按原厂启动序列调用，顺序见 <c>App.cs:145-171</c>。
    /// </summary>
    public static void RunBeforeStartPart() => Program.BeforeStartPart();

    /// <summary>原厂 <c>Program.BeforeStartMian</c>（主窗数据 + PreLoad）。</summary>
    public static void RunBeforeStartMian() => Program.BeforeStartMian();

    /// <summary>原厂 <c>Program.AppAfterStart</c>。</summary>
    public static void RunAppAfterStart() => Program.AppAfterStart();

    /// <summary>原厂数据根（等价于原厂 <c>Program.MainData</c>），未创建前为 null。</summary>
    public static MainWindowData MainData => s_mainData;

    /// <summary>
    /// 创建原厂主窗并返回，宿主负责 <c>Show()</c> 与设为 <c>Application.MainWindow</c>。
    /// </summary>
    public static Window CreateMainWindow()
    {
        EnsureMainData();
        MainWindow window = new MainWindow
        {
            DataContext = s_mainData
        };
        // 原厂 BaseWindow 依赖隐式样式（DefaultStyleKey）。跨程序集时应用级隐式样式查找偶发取不到，
        // 直接在应用资源里按类型取出并显式赋值，保证 Template/PART_View 一定存在。
        object implicitStyle = Application.Current?.TryFindResource(typeof(SunEyeVision.Plugin.Wpf.Controls.Foundation.BaseWindow));
        if (implicitStyle is Style baseWindowStyle && window.Style == null)
        {
            window.Style = baseWindowStyle;
        }

        return window;
    }

    /// <summary>创建（或复用）数据根并执行原厂预加载：菜单树、工具箱、语言与授权信息。</summary>
    public static MainWindowData EnsureMainData()
    {
        if (s_mainData != null)
        {
            return s_mainData;
        }

        NativeTypeRegistry.EnsureRegistered();
        MainWindowData data = new MainWindowData();
        Program.MainData = data;
        string modulesDir = SunEyeVision.Plugin.Wpf.Native.Shell.ApplicationData.AppData.ModulesDir;
        B3Trace($"before-PreLoad modulesDir={modulesDir} exists={System.IO.Directory.Exists(modulesDir)}");
        data.PreLoad();
        B3Trace("after-PreLoad");
        s_mainData = data;
        return s_mainData;
    }

    /// <summary>宿主注册"显示主窗"，供原厂菜单/命令内部调用 <c>Program.ShowMainWindow()</c>。</summary>
    public static void RegisterShowMainWindow(Action showMainWindow)
    {
        Program.ShowMainWindowHandler = showMainWindow ?? throw new ArgumentNullException(nameof(showMainWindow));
    }

    /// <summary>
    /// B3 接入期诊断：把模板、PART_View、标题栏与内容区的实际状态写到临时文件，
    /// 用于判断"有内容但不可见"与"模板未应用"两类问题。定位完成后随批次一并删除。
    /// </summary>
    public static void WriteTemplateDiagnostics(Window window, string tag)
    {
        try
        {
            string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "suneye-native-shell-diag.txt");
            FrameworkElement root = window.Content as FrameworkElement;
            window.UpdateLayout();
            object partView = window.Template?.FindName("PART_View", window);
            object titlebar = window.Template?.FindName("titlebar", window);
            string line = string.Join(" | ",
                tag,
                $"templateNull={window.Template == null}",
                $"templateType={window.Template?.GetType().Name}",
                $"partViewFound={partView != null}",
                $"titlebarFound={titlebar != null}",
                $"partViewSize={(partView as FrameworkElement)?.ActualWidth}x{(partView as FrameworkElement)?.ActualHeight}",
                $"titlebarSize={(titlebar as FrameworkElement)?.ActualWidth}x{(titlebar as FrameworkElement)?.ActualHeight}",
                $"window={window.ActualWidth}x{window.ActualHeight}",
                $"content={root?.ActualWidth}x{root?.ActualHeight}",
                $"contentType={root?.GetType().Name}",
                $"dataContext={window.DataContext?.GetType().Name}",
                $"menuCount={(s_mainData?.MenuSource?.Items as System.Collections.ICollection)?.Count ?? -1}",
                $"menuToolCount={(s_mainData?.MenuToolSource as System.Collections.ICollection)?.Count ?? -1}",
                $"logoNull={s_mainData?.LogoImage == null}",
                $"title={window.Title}",
                $"typeTable={SunEyeVision.SourceCommon.UtilSpace.ActivatorWrap.TypeTable.Count}",
                $"menuTypeRegistered={SunEyeVision.SourceCommon.UtilSpace.ActivatorWrap.TypeTable.ContainsKey("SunEyeVision.Plugin.Wpf.Native.Shell.Data.AppMainWindow.TitleMenueItemData")}",
                $"rawItems={RawItemCount(s_mainData?.MenuSource)}",
                $"xmlNs={SunEyeVision.SourceCommon.Xml.BaseNode.defaultNameSpace}",
                $"xmlExists={System.IO.File.Exists("Resources//MenuItems.xml")}",
                $"rootTag={ReadMenuRootTag()}",
                $"itemsField={DescribeItemsField()}",
                $"probeInit={ProbeMenuInit()}");
            System.IO.File.AppendAllText(path, DateTime.Now.ToString("O") + " " + line + Environment.NewLine);
        }
        catch (Exception ex)
        {
            System.IO.File.AppendAllText(
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), "suneye-native-shell-diag.txt"),
                "diag failed: " + ex + Environment.NewLine);
        }
    }

    private static int RawItemCount(object node)
    {
        if (node == null)
        {
            return -1;
        }

        for (Type type = node.GetType(); type != null; type = type.BaseType)
        {
            System.Reflection.FieldInfo field = type.GetField("items",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.NonPublic);
            if (field != null)
            {
                return (field.GetValue(node) as System.Collections.ICollection)?.Count ?? -1;
            }
        }

        return -2;
    }

    private static string ReadMenuRootTag()
    {
        try
        {
            System.Xml.XmlDocument document = new System.Xml.XmlDocument();
            document.Load("Resources//MenuItems.xml");
            return document.DocumentElement?.Name + "/" + document.DocumentElement?.ChildNodes.Count;
        }
        catch (Exception ex)
        {
            return "ERR:" + ex.GetType().Name;
        }
    }

    private static string DescribeItemsField()
    {
        System.Reflection.FieldInfo field = typeof(SunEyeVision.Plugin.Wpf.Native.Shell.Data.AppMainWindow.TitleMenueItemData)
            .GetField("items", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (field == null)
        {
            return "missing";
        }

        object created = null;
        try
        {
            created = SunEyeVision.SourceCommon.UtilSpace.ActivatorWrap.CreateInstance(field.FieldType);
        }
        catch (Exception ex)
        {
            return "createFail:" + ex.GetType().Name;
        }

        return (created == null ? "createNull" : created.GetType().Name) + "/" + field.FieldType.Name;
    }

    private static string ProbeMenuInit()
    {
        try
        {
            System.Xml.XmlDocument document = new System.Xml.XmlDocument();
            document.Load("Resources//MenuItems.xml");
            SunEyeVision.SourceCommon.Xml.BaseNode.defaultNameSpace =
                typeof(SunEyeVision.Plugin.Wpf.Native.Shell.Data.AppMainWindow.TitleMenueItemData).Namespace;
            var probe = new SunEyeVision.Plugin.Wpf.Native.Shell.Data.AppMainWindow.TitleMenueItemData();
            probe.Init(document.DocumentElement);
            int count = RawItemCount(probe);

            var itemsNode = document.DocumentElement.ChildNodes[0];
            var field = typeof(SunEyeVision.Plugin.Wpf.Native.Shell.Data.AppMainWindow.TitleMenueItemData)
                .GetField("items", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            var direct = new SunEyeVision.Plugin.Wpf.Native.Shell.Data.AppMainWindow.TitleMenueItemData();
            direct.SetValueByTypeCode(field, itemsNode);
            int directCount = RawItemCount(direct);

            return "init=" + count + "/direct=" + directCount + "/node=" + itemsNode.Name + "/kids=" + itemsNode.ChildNodes.Count
                + "/fieldNull=" + (field == null);
        }
        catch (Exception ex)
        {
            return "ERR:" + ex.GetType().Name + ":" + ex.Message;
        }
    }

    private static void B3Trace(string message)
    {
        System.IO.File.AppendAllText(
            System.IO.Path.Combine(System.IO.Path.GetTempPath(), "suneye-native-shell-b3.txt"),
            DateTime.Now.ToString("O") + " " + message + Environment.NewLine);
    }
}
