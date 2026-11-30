using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 平台内核的托管实现：模块参数存储。
/// </summary>
/// <remarks>
/// 原厂把模块参数的读写放在 <c>iMVS-6000PlatformSDK.dll</c> 里（
/// <see cref="NativeMethods"/> 中 <c>[DllImport(".\\iMVS-6000PlatformSDK.dll")]</c> 的
/// <c>IMVS_GetParamValue</c> / <c>IMVS_SetParamValue</c> / <c>IMVS_GetBinaryData</c> /
/// <c>IMVS_SetBinaryData</c>），该 DLL 属原厂闭源内核，不可随产品分发。
/// 本类按模块 ID + 参数名为键保存字符串与二进制参数，作为内核能力的托管替代，
/// 由 <see cref="ModuleManager"/> 的参数读写方法统一调用。
/// </remarks>
public static class ManagedModuleStore
{
    private sealed class ModuleEntry
    {
        public readonly Dictionary<string, string> Strings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public readonly Dictionary<string, byte[]> Binaries = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
    }

    private static readonly ConcurrentDictionary<uint, ModuleEntry> modules = new ConcurrentDictionary<uint, ModuleEntry>();

    private static ModuleEntry EntryOf(uint moduleId)
    {
        return modules.GetOrAdd(moduleId, _ => new ModuleEntry());
    }

    /// <summary>登记模块，便于后续按 ID 读写其参数。</summary>
    public static void Register(uint moduleId)
    {
        EntryOf(moduleId);
    }

    public static bool IsRegistered(uint moduleId)
    {
        return modules.ContainsKey(moduleId);
    }

    public static bool TryGetString(uint moduleId, string key, out string value)
    {
        value = null;
        if (key == null || !modules.TryGetValue(moduleId, out ModuleEntry entry))
        {
            return false;
        }
        lock (entry)
        {
            return entry.Strings.TryGetValue(key, out value);
        }
    }

    public static void SetString(uint moduleId, string key, string value)
    {
        if (key == null)
        {
            throw new ArgumentNullException(nameof(key));
        }
        ModuleEntry entry = EntryOf(moduleId);
        lock (entry)
        {
            entry.Strings[key] = value;
        }
    }

    public static bool TryGetBytes(uint moduleId, string key, out byte[] value)
    {
        value = null;
        if (key == null || !modules.TryGetValue(moduleId, out ModuleEntry entry))
        {
            return false;
        }
        lock (entry)
        {
            if (!entry.Binaries.TryGetValue(key, out byte[] stored))
            {
                return false;
            }
            value = stored == null ? Array.Empty<byte>() : (byte[])stored.Clone();
            return true;
        }
    }

    /// <summary>二进制命令接收者：由变量模块注册，处理导入/导出这类需要落盘的命令。</summary>
    public static Action<uint, string, byte[]> BinaryCommandSink { get; set; }

    public static void SetBytes(uint moduleId, string key, byte[] value)
    {
        if (key == null)
        {
            throw new ArgumentNullException(nameof(key));
        }
        if (key == "GlobalValueImport" || key == "GlobalValueExport")
        {
            // 这两个命令要落盘，由变量模块实现（格式已按原厂反编译取证）；
            // 没有接收者时显式失败，不让调用方以为导入/导出成功。
            var sink = BinaryCommandSink
                ?? throw new NotSupportedException($"{key}：当前没有变量模块接收导入/导出命令。");
            sink(moduleId, key, value);
            return;
        }
        ModuleEntry entry = EntryOf(moduleId);
        lock (entry)
        {
            entry.Binaries[key] = value == null ? Array.Empty<byte>() : (byte[])value.Clone();
        }
    }

    /// <summary>清空既有登记与数据（方案关闭、切换时调用）。</summary>
    public static void Clear()
    {
        modules.Clear();
    }
}
