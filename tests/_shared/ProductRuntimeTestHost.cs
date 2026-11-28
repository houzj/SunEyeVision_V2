using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;

namespace SunEyeVision.TestShared;

/// <summary>New Runtime tests bind product assemblies only from the sealed host root.</summary>
internal static class ProductRuntimeTestHost
{
    internal static string ProductRoot { get; private set; } = null!;
    // The sealed payload is the authority; no mutable SDK registration or test-only bypass.
    internal static SunEyeVision.Plugin.Runtime.RuntimeDirectorySnapshot CreateRuntimeDirectory()
        => new SunEyeVision.Plugin.Runtime.ReleasePayloadAuthority(ProductRoot).PrepareRuntimeDirectory();

    [ModuleInitializer]
    internal static void Initialize()
    {
        var metadata = typeof(ProductRuntimeTestHost).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(a => a.Key == "HostDebugRoot").Value;
        ProductRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(metadata
            ?? throw new InvalidOperationException("Missing formal product root metadata.")));
        using var document = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(ProductRoot, "release-payload.json")));
        if (document.RootElement.GetProperty("payloadSchemaVersion").GetInt32() != 2)
            throw new InvalidDataException("Runtime tests require the component product payload.");
        AssemblyLoadContext.Default.Resolving += (_, name) =>
        {
            var path = Path.Combine(ProductRoot, name.Name + ".dll");
            return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
        };
        // Pre-bind exact formal product bytes before any test body is JIT-compiled.
        foreach (var entry in document.RootElement.GetProperty("entries").EnumerateArray())
        {
            if (!entry.TryGetProperty("assemblyIdentity", out var identity)) continue;
            var name = new AssemblyName(identity.GetString()!);
            if (!name.Name!.StartsWith("SunEyeVision.", StringComparison.Ordinal)) continue;
            var relative = entry.GetProperty("path").GetString()!;
            if (relative.Contains('/') || relative.Contains('\\')) throw new InvalidDataException("Product assembly must be in host root.");
            var path = Path.Combine(ProductRoot, relative);
            var expected = entry.GetProperty("sha256").GetString();
            if (!string.Equals(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), expected, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Product assembly SHA mismatch: " + relative);
            var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
            if (!string.Equals(Path.GetFullPath(assembly.Location), path, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Test loaded a product assembly outside formal Release: " + assembly.Location);
        }
        AppContext.SetData("APP_CONTEXT_BASE_DIRECTORY", ProductRoot + Path.DirectorySeparatorChar);
        Environment.SetEnvironmentVariable("PATH", ProductRoot + Path.PathSeparator + Environment.GetEnvironmentVariable("PATH"));
        // 工具不自带语言子集（原厂语言包由平台加载）。测试用同一份原厂语言资源
        // （decompiled/Lang/zh-cn.xaml，存在才注入）作为显示名解析器，生产环境由 UI 注入。
        // 这里必须用反射：模块初始化期间直接引用产品类型会在加载钩子生效前解析令牌并失败。
        // 资产随测试程序集输出，路径按程序集位置取（AppContext.BaseDirectory 已被上面改到产品根）。
        var testRoot = Path.GetDirectoryName(typeof(ProductRuntimeTestHost).Assembly.Location);
        if (testRoot is not null)
        {
            var languagePath = Path.Combine(testRoot, "Assets", "lang-zh-cn.xaml");
            if (File.Exists(languagePath)) InjectParameterLocalization(languagePath);
        }
    }

    private static void InjectParameterLocalization(string languagePath)
    {
        var contracts = AssemblyLoadContext.Default.LoadFromAssemblyName(new AssemblyName("SunEyeVision.Plugin.Contracts"));
        var localization = contracts.GetType("SunEyeVision.Plugin.Contracts.ParameterDeclarations.ParameterLocalization")
            ?? throw new InvalidOperationException("Missing ParameterLocalization contract.");
        var parse = localization.GetMethod("Parse", BindingFlags.Public | BindingFlags.Static)
            ?? throw new InvalidOperationException("Missing ParameterLocalization.Parse.");
        var resolve = localization.GetMethod("Resolve", BindingFlags.Public | BindingFlags.Instance)
            ?? throw new InvalidOperationException("Missing ParameterLocalization.Resolve.");
        using var stream = File.OpenRead(languagePath);
        var texts = parse.Invoke(null, new object?[] { stream, languagePath })
            ?? throw new InvalidOperationException("ParameterLocalization.Parse returned null.");
        var host = localization.GetProperty("HostResolver", BindingFlags.Public | BindingFlags.Static)
            ?? throw new InvalidOperationException("Missing ParameterLocalization.HostResolver.");
        // Resolve 未命中时返回原键，契约层把"解析结果等于键"视为未命中，语义一致。
        Func<string, string?> resolver = key =>
        {
            var text = (string?)resolve.Invoke(texts, new object?[] { key, null });
            return string.IsNullOrEmpty(text) ? null : text;
        };
        host.SetValue(null, resolver);
    }
}
