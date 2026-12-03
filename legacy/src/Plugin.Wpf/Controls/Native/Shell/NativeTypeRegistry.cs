using System;
using SunEyeVision.Plugin.Wpf.Native.Shell.Data;
using XmlActivator = SunEyeVision.SourceCommon.UtilSpace.ActivatorWrap;

namespace SunEyeVision.Plugin.Wpf.Native.Shell;

/// <summary>
/// 原厂 XML 节点按"命名空间 + 节点名"反射建型，并且只认 <c>ActivatorWrap.TypeTable</c> 里已注册的类型；
/// 该表在原厂由 <c>myLibs\Librarys.Config</c>（或 AssemblyFoldersEx 注册表）驱动加载。
///
/// 本方 <c>BaseNode</c> 使用的是 <c>SourceCommon.UtilSpace.ActivatorWrap</c>（与 GateWay 下那份不是同一张表），
/// 该类型自带 <c>RegisterAssembly</c> 入口就是为此准备：程序集按职责改名后必须显式登记，
/// 否则节点名查不到类型会被静默跳过（表现为菜单/节点树为空）。
/// </summary>
internal static class NativeTypeRegistry
{
    private static bool s_registered;

    internal static void EnsureRegistered()
    {
        if (s_registered)
        {
            return;
        }

        XmlActivator.RegisterAssembly(typeof(MainWindowData).Assembly);

        s_registered = true;
    }
}
