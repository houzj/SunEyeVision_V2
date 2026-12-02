using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Manifest;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.Plugin.Wpf.Native.Shell;

/// <summary>
/// 本方工具的模块声明生成器（任务板 P0-2）。
/// <para>
/// 原厂工具箱只认 <c>Module(sp)/x64/&lt;分类&gt;/&lt;模块目录&gt;/</c> 下的声明文件与 <c>{Info}Cs.dll</c>
/// （见 <c>ToolBoxData.cs:89-140</c>、<c>ToolBoxItemData.AddNewItem</c>）。本类在工具箱预加载之前，
/// 把已部署到 <c>plugins/</c> 的本方工具翻译成原厂目录形状，使工具箱列出并列出的就是本方工具。
/// </para>
/// <para>
/// 只做翻译与落盘，不改动原厂目录里其它模块；已存在同名目录时按最新声明覆盖。
/// </para>
/// </summary>
public static class ToolModuleDeclarationEmitter
{
    private static readonly string TracePath =
        Path.Combine(Path.GetTempPath(), "suneye-module-emit.log");

    private static void Trace(string message)
    {
        try
        {
            File.AppendAllText(TracePath, DateTime.Now.ToString("HH:mm:ss.fff") + " " + message + Environment.NewLine);
        }
        catch
        {
        }
    }

    /// <summary>在工具箱预加载前调用；返回成功登记的模块数。</summary>
    public static int Emit(string exeDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(exeDirectory);

        string pluginsDirectory = Path.Combine(exeDirectory, "plugins");
        // 允许指定输出根（用于打包前校验：在临时目录生成，不写入发布载荷）。
        string overrideRoot = Environment.GetEnvironmentVariable("SUNEYE_MODULE_EMIT_ROOT");
        string modulesRoot = string.IsNullOrWhiteSpace(overrideRoot)
            ? Path.Combine(exeDirectory, "Module(sp)", "x64")
            : overrideRoot;
        if (!Directory.Exists(modulesRoot))
        {
            Trace($"skip emit: modulesRootExists={Directory.Exists(modulesRoot)}");
            return 0;
        }
        Trace($"start emit: plugins={pluginsDirectory} modules={modulesRoot}");

        int emitted = 0;
        List<string> candidates = new List<string>();
        foreach (string pluginDirectory in (Directory.Exists(pluginsDirectory) ? Directory.GetDirectories(pluginsDirectory) : Array.Empty<string>()))
        {
            candidates.AddRange(Directory.GetFiles(pluginDirectory, "*.dll"));
        }
        // 本方工具程序集当前随主程序部署在 exe 根目录（<exe>/SunEyeVision.Tool.*.Runtime.dll）。
        candidates.AddRange(Directory.GetFiles(Path.GetDirectoryName(pluginsDirectory)!, "SunEyeVision.Tool.*.dll"));
        Trace($"candidates={candidates.Count}");

        emitted = EmitByPairing(candidates, modulesRoot);
        Trace($"done emitted={emitted}");
        return emitted;
    }

    private static int TryEmitFromAssembly(string assemblyPath, string modulesRoot)
    {
        return 0;
    }

    /// <summary>两轮配对：先收集各程序集里的工具声明，再收集模块类型，按程序集名前缀配对后写声明。</summary>
    private static int EmitByPairing(List<string> candidates, string modulesRoot)
    {
        List<(ToolManifest Manifest, string AssemblyPath)> manifests = new List<(ToolManifest, string)>();
        List<(Type ModuleType, string AssemblyPath, string AssemblyName)> modules = new List<(Type, string, string)>();

        foreach (string assemblyPath in candidates)
        {
            Assembly assembly;
            try
            {
                assembly = Assembly.LoadFrom(assemblyPath);
            }
            catch (Exception loadError)
            {
                Trace($"load-fail {Path.GetFileName(assemblyPath)}: {loadError.GetType().Name}");
                continue;
            }

            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(type => type != null).ToArray()!;
            }

            foreach (Type type in types)
            {
                // 清单类型是 static class（反射表现为 abstract sealed），必须在 IsAbstract 过滤之前处理。
                PropertyInfo staticManifestEarly = type.GetProperty("Value", BindingFlags.Public | BindingFlags.Static);
                if (staticManifestEarly != null && staticManifestEarly.PropertyType == typeof(ToolManifest))
                {
                    try
                    {
                        if (staticManifestEarly.GetValue(null) is ToolManifest value)
                        {
                            manifests.Add((value, assemblyPath));
                            Trace($"manifest(static) {type.Name} id={value.Id} category={value.Category}");
                        }
                    }
                    catch (Exception staticError)
                    {
                        Exception deepest = staticError;
                    while (deepest.InnerException != null) { deepest = deepest.InnerException; }
                    Trace($"manifest-static-fail {type.Name}: {deepest.GetType().Name} :: {deepest.Message}");
                    }
                    continue;
                }

                if (type.IsAbstract)
                {
                    continue;
                }

                if (typeof(IVmModule).IsAssignableFrom(type))
                {
                    modules.Add((type, assemblyPath, assembly.GetName().Name!));
                    Trace($"module-type {assembly.GetName().Name}!{type.FullName}");
                    continue;
                }

                if (typeof(IToolDefinition).IsAssignableFrom(type))
                {
                    try
                    {
                        if (Activator.CreateInstance(type) is IToolDefinition definition && definition.ManifestSource is { } manifest)
                        {
                            manifests.Add((manifest, assemblyPath));
                            Trace($"manifest id={manifest.Id} category={manifest.Category} display={manifest.NodeDisplayType}");
                        }
                    }
                    catch (Exception createError)
                    {
                        Trace($"definition-create-fail {type.FullName}: {createError.GetType().Name}");
                    }
                }
            }
        }

        int emitted = 0;
        HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
        manifests = manifests.Where(entry => seen.Add(entry.Manifest.Id)).ToList();
        foreach ((ToolManifest manifest, string manifestAssemblyPath) in manifests)
        {
            string categoryRoot = Path.Combine(modulesRoot, manifest.Category);
            if (!Directory.Exists(categoryRoot))
            {
                Trace($"category-missing {manifest.Category} for {manifest.Id}");
                continue;
            }

            // 模块类型与声明通常分属两个程序集：模块程序集名以工具 Id 为前缀（Tool.X 与 Tool.X.Runtime）。
            // 优先同程序集配对（清单与模块类常在同一 Runtime 程序集），再退回按程序集名包含工具 Id。
            (Type ModuleType, string AssemblyPath, string AssemblyName) match =
                modules.FirstOrDefault(entry => string.Equals(entry.AssemblyPath, manifestAssemblyPath, StringComparison.OrdinalIgnoreCase));
            if (match.ModuleType == null)
            {
                match = modules.FirstOrDefault(entry => entry.AssemblyName.Contains(manifest.Id, StringComparison.Ordinal));
            }
            if (match.ModuleType == null)
            {
                Trace($"module-type-missing for {manifest.Id}");
                continue;
            }

            string moduleName = manifest.Id;
            string moduleDirectory = Path.Combine(categoryRoot, moduleName);
            Directory.CreateDirectory(moduleDirectory);
            ManifestDefaultsXmlExporter.WriteModuleDeclarationSet(manifest, moduleDirectory, moduleName);
            // 不复制程序集：发布载荷要求“一个组件只有一个文件”（Release.Common.ps1:315 身份查重），
            // 模块目录里的 {Info}Cs.dll 必须就是该组件的唯一住所；把根目录副本再拷进模块目录会造成
            // componentId 重复，封存直接失败。程序集落位由打包环节统一决定。
            Trace($"module-assembly required: {moduleName}Cs.dll <- {Path.GetFileName(match.AssemblyPath)} (打包环节落位)");
            // modulesRoot = <exe>/Module(sp)/x64，清单在 <exe>/ModulePathGenerate.txt（退两级）。
            string modulePathFile = Path.GetFullPath(Path.Combine(modulesRoot, "..", "..", "ModulePathGenerate.txt"));
            AppendModulePathEntry(modulePathFile, moduleName, manifest.Category, manifest.NodeDisplayType);
            emitted++;
            Trace($"emitted {moduleName} -> {moduleDirectory}");
        }

        return emitted;
    }

    private static void AppendModulePathEntry(string pathFile, string moduleName, string category, string displayType)
    {
        string fullPath = Path.GetFullPath(pathFile);
        string directory = Path.GetDirectoryName(fullPath)!;
        if (!Directory.Exists(directory))
        {
            return;
        }

        List<string> lines = File.Exists(fullPath)
            ? File.ReadAllLines(fullPath).ToList()
            : new List<string>();

        string prefix = moduleName + " #";
        lines.RemoveAll(line => line.StartsWith(prefix, StringComparison.Ordinal));
        string path = Path.Combine("Module(sp)", "x64", category, moduleName);
        lines.Add($"{moduleName} # {path} # {displayType}");
        File.WriteAllLines(fullPath, lines);
    }
}
