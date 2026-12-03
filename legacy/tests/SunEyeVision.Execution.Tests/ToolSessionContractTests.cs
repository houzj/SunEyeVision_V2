using System.Reflection;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Runtime;
using Xunit;

namespace SunEyeVision.Execution.Tests;

/// <summary>
/// 工具会话契约（驱动语义 D-3）：同一会话实例不会被并发复用；
/// 实现 <see cref="IReusableToolSession"/> 的工具按"空闲可用"复用且不随单次调用释放，
/// 未实现的工具每次调用新建并在调用结束时释放。工具作者据此决定能否在会话里保留状态。
/// </summary>
public sealed class ToolSessionContractTests
{
    private static RuntimeDirectorySnapshot PrepareDirectory()
    {
        var plain = new ToolComponentMetadata("session-plain", "SessionPlainProbe",
            ToolComponentRole.Runtime, FoundationContract.Major, FoundationContract.Minor);
        var reusable = new ToolComponentMetadata("session-reusable", "SessionReusableProbe",
            ToolComponentRole.Runtime, FoundationContract.Major, FoundationContract.Minor);
        return (RuntimeDirectorySnapshot)typeof(RuntimeDirectorySnapshot)
            .GetMethod("Prepare", BindingFlags.Static | BindingFlags.NonPublic)!
            .Invoke(null, new object[]
            {
                new[] { new ToolComponentRegistration(plain, typeof(SessionPlainProbeDefinition)),
                        new ToolComponentRegistration(reusable, typeof(SessionReusableProbeDefinition)) }
            })!;
    }

    [Fact]
    public void Non_reusable_sessions_are_created_per_acquire_and_disposed_with_the_lease()
    {
        var directory = PrepareDirectory();
        var definition = directory.TryCreateDefinition("SessionPlainProbe")!;
        SessionPlainProbeDefinition.Reset();

        var first = directory.AcquireSession(definition);
        var second = directory.AcquireSession(definition);
        Assert.NotSame(first.Session, second.Session);
        Assert.Equal(2, SessionPlainProbeDefinition.Created);

        first.Dispose();
        second.Dispose();
        // 非复用会话随租约释放立即释放，不进入缓存。
        Assert.Equal(2, SessionPlainProbeDefinition.Disposed);
    }

    [Fact]
    public void Reusable_session_is_reused_only_while_idle_and_survives_lease_disposal()
    {
        var directory = PrepareDirectory();
        var definition = directory.TryCreateDefinition("SessionReusableProbe")!;
        SessionReusableProbeDefinition.Reset();

        var first = directory.AcquireSession(definition);
        var session = first.Session;
        // 占用中的会话不得并发复用：第二次获取必须新建。
        var busy = directory.AcquireSession(definition);
        Assert.NotSame(session, busy.Session);
        busy.Dispose();

        first.Dispose();
        // 释放后回到空闲池，复用同一个实例，且没有被释放。
        var again = directory.AcquireSession(definition);
        Assert.Same(session, again.Session);
        again.Dispose();
        Assert.Equal(2, SessionReusableProbeDefinition.Created);
        Assert.Equal(0, SessionReusableProbeDefinition.Disposed);
    }
}

public sealed class SessionPlainProbeSession : IToolSession<SessionPlainProbeSettings, SessionPlainProbeOutput>
{
    public ValueTask<ToolOutcome<SessionPlainProbeOutput>> ExecuteAsync(ToolInvocation<SessionPlainProbeSettings> invocation)
        => ValueTask.FromResult(new ToolOutcome<SessionPlainProbeOutput>(true, new SessionPlainProbeOutput(),
            BusinessJudgment.Pass, Array.Empty<Diagnostic>()));
    public ValueTask DisposeAsync()
    {
        SessionPlainProbeDefinition.Disposed++;
        return ValueTask.CompletedTask;
    }
}

public sealed class SessionReusableProbeSession : IToolSession<SessionReusableProbeSettings, SessionReusableProbeOutput>, IReusableToolSession
{
    public ValueTask<ToolOutcome<SessionReusableProbeOutput>> ExecuteAsync(ToolInvocation<SessionReusableProbeSettings> invocation)
        => ValueTask.FromResult(new ToolOutcome<SessionReusableProbeOutput>(true, new SessionReusableProbeOutput(),
            BusinessJudgment.Pass, Array.Empty<Diagnostic>()));
    public ValueTask DisposeAsync()
    {
        SessionReusableProbeDefinition.Disposed++;
        return ValueTask.CompletedTask;
    }
}

public sealed record SessionPlainProbeSettings : IToolSettings<SessionPlainProbeSettings> { public SessionPlainProbeSettings Freeze() => this with { }; }
public sealed record SessionReusableProbeSettings : IToolSettings<SessionReusableProbeSettings> { public SessionReusableProbeSettings Freeze() => this with { }; }
public sealed class SessionPlainProbeOutput : IToolOutput { public IReadOnlyDictionary<string, object?> ToValues() => new Dictionary<string, object?>(); }
public sealed class SessionReusableProbeOutput : IToolOutput { public IReadOnlyDictionary<string, object?> ToValues() => new Dictionary<string, object?>(); }

public sealed class SessionPlainProbeDefinition : IToolDefinition<SessionPlainProbeSettings, SessionPlainProbeOutput>, IToolSettingsFields, IToolCatalogProvider
{
    internal static int Created, Disposed;
    internal static void Reset() { Created = 0; Disposed = 0; }
    private static readonly ToolSchema Schema = new(Array.Empty<Port>(), Array.Empty<Port>());
    public string ToolId => "SessionPlainProbe";
    public ToolCatalogDescriptor Catalog { get; } = new("普通会话测试工具", "会话不复用", "generic", "测试", 0);
    public ToolSchema Describe() => Schema;
    public ToolSchema SettingsSchema { get; } = new(Array.Empty<Port>(), Array.Empty<Port>());
    public InputValues ReadSettings(object settings) => new(SettingsSchema.Inputs, new Dictionary<string, object?>());
    public object MaterializeSettings(InputValues values) => new SessionPlainProbeSettings();
    public IReadOnlyList<Diagnostic> Validate(SessionPlainProbeSettings settings) => Array.Empty<Diagnostic>();
    public ToolCapabilities Capabilities() => ToolCapabilities.None;
    public IToolSession<SessionPlainProbeSettings, SessionPlainProbeOutput> CreateSession() { Created++; return new SessionPlainProbeSession(); }
}

public sealed class SessionReusableProbeDefinition : IToolDefinition<SessionReusableProbeSettings, SessionReusableProbeOutput>, IToolSettingsFields, IToolCatalogProvider
{
    internal static int Created, Disposed;
    internal static void Reset() { Created = 0; Disposed = 0; }
    private static readonly ToolSchema Schema = new(Array.Empty<Port>(), Array.Empty<Port>());
    public string ToolId => "SessionReusableProbe";
    public ToolCatalogDescriptor Catalog { get; } = new("复用会话测试工具", "会话按空闲复用", "generic", "测试", 0);
    public ToolSchema Describe() => Schema;
    public ToolSchema SettingsSchema { get; } = new(Array.Empty<Port>(), Array.Empty<Port>());
    public InputValues ReadSettings(object settings) => new(SettingsSchema.Inputs, new Dictionary<string, object?>());
    public object MaterializeSettings(InputValues values) => new SessionReusableProbeSettings();
    public IReadOnlyList<Diagnostic> Validate(SessionReusableProbeSettings settings) => Array.Empty<Diagnostic>();
    public ToolCapabilities Capabilities() => ToolCapabilities.None;
    public IToolSession<SessionReusableProbeSettings, SessionReusableProbeOutput> CreateSession() { Created++; return new SessionReusableProbeSession(); }
}
