using System;
using SunEyeVision.SourceCommon.GateWay.Util;
using SunEyeVision.Plugin.Wpf.Native.Shell.Data;

namespace SunEyeVision.Plugin.Wpf.Native.Shell;

/// <summary>
/// 原厂 XML 节点按"命名空间 + 节点名"反射建型（<c>BaseNode.LoadNodeListE</c>），
/// 并且只认 <c>ActivatorWrap.TypeTable</c> 里已注册的类型；该表在原厂由 exe 目录的
/// <c>Librarys.Config</c> 驱动加载。本平台没有该清单，因此在装配原厂主界面前把本程序集
/// 的 public 类型显式登记，等价于原厂的"程序集清单已加载"这一前置条件。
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

        System.Collections.Hashtable table = ActivatorWrap.TypeTable;
        lock (table)
        {
            foreach (Type type in typeof(MainWindowData).Assembly.GetTypes())
            {
                if (!type.IsPublic || type.FullName == null)
                {
                    continue;
                }

                if (table.ContainsKey(type.FullName))
                {
                    continue;
                }

                table.Add(type.FullName, type);
            }
        }

        s_registered = true;
    }
}
