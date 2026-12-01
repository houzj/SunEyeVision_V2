using System.Runtime.CompilerServices;
using SunEyeVision.SourceCommon.UtilSpace;

namespace SunEyeVision.SourceParameter.ParamTab;

/// <summary>
/// 把本程序集里的 XML 节点类型登记进 <see cref="ActivatorWrap"/> 类型表。
/// </summary>
/// <remarks>
/// 原厂靠 <c>Librarys.Config</c>/注册表清单扫描程序集建表，本方按职责改名后清单里没有本程序集，
/// 节点名会解析不到并被静默跳过（<c>BaseNode.LoadNodeListE</c> 的 ignoreUnknown 分支），
/// 表现为原厂 <c>AlgorithmTab.xml</c> 解析出 0 个页签。
/// </remarks>
internal static class ParamTabNodeRegistration
{
    [ModuleInitializer]
    internal static void Register()
    {
        ActivatorWrap.RegisterAssembly(typeof(AlgorithmTabRoot).Assembly);
    }
}
