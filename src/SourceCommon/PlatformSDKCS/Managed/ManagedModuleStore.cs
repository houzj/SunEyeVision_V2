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

    public static void SetBytes(uint moduleId, string key, byte[] value)
    {
        if (key == null)
        {
            throw new ArgumentNullException(nameof(key));
        }
        if (key == "GlobalValueImport" || key == "GlobalValueExport")
        {
            // 变量的 .gvar 文件由原厂内核读写，托管态无法解析其格式（尚未取得样例）。
            // 这里显式失败，让窗口走到原有的“导入/导出失败”提示，而不是看起来成功却什么都没做。
            throw new NotSupportedException($"{key}：.gvar 文件格式未取证，托管实现尚未提供。");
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
