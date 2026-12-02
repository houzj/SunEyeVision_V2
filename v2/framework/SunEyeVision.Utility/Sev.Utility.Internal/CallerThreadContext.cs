using System;
using System.Threading;

namespace SunEyeVision.Utility.Internal;

/// <summary>
/// 调用上下文快照。原件通过 <c>Thread.GetLogicalCallContext</c> 与
/// <c>System.Web.HttpContext</c> 在线程上存取上下文，这两者在 .NET Core 均已移除；
/// 这里改用 <see cref="ExecutionContext"/> 捕获 AsyncLocal 流。
/// 说明：.NET Core 不允许把上下文"贴回"当前线程，<see cref="Apply"/> 只能在该上下文内执行一次切换，
/// 因此跨线程的调用上下文恢复属于已知行为差异（线程池的 AsyncLocal 由运行时自动流动）。
/// </summary>
internal sealed class CallerThreadContext
{
    private ExecutionContext? _context;

    public bool CapturedCallContext => _context is not null;

    /// <summary>.NET Core 无 System.Web，永远为 false。</summary>
    public bool CapturedHttpContext => false;

    private CallerThreadContext()
    {
    }

    public static CallerThreadContext Capture(bool captureCallContext, bool captureHttpContext)
    {
        var callerThreadContext = new CallerThreadContext();
        if (captureCallContext)
        {
            callerThreadContext._context = ExecutionContext.Capture();
        }
        return callerThreadContext;
    }

    public static void Apply(CallerThreadContext callerThreadContext)
    {
        if (callerThreadContext == null)
        {
            throw new ArgumentNullException(nameof(callerThreadContext));
        }
        if (callerThreadContext._context is { } captured)
        {
            ExecutionContext.Run(captured, static _ => { }, null);
        }
    }
}
