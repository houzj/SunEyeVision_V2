using System.Runtime.CompilerServices;

// 模块框架的托管实现：对外只暴露给产品内部程序集（原厂 ModuleFrame 通过 C 导出对客户端提供能力，
// 这里以 InternalsVisibleTo 取代，保证类型不进入公开 API 面）。
[assembly: InternalsVisibleTo("SunEyeVision.Core")]
